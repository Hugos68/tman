namespace Tman.Core
{
    /// <summary>
    /// Paths of the shipped asset templates and custom items.
    /// </summary>
    internal static class Assets
    {
        private const string TemplatesFolder = "Assets/Templates/";

        public static string Template(string file) => TemplatesFolder + file;
    }
}
