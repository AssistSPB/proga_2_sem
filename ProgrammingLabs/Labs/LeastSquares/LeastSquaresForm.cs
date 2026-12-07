using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExcelDataReader;

namespace ProgrammingLabs.Labs.LeastSquares
{
    public partial class LeastSquaresForm : Form
    {
        private static readonly Color Background = Color.FromArgb(49, 53, 39);
        private static readonly Color Surface = Color.FromArgb(60, 65, 48);
        private static readonly Color Foreground = Color.FromArgb(215, 215, 190);
        private static readonly Color Accent = Color.FromArgb(172, 185, 132);
        private static readonly Color GridColor = Color.FromArgb(83, 91, 70);
        private static readonly Color Border = Color.FromArgb(104, 112, 86);
        private static readonly Color InputBack = Color.FromArgb(46, 51, 39);
        private static readonly Color PlotBack = Color.FromArgb(34, 37, 29);

        private readonly List<PointD> _points = new List<PointD>();
        private double[]? _linear;
        private double[]? _quadratic;

        public LeastSquaresForm()
        {
            InitializeComponent();
            WireEvents();
            UpdateCount();
        }

        private void WireEvents()
        {
            mnuCalculate.Click += delegate { Calculate(); };
            mnuClear.Click += delegate { ClearAll(); };
            mnuGenerate.Click += delegate { GeneratePoints(); };
            mnuExcel.Click += delegate { LoadExcel(); };
            mnuGoogle.Click += async delegate { await LoadGoogle(); };
            mnuExit.Click += delegate { Close(); };

            gridPoints.CellValidating += GridPointsCellValidating;
            gridPoints.CellEndEdit += delegate { UpdateCount(); };
            gridPoints.CellValueChanged += delegate { UpdateCount(); };
            gridPoints.RowsRemoved += delegate { UpdateCount(); };
        }

        private void GridPointsCellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            DataGridViewRow row = gridPoints.Rows[e.RowIndex];
            row.ErrorText = string.Empty;
            string text = Convert.ToString(e.FormattedValue, CultureInfo.CurrentCulture) ?? string.Empty;
            if (text.Trim().Length == 0) return;
            if (TryParseNumber(text, out _)) return;

            e.Cancel = true;
            row.ErrorText = "Введите число, например 1,5 или -3.";
            lblStatus.Text = "Некорректное значение: «" + text + "».";
        }

        private void UpdateCount()
        {
            int count = 0;
            foreach (DataGridViewRow row in gridPoints.Rows)
            {
                if (row.IsNewRow) continue;
                string x = Convert.ToString(row.Cells[0].Value, CultureInfo.CurrentCulture) ?? string.Empty;
                string y = Convert.ToString(row.Cells[1].Value, CultureInfo.CurrentCulture) ?? string.Empty;
                if (x.Trim().Length > 0 || y.Trim().Length > 0) count++;
            }
            lblCount.Text = "Заполнено строк: " + count.ToString(CultureInfo.CurrentCulture);
        }

        private void Calculate()
        {
            try
            {
                if (gridPoints.IsCurrentCellInEditMode && !gridPoints.EndEdit()) return;

                List<PointD> points = ReadPoints();
                if (points.Count < 2)
                    throw new ArgumentException("Введите минимум две точки (x, y).");

                double[]? linear = null;
                double[]? quadratic = null;
                string linearError = string.Empty;
                string quadraticError = string.Empty;

                try
                {
                    linear = FitPolynomial(points, 1);
                }
                catch (Exception ex)
                {
                    linearError = ex.Message;
                }

                try
                {
                    quadratic = FitPolynomial(points, 2);
                }
                catch (Exception ex)
                {
                    quadraticError = ex.Message;
                }

                if (linear == null && quadratic == null)
                    throw new ArgumentException(linearError + " " + quadraticError);

                _points.Clear();
                _points.AddRange(points);
                _linear = linear;
                _quadratic = quadratic;

                FillResults(points, linear, quadratic, linearError, quadraticError);
                plotPanel.SetData(_points, _linear, _quadratic);
                lblStatus.Text = "Рассчитано по " + points.Count.ToString(CultureInfo.CurrentCulture) + " точкам.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                MessageBox.Show(this, ex.Message, "Ошибка расчёта",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private List<PointD> ReadPoints()
        {
            var points = new List<PointD>();
            for (int i = 0; i < gridPoints.Rows.Count; i++)
            {
                DataGridViewRow row = gridPoints.Rows[i];
                if (row.IsNewRow) continue;

                string xText = Convert.ToString(row.Cells[0].Value, CultureInfo.CurrentCulture) ?? string.Empty;
                string yText = Convert.ToString(row.Cells[1].Value, CultureInfo.CurrentCulture) ?? string.Empty;
                bool emptyX = xText.Trim().Length == 0;
                bool emptyY = yText.Trim().Length == 0;
                if (emptyX && emptyY) continue;

                int number = row.Index + 1;
                if (emptyX || emptyY)
                    throw new FormatException("Строка " + number.ToString(CultureInfo.CurrentCulture) +
                        ": заполните обе ячейки — x и y.");

                if (!TryParseNumber(xText, out double x))
                    throw new FormatException("Строка " + number.ToString(CultureInfo.CurrentCulture) +
                        ": значение x = «" + xText + "» не является числом.");

                if (!TryParseNumber(yText, out double y))
                    throw new FormatException("Строка " + number.ToString(CultureInfo.CurrentCulture) +
                        ": значение y = «" + yText + "» не является числом.");

                points.Add(new PointD(x, y));
            }
            return points;
        }

        private static double[] FitPolynomial(IReadOnlyList<PointD> points, int degree)
        {
            int needed = degree + 1;
            var distinct = new HashSet<double>();
            foreach (PointD point in points)
                distinct.Add(point.X);

            if (distinct.Count < needed)
                throw new InvalidOperationException("Для n = " + degree.ToString(CultureInfo.CurrentCulture) +
                    " нужны минимум " + needed.ToString(CultureInfo.CurrentCulture) +
                    " точки с различными x.");

            int count = points.Count;
            double mean = 0;
            foreach (PointD point in points)
                mean += point.X;
            mean /= count;

            double maxOffset = 0;
            foreach (PointD point in points)
                maxOffset = Math.Max(maxOffset, Math.Abs(point.X - mean));
            double scale = maxOffset > 0 ? maxOffset : 1.0;

            var sums = new double[2 * degree + 1];
            var right = new double[degree + 1];
            foreach (PointD point in points)
            {
                double v = (point.X - mean) / scale;
                double power = 1.0;
                for (int k = 0; k <= 2 * degree; k++)
                {
                    sums[k] += power;
                    if (k <= degree)
                        right[k] += power * point.Y;
                    power *= v;
                }
            }

            var matrix = new double[degree + 1, degree + 1];
            for (int i = 0; i <= degree; i++)
                for (int j = 0; j <= degree; j++)
                    matrix[i, j] = sums[i + j];

            double[] c = SolveLinearSystem(matrix, right);

            var result = new double[degree + 1];
            if (degree == 1)
            {
                result[0] = c[0] - c[1] * mean / scale;
                result[1] = c[1] / scale;
            }
            else
            {
                double scale2 = scale * scale;
                result[0] = c[0] - c[1] * mean / scale + c[2] * mean * mean / scale2;
                result[1] = c[1] / scale - 2.0 * c[2] * mean / scale2;
                result[2] = c[2] / scale2;
            }

            foreach (double value in result)
            {
                if (!LeastSquaresMath.IsFinite(value))
                    throw new InvalidOperationException("Не удалось вычислить коэффициенты: переполнение.");
            }

            return result;
        }

        private static double[] SolveLinearSystem(double[,] matrix, double[] right)
        {
            int n = right.Length;
            var a = new double[n, n + 1];
            double maxEntry = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    a[i, j] = matrix[i, j];
                    maxEntry = Math.Max(maxEntry, Math.Abs(matrix[i, j]));
                }
                a[i, n] = right[i];
            }

            if (!(maxEntry > 0) || !LeastSquaresMath.IsFinite(maxEntry))
                throw new InvalidOperationException("Система нормальных уравнений вырождена: проверьте точки.");

            for (int col = 0; col < n; col++)
            {
                int pivot = col;
                for (int row = col + 1; row < n; row++)
                {
                    if (Math.Abs(a[row, col]) > Math.Abs(a[pivot, col]))
                        pivot = row;
                }

                if (Math.Abs(a[pivot, col]) < 1e-12 * maxEntry)
                    throw new InvalidOperationException("Система нормальных уравнений вырождена: точки расположены неудачно.");

                if (pivot != col)
                {
                    for (int c = col; c <= n; c++)
                    {
                        double temp = a[col, c];
                        a[col, c] = a[pivot, c];
                        a[pivot, c] = temp;
                    }
                }

                double lead = a[col, col];
                for (int row = col + 1; row < n; row++)
                {
                    double factor = a[row, col] / lead;
                    if (factor == 0) continue;
                    for (int c = col; c <= n; c++)
                        a[row, c] -= factor * a[col, c];
                }
            }

            var solution = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = a[i, n];
                for (int j = i + 1; j < n; j++)
                    sum -= a[i, j] * solution[j];
                solution[i] = sum / a[i, i];
                if (!LeastSquaresMath.IsFinite(solution[i]))
                    throw new InvalidOperationException("Не удалось вычислить коэффициенты: переполнение.");
            }
            return solution;
        }

        private void FillResults(List<PointD> points, double[]? linear, double[]? quadratic,
            string linearError, string quadraticError)
        {
            double meanY = 0;
            foreach (PointD point in points)
                meanY += point.Y;
            meanY /= points.Count;

            double sst = 0;
            foreach (PointD point in points)
            {
                double d = point.Y - meanY;
                sst += d * d;
            }

            gridResults.Rows.Clear();
            AddResultRow("n = 1", "Линейная", linear, points, sst);
            AddResultRow("n = 2", "Квадратичная", quadratic, points, sst);

            var summary = new StringBuilder();
            summary.AppendLine("Метод наименьших квадратов");
            summary.AppendLine("f(x) = a0 + a1·x + a2·x^2 + ...");
            summary.AppendLine();
            AppendSummary(summary, 1, "линейная", linear, points, sst, linearError);
            AppendSummary(summary, 2, "квадратичная", quadratic, points, sst, quadraticError);
            txtSummary.Text = summary.ToString();
        }

        private void AddResultRow(string degree, string kind, double[]? coefficients,
            IReadOnlyList<PointD> points, double sst)
        {
            if (coefficients == null)
            {
                gridResults.Rows.Add(degree, kind, "—", "—", "—", "—", "—");
                return;
            }

            double sse = ComputeSse(coefficients, points);
            double r2 = sst > 0 ? 1.0 - sse / sst : (sse < 1e-24 ? 1.0 : 0.0);

            gridResults.Rows.Add(
                degree,
                kind,
                FormatNumber(coefficients[0]),
                coefficients.Length > 1 ? FormatNumber(coefficients[1]) : "—",
                coefficients.Length > 2 ? FormatNumber(coefficients[2]) : "—",
                FormatNumber(sse),
                r2.ToString("0.000000", CultureInfo.CurrentCulture));
        }

        private static void AppendSummary(StringBuilder summary, int degree, string kind,
            double[]? coefficients, IReadOnlyList<PointD> points, double sst, string error)
        {
            summary.Append("n = ").Append(degree.ToString(CultureInfo.CurrentCulture))
                .Append(" (").Append(kind).AppendLine("):");

            if (coefficients == null)
            {
                summary.Append("  не рассчитано: ").AppendLine(error);
                summary.AppendLine();
                return;
            }

            summary.Append("  ").AppendLine(PolynomialText(coefficients));

            double sse = ComputeSse(coefficients, points);
            double rmse = Math.Sqrt(sse / points.Count);
            double r2 = sst > 0 ? 1.0 - sse / sst : (sse < 1e-24 ? 1.0 : 0.0);

            summary.Append("  S = ").Append(FormatNumber(sse))
                .Append("   R² = ").Append(r2.ToString("0.000000", CultureInfo.CurrentCulture))
                .Append("   RMSE = ").AppendLine(FormatNumber(rmse));
            summary.AppendLine();
        }

        private static double ComputeSse(double[] coefficients, IReadOnlyList<PointD> points)
        {
            double sse = 0;
            foreach (PointD point in points)
            {
                double d = LeastSquaresMath.Evaluate(coefficients, point.X) - point.Y;
                sse += d * d;
            }
            return sse;
        }

        private static string PolynomialText(double[] coefficients)
        {
            var parts = new List<string>();
            for (int i = coefficients.Length - 1; i >= 0; i--)
            {
                double value = coefficients[i];
                if (Math.Abs(value) < 1e-12) continue;

                string body = FormatNumber(Math.Abs(value));
                if (i == 1) body += "·x";
                else if (i > 1) body += "·x^" + i.ToString(CultureInfo.CurrentCulture);

                parts.Add((value < 0 ? "−" : "+") + " " + body);
            }

            if (parts.Count == 0) return "y = 0";

            string text = string.Join(" ", parts);
            if (text.StartsWith("+ ", StringComparison.Ordinal))
                text = text.Substring(2);
            else if (text.StartsWith("− ", StringComparison.Ordinal))
                text = "−" + text.Substring(2);

            return "y = " + text;
        }

        private static string FormatNumber(double value)
        {
            if (value == 0) return "0";
            double abs = Math.Abs(value);
            if (abs >= 1e6 || abs < 1e-4)
                return value.ToString("0.#####E+0", CultureInfo.CurrentCulture);
            return value.ToString("0.######", CultureInfo.CurrentCulture);
        }

        private void ClearAll()
        {
            gridPoints.Rows.Clear();
            ResetResults();
            UpdateCount();
            lblStatus.Text = "Данные очищены.";
        }

        private void ResetResults()
        {
            _points.Clear();
            _linear = null;
            _quadratic = null;
            gridResults.Rows.Clear();
            txtSummary.Text = "Результаты появятся после нажатия «Рассчитать».";
            plotPanel.SetData(_points, null, null);
        }

        private void GeneratePoints()
        {
            using var dialog = new GenerateForm();
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            LoadPoints(dialog.Points);
        }

        private void LoadPoints(IReadOnlyList<PointD> points)
        {
            gridPoints.Rows.Clear();
            foreach (PointD point in points)
            {
                gridPoints.Rows.Add(
                    point.X.ToString("G12", CultureInfo.CurrentCulture),
                    point.Y.ToString("G12", CultureInfo.CurrentCulture));
            }
            UpdateCount();
            Calculate();
        }

        private void LoadExcel()
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Excel файлы (*.xlsx;*.xls)|*.xlsx;*.xls|Все файлы (*.*)|*.*",
                Title = "Выберите Excel-файл с точками"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                List<PointD> points = ReadExcel(dialog.FileName);
                if (points.Count < 2)
                    throw new FormatException("В файле найдено меньше двух пар чисел (x, y).");
                LoadPoints(points);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка загрузки Excel: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static List<PointD> ReadExcel(string path)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var points = new List<PointD>();

            using var stream = File.Open(path, FileMode.Open, FileAccess.Read);
            using var reader = ExcelReaderFactory.CreateReader(stream);

            do
            {
                bool seenData = false;
                int rowNumber = 0;
                while (reader.Read())
                {
                    rowNumber++;
                    if (reader.FieldCount < 2) continue;

                    string first = CellText(reader.GetValue(0));
                    string second = CellText(reader.GetValue(1));
                    if (first.Length == 0 && second.Length == 0) continue;

                    bool okX = TryParseNumber(first, out double x);
                    bool okY = TryParseNumber(second, out double y);
                    if (okX && okY)
                    {
                        points.Add(new PointD(x, y));
                        seenData = true;
                        continue;
                    }

                    if (!seenData) continue;

                    throw new FormatException("строка " + rowNumber.ToString(CultureInfo.CurrentCulture) +
                        ": ожидались два числа, получено «" + first + "» и «" + second + "».");
                }
            } while (reader.NextResult());

            return points;
        }

        private static string CellText(object? value)
        {
            if (value == null) return string.Empty;
            if (value is double number)
                return number.ToString("G15", CultureInfo.InvariantCulture);
            if (value is DateTime)
                return string.Empty;
            if (value is bool)
                return string.Empty;
            return Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
        }

        private async Task LoadGoogle()
        {
            using var dialog = new GoogleLinkForm();
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                List<PointD> points = await ReadGoogle(dialog.SheetUrl, dialog.UseHtml);
                if (points.Count < 2)
                    throw new FormatException("В таблице найдено меньше двух пар чисел (x, y).");
                LoadPoints(points);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка загрузки Google Sheets: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static async Task<List<PointD>> ReadGoogle(string url, bool useHtml)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("Пустая ссылка.");

            string id = ExtractSpreadsheetId(url);
            string gid = ExtractGid(url) ?? "0";
            string requestUrl = useHtml
                ? "https://docs.google.com/spreadsheets/d/" + id + "/gviz/tq?tqx=out:html&gid=" + gid
                : "https://docs.google.com/spreadsheets/d/" + id + "/export?format=csv&gid=" + gid;

            string content;
            using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) })
                content = await client.GetStringAsync(requestUrl);

            return useHtml ? ParseGoogleHtml(content) : ParseGoogleCsv(content);
        }

        private static List<PointD> ParseGoogleCsv(string content)
        {
            var points = new List<PointD>();
            bool seenData = false;
            string[] lines = content.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] cells = line.Split(',');
                if (cells.Length < 2) continue;

                string first = cells[0].Trim().Trim('"');
                string second = cells[1].Trim().Trim('"');
                bool okX = TryParseNumber(first, out double x);
                bool okY = TryParseNumber(second, out double y);
                if (okX && okY)
                {
                    points.Add(new PointD(x, y));
                    seenData = true;
                    continue;
                }

                if (!seenData) continue;

                throw new FormatException("строка " + (i + 1).ToString(CultureInfo.CurrentCulture) +
                    ": ожидались два числа.");
            }
            return points;
        }

        private static List<PointD> ParseGoogleHtml(string content)
        {
            var points = new List<PointD>();
            bool seenData = false;

            MatchCollection rows = Regex.Matches(content, @"<tr[^>]*>(.*?)</tr>",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);

            foreach (Match row in rows)
            {
                MatchCollection cells = Regex.Matches(row.Groups[1].Value, @"<td[^>]*>(.*?)</td>",
                    RegexOptions.Singleline | RegexOptions.IgnoreCase);
                if (cells.Count < 2) continue;

                string first = HtmlCellText(cells[0].Groups[1].Value);
                string second = HtmlCellText(cells[1].Groups[1].Value);
                bool okX = TryParseNumber(first, out double x);
                bool okY = TryParseNumber(second, out double y);
                if (okX && okY)
                {
                    points.Add(new PointD(x, y));
                    seenData = true;
                    continue;
                }

                if (!seenData) continue;

                throw new FormatException("HTML-таблица содержит нечисловые значения.");
            }
            return points;
        }

        private static string HtmlCellText(string html)
        {
            string text = Regex.Replace(html, "<[^>]+>", string.Empty);
            return WebUtility.HtmlDecode(text).Trim();
        }

        private static string ExtractSpreadsheetId(string url)
        {
            Match match = Regex.Match(url, @"/spreadsheets/d/([a-zA-Z0-9-_]+)");
            if (match.Success) return match.Groups[1].Value;
            throw new FormatException(
                "Не удалось извлечь ID таблицы из ссылки. Проверьте, что ссылка вида " +
                "https://docs.google.com/spreadsheets/d/XXXXXXXXX/edit");
        }

        private static string? ExtractGid(string url)
        {
            Match match = Regex.Match(url, @"[#&]gid=(\d+)");
            return match.Success ? match.Groups[1].Value : null;
        }

        private static bool TryParseNumber(string? text, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string prepared = text.Trim().Replace('\u00A0', ' ').Replace(" ", string.Empty);

            if (double.TryParse(prepared, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
                && LeastSquaresMath.IsFinite(value))
                return true;

            if (double.TryParse(prepared.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && LeastSquaresMath.IsFinite(value))
                return true;

            value = 0;
            return false;
        }

        private sealed class GenerateForm : Form
        {
            private readonly ComboBox _kind;
            private readonly NumericUpDown _count;
            private readonly NumericUpDown _from;
            private readonly NumericUpDown _to;
            private readonly NumericUpDown _noise;

            public IReadOnlyList<PointD> Points { get; private set; } = Array.Empty<PointD>();

            public GenerateForm()
            {
                Text = "Генерация точек";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                BackColor = Background;
                ForeColor = Foreground;
                Font = new Font("Tahoma", 9F);
                ClientSize = new Size(470, 330);

                var layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 8,
                    Padding = new Padding(16),
                    BackColor = Background
                };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
                for (int i = 0; i < 7; i++)
                    layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

                _kind = new ComboBox
                {
                    Dock = DockStyle.Fill,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = InputBack,
                    ForeColor = Foreground,
                    Font = new Font("Tahoma", 9F),
                    Margin = new Padding(3, 4, 3, 4)
                };
                _kind.Items.AddRange(new object[]
                {
                    "Линейная: y = 2x + 1",
                    "Квадратичная: y = 0,5x² − x + 2",
                    "Случайные точки"
                });
                _kind.SelectedIndex = 0;

                _count = MakeNumeric(3, 500, 12, 0);
                _from = MakeNumeric(-1000000, 1000000, 0, 2);
                _to = MakeNumeric(-1000000, 1000000, 10, 2);
                _noise = MakeNumeric(0, 100, 20, 0);

                AddRow(layout, 0, "Вид зависимости:", _kind);
                AddRow(layout, 1, "Количество точек:", _count);
                AddRow(layout, 2, "x от:", _from);
                AddRow(layout, 3, "x до:", _to);
                AddRow(layout, 4, "Шум, %:", _noise);

                var hint = new Label
                {
                    Dock = DockStyle.Fill,
                    ForeColor = Accent,
                    Font = new Font("Tahoma", 8F),
                    Margin = new Padding(3, 8, 3, 4),
                    Text = "Модель задаёт закономерность, шум добавляет случайный разброс.\n" +
                           "Для случайных точек шум определяет диапазон значений y."
                };
                layout.Controls.Add(hint, 0, 5);
                layout.SetColumnSpan(hint, 2);

                var buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    BackColor = Background,
                    Margin = new Padding(0, 8, 0, 0)
                };
                var okButton = MakeButton("Сгенерировать", DialogResult.OK);
                var cancelButton = MakeButton("Отмена", DialogResult.Cancel);
                okButton.Click += delegate
                {
                    if (_from.Value >= _to.Value)
                    {
                        MessageBox.Show(this, "Значение «x от» должно быть меньше «x до».",
                            "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DialogResult = DialogResult.None;
                        return;
                    }
                    Points = BuildPoints();
                };
                buttons.Controls.Add(okButton);
                buttons.Controls.Add(cancelButton);
                layout.Controls.Add(buttons, 0, 7);
                layout.SetColumnSpan(buttons, 2);

                Controls.Add(layout);
                AcceptButton = okButton;
                CancelButton = cancelButton;
            }

            private IReadOnlyList<PointD> BuildPoints()
            {
                int count = (int)_count.Value;
                double from = (double)_from.Value;
                double to = (double)_to.Value;
                double noise = (double)_noise.Value / 100.0;
                var random = new Random();

                var xs = new double[count];
                var ys = new double[count];
                for (int i = 0; i < count; i++)
                {
                    double t = (double)i / (count - 1);
                    double x = from + (to - from) * t;
                    xs[i] = x;
                    ys[i] = _kind.SelectedIndex switch
                    {
                        0 => 2.0 * x + 1.0,
                        1 => 0.5 * x * x - x + 2.0,
                        _ => random.NextDouble() * 10.0
                    };
                }

                double amplitude = 0;
                if (_kind.SelectedIndex != 2)
                {
                    double min = ys[0];
                    double max = ys[0];
                    for (int i = 1; i < count; i++)
                    {
                        min = Math.Min(min, ys[i]);
                        max = Math.Max(max, ys[i]);
                    }
                    amplitude = max - min;
                }

                var points = new List<PointD>(count);
                for (int i = 0; i < count; i++)
                {
                    double y = ys[i];
                    if (noise > 0)
                    {
                        double scale = amplitude > 0 ? amplitude : Math.Max(1.0, Math.Abs(y));
                        y += (random.NextDouble() * 2.0 - 1.0) * noise * scale;
                    }
                    points.Add(new PointD(Math.Round(xs[i], 4), Math.Round(y, 4)));
                }
                return points;
            }

            private NumericUpDown MakeNumeric(decimal min, decimal max, decimal value, int decimals)
            {
                return new NumericUpDown
                {
                    Dock = DockStyle.Fill,
                    Minimum = min,
                    Maximum = max,
                    Value = Math.Min(max, Math.Max(min, value)),
                    DecimalPlaces = decimals,
                    Increment = decimals > 0 ? 0.5m : 1m,
                    BackColor = InputBack,
                    ForeColor = Foreground,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Consolas", 9.5F),
                    Margin = new Padding(3, 4, 3, 4)
                };
            }

            private static void AddRow(TableLayoutPanel layout, int row, string text, Control control)
            {
                layout.Controls.Add(new Label
                {
                    Text = text,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Foreground,
                    Margin = new Padding(3, 4, 6, 4)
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
                    Size = new Size(140, 32),
                    Margin = new Padding(4)
                };
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(84, 96, 69);
                return button;
            }
        }

        private sealed class GoogleLinkForm : Form
        {
            private readonly TextBox _url;
            private readonly CheckBox _html;

            public string SheetUrl => _url.Text.Trim();
            public bool UseHtml => _html.Checked;

            public GoogleLinkForm()
            {
                Text = "Импорт из Google Sheets";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                BackColor = Background;
                ForeColor = Foreground;
                Font = new Font("Tahoma", 9F);
                ClientSize = new Size(600, 250);

                var layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 5,
                    Padding = new Padding(16),
                    BackColor = Background
                };
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

                var intro = new Label
                {
                    Dock = DockStyle.Fill,
                    ForeColor = Foreground,
                    Margin = new Padding(3, 0, 3, 10),
                    Text = "Вставьте ссылку на Google-таблицу.\n" +
                           "Таблица должна быть опубликована или доступна по ссылке."
                };

                _url = new TextBox
                {
                    Dock = DockStyle.Fill,
                    Text = "https://docs.google.com/spreadsheets/d/",
                    Font = new Font("Consolas", 9.5F),
                    BackColor = InputBack,
                    ForeColor = Foreground,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(3, 4, 3, 10)
                };

                _html = new CheckBox
                {
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Foreground,
                    Text = "Использовать HTML-формат (если CSV не работает)",
                    Margin = new Padding(3, 4, 3, 10)
                };

                var hint = new Label
                {
                    Dock = DockStyle.Fill,
                    ForeColor = Accent,
                    Font = new Font("Tahoma", 8F),
                    Margin = new Padding(3, 0, 3, 0),
                    Text = "Пример: https://docs.google.com/spreadsheets/d/1AbCdEf123.../edit#gid=0"
                };

                var buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    BackColor = Background,
                    Margin = new Padding(0, 8, 0, 0)
                };

                var okButton = MakeButton("Загрузить", DialogResult.OK);
                var cancelButton = MakeButton("Отмена", DialogResult.Cancel);
                okButton.Click += delegate
                {
                    if (string.IsNullOrWhiteSpace(SheetUrl))
                    {
                        MessageBox.Show(this, "Вставьте ссылку на таблицу.", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DialogResult = DialogResult.None;
                        return;
                    }

                    if (!Regex.IsMatch(SheetUrl, @"/spreadsheets/d/([a-zA-Z0-9-_]+)"))
                    {
                        MessageBox.Show(this,
                            "Не удалось найти ID таблицы в ссылке.\n\n" +
                            "Убедитесь, что ссылка вида:\nhttps://docs.google.com/spreadsheets/d/XXXXXXXXX/edit",
                            "Неверная ссылка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DialogResult = DialogResult.None;
                    }
                };

                buttons.Controls.Add(okButton);
                buttons.Controls.Add(cancelButton);

                layout.Controls.Add(intro, 0, 0);
                layout.Controls.Add(_url, 0, 1);
                layout.Controls.Add(_html, 0, 2);
                layout.Controls.Add(hint, 0, 3);
                layout.Controls.Add(buttons, 0, 4);

                Controls.Add(layout);
                AcceptButton = okButton;
                CancelButton = cancelButton;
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
                    Size = new Size(140, 32),
                    Margin = new Padding(4)
                };
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(84, 96, 69);
                return button;
            }
        }
    }

    internal readonly struct PointD
    {
        public PointD(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; }
        public double Y { get; }
    }

    internal static class LeastSquaresMath
    {
        public static double Evaluate(double[] coefficients, double x)
        {
            double result = 0;
            for (int i = coefficients.Length - 1; i >= 0; i--)
                result = result * x + coefficients[i];
            return result;
        }

        public static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }

    internal sealed class LeastSquaresPlotPanel : Panel
    {
        private IReadOnlyList<PointD> _points = Array.Empty<PointD>();
        private double[]? _linear;
        private double[]? _quadratic;

        public LeastSquaresPlotPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.FromArgb(34, 37, 29);
            ResizeRedraw = true;
        }

        public void SetData(IReadOnlyList<PointD> points, double[]? linear, double[]? quadratic)
        {
            _points = points;
            _linear = linear;
            _quadratic = quadratic;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            int width = ClientSize.Width;
            int height = ClientSize.Height;
            var plot = new Rectangle(70, 18, Math.Max(30, width - 94), Math.Max(30, height - 64));

            if (_points.Count == 0)
            {
                using Font font = new Font("Tahoma", 10F);
                using Brush brush = new SolidBrush(Color.FromArgb(175, 190, 195, 168));
                g.DrawString("Добавьте точки и нажмите «Рассчитать»", font, brush, 18F, 18F);
                return;
            }

            ComputeRanges(out double xMin, out double xMax, out double yMin, out double yMax);

            Func<double, float> toX = x => plot.Left + (float)((x - xMin) / (xMax - xMin) * plot.Width);
            Func<double, float> toY = y => plot.Bottom - (float)((y - yMin) / (yMax - yMin) * plot.Height);

            DrawGrid(g, plot, xMin, xMax, yMin, yMax, toX, toY);

            g.SetClip(plot);
            if (_quadratic != null)
                DrawCurve(g, _quadratic, Color.FromArgb(110, 170, 235), 2.0f, toX, toY, xMin, xMax);
            if (_linear != null)
                DrawCurve(g, _linear, Color.FromArgb(239, 177, 91), 2.4f, toX, toY, xMin, xMax);
            DrawPoints(g, toX, toY);
            g.ResetClip();

            DrawLegend(g, plot);
        }

        private void ComputeRanges(out double xMin, out double xMax, out double yMin, out double yMax)
        {
            xMin = double.PositiveInfinity;
            xMax = double.NegativeInfinity;
            yMin = double.PositiveInfinity;
            yMax = double.NegativeInfinity;

            foreach (PointD point in _points)
            {
                xMin = Math.Min(xMin, point.X);
                xMax = Math.Max(xMax, point.X);
                yMin = Math.Min(yMin, point.Y);
                yMax = Math.Max(yMax, point.Y);
            }

            if (!(xMax > xMin)) { xMin -= 1.0; xMax += 1.0; }
            if (!(yMax > yMin)) { yMin -= 1.0; yMax += 1.0; }

            if (_linear != null || _quadratic != null)
            {
                for (int i = 0; i <= 240; i++)
                {
                    double x = xMin + (xMax - xMin) * i / 240.0;
                    if (_linear != null)
                    {
                        double y = LeastSquaresMath.Evaluate(_linear, x);
                        if (LeastSquaresMath.IsFinite(y))
                        {
                            yMin = Math.Min(yMin, y);
                            yMax = Math.Max(yMax, y);
                        }
                    }
                    if (_quadratic != null)
                    {
                        double y = LeastSquaresMath.Evaluate(_quadratic, x);
                        if (LeastSquaresMath.IsFinite(y))
                        {
                            yMin = Math.Min(yMin, y);
                            yMax = Math.Max(yMax, y);
                        }
                    }
                }
            }

            double padX = (xMax - xMin) * 0.06;
            double padY = (yMax - yMin) * 0.08;
            if (!(padX > 0) || !LeastSquaresMath.IsFinite(padX)) padX = 1.0;
            if (!(padY > 0) || !LeastSquaresMath.IsFinite(padY)) padY = 1.0;

            xMin -= padX;
            xMax += padX;
            yMin -= padY;
            yMax += padY;

            if (!(xMax > xMin)) { xMin = -1.0; xMax = 1.0; }
            if (!(yMax > yMin)) { yMin = -1.0; yMax = 1.0; }
        }

        private static void DrawGrid(Graphics g, Rectangle plot, double xMin, double xMax,
            double yMin, double yMax, Func<double, float> toX, Func<double, float> toY)
        {
            using var gridPen = new Pen(Color.FromArgb(55, 112, 120, 91), 1f);
            using var borderPen = new Pen(Color.FromArgb(140, 112, 120, 91), 1f);
            using var axisPen = new Pen(Color.FromArgb(170, 190, 197, 158), 1.4f);
            using var font = new Font("Tahoma", 8F);
            using var textBrush = new SolidBrush(Color.FromArgb(185, 190, 195, 168));
            using var right = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };

            double stepX = NiceStep(xMax - xMin);
            double stepY = NiceStep(yMax - yMin);

            for (double x = Math.Ceiling(xMin / stepX) * stepX, guard = 0;
                 x <= xMax && guard < 500;
                 x += stepX, guard++)
            {
                float px = toX(x);
                g.DrawLine(gridPen, px, plot.Top, px, plot.Bottom);
                g.DrawString(TickText(x, stepX), font, textBrush,
                    new RectangleF(px - 45F, plot.Bottom + 4F, 90F, 18F), center);
            }

            for (double y = Math.Ceiling(yMin / stepY) * stepY, guard = 0;
                 y <= yMax && guard < 500;
                 y += stepY, guard++)
            {
                float py = toY(y);
                g.DrawLine(gridPen, plot.Left, py, plot.Right, py);
                g.DrawString(TickText(y, stepY), font, textBrush,
                    new RectangleF(0F, py - 9F, plot.Left - 6F, 18F), right);
            }

            if (xMin < 0 && 0 < xMax)
                g.DrawLine(axisPen, toX(0), plot.Top, toX(0), plot.Bottom);
            if (yMin < 0 && 0 < yMax)
                g.DrawLine(axisPen, plot.Left, toY(0), plot.Right, toY(0));

            g.DrawRectangle(borderPen, plot);
        }

        private static void DrawCurve(Graphics g, double[] coefficients, Color color, float thickness,
            Func<double, float> toX, Func<double, float> toY, double xMin, double xMax)
        {
            var points = new List<PointF>(512);
            for (int i = 0; i <= 500; i++)
            {
                double x = xMin + (xMax - xMin) * i / 500.0;
                double y = LeastSquaresMath.Evaluate(coefficients, x);
                if (!LeastSquaresMath.IsFinite(y)) continue;
                points.Add(new PointF(toX(x), toY(y)));
            }

            if (points.Count > 1)
            {
                using var pen = new Pen(color, thickness);
                g.DrawLines(pen, points.ToArray());
            }
        }

        private void DrawPoints(Graphics g, Func<double, float> toX, Func<double, float> toY)
        {
            float radius = _points.Count > 200 ? 2.2f : 3.6f;
            using var brush = new SolidBrush(Color.FromArgb(215, 215, 190));
            using var outline = new Pen(Color.FromArgb(180, 34, 37, 29), 0.8f);

            foreach (PointD point in _points)
            {
                float px = toX(point.X);
                float py = toY(point.Y);
                g.FillEllipse(brush, px - radius, py - radius, radius * 2F, radius * 2F);
                g.DrawEllipse(outline, px - radius, py - radius, radius * 2F, radius * 2F);
            }
        }

        private void DrawLegend(Graphics g, Rectangle plot)
        {
            int rows = 1 + (_linear != null ? 1 : 0) + (_quadratic != null ? 1 : 0);
            var box = new Rectangle(plot.Left + 10, plot.Top + 10, 182, rows * 19 + 8);

            using (var back = new SolidBrush(Color.FromArgb(205, 30, 33, 26)))
            using (var border = new Pen(Color.FromArgb(130, 112, 120, 91), 1f))
            {
                g.FillRectangle(back, box);
                g.DrawRectangle(border, box);
            }

            using var font = new Font("Tahoma", 8.5F);
            using var text = new SolidBrush(Color.FromArgb(215, 215, 190));
            int y = box.Top + 5;
            DrawLegendRow(g, font, text, box.Left + 8, y, "Точки", Color.FromArgb(215, 215, 190), true);
            y += 19;
            if (_linear != null)
            {
                DrawLegendRow(g, font, text, box.Left + 8, y, "n = 1 — линейная", Color.FromArgb(239, 177, 91), false);
                y += 19;
            }
            if (_quadratic != null)
                DrawLegendRow(g, font, text, box.Left + 8, y, "n = 2 — квадратичная", Color.FromArgb(110, 170, 235), false);
        }

        private static void DrawLegendRow(Graphics g, Font font, Brush text, int x, int y,
            string label, Color color, bool point)
        {
            if (point)
            {
                using var brush = new SolidBrush(color);
                g.FillEllipse(brush, x + 2, y + 2, 8, 8);
            }
            else
            {
                using var pen = new Pen(color, 2.4f);
                g.DrawLine(pen, x, y + 7, x + 14, y + 7);
            }
            g.DrawString(label, font, text, x + 20, y);
        }

        private static double NiceStep(double range)
        {
            if (!(range > 0) || !LeastSquaresMath.IsFinite(range)) return 1.0;
            double raw = range / 8.0;
            double magnitude = Math.Pow(10.0, Math.Floor(Math.Log10(raw)));
            double normalized = raw / magnitude;
            double step = normalized <= 1.0 ? 1.0 : normalized <= 2.0 ? 2.0 : normalized <= 5.0 ? 5.0 : 10.0;
            return step * magnitude;
        }

        private static string TickText(double value, double step)
        {
            if (Math.Abs(value) < step * 1e-9) return "0";
            if (Math.Abs(value) >= 1e6 || Math.Abs(value) < 1e-4)
                return value.ToString("0.##E+0", CultureInfo.CurrentCulture);

            int decimals = Math.Max(0, (int)Math.Ceiling(-Math.Log10(step)));
            decimals = Math.Min(decimals, 8);
            return value.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.CurrentCulture);
        }
    }
}
