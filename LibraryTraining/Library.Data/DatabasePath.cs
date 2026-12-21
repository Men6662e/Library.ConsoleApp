namespace Library.Data;

public static class DatabasePath
{
    public static string Resolve()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (directory is not null && !directory.GetFiles("*.sln*").Any())
        {
            directory = directory.Parent;
        }

        var solutionRoot = directory?.FullName ?? Directory.GetCurrentDirectory();
        return Path.Combine(solutionRoot, "Library.ConsoleApp", "library.db");
    }
}
