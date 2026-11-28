using OneGTMLab.CacByChannel;

if (args.Length == 0 || args[0] is "-h" or "--help")
{
    Console.Error.WriteLine("usage: cacbychannel channels.csv [--target 1500]\nCSV columns: channel, spend, new_customers. More: https://www.onegtmlab.dev/glossary/demand-generation");
    return 2;
}
try
{
    double? target = null;
    if (args.Length >= 3 && args[1] == "--target") target = double.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture);
    Console.Write(Cac.Format(Cac.ParseCsv(File.ReadAllText(args[0])), target));
    return 0;
}
catch (Exception e) when (e is ArgumentException or IOException or FormatException)
{
    Console.Error.WriteLine("error: " + e.Message);
    return 1;
}
