using CitizenRegistryApi.Models;

namespace CitizenRegistryApi.Utils;

public static class CsvHelper
{
    public static void EnsureFileExists(string path)
    {
        var directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(path))
        {
            File.Create(path).Dispose();
        }
    }

    public static List<Citizen> ReadCitizens(string path)
    {
        EnsureFileExists(path);

        var lines = File.ReadAllLines(path);
        var citizens = new List<Citizen>();

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            citizens.Add(ParseCitizen(line, i + 1));
        }

        return citizens;
    }

    public static void WriteCitizens(string path, List<Citizen> citizens)
    {
        EnsureFileExists(path);

        var lines = citizens.Select(ToCsvLine).ToArray();
        File.WriteAllLines(path, lines);
    }

    private static Citizen ParseCitizen(string line, int lineNumber)
    {
        var parts = line.Split(',');

        if (parts.Length != 5)
        {
            throw new FormatException($"La línea {lineNumber} del archivo CSV no tiene 5 columnas.");
        }

        return new Citizen
        {
            FirstName = parts[0],
            LastName = parts[1],
            CI = parts[2],
            BloodGroup = parts[3],
            PersonalAsset = parts[4]
        };
    }

    private static string ToCsvLine(Citizen citizen)
    {
        return string.Join(",",
            citizen.FirstName,
            citizen.LastName,
            citizen.CI,
            citizen.BloodGroup,
            citizen.PersonalAsset
        );
    }
}