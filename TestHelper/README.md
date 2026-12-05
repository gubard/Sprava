# TestHelper

TestHelper can convert an existing Sprava LiteDB file into a new SQLite database.
The source file is read without modification, and an existing destination file is never overwritten.

```bash
dotnet run --project TestHelper/TestHelper.csproj -- --convert /path/to/source.litedb /path/to/destination.sqlite
```

The destination directory must already exist. On success, the command prints the number of imported
records for each collection. On failure, it returns a non-zero exit code and removes only its own
incomplete temporary database.

Close Sprava before converting. The converter copies the source into the destination directory,
so sufficient free space is needed for both the LiteDB copy and the SQLite database. Encrypted
LiteDB databases are not supported.

Run the converter integration checks with:

```bash
dotnet run --project TestHelper/TestHelper.csproj -- --self-test
```

Running TestHelper without arguments preserves the existing environment-folder diagnostic output.