using System.Data;
using System.IO;
namespace Practica13_14_15
{
    public class MatrixService
    {
        private readonly Random _rnd = new Random();
        public int[,] CreateRandom(int rows, int cols, int min = -10, int max = 10)
        {
            int[,] a = new int[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    a[i, j] = _rnd.Next(min, max + 1);
            return a;
        }
        public void Clear(int[,]? a)
        {
            if (a == null) return;
            for (int i = 0; i < a.GetLength(0); i++)
                for (int j = 0; j < a.GetLength(1); j++)
                    a[i, j] = 0;
        }
        public void SaveToFile(string path, int[,] a)
        {
            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine($"{rows} {cols}");
                for (int i = 0; i < rows; i++)
                {
                    string[] line = new string[cols];
                    for (int j = 0; j < cols; j++)
                        line[j] = a[i, j].ToString();
                    sw.WriteLine(string.Join(" ", line));
                }
            }
        }
        public int[,] LoadFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string[] dims = lines[0].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int rows = int.Parse(dims[0]);
            int cols = int.Parse(dims[1]);

            int[,] a = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i + 1].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < cols; j++)
                    a[i, j] = int.Parse(parts[j]);
            }
            return a;
        }
        public DataTable ToDataTable(int[,] a)
        {
            DataTable dt = new DataTable();
            for (int j = 0; j < a.GetLength(1); j++)
                dt.Columns.Add($"Ст{j + 1}", typeof(int));

            for (int i = 0; i < a.GetLength(0); i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < a.GetLength(1); j++)
                    row[j] = a[i, j];
                dt.Rows.Add(row);
            }
            return dt;
        }
    }
}