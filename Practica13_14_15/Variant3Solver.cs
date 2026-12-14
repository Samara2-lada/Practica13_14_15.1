namespace Practica13_14_15
{
    public class Variant3Solver
    {
        // Возвращает номер последней строки (с 1), содержащей максимальное
        // количество одинаковых элементов, либо 0 если матрица пустая
        public int FindLastRowWithMaxEqualElements(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows == 0 || cols == 0)
                return 0;

            int maxEqualCount = 0;
            int result = 0;

            for (int i = 0; i < rows; i++)
            {
                // Считаем максимальную частоту повторения элемента в строке i
                var frequency = new Dictionary<int, int>();
                for (int j = 0; j < cols; j++)
                {
                    int value = matrix[i, j];
                    if (frequency.ContainsKey(value))
                        frequency[value]++;
                    else
                        frequency[value] = 1;
                }

                int rowMax = frequency.Values.Max();

                // Если нашли строку с большим количеством одинаковых элементов —
                // запоминаем её. При равенстве берём последнюю (>=).
                if (rowMax >= maxEqualCount)
                {
                    maxEqualCount = rowMax;
                    result = i + 1;
                }
            }

            return result;
        }
    }
}