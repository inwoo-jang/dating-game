namespace DatingSim.Core
{
    /// <summary>MVP 규칙 상수. 밸런스 조정은 전부 여기서.</summary>
    public static class GameConfig
    {
        public const int FinalDay = 7;
        public const int ActionsPerDay = 1;   // 하루에 만날 수 있는 캐릭터 수
        public const int RomanceEndingAffection = 60;
        public const int RomanceEndingTrust = 40;
        public const int RomanceEndingAttraction = 50;

        public const string SceneBoot = "Boot";
        public const string SceneTitle = "Title";
        public const string ScenePrologue = "Prologue";
        public const string SceneMain = "Main";
        public const string SceneEnding = "Ending";
    }
}
