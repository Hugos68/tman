namespace Tman.Generator
{
    /// <summary>
    /// Waypoint kind numbers shared by Nadeo's game files and the generated catalog.
    /// </summary>
    internal static class WaypointKinds
    {
        public const int Start = 0;

        public const int Finish = 1;

        public const int Checkpoint = 2;

        public const int StartFinish = 4;

        // Nadeo calls kind 4 "Multilap"; the catalog enum calls it "StartFinish".
        public static readonly (int Kind, string Name)[] NameTokens =
            [(Start, "Start"), (Finish, "Finish"), (Checkpoint, "Checkpoint"), (StartFinish, "Multilap")];

        public static readonly (int Kind, string Name)[] CatalogNames =
            [(Start, "Start"), (Finish, "Finish"), (Checkpoint, "Checkpoint"), (StartFinish, "StartFinish")];
    }
}
