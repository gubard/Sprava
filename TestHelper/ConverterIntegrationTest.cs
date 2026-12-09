using Aya.Contract.Models;
using Hestia.Contract.Models;
using Microsoft.Data.Sqlite;
using Neotoma.Contract.Models;
using Nestor.Db.Models;
using Rooster.Contract.Models;
using Turtle.Contract.Models;
using UltraLiteDB;

public static class ConverterIntegrationTest
{
    public static async Task RunAsync()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            $"sprava-converter-test-{Guid.NewGuid():N}"
        );

        Directory.CreateDirectory(directory);

        try
        {
            await VerifyAllCollectionsAsync(directory);
            await VerifyEmptyDatabaseAsync(directory);
            await VerifyExistingDestinationIsPreservedAsync(directory);
            await VerifyFailedConversionIsRemovedAsync(directory);
            await VerifyInvalidReferenceIsRejectedAsync(directory);
            await VerifyForwardReferencesAcrossBatchesAsync(directory);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static async Task VerifyAllCollectionsAsync(string directory)
    {
        var sourcePath = Path.Combine(directory, "source.litedb");
        var destinationPath = Path.Combine(directory, "converted.sqlite");

        var fileId = Guid.NewGuid();
        var parentToDoId = Guid.NewGuid();
        var childToDoId = Guid.NewGuid();
        var parentCredentialId = Guid.NewGuid();
        var childCredentialId = Guid.NewGuid();
        var fileObjectId = Guid.NewGuid();
        var alarmId = Guid.NewGuid();
        var idempotentId = Guid.NewGuid();
        var blob = new byte[] { 0, 1, 2, 128, 255 };
        var dueDateTime = new DateTimeOffset(2025, 6, 7, 8, 9, 10, TimeSpan.FromHours(2));

        using (var source = new UltraLiteDatabase(new ConnectionString(sourcePath)))
        {
            source
                .GetFileEntityCollection()
                .Insert(new FileEntity { Id = fileId, Name = "primary" }.ToBsonDocument());

            source
                .GetFileEntityCollection()
                .Insert(new BsonDocument { ["_id"] = Guid.NewGuid(), ["Name"] = "partial" });

            source
                .GetToDoEntityCollection()
                .Insert(
                    new ToDoEntity
                    {
                        Id = childToDoId,
                        Name = "child",
                        ParentId = parentToDoId,
                        OrderIndex = 4_000_000_001,
                        DueDate = new DateOnly(2025, 6, 7),
                    }.ToBsonDocument()
                );

            source
                .GetToDoEntityCollection()
                .Insert(new ToDoEntity { Id = parentToDoId, Name = "parent" }.ToBsonDocument());

            source
                .GetCredentialEntityCollection()
                .Insert(
                    new CredentialEntity
                    {
                        Id = childCredentialId,
                        Name = "child credential",
                        ParentId = parentCredentialId,
                    }.ToBsonDocument()
                );

            source
                .GetCredentialEntityCollection()
                .Insert(
                    new CredentialEntity
                    {
                        Id = parentCredentialId,
                        Name = "parent credential",
                    }.ToBsonDocument()
                );

            source
                .GetFileObjectEntityCollection()
                .Insert(
                    new FileObjectEntity
                    {
                        Id = fileObjectId,
                        Description = "file object",
                        Path = "documents/item.bin",
                        Hash = "sample-hash",
                        Data = blob,
                    }.ToBsonDocument()
                );

            source
                .GetAlarmEntityCollection()
                .Insert(
                    new AlarmEntity
                    {
                        Id = alarmId,
                        Name = "alarm",
                        DueDateTime = dueDateTime,
                        IsCompleted = true,
                    }.ToBsonDocument()
                );

            var eventDocument = new EventEntity
            {
                EntityId = fileId,
                EntityType = nameof(FileEntity),
                EntityProperty = nameof(FileEntity.Name),
                UserId = "test-user",
                CreatedAt = dueDateTime,
                EntityUInt32Value = 4_000_000_001,
                EntityByteArrayValue = blob,
                EntityDateTimeOffsetValue = dueDateTime,
                EntityDateOnlyValue = new DateOnly(2024, 2, 29),
                EntityTimeOnlyValue = new TimeOnly(12, 34, 56),
                EntityTimeSpanValue = TimeSpan.FromMinutes(90),
                TransactionId = Guid.NewGuid(),
            }.ToBsonDocument();
            eventDocument["_id"] = 1001L;
            source.GetEventEntityCollection().Insert(eventDocument);

            source
                .GetObjectEntityCollection()
                .Insert(
                    new ObjectEntity
                    {
                        Key = "test-object",
                        Content = blob,
                        ContentType = "json",
                    }.ToBsonDocument()
                );

            source
                .GetIdempotentEntityCollection()
                .Insert(
                    new IdempotentEntity
                    {
                        Id = idempotentId,
                        Data = blob,
                        DataType = "json",
                        CreatedAt = dueDateTime,
                    }.ToBsonDocument()
                );
        }

        var sourceBefore = await System.IO.File.ReadAllBytesAsync(sourcePath);
        var counts = await LiteDbToSqliteConverter.ConvertAsync(sourcePath, destinationPath);
        var sourceAfter = await System.IO.File.ReadAllBytesAsync(sourcePath);
        Assert(sourceBefore.SequenceEqual(sourceAfter), "source remains unchanged");

        Assert(counts["FileEntity"] == 2, "FileEntity count");
        Assert(counts["ToDoEntity"] == 2, "ToDoEntity count");
        Assert(counts["CredentialEntity"] == 2, "CredentialEntity count");
        Assert(counts["FileObjectEntity"] == 1, "FileObjectEntity count");
        Assert(counts["AlarmEntity"] == 1, "AlarmEntity count");
        Assert(counts["EventEntity"] == 1, "EventEntity count");
        Assert(counts["ObjectEntity"] == 1, "ObjectEntity count");
        Assert(counts["IdempotentEntity"] == 1, "IdempotentEntity count");

        await using var connection = await OpenSqliteAsync(destinationPath);

        Assert(
            await ReadInt64Async(connection, "SELECT COUNT(*) FROM Migrations") > 0,
            "migrations"
        );
        Assert(await ReadInt64Async(connection, "SELECT COUNT(*) FROM Files") == 2, "Files rows");
        Assert(await ReadInt64Async(connection, "SELECT COUNT(*) FROM ToDos") == 2, "ToDos rows");
        Assert(
            await ReadInt64Async(connection, "SELECT COUNT(*) FROM Credentials") == 2,
            "Credentials rows"
        );
        Assert(
            await ReadInt64Async(connection, "SELECT COUNT(*) FROM FileObjects") == 1,
            "FileObjects rows"
        );
        Assert(await ReadInt64Async(connection, "SELECT COUNT(*) FROM Alarms") == 1, "Alarms rows");
        Assert(await ReadInt64Async(connection, "SELECT COUNT(*) FROM Events") == 1, "Events rows");
        Assert(
            await ReadInt64Async(connection, "SELECT COUNT(*) FROM Objects") == 1,
            "Objects rows"
        );
        Assert(
            await ReadInt64Async(connection, "SELECT COUNT(*) FROM Idempotents") == 1,
            "Idempotents rows"
        );

        Assert(
            await ReadStringAsync(connection, "SELECT Icon FROM Files WHERE Name = 'partial'")
                == string.Empty,
            "default value for missing FileEntity fields"
        );
        var storedOrderIndex = await ReadInt64Async(
            connection,
            "SELECT OrderIndex FROM ToDos WHERE Name = 'child'"
        );
        Assert(storedOrderIndex == 4_000_000_001, $"unsigned ToDo value ({storedOrderIndex})");
        var storedCredentialParentId = await ReadStringAsync(
            connection,
            "SELECT ParentId FROM Credentials WHERE Name = 'child credential'"
        );
        var storedParentCredentialId = await ReadStringAsync(
            connection,
            "SELECT Id FROM Credentials WHERE Name = 'parent credential'"
        );
        Assert(storedCredentialParentId == storedParentCredentialId, "credential self-reference");
        Assert(Guid.Parse(storedCredentialParentId!) == parentCredentialId, "credential parent ID");
        Assert(
            Guid.Parse(
                (
                    await ReadStringAsync(
                        connection,
                        "SELECT Id FROM Credentials WHERE Name = 'child credential'"
                    )
                )!
            ) == childCredentialId,
            "credential ID"
        );
        Assert(
            await ReadInt64Async(connection, "SELECT DueDate FROM ToDos WHERE Name = 'child'")
                == new DateOnly(2025, 6, 7).DayNumber,
            "ToDo date"
        );
        Assert(
            await ReadInt64Async(connection, "SELECT DueDateTime FROM Alarms WHERE Name = 'alarm'")
                == dueDateTime.UtcTicks,
            "alarm timestamp"
        );
        Assert(
            (
                await ReadBytesAsync(
                    connection,
                    "SELECT Data FROM FileObjects WHERE Path = 'documents/item.bin'"
                )
            ).SequenceEqual(blob),
            "file object binary data"
        );
        Assert(
            await ReadStringAsync(
                connection,
                "SELECT Hash FROM FileObjects WHERE Path = 'documents/item.bin'"
            ) == "sample-hash",
            "file object hash"
        );
        Assert(
            (
                await ReadBytesAsync(
                    connection,
                    "SELECT Data FROM Idempotents WHERE DataType = 'json'"
                )
            ).SequenceEqual(blob),
            "idempotent binary data"
        );
        Assert(
            await ReadInt64Async(connection, "SELECT EntityUInt32Value FROM Events")
                == 4_000_000_001,
            "event unsigned value"
        );
        Assert(
            await ReadInt64Async(
                connection,
                "SELECT COUNT(*) FROM Events WHERE EntityByteValue IS NULL AND EntityCharValue IS NULL"
            ) == 1,
            "event null values"
        );
        Assert(await ReadInt64Async(connection, "SELECT Id FROM Events") == 1001, "event ID");
        Assert(
            await ReadInt64Async(connection, "SELECT EntityDateOnlyValue FROM Events")
                == new DateOnly(2024, 2, 29).DayNumber,
            "event date"
        );
        Assert(
            await ReadInt64Async(connection, "SELECT EntityTimeOnlyValue FROM Events")
                == new TimeOnly(12, 34, 56).Ticks,
            "event time"
        );
        Assert(
            await ReadInt64Async(connection, "SELECT EntityTimeSpanValue FROM Events")
                == TimeSpan.FromMinutes(90).Ticks,
            "event time span"
        );
        Assert(
            (
                await ReadBytesAsync(connection, "SELECT EntityByteArrayValue FROM Events")
            ).SequenceEqual(blob),
            "event binary data"
        );
    }

    private static async Task VerifyEmptyDatabaseAsync(string directory)
    {
        var sourcePath = Path.Combine(directory, "empty.litedb");
        var destinationPath = Path.Combine(directory, "empty.sqlite");

        using (var source = new UltraLiteDatabase(new ConnectionString(sourcePath)))
        {
            source
                .GetFileEntityCollection()
                .Insert(
                    new FileEntity { Id = Guid.NewGuid(), Name = "discarded" }.ToBsonDocument()
                );
            source.DropFileEntityCollection();
        }

        var counts = await LiteDbToSqliteConverter.ConvertAsync(sourcePath, destinationPath);

        Assert(counts.Values.All(count => count == 0), "empty source counts");

        await using var connection = await OpenSqliteAsync(destinationPath);
        Assert(
            await ReadInt64Async(connection, "SELECT COUNT(*) FROM Migrations") > 0,
            "empty schema"
        );
    }

    private static async Task VerifyExistingDestinationIsPreservedAsync(string directory)
    {
        var sourcePath = Path.Combine(directory, "source.litedb");
        var destinationPath = Path.Combine(directory, "converted.sqlite");
        var before = await System.IO.File.ReadAllBytesAsync(destinationPath);

        await AssertThrowsAsync<IOException>(
            () => LiteDbToSqliteConverter.ConvertAsync(sourcePath, destinationPath),
            "existing destination"
        );

        var after = await System.IO.File.ReadAllBytesAsync(destinationPath);
        Assert(before.SequenceEqual(after), "existing destination remains unchanged");
    }

    private static async Task VerifyFailedConversionIsRemovedAsync(string directory)
    {
        var sourcePath = Path.Combine(directory, "invalid.litedb");
        var destinationPath = Path.Combine(directory, "invalid.sqlite");

        using (var source = new UltraLiteDatabase(new ConnectionString(sourcePath)))
        {
            source.GetCollection("FileEntity").Insert(new BsonDocument { ["_id"] = "not-a-guid" });
        }

        await AssertThrowsAsync<Exception>(
            () => LiteDbToSqliteConverter.ConvertAsync(sourcePath, destinationPath),
            "invalid source document"
        );

        Assert(!System.IO.File.Exists(destinationPath), "failed conversion leaves no destination");
        Assert(
            !Directory
                .EnumerateFiles(directory)
                .Any(path => path.StartsWith(destinationPath, StringComparison.Ordinal)),
            "failed conversion removes its temporary output"
        );
    }

    private static async Task VerifyInvalidReferenceIsRejectedAsync(string directory)
    {
        var sourcePath = Path.Combine(directory, "orphan.litedb");
        var destinationPath = Path.Combine(directory, "orphan.sqlite");

        using (var source = new UltraLiteDatabase(new ConnectionString(sourcePath)))
        {
            source
                .GetCredentialEntityCollection()
                .Insert(
                    new CredentialEntity
                    {
                        Id = Guid.NewGuid(),
                        Name = "orphan",
                        ParentId = Guid.NewGuid(),
                    }.ToBsonDocument()
                );
        }

        await AssertThrowsAsync<InvalidDataException>(
            () => LiteDbToSqliteConverter.ConvertAsync(sourcePath, destinationPath),
            "invalid credential parent"
        );
        Assert(!System.IO.File.Exists(destinationPath), "orphan leaves no destination");
        Assert(
            !Directory
                .EnumerateFiles(directory)
                .Any(path => path.StartsWith(destinationPath, StringComparison.Ordinal)),
            "orphan removes temporary files"
        );
    }

    private static async Task VerifyForwardReferencesAcrossBatchesAsync(string directory)
    {
        var sourcePath = Path.Combine(directory, "forward.litedb");
        var destinationPath = Path.Combine(directory, "forward.sqlite");
        var parentId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");

        using (var source = new UltraLiteDatabase(new ConnectionString(sourcePath)))
        {
            var collection = source.GetCredentialEntityCollection();
            for (var i = 1; i <= 25; i++)
            {
                collection.Insert(
                    new CredentialEntity
                    {
                        Id = new Guid(i, 0, 0, new byte[8]),
                        Name = $"child {i}",
                        ParentId = parentId,
                    }.ToBsonDocument()
                );
            }

            collection.Insert(
                new CredentialEntity { Id = parentId, Name = "parent" }.ToBsonDocument()
            );
            Assert(
                collection.FindAll().Last()["_id"].AsGuid == parentId,
                "parent is read after multiple child batches"
            );
        }

        var counts = await LiteDbToSqliteConverter.ConvertAsync(sourcePath, destinationPath);
        Assert(counts["CredentialEntity"] == 26, "forward references across batches");
        await using var connection = await OpenSqliteAsync(destinationPath);
        Assert(
            await ReadInt64Async(connection, "SELECT COUNT(*) FROM Credentials") == 26,
            "all credentials imported"
        );
    }

    private static async Task<SqliteConnection> OpenSqliteAsync(string path)
    {
        var connection = new SqliteConnection(
            new SqliteConnectionStringBuilder { DataSource = path }.ConnectionString
        );

        await connection.OpenAsync();

        return connection;
    }

    private static async Task<long> ReadInt64Async(
        SqliteConnection connection,
        string sql,
        params (string Name, object Value)[] parameters
    )
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);

        return Convert.ToInt64(await command.ExecuteScalarAsync());
    }

    private static async Task<string?> ReadStringAsync(
        SqliteConnection connection,
        string sql,
        params (string Name, object Value)[] parameters
    )
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);

        return (string?)await command.ExecuteScalarAsync();
    }

    private static async Task<byte[]> ReadBytesAsync(
        SqliteConnection connection,
        string sql,
        params (string Name, object Value)[] parameters
    )
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        AddParameters(command, parameters);

        return (byte[])(await command.ExecuteScalarAsync())!;
    }

    private static void AddParameters(
        SqliteCommand command,
        (string Name, object Value)[] parameters
    )
    {
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }
    }

    private static async Task AssertThrowsAsync<TException>(Func<Task> action, string scenario)
        where TException : Exception
    {
        try
        {
            await action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Expected {typeof(TException).Name}: {scenario}.");
    }

    private static void Assert(bool condition, string scenario)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"Integration test failed: {scenario}.");
        }
    }
}
