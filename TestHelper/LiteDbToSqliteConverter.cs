using System.Data.Common;
using Aya.Contract.Models;
using Hestia.Contract.Models;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Neotoma.Contract.Models;
using Nestor.Db.Helpers;
using Nestor.Db.LiteDb.Helpers;
using Nestor.Db.Models;
using Nestor.Db.Services;
using Rooster.Contract.Models;
using Sprava.Services;
using Turtle.Contract.Models;
using UltraLiteDB;

public static class LiteDbToSqliteConverter
{
    private const int InsertBatchSize = 20;

    public static async Task<IReadOnlyDictionary<string, int>> ConvertAsync(
        string sourcePath,
        string destinationPath,
        CancellationToken ct = default
    )
    {
        var source = new FileInfo(Path.GetFullPath(sourcePath));
        var destination = new FileInfo(Path.GetFullPath(destinationPath));

        if (!source.Exists)
        {
            throw new FileNotFoundException(
                "The LiteDB source file does not exist.",
                source.FullName
            );
        }

        if (PathsEqual(source.FullName, destination.FullName))
        {
            throw new ArgumentException("Source and destination paths must be different.");
        }

        if (destination.Exists)
        {
            throw new IOException($"Destination file already exists: {destination.FullName}");
        }

        var destinationDirectory = destination.DirectoryName;

        if (destinationDirectory is null || !Directory.Exists(destinationDirectory))
        {
            throw new DirectoryNotFoundException(
                $"Destination directory does not exist: {destinationDirectory}"
            );
        }

        var temporary = new FileInfo($"{destination.FullName}.{Guid.NewGuid():N}.tmp");
        var sourceCopy = new FileInfo(temporary.FullName + ".litedb");
        var sourceCopyCreated = false;

        using (new FileStream(temporary.FullName, FileMode.CreateNew, FileAccess.ReadWrite)) { }

        try
        {
            await using (
                var input = new FileStream(
                    source.FullName,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.None
                )
            )
            {
                if (input.Length == 0)
                {
                    throw new InvalidDataException("The LiteDB source file is empty.");
                }

                await using var copy = new FileStream(
                    sourceCopy.FullName,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None
                );
                sourceCopyCreated = true;
                await input.CopyToAsync(copy, ct);
            }

            var counts = await ConvertCoreAsync(sourceCopy, temporary, ct);
            System.IO.File.Move(temporary.FullName, destination.FullName);

            return counts;
        }
        catch
        {
            DeleteIfExists(temporary.FullName);
            DeleteIfExists(temporary.FullName + "-journal");
            DeleteIfExists(temporary.FullName + "-wal");
            DeleteIfExists(temporary.FullName + "-shm");

            throw;
        }
        finally
        {
            if (sourceCopyCreated)
            {
                DeleteIfExists(sourceCopy.FullName);
            }
        }
    }

    private static async Task<IReadOnlyDictionary<string, int>> ConvertCoreAsync(
        FileInfo sourceFile,
        FileInfo destinationFile,
        CancellationToken ct
    )
    {
        using var source = new UltraLiteDatabase(
            new ConnectionString { Filename = sourceFile.FullName }
        );
        using var loggerFactory = LoggerFactory.Create(_ => { });

        var database = new AdoDatabase(
            new ConverterConnectionFactory(destinationFile),
            loggerFactory
        );

        await ISpravaServiceProvider.GetMigrator().MigrateAsync(database, ct);
        await EnsureFileObjectHashColumnAsync(database, ct);
        await EnsureIdempotentTableAsync(database, ct);

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);

        await database.ExecuteAsync(
            async command =>
            {
                await ExecutePragmaAsync(command, "PRAGMA defer_foreign_keys = ON;", ct);

                counts.Add(
                    "FileEntity",
                    await ImportCollectionAsync<FileEntity>(
                        source,
                        command,
                        "FileEntity",
                        document => document.ToFileEntity(),
                        () => new FileEntity().ToBsonDocument(),
                        entities => entities.CreateInsertQuery(),
                        ct
                    )
                );

                counts.Add(
                    "ToDoEntity",
                    await ImportCollectionAsync<ToDoEntity>(
                        source,
                        command,
                        "ToDoEntity",
                        document => document.ToToDoEntity(),
                        () => new ToDoEntity().ToBsonDocument(),
                        entities => entities.CreateInsertQuery(),
                        ct
                    )
                );

                counts.Add(
                    "CredentialEntity",
                    await ImportCollectionAsync<CredentialEntity>(
                        source,
                        command,
                        "CredentialEntity",
                        document => document.ToCredentialEntity(),
                        () => new CredentialEntity().ToBsonDocument(),
                        entities => entities.CreateInsertQuery(),
                        ct
                    )
                );

                counts.Add(
                    "FileObjectEntity",
                    await ImportCollectionAsync<FileObjectEntity>(
                        source,
                        command,
                        "FileObjectEntity",
                        document => document.ToFileObjectEntity(),
                        () => new FileObjectEntity().ToBsonDocument(),
                        entities => entities.CreateInsertQuery(),
                        ct
                    )
                );

                counts.Add(
                    "AlarmEntity",
                    await ImportCollectionAsync<AlarmEntity>(
                        source,
                        command,
                        "AlarmEntity",
                        document => document.ToAlarmEntity(),
                        () => new AlarmEntity().ToBsonDocument(),
                        entities => entities.CreateInsertQuery(),
                        ct
                    )
                );

                counts.Add(
                    "ObjectEntity",
                    await ImportCollectionAsync<ObjectEntity>(
                        source,
                        command,
                        "ObjectEntity",
                        document => document.ToObjectEntity(),
                        () => new ObjectEntity().ToBsonDocument(),
                        entities => entities.CreateInsertQuery(),
                        ct
                    )
                );

                counts.Add(
                    "IdempotentEntity",
                    await ImportCollectionAsync<IdempotentEntity>(
                        source,
                        command,
                        "IdempotentEntity",
                        document => document.ToIdempotentEntity(),
                        () => new IdempotentEntity().ToBsonDocument(),
                        entities => entities.CreateInsertQuery(),
                        ct
                    )
                );

                command.CommandText = "PRAGMA foreign_key_check;";
                command.Parameters.Clear();
                await using var violations = await command.ExecuteReaderAsync(ct);
                if (await violations.ReadAsync(ct))
                {
                    throw new InvalidDataException(
                        $"Foreign key violation in SQLite table '{violations.GetString(0)}'."
                    );
                }
            },
            ct
        );

        return counts;
    }

    private static decimal? ReadDecimal(BsonValue value)
    {
        return value.IsNull ? null : value.AsDecimal;
    }

    private static char? ReadChar(BsonValue value)
    {
        if (value.IsNull)
        {
            return null;
        }

        return value.AsString[0];
    }

    private static Guid? ReadGuid(BsonValue value)
    {
        return value.IsNull ? null : value.AsGuid;
    }

    private static DateTime? ReadDateTime(BsonValue value)
    {
        return value.IsNull ? null : value.AsDateTime;
    }

    private static async ValueTask EnsureFileObjectHashColumnAsync(
        IAdoDatabase database,
        CancellationToken ct
    )
    {
        var columnCount = await database.ExecuteAsync(
            command =>
                command.ExecuteScalarAsync(
                    new SqlQuery(
                        "SELECT COUNT(*) FROM pragma_table_info('FileObjects') WHERE name = 'Hash';"
                    ),
                    ct
                ),
            ct
        );

        if (Convert.ToInt64(columnCount) > 0)
        {
            return;
        }

        await database.ExecuteAsync(
            command =>
                command.ExecuteNonQueryAsync(
                    new SqlQuery(
                        "ALTER TABLE FileObjects ADD COLUMN Hash TEXT NOT NULL DEFAULT '';"
                    ),
                    ct
                ),
            ct
        );
    }

    private static async ValueTask EnsureIdempotentTableAsync(
        IAdoDatabase database,
        CancellationToken ct
    )
    {
        await database.ExecuteAsync(
            command =>
                command.ExecuteNonQueryAsync(
                    new SqlQuery(
                        @"
CREATE TABLE IF NOT EXISTS Idempotents (
    Id TEXT PRIMARY KEY NOT NULL,
    Data BLOB NOT NULL,
    DataType TEXT NOT NULL,
    CreatedAt INTEGER NOT NULL
);"
                    ),
                    ct
                ),
            ct
        );
    }

    private static async ValueTask<int> ImportCollectionAsync<TEntity>(
        UltraLiteDatabase source,
        DbCommand command,
        string collectionName,
        Func<BsonDocument, TEntity> readEntity,
        Func<BsonDocument> createDefaultDocument,
        Func<TEntity[], SqlQuery> createInsertQuery,
        CancellationToken ct
    )
    {
        if (!source.CollectionExists(collectionName))
        {
            return 0;
        }

        var collection = source.GetCollection(collectionName);
        var batch = new List<TEntity>(InsertBatchSize);
        var count = 0;

        foreach (var sourceDocument in collection.FindAll())
        {
            if (!sourceDocument.ContainsKey("_id") || sourceDocument["_id"].IsNull)
            {
                throw new InvalidDataException(
                    $"Collection '{collectionName}' contains a document without an identifier."
                );
            }

            var document = createDefaultDocument();

            foreach (var (key, value) in sourceDocument)
            {
                document[key] = value;
            }

            batch.Add(readEntity(document));

            if (batch.Count == InsertBatchSize)
            {
                await InsertBatchAsync(command, batch, createInsertQuery, ct);
                count += batch.Count;
                batch.Clear();
            }
        }

        if (batch.Count > 0)
        {
            await InsertBatchAsync(command, batch, createInsertQuery, ct);
            count += batch.Count;
        }

        return count;
    }

    private static async ValueTask InsertBatchAsync<TEntity>(
        DbCommand command,
        List<TEntity> batch,
        Func<TEntity[], SqlQuery> createInsertQuery,
        CancellationToken ct
    )
    {
        await command.ExecuteNonQueryAsync(createInsertQuery(batch.ToArray()), ct);
    }

    private static async ValueTask ExecutePragmaAsync(
        DbCommand command,
        string pragma,
        CancellationToken ct
    )
    {
        command.CommandText = pragma;
        command.Parameters.Clear();
        await command.ExecuteNonQueryAsync(ct);
    }

    private static bool PathsEqual(string left, string right)
    {
        return string.Equals(
            left,
            right,
            OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal
        );
    }

    private static void DeleteIfExists(string path)
    {
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
    }

    private sealed class ConverterConnectionFactory(FileInfo file) : IDbConnectionFactory
    {
        public DbConnection Create()
        {
            return new SqliteConnection(
                new SqliteConnectionStringBuilder
                {
                    DataSource = file.FullName,
                    Pooling = false,
                }.ConnectionString
            );
        }
    }
}
