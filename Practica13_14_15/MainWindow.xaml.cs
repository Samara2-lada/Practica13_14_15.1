using Microsoft.Win32;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
namespace Practica13_14_15
{
    public partial class MainWindow : Window
    {
        private readonly MatrixService _matrixService = new MatrixService();
        private readonly Variant3Solver _solver = new Variant3Solver();
        private readonly InputValidator _validator = new InputValidator();
        private readonly ConfigService _config = new ConfigService();
        private int[,] _matrix;
        private int _rows = 4;
        private int _cols = 4;
        private string _oldSize = "4";
        private bool _forceClose = false;

        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, args) => sbTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            timer.Start();
            sbTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            if (!CheckPassword())
            {
                _forceClose = true;
                Close();
                return;
            }

            (_rows, _cols) = _config.Load(_rows, _cols);
            tbRows.Text = _rows.ToString();
            tbCols.Text = _cols.ToString();
            ResetMatrix(_rows, _cols);
        }
        private bool CheckPassword()
        {
            var win = new Window
            {
                Title = "Пароль",
                Width = 250,
                Height = 140,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize
            };

            var sp = new StackPanel { Margin = new Thickness(12) };
            sp.Children.Add(new TextBlock { Text = "Пароль:", Margin = new Thickness(0, 0, 0, 6) });
            var pb = new PasswordBox { PasswordChar = '*', Margin = new Thickness(0, 0, 0, 10) };
            var btn = new Button { Content = "ОК", IsDefault = true, Width = 75, HorizontalAlignment = HorizontalAlignment.Right };
            bool ok = false;
            btn.Click += (s, args) =>
            {
                if (pb.Password == "123")
                {
                    ok = true;
                    win.Close();
                }
                else
                {
                    MessageBox.Show("Неверный пароль");
                    pb.Clear();
                    pb.Focus();
                }
            };
            sp.Children.Add(pb);
            sp.Children.Add(btn);
            win.Content = sp;
            pb.Focus();
            win.ShowDialog();
            return ok;
        }
        private void ResetMatrix(int rows, int cols)
        {
            _rows = rows;
            _cols = cols;
            _matrix = new int[_rows, _cols];
            dgMatrix.ItemsSource = _matrixService.ToDataTable(_matrix).DefaultView;
            tbResult.Clear();
            sbSize.Text = $"Размер: {_rows}x{_cols}";
        }
        private bool TryReadGrid()
        {
            if (!(dgMatrix.ItemsSource is DataView dv) || dv.Count == 0)
            {
                MessageBox.Show("Нет данных в таблице");
                return false;
            }

            int[,] temp = new int[dv.Count, dv.Table.Columns.Count];
            for (int i = 0; i < dv.Count; i++)
            {
                for (int j = 0; j < dv.Table.Columns.Count; j++)
                {
                    if (!_validator.TryParseInt(dv[i][j]?.ToString(), out int val))
                    {
                        MessageBox.Show($"Ошибка в ячейке ({i + 1}; {j + 1})");
                        return false;
                    }
                    temp[i, j] = val;
                }
            }

            _matrix = temp;
            return true;
        }
        private void Size_GotFocus(object sender, RoutedEventArgs e) => _oldSize = ((TextBox)sender).Text;
        private void Size_LostFocus(object sender, RoutedEventArgs e)
        {
            var tb = (TextBox)sender;
            if (!_validator.TryParseSize(tb.Text, out _))
            {
                MessageBox.Show("Введите число от 1 до 30");
                tb.Text = _oldSize;
            }
        }
        private void ApplySize_Click(object sender, RoutedEventArgs e)
        {
            if (!_validator.TryParseSize(tbRows.Text, out int r) ||
                !_validator.TryParseSize(tbCols.Text, out int c))
            {
                MessageBox.Show("Некорректный размер");
                return;
            }
            ResetMatrix(r, c);
        }
        private void Fill_Click(object sender, RoutedEventArgs e)
        {
            if (!_validator.TryParseSize(tbRows.Text, out int r) ||
                !_validator.TryParseSize(tbCols.Text, out int c))
            {
                MessageBox.Show("Проверьте размеры M и N");
                return;
            }
            _rows = r;
            _cols = c;
            _matrix = _matrixService.CreateRandom(_rows, _cols);
            dgMatrix.ItemsSource = _matrixService.ToDataTable(_matrix).DefaultView;
            tbResult.Clear();
            sbSize.Text = $"Размер: {_rows}x{_cols}";
        }
        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!TryReadGrid()) return;
                int row = _solver.FindLastRowWithMaxEqualElements(_matrix);
                tbResult.Text = row == 0
                    ? "Матрица пустая (0)."
                    : $"Последняя строка с максимальным количеством одинаковых элементов: {row}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка расчёта: " + ex.Message);
            }
        }
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            _matrixService.Clear(_matrix);
            if (_matrix != null)
                dgMatrix.ItemsSource = _matrixService.ToDataTable(_matrix).DefaultView;
            tbResult.Clear();
        }
        private void ClearResult_Click(object sender, RoutedEventArgs e) => tbResult.Clear();
        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var win = new Window
            {
                Title = "Настройки",
                Width = 240,
                Height = 185,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize
            };
            var sp = new StackPanel { Margin = new Thickness(12) };
            sp.Children.Add(new TextBlock { Text = "Строк (M):" });
            var boxM = new TextBox { Text = _rows.ToString(), Margin = new Thickness(0, 4, 0, 8) };
            sp.Children.Add(boxM);

            sp.Children.Add(new TextBlock { Text = "Столбцов (N):" });
            var boxN = new TextBox { Text = _cols.ToString(), Margin = new Thickness(0, 4, 0, 12) };
            sp.Children.Add(boxN);

            var btn = new Button { Content = "Сохранить", IsDefault = true, Width = 85, HorizontalAlignment = HorizontalAlignment.Right };
            btn.Click += (s, args) =>
            {
                if (!_validator.TryParseSize(boxM.Text, out int r) ||
                    !_validator.TryParseSize(boxN.Text, out int c))
                {
                    MessageBox.Show("Введите числа от 1 до 30");
                    return;
                }
                try
                {
                    _config.Save(r, c);
                    tbRows.Text = r.ToString();
                    tbCols.Text = c.ToString();
                    ResetMatrix(r, c);
                    win.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка записи config.ini: " + ex.Message);
                }
            };
            sp.Children.Add(btn);
            win.Content = sp;
            win.ShowDialog();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!TryReadGrid()) return;
                var sfd = new SaveFileDialog { Filter = "Текст (*.txt)|*.txt" };
                if (sfd.ShowDialog() == true)
                {
                    _matrixService.SaveToFile(sfd.FileName, _matrix);
                    MessageBox.Show("Сохранено");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog { Filter = "Текст (*.txt)|*.txt" };
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    _matrix = _matrixService.LoadFromFile(ofd.FileName);
                    _rows = _matrix.GetLength(0);
                    _cols = _matrix.GetLength(1);
                    tbRows.Text = _rows.ToString();
                    tbCols.Text = _cols.ToString();
                    dgMatrix.ItemsSource = _matrixService.ToDataTable(_matrix).DefaultView;
                    tbResult.Clear();
                    sbSize.Text = $"Размер: {_rows}x{_cols}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка открытия: " + ex.Message);
                }
            }
        }
        private void dgMatrix_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            tbResult.Clear();
            if (e.EditingElement is TextBox box && !_validator.TryParseInt(box.Text, out _))
            {
                MessageBox.Show("Введите целое число");
                e.Cancel = true;
            }
        }
        private void dgMatrix_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dgMatrix.CurrentCell.IsValid && dgMatrix.CurrentCell.Item != null)
            {
                int r = dgMatrix.Items.IndexOf(dgMatrix.CurrentCell.Item) + 1;
                int c = dgMatrix.CurrentCell.Column.DisplayIndex + 1;
                sbCell.Text = $"Ячейка: ({r}; {c})";
            }
        }
        private void About_Click(object sender, RoutedEventArgs e) =>
            MessageBox.Show(
                "Практические 13-15 (Вариант 3): номер последней строки матрицы, " +
                "содержащей максимальное количество одинаковых элементов.",
                "О программе");

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_forceClose) return;
            if (MessageBox.Show("Выйти?", "Выход", MessageBoxButton.YesNo) == MessageBoxResult.No)
                this.Close();
        }
    }
}