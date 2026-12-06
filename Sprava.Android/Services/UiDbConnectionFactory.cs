using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Threading;
using Gaia.Services;
using Inanna.Models;
using Microsoft.Extensions.Logging;
using Nestor.Db.Services;
using Nestor.Db.Sqlite.Services;

namespace Sprava.Android.Services;

public sealed class UiDbConnectionFactory : IDbConnectionFactory
{
    public UiDbConnectionFactory(
        AppState appState,
        IMigrator migrator,
        IStorageService storageService,
        ILoggerFactory logger
    )
    {
        _appState = appState;
        _migrator = migrator;
        _storageService = storageService;
        _logger = logger;
        _factories = new();
    }

    public DbConnection Create()
    {
        var dbFile = CreateDbFile();
        InitDbContextAsync(dbFile);

        return _factories[dbFile].Create();
    }

    private readonly AppState _appState;
    private readonly IMigrator _migrator;
    private readonly IStorageService _storageService;
    private readonly Dictionary<FileInfo, IDbConnectionFactory> _factories;
    private readonly ILoggerFactory _logger;

    private FileInfo CreateDbFile()
    {
        if (_appState.User is null)
        {
            return new($"{_storageService.GetAppDirectory()}/sprava.sqlite");
        }

        return new($"{_storageService.GetAppDirectory()}/{_appState.User.Id}.sqlite");
    }

    private void InitDbContextAsync(FileInfo file)
    {
        if (_factories.ContainsKey(file))
        {
            return;
        }

        var factory = new FileSqliteDbConnectionFactory(file);
        _migrator.MigrateAsync(new AdoDatabase(factory, _logger), CancellationToken.None);
        _factories.Add(file, factory);
    }
}
