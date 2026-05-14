using System;

bool minIsWhite = true; // Set to false if you want to set photometric to MINISBLACK
if (args.Length > 1)
{
    Console.WriteLine("Too many arguments. Usage: fixfx [--miniswhite|--minisblack]");
    return;
}

if (args.Length == 1)
{
    string arg = args[0];
    
    if (arg.Equals("--minisblack", StringComparison.OrdinalIgnoreCase))
    {
        minIsWhite = false;
    }
    else if (arg.Equals("--miniswhite", StringComparison.OrdinalIgnoreCase))
    {
        minIsWhite = true;
    }
    else
    {
        Console.WriteLine($"Unknown argument: {arg}");
        Console.WriteLine("Usage: fixfx [--miniswhite|--minisblack]");
        return;
    }
}

var options = new EnumerationOptions {
    RecurseSubdirectories = true,
    IgnoreInaccessible = true
};


// get all tiff or tif files in the current directory and recursively in subdirectories
IEnumerable<string> tiffFiles = Directory
    .EnumerateFiles(Directory.GetCurrentDirectory(), "*", options)
    .Where(file => file.EndsWith(".tif", StringComparison.OrdinalIgnoreCase)
        || file.EndsWith(".tiff", StringComparison.OrdinalIgnoreCase));

foreach (string file in tiffFiles)
{
    try
    {
        TiffReader.NormalizePhotometric(file, minIsWhite);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error processing file {file}: {ex.Message}");
    }
}
