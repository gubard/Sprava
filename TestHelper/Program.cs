using Gaia.Helpers;

if (args.Length == 0)
{
    var folders = Enum.GetValues<Environment.SpecialFolder>();

    Console.WriteLine($"OS: {OsHelper.OsType}");

    foreach (var folder in folders)
    {
        Console.WriteLine($"{folder}: {folder.GetPath()}");
    }
}
else if (args is ["--convert", var sourcePath, var destinationPath])
{
    try
    {
        var counts = await LiteDbToSqliteConverter.ConvertAsync(sourcePath, destinationPath);

        foreach (var (collectionName, count) in counts)
        {
            Console.WriteLine($"{collectionName}: {count}");
        }

        Console.WriteLine($"Converted database to {Path.GetFullPath(destinationPath)}");
    }
    catch (Exception exception)
    {
        Console.Error.WriteLine($"Conversion failed: {exception.Message}");
        Environment.ExitCode = 1;
    }
}
else if (args is ["--self-test"])
{
    try
    {
        await ConverterIntegrationTest.RunAsync();
        Console.WriteLine("Converter integration test passed.");
    }
    catch (Exception exception)
    {
        Console.Error.WriteLine($"Converter integration test failed: {exception}");
        Environment.ExitCode = 1;
    }
}
else if (args is ["--help"])
{
    Console.WriteLine("Usage:");
    Console.WriteLine("  TestHelper");
    Console.WriteLine("  TestHelper --convert <source.litedb> <destination.sqlite>");
    Console.WriteLine("  TestHelper --self-test");
}
else
{
    Console.Error.WriteLine("Invalid arguments. Run TestHelper --help for usage.");
    Environment.ExitCode = 2;
}
