using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using ExcelDataReader;

namespace ProgrammingLabs.Labs.SLAE
{
    public partial class SlaeForm : Form
    {
        private static readonly Color Background = Color.FromArgb(49, 53, 39);
        private static readonly Color Surface = Color.FromArgb(60, 65, 48);
        private static readonly Color InputBack = Color.FromArgb(46, 50, 37);
        private static readonly Color Border = Color.FromArgb(112, 120, 91);
        private static readonly Color Foreground = Color.FromArgb(215, 215, 190);
        private static readonly Color Accent = Color.FromArgb(172, 185, 132);
        private static readonly Color GridHeader = Color.FromArgb(83, 91, 70);
        private static readonly Color GridRow = Color.FromArgb(55, 60, 44);
        private static readonly Color GridAltRow = Color.FromArgb(63, 69, 51);

        private sealed class SolveResult
        {
            public double[] X { get; set; } = Array.Empty<double>();
            public long ElapsedMs { get; set; }
            public string Status { get; set; } = string.Empty;
        }

        public SlaeForm()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            InitializeComponent();
            WireEvents();
            ApplyPalette();
            ConfigureGrids();
            SetSize(3);
            ClearResultValues();
            lblStatus.Text = "Готово к вводу/генерации.";
        }

        private void WireEvents()
        {
            mnuGauss.Click += async delegate { await SolveAsync("Гаусс"); };
            mnuJordan.Click += async delegate { await SolveAsync("Жордана-Гаусса"); };
            mnuCramer.Click += async delegate { await SolveAsync("Крамер"); };
            mnuGenerate.Click += delegate { GenerateData(); };
            mnuLoadExcel.Click += delegate { LoadFromExcel(); };
            mnuLoadGoogle.Click += async delegate { await LoadFromGoogle(); };
            mnuExportExcel.Click += delegate { ExportToExcel(); };
            mnuClear.Click += delegate { ClearAll(); };
            mnuExit.Click += delegate { Close(); };
            numSize.ValueChanged += delegate { SetSize((int)numSize.Value); };
        }

        private void ApplyPalette()
        {
            BackColor = Background;
            ForeColor = Foreground;
            menuStrip1.BackColor = GridHeader;
            menuStrip1.ForeColor = Accent;
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new MenuColors());

            foreach (ToolStripMenuItem item in menuStrip1.Items)
                ApplyMenuColors(item);

            rootLayout.BackColor = Background;
            topPanel.BackColor = Surface;
            lblSize.ForeColor = Foreground;
            lblStatus.ForeColor = Accent;
            numSize.BackColor = InputBack;
            numSize.ForeColor = Foreground;

            StyleGrid(gridMatrix);
            StyleGrid(gridResult);
        }

        private static void ApplyMenuColors(ToolStripMenuItem item)
        {
            item.ForeColor = Accent;
            item.BackColor = GridHeader;
            foreach (ToolStripItem sub in item.DropDownItems)
            {
                sub.ForeColor = Accent;
                sub.BackColor = Surface;
            }
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = InputBack;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.DefaultCellStyle.BackColor = GridRow;
            grid.DefaultCellStyle.ForeColor = Foreground;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(90, 102, 72);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Font = new Font("Consolas", 9.5F);
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Accent;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            grid.RowHeadersDefaultCellStyle.BackColor = GridHeader;
            grid.RowHeadersDefaultCellStyle.ForeColor = Accent;
            grid.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Foreground;
        }

        private void ConfigureGrids()
        {
            ConfigureEditableGrid(gridMatrix);
            ConfigureEditableGrid(gridResult);
            gridResult.ReadOnly = true;
            gridResult.AllowUserToAddRows = false;
        }

        private static void ConfigureEditableGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersWidth = 55;
            grid.ColumnHeadersHeight = 30;
            grid.RowTemplate.Height = 28;
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.MultiSelect = false;
        }

        private void SetSize(int n)
        {
            n = Math.Max(2, Math.Min(50, n));

            gridMatrix.Columns.Clear();
            gridMatrix.Rows.Clear();
            for (int j = 0; j < n; j++)
                gridMatrix.Columns.Add("a" + j, "a" + (j + 1));
            gridMatrix.Columns.Add("b", "b");

            gridMatrix.Rows.Add(n);
            for (int i = 0; i < n; i++)
                gridMatrix.Rows[i].HeaderCell.Value = (i + 1).ToString(CultureInfo.CurrentCulture);

            gridResult.Columns.Clear();
            gridResult.Rows.Clear();
            for (int i = 0; i < n; i++)
                gridResult.Columns.Add("x" + i, "x" + (i + 1));
            gridResult.Rows.Add(1);
            gridResult.Rows[0].HeaderCell.Value = "X";
            ClearResultValues();
        }

        private void GenerateData()
        {
            using (var dialog = new GenerateDialog((int)numSize.Value))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                int n = dialog.MatrixSize;
                double min = dialog.MinValue;
                double max = dialog.MaxValue;
                bool integers = dialog.IntegersOnly;
                var rnd = new Random();

                numSize.Value = n;
                SetSize(n);
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                        gridMatrix.Rows[i].Cells[j].Value = FormatGenerated(rnd, min, max, integers);
                    gridMatrix.Rows[i].Cells[n].Value = FormatGenerated(rnd, min, max, integers);
                }
                ClearResultValues();
                lblStatus.Text = "Сгенерирована матрица " + n + "x" + n +
                    " (диапазон [" + min.ToString("0.###", CultureInfo.CurrentCulture) +
                    "; " + max.ToString("0.###", CultureInfo.CurrentCulture) + "]).";
            }
        }

        private static string FormatGenerated(Random rnd, double min, double max, bool integers)
        {
            if (integers)
            {
                int iMin = (int)Math.Ceiling(min);
                int iMax = (int)Math.Floor(max);
                if (iMin > iMax) { iMin = (int)Math.Round(min); iMax = iMin; }
                int intValue = rnd.Next(iMin, iMax + 1);
                return intValue.ToString(CultureInfo.CurrentCulture);
            }

            double doubleValue = min + rnd.NextDouble() * (max - min);
            return Math.Round(doubleValue, 3).ToString("0.###", CultureInfo.CurrentCulture);
        }

        private void ClearAll()
        {
            int n = (int)numSize.Value;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= n; j++)
                    gridMatrix.Rows[i].Cells[j].Value = string.Empty;
            }
            ClearResultValues();
            lblStatus.Text = "Таблица очищена.";
        }

        private void ClearResultValues()
        {
            for (int j = 0; j < gridResult.Columns.Count; j++)
                gridResult.Rows[0].Cells[j].Value = string.Empty;
        }

        private bool TryReadSystem(out double[,] a, out double[] b, out string error)
        {
            int n = (int)numSize.Value;
            a = new double[n, n];
            b = new double[n];
            error = string.Empty;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    string text = Convert.ToString(gridMatrix.Rows[i].Cells[j].Value, CultureInfo.CurrentCulture) ?? string.Empty;
                    if (!TryParseDouble(text, out double value))
                    {
                        error = "Некорректное значение A[" + (i + 1) + "," + (j + 1) + "]: \"" + text.Trim() + "\".";
                        return false;
                    }
                    a[i, j] = value;
                }

                string bText = Convert.ToString(gridMatrix.Rows[i].Cells[n].Value, CultureInfo.CurrentCulture) ?? string.Empty;
                if (!TryParseDouble(bText, out double bValue))
                {
                    error = "Некорректное значение B[" + (i + 1) + "]: \"" + bText.Trim() + "\".";
                    return false;
                }
                b[i] = bValue;
            }

            return true;
        }

        private static bool TryParseDouble(string text, out double value)
        {
            text = (text ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                value = 0;
                return false;
            }
            string normalized = text.Replace(',', '.');
            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private async Task SolveAsync(string method)
        {
            if (!TryReadSystem(out double[,] a, out double[] b, out string error))
            {
                MessageBox.Show(this, error, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetBusy(true);
            lblStatus.Text = "Выполняется метод: " + method + "...";
            try
            {
                double[,] aCopy = (double[,])a.Clone();
                double[] bCopy = (double[])b.Clone();
                Stopwatch sw = Stopwatch.StartNew();
                SolveResult result = await Task.Run(() => SolveByMethod(method, aCopy, bCopy));
                sw.Stop();
                result.ElapsedMs = sw.ElapsedMilliseconds;

                if (result.X.Length == 0)
                {
                    ClearResultValues();
                    lblStatus.Text = method + ": " + result.Status + " Время: " + result.ElapsedMs + " мс.";
                    MessageBox.Show(this, result.Status, "Решение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                for (int i = 0; i < result.X.Length && i < gridResult.Columns.Count; i++)
                    gridResult.Rows[0].Cells[i].Value = result.X[i].ToString("0.######", CultureInfo.CurrentCulture);

                lblStatus.Text = method + ": решение найдено. Время: " + result.ElapsedMs + " мс.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка вычисления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка при вычислении.";
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static SolveResult SolveByMethod(string method, double[,] a, double[] b)
        {
            switch (method)
            {
                case "Гаусс":
                    return SolveGauss(a, b);
                case "Жордана-Гаусса":
                    return SolveJordanGauss(a, b);
                case "Крамер":
                    return SolveCramer(a, b);
                default:
                    return new SolveResult { Status = "Неизвестный метод." };
            }
        }

        private static SolveResult SolveGauss(double[,] a, double[] b)
        {
            int n = b.Length;
            double[,] m = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) m[i, j] = a[i, j];
                m[i, n] = -b[i];
            }

            for (int k = 0; k < n; k++)
            {
                int pivot = k;
                double max = Math.Abs(m[k, k]);
                for (int i = k + 1; i < n; i++)
                {
                    double val = Math.Abs(m[i, k]);
                    if (val > max) { max = val; pivot = i; }
                }
                if (max < 1e-12)
                    return new SolveResult { Status = "Система не имеет единственного решения (вырожденная матрица)." };

                if (pivot != k)
                {
                    for (int j = k; j <= n; j++)
                    {
                        double tmp = m[k, j];
                        m[k, j] = m[pivot, j];
                        m[pivot, j] = tmp;
                    }
                }

                for (int i = k + 1; i < n; i++)
                {
                    double factor = m[i, k] / m[k, k];
                    if (Math.Abs(factor) < 1e-18) continue;
                    for (int j = k; j <= n; j++)
                        m[i, j] -= factor * m[k, j];
                }
            }

            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = m[i, n];
                for (int j = i + 1; j < n; j++)
                    sum -= m[i, j] * x[j];
                if (Math.Abs(m[i, i]) < 1e-12)
                    return new SolveResult { Status = "Система не имеет единственного решения." };
                x[i] = sum / m[i, i];
            }

            return new SolveResult { X = x, Status = "OK" };
        }

        private static SolveResult SolveJordanGauss(double[,] a, double[] b)
        {
            int n = b.Length;
            double[,] m = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) m[i, j] = a[i, j];
                m[i, n] = -b[i];
            }

            for (int k = 0; k < n; k++)
            {
                int pivot = k;
                double max = Math.Abs(m[k, k]);
                for (int i = k + 1; i < n; i++)
                {
                    double val = Math.Abs(m[i, k]);
                    if (val > max) { max = val; pivot = i; }
                }
                if (max < 1e-12)
                    return new SolveResult { Status = "Система не имеет единственного решения (вырожденная матрица)." };

                if (pivot != k)
                {
                    for (int j = k; j <= n; j++)
                    {
                        double tmp = m[k, j];
                        m[k, j] = m[pivot, j];
                        m[pivot, j] = tmp;
                    }
                }

                double diag = m[k, k];
                for (int j = k; j <= n; j++)
                    m[k, j] /= diag;

                for (int i = 0; i < n; i++)
                {
                    if (i == k) continue;
                    double factor = m[i, k];
                    if (Math.Abs(factor) < 1e-18) continue;
                    for (int j = k; j <= n; j++)
                        m[i, j] -= factor * m[k, j];
                }
            }

            double[] x = new double[n];
            for (int i = 0; i < n; i++)
                x[i] = m[i, n];

            return new SolveResult { X = x, Status = "OK" };
        }

        private static SolveResult SolveCramer(double[,] a, double[] b)
        {
            int n = b.Length;
            double detA = Determinant(a, n);
            if (Math.Abs(detA) < 1e-12)
                return new SolveResult { Status = "Определитель матрицы A равен 0 — метод Крамера неприменим." };

            double[] x = new double[n];
            double[] rhs = new double[n];
            for (int i = 0; i < n; i++) rhs[i] = -b[i];

            for (int col = 0; col < n; col++)
            {
                double[,] m = (double[,])a.Clone();
                for (int i = 0; i < n; i++)
                    m[i, col] = rhs[i];
                x[col] = Determinant(m, n) / detA;
            }

            return new SolveResult { X = x, Status = "OK" };
        }

        private static double Determinant(double[,] source, int n)
        {
            double[,] a = (double[,])source.Clone();
            double det = 1.0;
            int sign = 1;
            for (int k = 0; k < n; k++)
            {
                int pivot = k;
                double max = Math.Abs(a[k, k]);
                for (int i = k + 1; i < n; i++)
                {
                    double val = Math.Abs(a[i, k]);
                    if (val > max) { max = val; pivot = i; }
                }
                if (max < 1e-12) return 0.0;
                if (pivot != k)
                {
                    for (int j = k; j < n; j++)
                    {
                        double tmp = a[k, j];
                        a[k, j] = a[pivot, j];
                        a[pivot, j] = tmp;
                    }
                    sign = -sign;
                }
                det *= a[k, k];
                for (int i = k + 1; i < n; i++)
                {
                    double factor = a[i, k] / a[k, k];
                    if (Math.Abs(factor) < 1e-18) continue;
                    for (int j = k + 1; j < n; j++)
                        a[i, j] -= factor * a[k, j];
                }
            }
            return det * sign;
        }

        private void SetBusy(bool busy)
        {
            menuStrip1.Enabled = !busy;
            numSize.Enabled = !busy;
            gridMatrix.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private void LoadFromExcel()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Excel (*.xlsx;*.xls)|*.xlsx;*.xls|Все файлы (*.*)|*.*";
                dialog.Title = "Загрузить матрицу A и вектор B";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var table = ReadTableFromExcel(dialog.FileName);
                    ApplyTable(table);
                    lblStatus.Text = "Данные загружены из Excel: " + Path.GetFileName(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Не удалось загрузить файл: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static List<double[]> ReadTableFromExcel(string path)
        {
            using (var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var rows = new List<double[]>();
                do
                {
                    while (reader.Read())
                    {
                        var values = new List<double>();
                        for (int c = 0; c < reader.FieldCount; c++)
                        {
                            object cell = reader.GetValue(c);
                            string text = Convert.ToString(cell, CultureInfo.CurrentCulture) ?? string.Empty;
                            if (string.IsNullOrWhiteSpace(text))
                            {
                                if (values.Count > 0) values.Add(double.NaN);
                                continue;
                            }
                            if (TryParseDouble(text, out double v))
                                values.Add(v);
                            else if (values.Count > 0)
                                values.Add(double.NaN);
                        }
                        while (values.Count > 0 && double.IsNaN(values[values.Count - 1]))
                            values.RemoveAt(values.Count - 1);
                        if (values.Count > 0)
                            rows.Add(values.ToArray());
                    }
                    if (rows.Count > 0) break;
                } while (reader.NextResult());

                if (rows.Count == 0)
                    throw new InvalidOperationException("Не найдено числовых данных в файле.");
                return rows;
            }
        }

        private async Task LoadFromGoogle()
        {
            string url = ShowInputDialog("Загрузка из Google Sheets",
                "Вставьте ссылку на Google-таблицу (доступ по ссылке / публикация):");
            if (string.IsNullOrWhiteSpace(url)) return;

            SetBusy(true);
            lblStatus.Text = "Загрузка данных из Google Sheets...";
            try
            {
                var table = await Task.Run(() => ReadTableFromGoogle(url.Trim()));
                ApplyTable(table);
                lblStatus.Text = "Данные загружены из Google Sheets.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось загрузить Google-таблицу: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка загрузки из Google Sheets.";
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static List<double[]> ReadTableFromGoogle(string url)
        {
            string exportUrl = BuildGoogleCsvUrl(url);
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(20);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");
                string csv = client.GetStringAsync(exportUrl).GetAwaiter().GetResult();
                return ParseCsv(csv);
            }
        }

        private static string BuildGoogleCsvUrl(string url)
        {
            Match m = Regex.Match(url, @"/spreadsheets/d/([a-zA-Z0-9-_]+)");
            if (!m.Success)
                throw new ArgumentException("Не удалось распознать ссылку Google Sheets.");
            string id = m.Groups[1].Value;
            Match g = Regex.Match(url, @"[?&]gid=(\d+)");
            string gid = g.Success ? g.Groups[1].Value : "0";
            return "https://docs.google.com/spreadsheets/d/" + id + "/export?format=csv&gid=" + gid;
        }

        private static List<double[]> ParseCsv(string csv)
        {
            var rows = new List<double[]>();
            using (var reader = new StringReader(csv))
            {
                string? csvLine;
                while ((csvLine = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(csvLine)) continue;
                    var values = new List<double>();
                    bool hasBad = false;
                    foreach (string cell in SplitCsvLine(csvLine))
                    {
                        if (TryParseDouble(cell, out double v))
                            values.Add(v);
                        else if (!string.IsNullOrWhiteSpace(cell))
                            hasBad = true;
                    }
                    if (values.Count > 0 && !hasBad)
                        rows.Add(values.ToArray());
                    else if (values.Count > 0 && hasBad && rows.Count == 0)
                        continue; // header
                    else if (rows.Count > 0)
                        break;
                }
            }
            if (rows.Count == 0)
                throw new InvalidOperationException("Не найдено числовых данных.");
            return rows;
        }

        private static IEnumerable<string> SplitCsvLine(string line)
        {
            var list = new List<string>();
            bool inQuotes = false;
            var cur = new StringBuilder();
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"') { cur.Append('"'); i++; }
                    else inQuotes = !inQuotes;
                }
                else if (ch == ',' && !inQuotes)
                {
                    list.Add(cur.ToString());
                    cur.Clear();
                }
                else
                {
                    cur.Append(ch);
                }
            }
            list.Add(cur.ToString());
            return list;
        }

        private void ApplyTable(List<double[]> table)
        {
            if (table == null || table.Count == 0)
                throw new InvalidOperationException("Таблица пустая.");

            int n = table.Count;
            int cols = table.Max(r => r.Length);
            if (cols < 3)
                throw new InvalidOperationException("Ожидаются столбцы матрицы A и столбец B (минимум 3 столбца).");

            if (cols == n + 1) { /* ok */ }
            else if (cols >= n + 1) { cols = n + 1; }
            else
                throw new InvalidOperationException("Столбцов меньше, чем нужно для A(" + n + "x" + n + ") и B.");

            if (n < 2 || n > 50)
                throw new InvalidOperationException("Размер системы должен быть от 2 до 50.");

            numSize.Value = n;
            SetSize(n);
            for (int i = 0; i < n; i++)
            {
                double[] row = table[i];
                for (int j = 0; j < n; j++)
                {
                    double v = j < row.Length ? row[j] : double.NaN;
                    gridMatrix.Rows[i].Cells[j].Value = double.IsNaN(v) ? string.Empty : v.ToString(CultureInfo.CurrentCulture);
                }
                double bv = n < row.Length ? row[n] : double.NaN;
                gridMatrix.Rows[i].Cells[n].Value = double.IsNaN(bv) ? string.Empty : bv.ToString(CultureInfo.CurrentCulture);
            }
            ClearResultValues();
        }

        private void ExportToExcel()
        {
            if (!TryReadSystem(out double[,] a, out double[] b, out string error))
            {
                MessageBox.Show(this, "Экспорт возможен после корректного заполнения матрицы A и вектора B.\n" + error,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double[] x = ReadResultVector();
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Excel (*.xlsx)|*.xlsx";
                dialog.Title = "Экспорт A, B, X в Excel";
                dialog.FileName = "slae_result.xlsx";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("SLAE");
                        int n = b.Length;
                        ws.Cell(1, 1).Value = "Матрица A";
                        for (int j = 0; j < n; j++)
                            ws.Cell(2, 1 + j).Value = "a" + (j + 1);
                        ws.Cell(2, 1 + n).Value = "B";
                        for (int i = 0; i < n; i++)
                        {
                            for (int j = 0; j < n; j++)
                                ws.Cell(3 + i, 1 + j).Value = a[i, j];
                            ws.Cell(3 + i, 1 + n).Value = b[i];
                        }

                        int colX = n + 3;
                        ws.Cell(1, colX).Value = "Вектор X";
                        for (int i = 0; i < n; i++)
                        {
                            ws.Cell(2, colX + i).Value = "x" + (i + 1);
                            if (i < x.Length && !double.IsNaN(x[i]))
                                ws.Cell(3, colX + i).Value = x[i];
                            else
                                ws.Cell(3, colX + i).Value = "";
                        }

                        ws.Range(1, 1, 1, n + 1).Style.Font.Bold = true;
                        ws.Range(2, 1, 2, n + 1).Style.Font.Bold = true;
                        ws.Cell(1, colX).Style.Font.Bold = true;
                        ws.Range(2, colX, 2, colX + n - 1).Style.Font.Bold = true;
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(dialog.FileName);
                    }
                    lblStatus.Text = "Экспортировано в Excel: " + Path.GetFileName(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Не удалось сохранить файл: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private double[] ReadResultVector()
        {
            var x = new double[gridResult.Columns.Count];
            bool any = false;
            for (int i = 0; i < gridResult.Columns.Count; i++)
            {
                string text = Convert.ToString(gridResult.Rows[0].Cells[i].Value, CultureInfo.CurrentCulture) ?? string.Empty;
                if (TryParseDouble(text, out double v))
                {
                    x[i] = v;
                    any = true;
                }
                else
                {
                    x[i] = double.NaN;
                }
            }
            return any ? x : Array.Empty<double>();
        }

        private static string ShowInputDialog(string title, string prompt)
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ClientSize = new Size(640, 160);
                form.BackColor = Background;
                form.ForeColor = Foreground;
                form.Font = new Font("Tahoma", 9F);

                var label = new Label { Left = 12, Top = 12, Width = 610, Height = 40, Text = prompt, ForeColor = Foreground };
                var box = new TextBox { Left = 12, Top = 55, Width = 610, BackColor = InputBack, ForeColor = Foreground, BorderStyle = BorderStyle.FixedSingle };
                var ok = new Button { Text = "Загрузить", Left = 430, Width = 90, Top = 100, DialogResult = DialogResult.OK, FlatStyle = FlatStyle.Flat, BackColor = Surface, ForeColor = Foreground };
                var cancel = new Button { Text = "Отмена", Left = 530, Width = 90, Top = 100, DialogResult = DialogResult.Cancel, FlatStyle = FlatStyle.Flat, BackColor = Surface, ForeColor = Foreground };
                ok.FlatAppearance.BorderColor = Border;
                cancel.FlatAppearance.BorderColor = Border;
                form.Controls.AddRange(new Control[] { label, box, ok, cancel });
                form.AcceptButton = ok;
                form.CancelButton = cancel;
                return form.ShowDialog() == DialogResult.OK ? box.Text : string.Empty;
            }
        }

        private sealed class GenerateDialog : Form
        {
            private readonly NumericUpDown _size;
            private readonly NumericUpDown _min;
            private readonly NumericUpDown _max;
            private readonly CheckBox _integers;

            public int MatrixSize => (int)_size.Value;
            public double MinValue => (double)_min.Value;
            public double MaxValue => (double)_max.Value;
            public bool IntegersOnly => _integers.Checked;

            public GenerateDialog(int currentSize)
            {
                Text = "Генерация СЛАУ";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MinimizeBox = false;
                MaximizeBox = false;
                ShowInTaskbar = false;
                ClientSize = new Size(420, 250);
                BackColor = Background;
                ForeColor = Foreground;
                Font = new Font("Tahoma", 9F);

                var layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 6,
                    Padding = new Padding(14),
                    BackColor = Background
                };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
                for (int i = 0; i < 5; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                _size = MakeNum(2, 50, Math.Max(2, Math.Min(50, currentSize)), 0);
                _min = MakeNum(-100000, 100000, -20, 3);
                _max = MakeNum(-100000, 100000, 20, 3);
                _integers = new CheckBox
                {
                    Text = "Только целые числа",
                    Checked = true,
                    AutoSize = true,
                    ForeColor = Foreground,
                    Dock = DockStyle.Fill
                };

                AddRow(layout, 0, "Размер N:", _size);
                AddRow(layout, 1, "Минимум:", _min);
                AddRow(layout, 2, "Максимум:", _max);
                layout.Controls.Add(_integers, 0, 3);
                layout.SetColumnSpan(_integers, 2);

                var buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    BackColor = Background,
                    Margin = new Padding(0, 8, 0, 0)
                };
                var ok = MakeButton("Сгенерировать", DialogResult.OK);
                var cancel = MakeButton("Отмена", DialogResult.Cancel);
                ok.Click += delegate
                {
                    if (_min.Value > _max.Value)
                    {
                        MessageBox.Show(this, "Минимум не должен быть больше максимума.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DialogResult = DialogResult.None;
                    }
                };
                buttons.Controls.Add(ok);
                buttons.Controls.Add(cancel);
                layout.Controls.Add(buttons, 0, 5);
                layout.SetColumnSpan(buttons, 2);

                Controls.Add(layout);
                AcceptButton = ok;
                CancelButton = cancel;
            }

            private static NumericUpDown MakeNum(decimal min, decimal max, decimal value, int decimals)
            {
                return new NumericUpDown
                {
                    Dock = DockStyle.Fill,
                    Minimum = min,
                    Maximum = max,
                    DecimalPlaces = decimals,
                    Value = Math.Max(min, Math.Min(max, value)),
                    BackColor = InputBack,
                    ForeColor = Foreground,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Consolas", 9.5F)
                };
            }

            private static void AddRow(TableLayoutPanel layout, int row, string text, Control control)
            {
                layout.Controls.Add(new Label
                {
                    Text = text,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Foreground
                }, 0, row);
                layout.Controls.Add(control, 1, row);
            }

            private static Button MakeButton(string text, DialogResult result)
            {
                var button = new Button
                {
                    Text = text,
                    DialogResult = result,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Surface,
                    ForeColor = Foreground,
                    Size = new Size(120, 32),
                    Margin = new Padding(4)
                };
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(84, 96, 69);
                return button;
            }
        }

        private sealed class MenuColors : ProfessionalColorTable
        {
            public override Color MenuItemSelected => Color.FromArgb(84, 96, 69);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(84, 96, 69);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(84, 96, 69);
            public override Color MenuItemBorder => Border;
            public override Color MenuBorder => Border;
            public override Color ToolStripDropDownBackground => Surface;
            public override Color ImageMarginGradientBegin => Surface;
            public override Color ImageMarginGradientMiddle => Surface;
            public override Color ImageMarginGradientEnd => Surface;
            public override Color MenuItemPressedGradientBegin => GridHeader;
            public override Color MenuItemPressedGradientEnd => GridHeader;
        }
    }
}
