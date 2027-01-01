namespace AnlgMusic.Core.Library;

/// <summary>
/// 本地曲库根目录的默认位置：环境变量 ANLGMUSIC_DIR 优先，
/// 其次用户音乐目录下的 ANLG Music。各端共用同一套约定。
/// </summary>
public static class LocalLibraryPaths
{
    public static string MusicRoot()
    {
        var custom = Environment.GetEnvironmentVariable("ANLGMUSIC_DIR");
        if (!string.IsNullOrWhiteSpace(custom))
        {
            return custom;
        }

        var music = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
        if (string.IsNullOrWhiteSpace(music))
        {
            music = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Music");
        }

        return Path.Combine(music, "ANLG Music");
    }
}
