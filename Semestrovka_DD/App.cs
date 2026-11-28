using SemestrovkaDD.Data;

namespace SemestrovkaDD;
public static class App
{
    public static GameRepository Repository { get; private set; } = null!;
    public static void Initialize() => Repository = new GameRepository(new Database(DatabaseSettings.ReadConnectionString()));
}
