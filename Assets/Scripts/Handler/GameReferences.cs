using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public static partial class GameReferences {
    private static GameReferencesSO gameReferencesSO;

    public static void Initialize(GameReferencesSO gameReferencesSO) {
        GameReferences.gameReferencesSO = gameReferencesSO;
    }

    public static GameReferencesSO GetGameReferencesSO() {
        return gameReferencesSO;
    }
}
