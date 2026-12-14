using System.IO;
namespace Practica13_14_15
{
    public class ConfigService
    {
        private readonly string _path;

        public ConfigService(string path = "config.ini")
        {
            _path = path;
        }

        public (int rows, int cols) Load(int defaultRows = 4, int defaultCols = 4)
        {
            if (!File.Exists(_path))
                return (defaultRows, defaultCols);

            string[] lines = File.ReadAllLines(_path);
            if (lines.Length >= 2 &&
                int.TryParse(lines[0].Trim(), out int r) && r > 0 &&
                int.TryParse(lines[1].Trim(), out int c) && c > 0)
            {
                return (r, c);
            }

            return (defaultRows, defaultCols);
        }

        public void Save(int rows, int cols)
        {
            File.WriteAllLines(_path, new[] { rows.ToString(), cols.ToString() });
        }
    }
}