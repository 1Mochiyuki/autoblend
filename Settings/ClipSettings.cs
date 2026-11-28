using System.Text.Json;

namespace AutoBlend.Settings;

public record ClipSettings
{
    public bool CombineGameAudio { get; init; }
    public bool CombineMicAudio { get; init; }
    public bool CombineDiscordAudio { get; init; }
    public bool CombineMusicAudio { get; init; }
    public bool CombineDesktopAudio { get; init; }
    public bool UseMaster { get; init; }
    public bool RemoveEmptyAudioChannels { get; init; }

    public static ClipSettings Defaults => new();

    private static string SettingsPath => Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Autoblend", "settings.json"
    );
    public static ClipSettings Load()
    {
        var path = Path.GetDirectoryName(SettingsPath)!;
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        var settingsText = File.ReadAllText(SettingsPath);
        if (string.IsNullOrEmpty(settingsText))
        {
            throw new Exception("what the fuck");
        }


        return JsonSerializer.Deserialize<ClipSettings>(settingsText) ?? Defaults;

    }
    public void Save()
    {
        var path = Path.GetDirectoryName(SettingsPath)!;
        try
        {

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

}
