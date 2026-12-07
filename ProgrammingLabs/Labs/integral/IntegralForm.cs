using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace ProgrammingLabs.Labs.Integral
{
    public partial class IntegralForm : Form
    {
        // Единая палитра, как в остальных лабораторных работах проекта.
        private static readonly Color Background = Color.FromArgb(49, 53, 39);
        private static readonly Color Surface = Color.FromArgb(60, 65, 48);
        private static readonly Color Foreground = Color.FromArgb(215, 215, 190);
        private static readonly Color Accent = Color.FromArgb(172, 185, 132);
        private static readonly Color GridColor = Color.FromArgb(83, 91, 70);
        private static readonly Color Border = Color.FromArgb(104, 112, 86);
        private static readonly Color InputBack = Color.FromArgb(46, 51, 39);

        private const int MaxAutomaticSteps = 262144;
        private const int MaxManualSteps = 200000;

        private readonly List<MethodResult> _results = new List<MethodResult>();
        private Func<double, double> _function;
        private string _functionText = string.Empty;
        private double _a;
        private double _b;
        private double _epsilon;
        private MethodResult _selectedResult;

        public IntegralForm()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            mnuCalculate.Click += delegate { Calculate(); };
            mnuClear.Click += delegate { ClearResults(); };
            mnuGenerate.Click += delegate { GenerateExample(); };
            mnuExit.Click += delegate { Close(); };
            gridResults.SelectionChanged += GridResults_SelectionChanged;
            gridHistory.SelectionChanged += GridHistory_SelectionChanged;
        }

        private void Calculate()
        {
            try
            {
                _functionText = txtFunction.Text.Trim();
                if (string.IsNullOrWhiteSpace(_functionText))
                    throw new ArgumentException("Введите функцию f(x).");

                _function = FunctionExpressionParser.Compile(_functionText);
                _a = ReadDouble(txtA.Text, "левая граница a");
                _b = ReadDouble(txtB.Text, "правая граница b");
                _epsilon = ReadDouble(txtEpsilon.Text, "точность");
                int startSteps = ReadInt(txtSteps.Text, "количество шагов");

                if (_a == _b)
                    throw new ArgumentException("Границы интегрирования должны отличаться.");
                if (_epsilon <= 0.0 || _epsilon >= 1.0)
                    throw new ArgumentException("Точность должна быть положительным числом меньше 1.");
                if (startSteps < 1 || startSteps > MaxManualSteps)
                    throw new ArgumentException("Количество шагов должно быть от 1 до " + MaxManualSteps + ".");
                if (!chkRectangles.Checked && !chkTrapezoids.Checked && !chkSimpson.Checked)
                    throw new ArgumentException("Выберите хотя бы один метод.");

                // Проверяем функцию на границах и в середине интервала до запуска методов.
                EvaluateFunction(_function, _a);
                EvaluateFunction(_function, _b);
                EvaluateFunction(_function, (_a + _b) / 2.0);

                _results.Clear();
                gridResults.Rows.Clear();
                gridHistory.Rows.Clear();
                _selectedResult = null;

                if (chkRectangles.Checked)
                    RunMethod(IntegralQuadratureKind.MidpointRectangles, startSteps);
                if (chkTrapezoids.Checked)
                    RunMethod(IntegralQuadratureKind.Trapezoids, startSteps);
                if (chkSimpson.Checked)
                    RunMethod(IntegralQuadratureKind.Simpson, startSteps);

                foreach (MethodResult result in _results)
                {
                    int row = gridResults.Rows.Add(
                        result.DisplayName,
                        result.Steps.ToString(CultureInfo.CurrentCulture),
                        FormatNumber(result.Value),
                        result.Error.HasValue ? FormatNumber(result.Error.Value) : "не оценена",
                        result.Converged ? "Точность достигнута" : result.Status);
                    gridResults.Rows[row].Tag = result;
                }

                if (gridResults.Rows.Count > 0)
                {
                    gridResults.ClearSelection();
                    gridResults.Rows[0].Selected = true;
                    gridResults.CurrentCell = gridResults.Rows[0].Cells[0];
                    ShowResult(_results[0]);
                }

                lblStatus.Text = "Расчёт завершён. Оценка точности выполнялась сравнением сеток N и 2N (правило Рунге).";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось выполнить расчёт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Проверьте исходные данные.";
            }
        }

        private void RunMethod(IntegralQuadratureKind kind, int requestedSteps)
        {
            try
            {
                if (kind == IntegralQuadratureKind.Simpson && !chkAuto.Checked && requestedSteps % 2 != 0)
                    throw new ArgumentException("Для метода Симпсона количество шагов N должно быть чётным.");

                MethodResult result = chkAuto.Checked
                    ? CalculateAutomatically(kind, requestedSteps)
                    : CalculateManually(kind, requestedSteps);

                _results.Add(result);
            }
            catch (Exception ex)
            {
                MethodResult failed = new MethodResult();
                failed.Kind = kind;
                failed.DisplayName = GetMethodName(kind);
                failed.Status = ex.Message;
                failed.Converged = false;
                failed.Steps = 0;
                failed.Value = double.NaN;
                failed.History = new List<HistoryEntry>();
                _results.Add(failed);
            }
        }

        private MethodResult CalculateAutomatically(IntegralQuadratureKind kind, int requestedSteps)
        {
            int n = requestedSteps;
            bool adjustedForSimpson = false;
            if (kind == IntegralQuadratureKind.Simpson && n % 2 != 0)
            {
                n++;
                adjustedForSimpson = true;
            }

            if (n > MaxAutomaticSteps / 2)
                throw new ArgumentException("Для автоматического подбора начальное N слишком велико. Уменьшите его до " + (MaxAutomaticSteps / 2) + " или меньше.");

            List<HistoryEntry> history = new List<HistoryEntry>();
            double previousValue = Integrate(kind, n);
            history.Add(new HistoryEntry(n, Math.Abs((_b - _a) / n), previousValue, null,
                adjustedForSimpson ? "Начальное N округлено вверх до чётного" : "Начальное разбиение"));

            int order = GetOrder(kind);
            double divisor = Math.Pow(2.0, order) - 1.0;
            double error = double.PositiveInfinity;
            int currentN = n;
            double currentValue = previousValue;

            while (currentN <= MaxAutomaticSteps / 2)
            {
                int nextN = currentN * 2;
                double nextValue = Integrate(kind, nextN);
                error = Math.Abs(nextValue - currentValue) / divisor;
                history.Add(new HistoryEntry(nextN, Math.Abs((_b - _a) / nextN), nextValue, error,
                    error <= _epsilon ? "Точность достигнута" : "Уточнение сетки"));

                currentN = nextN;
                currentValue = nextValue;
                if (error <= _epsilon)
                {
                    return new MethodResult
                    {
                        Kind = kind,
                        DisplayName = GetMethodName(kind),
                        Steps = currentN,
                        Value = currentValue,
                        Error = error,
                        Converged = true,
                        Status = adjustedForSimpson ? "N округлено до чётного" : "Точность достигнута",
                        History = history
                    };
                }
            }

            return new MethodResult
            {
                Kind = kind,
                DisplayName = GetMethodName(kind),
                Steps = currentN,
                Value = currentValue,
                Error = error,
                Converged = false,
                Status = "Лимит N достигнут до выполнения заданной точности",
                History = history
            };
        }

        private MethodResult CalculateManually(IntegralQuadratureKind kind, int n)
        {
            if (n > MaxAutomaticSteps / 2)
                throw new ArgumentException("Для оценки точности контрольное разбиение 2N слишком велико. Уменьшите N до " + (MaxAutomaticSteps / 2) + " или меньше.");

            double value = Integrate(kind, n);
            double doubledValue = Integrate(kind, n * 2);
            int order = GetOrder(kind);
            double factor = Math.Pow(2.0, order);
            // Оценка ошибки именно для введённой сетки N.
            double error = Math.Abs(doubledValue - value) * factor / (factor - 1.0);

            List<HistoryEntry> history = new List<HistoryEntry>();
            history.Add(new HistoryEntry(n, Math.Abs((_b - _a) / n), value, error,
                "Введённое вручную количество шагов"));
            history.Add(new HistoryEntry(n * 2, Math.Abs((_b - _a) / (n * 2)), doubledValue,
                Math.Abs(doubledValue - value) / (factor - 1.0), "Контрольное значение на сетке 2N"));

            return new MethodResult
            {
                Kind = kind,
                DisplayName = GetMethodName(kind),
                Steps = n,
                Value = value,
                Error = error,
                Converged = error <= _epsilon,
                Status = error <= _epsilon ? "Заданная точность выполнена" : "Оценка ошибки больше заданной точности",
                History = history
            };
        }

        private double Integrate(IntegralQuadratureKind kind, int n)
        {
            if (n < 1)
                throw new ArgumentOutOfRangeException("n", "Количество шагов должно быть положительным.");
            if (kind == IntegralQuadratureKind.Simpson && n % 2 != 0)
                throw new ArgumentException("Для метода Симпсона N должно быть чётным.");

            double h = (_b - _a) / n;
            double sum = 0.0;
            double compensation = 0.0;

            if (kind == IntegralQuadratureKind.MidpointRectangles)
            {
                // Средние прямоугольники: I ≈ h * Σ f(a + (i + 1/2)h).
                for (int i = 0; i < n; i++)
                    KahanAdd(ref sum, ref compensation, EvaluateFunction(_function, _a + (i + 0.5) * h));
                return h * sum;
            }

            if (kind == IntegralQuadratureKind.Trapezoids)
            {
                // Трапеции: I ≈ h * (f(a)/2 + Σ f(a + ih) + f(b)/2).
                KahanAdd(ref sum, ref compensation, EvaluateFunction(_function, _a) / 2.0);
                for (int i = 1; i < n; i++)
                    KahanAdd(ref sum, ref compensation, EvaluateFunction(_function, _a + i * h));
                KahanAdd(ref sum, ref compensation, EvaluateFunction(_function, _b) / 2.0);
                return h * sum;
            }

            // Симпсон: I ≈ h/3 * (f(a) + 4Σf(x_нечёт.) + 2Σf(x_чёт.) + f(b)).
            KahanAdd(ref sum, ref compensation, EvaluateFunction(_function, _a));
            KahanAdd(ref sum, ref compensation, EvaluateFunction(_function, _b));
            for (int i = 1; i < n; i++)
            {
                double weight = (i % 2 == 0) ? 2.0 : 4.0;
                KahanAdd(ref sum, ref compensation, weight * EvaluateFunction(_function, _a + i * h));
            }
            return h * sum / 3.0;
        }

        private static void KahanAdd(ref double sum, ref double compensation, double value)
        {
            double adjusted = value - compensation;
            double temp = sum + adjusted;
            compensation = (temp - sum) - adjusted;
            sum = temp;
        }

        private static double EvaluateFunction(Func<double, double> function, double x)
        {
            double value = function(x);
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArithmeticException("Функция не определена или выходит за числовой диапазон при x = " + FormatNumber(x) + ". Проверьте область определения.");
            return value;
        }

        private void ShowResult(MethodResult result)
        {
            _selectedResult = result;
            gridHistory.Rows.Clear();
            if (result == null)
            {
                lblPlotTitle.Text = "График функции и разбиения";
                plotPanel.SetPlot(null, 0, 1, 1, IntegralQuadratureKind.MidpointRectangles);
                return;
            }

            if (result.History == null || result.History.Count == 0)
            {
                lblPlotTitle.Text = result.DisplayName + " — нет данных для построения разбиения";
                plotPanel.SetPlot(null, 0, 1, 1, IntegralQuadratureKind.MidpointRectangles);
                return;
            }

            foreach (HistoryEntry entry in result.History)
            {
                int row = gridHistory.Rows.Add(
                    entry.Steps.ToString(CultureInfo.CurrentCulture),
                    FormatNumber(entry.StepSize),
                    FormatNumber(entry.Value),
                    entry.Error.HasValue ? FormatNumber(entry.Error.Value) : "—",
                    entry.Note);
                gridHistory.Rows[row].Tag = entry;
            }

            if (gridHistory.Rows.Count > 0)
            {
                int desiredRow = 0;
                for (int i = 0; i < gridHistory.Rows.Count; i++)
                {
                    HistoryEntry entry = gridHistory.Rows[i].Tag as HistoryEntry;
                    if (entry != null && entry.Steps == result.Steps)
                    {
                        desiredRow = i;
                        break;
                    }
                }
                gridHistory.ClearSelection();
                gridHistory.Rows[desiredRow].Selected = true;
                gridHistory.CurrentCell = gridHistory.Rows[desiredRow].Cells[0];
                ApplyHistoryEntry(gridHistory.Rows[desiredRow].Tag as HistoryEntry);
            }

            lblPlotTitle.Text = result.DisplayName + " — N = " + result.Steps.ToString(CultureInfo.CurrentCulture) +
                (chkAuto.Checked ? " (автоматический подбор)" : " (ручной ввод)");
        }

        private void GridResults_SelectionChanged(object sender, EventArgs e)
        {
            if (gridResults.SelectedRows.Count == 0)
                return;
            MethodResult result = gridResults.SelectedRows[0].Tag as MethodResult;
            if (result != null)
                ShowResult(result);
        }

        private void GridHistory_SelectionChanged(object sender, EventArgs e)
        {
            if (gridHistory.SelectedRows.Count == 0)
                return;
            HistoryEntry entry = gridHistory.SelectedRows[0].Tag as HistoryEntry;
            ApplyHistoryEntry(entry);
        }

        private void ApplyHistoryEntry(HistoryEntry entry)
        {
            if (entry == null || _selectedResult == null || _function == null)
                return;
            lblPlotTitle.Text = _selectedResult.DisplayName + " — N = " + entry.Steps.ToString(CultureInfo.CurrentCulture) +
                " | h = " + FormatNumber(entry.StepSize);
            plotPanel.SetPlot(_function, _a, _b, entry.Steps, _selectedResult.Kind);
        }

        private void ClearResults()
        {
            _results.Clear();
            _selectedResult = null;
            _function = null;
            _functionText = string.Empty;
            gridResults.Rows.Clear();
            gridHistory.Rows.Clear();
            plotPanel.SetPlot(null, 0, 1, 1, IntegralQuadratureKind.MidpointRectangles);
            lblPlotTitle.Text = "График функции и разбиения";
            lblStatus.Text = "Результаты очищены.";
        }

        private void GenerateExample()
        {
            // Генератор не использует 25 как включённую верхнюю границу: максимум ограничен 24,999.
            string[] functions =
            {
                "sin(x)",
                "cos(x) + x/5",
                "x^2 - 3*x + 1",
                "1/(x^2 + 1)",
                "sqrt(x + 25)"
            };

            Random random = new Random(unchecked(Environment.TickCount * 31 + Guid.NewGuid().GetHashCode()));
            txtFunction.Text = functions[random.Next(functions.Length)];

            double first = -24.999 + random.NextDouble() * 49.998;
            double second = -24.999 + random.NextDouble() * 49.998;
            while (Math.Abs(second - first) < 0.5)
                second = -24.999 + random.NextDouble() * 49.998;

            if (first > second)
            {
                double temp = first;
                first = second;
                second = temp;
            }

            // Для sqrt(x + 25) не допускаем отрицательный аргумент.
            if (txtFunction.Text == "sqrt(x + 25)")
            {
                first = Math.Max(0.0, first);
                second = Math.Max(first + 0.5, second);
                second = Math.Min(24.999, second);
            }

            txtA.Text = FormatNumber(first);
            txtB.Text = FormatNumber(second);
            txtEpsilon.Text = "0,001";
            txtSteps.Text = "24";
            chkRectangles.Checked = true;
            chkTrapezoids.Checked = true;
            chkSimpson.Checked = true;
            lblStatus.Text = "Сгенерирован пример. Числовые границы генератора лежат в пределах ±24,999.";
        }

        private static double ReadDouble(string text, string fieldName)
        {
            string normalized = (text ?? string.Empty).Trim().Replace(',', '.');
            double value;
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentException("Поле «" + fieldName + "» должно содержать корректное вещественное число.");
            return value;
        }

        private static int ReadInt(string text, string fieldName)
        {
            int value;
            if (!int.TryParse((text ?? string.Empty).Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                throw new ArgumentException("Поле «" + fieldName + "» должно содержать целое число.");
            return value;
        }

        private static string FormatNumber(double value)
        {
            return value.ToString("G10", CultureInfo.CurrentCulture);
        }

        private static int GetOrder(IntegralQuadratureKind kind)
        {
            return kind == IntegralQuadratureKind.Simpson ? 4 : 2;
        }

        private static string GetMethodName(IntegralQuadratureKind kind)
        {
            switch (kind)
            {
                case IntegralQuadratureKind.MidpointRectangles: return "Средние прямоугольники";
                case IntegralQuadratureKind.Trapezoids: return "Трапеции";
                default: return "Параболы (Симпсон)";
            }
        }

        private sealed class HistoryEntry
        {
            public int Steps;
            public double StepSize;
            public double Value;
            public double? Error;
            public string Note;

            public HistoryEntry(int steps, double stepSize, double value, double? error, string note)
            {
                Steps = steps;
                StepSize = stepSize;
                Value = value;
                Error = error;
                Note = note;
            }
        }

        private sealed class MethodResult
        {
            public IntegralQuadratureKind Kind;
            public string DisplayName;
            public int Steps;
            public double Value;
            public double? Error;
            public bool Converged;
            public string Status;
            public List<HistoryEntry> History;
        }

        private sealed class FunctionExpressionParser
        {
            private readonly string _text;
            private int _position;

            private FunctionExpressionParser(string text)
            {
                _text = text;
                _position = 0;
            }

            public static Func<double, double> Compile(string expression)
            {
                FunctionExpressionParser parser = new FunctionExpressionParser(expression);
                Func<double, double> result = parser.ParseExpression();
                parser.SkipWhiteSpace();
                if (parser._position < parser._text.Length)
                    throw parser.Error("Лишний символ «" + parser._text[parser._position] + "».");
                return result;
            }

            private Func<double, double> ParseExpression()
            {
                Func<double, double> left = ParseTerm();
                while (true)
                {
                    SkipWhiteSpace();
                    if (Match('+'))
                    {
                        Func<double, double> right = ParseTerm();
                        Func<double, double> oldLeft = left;
                        left = delegate(double x) { return oldLeft(x) + right(x); };
                    }
                    else if (Match('-'))
                    {
                        Func<double, double> right = ParseTerm();
                        Func<double, double> oldLeft = left;
                        left = delegate(double x) { return oldLeft(x) - right(x); };
                    }
                    else
                        return left;
                }
            }

            private Func<double, double> ParseTerm()
            {
                Func<double, double> left = ParseUnary();
                while (true)
                {
                    SkipWhiteSpace();
                    if (Match('*'))
                    {
                        Func<double, double> right = ParseUnary();
                        Func<double, double> oldLeft = left;
                        left = delegate(double x) { return oldLeft(x) * right(x); };
                    }
                    else if (Match('/'))
                    {
                        Func<double, double> right = ParseUnary();
                        Func<double, double> oldLeft = left;
                        left = delegate(double x) { return oldLeft(x) / right(x); };
                    }
                    else if (StartsImplicitFactor())
                    {
                        Func<double, double> right = ParseUnary();
                        Func<double, double> oldLeft = left;
                        left = delegate(double x) { return oldLeft(x) * right(x); };
                    }
                    else
                        return left;
                }
            }

            private Func<double, double> ParseUnary()
            {
                SkipWhiteSpace();
                if (Match('+'))
                    return ParseUnary();
                if (Match('-'))
                {
                    Func<double, double> inner = ParseUnary();
                    return delegate(double x) { return -inner(x); };
                }
                return ParsePower();
            }

            private Func<double, double> ParsePower()
            {
                Func<double, double> left = ParsePrimary();
                SkipWhiteSpace();
                if (Match('^'))
                {
                    Func<double, double> right = ParseUnary();
                    return delegate(double x) { return Math.Pow(left(x), right(x)); };
                }
                return left;
            }

            private Func<double, double> ParsePrimary()
            {
                SkipWhiteSpace();
                if (Match('('))
                {
                    Func<double, double> inner = ParseExpression();
                    SkipWhiteSpace();
                    if (!Match(')'))
                        throw Error("Ожидается закрывающая скобка ) .");
                    return inner;
                }

                if (_position >= _text.Length)
                    throw Error("Ожидается число, x или функция.");

                char current = _text[_position];
                if (char.IsDigit(current) || current == '.' || current == ',')
                    return ParseNumber();

                if (char.IsLetter(current) || current == 'π')
                    return ParseIdentifier();

                throw Error("Неожиданный символ «" + current + "».");
            }

            private Func<double, double> ParseNumber()
            {
                int start = _position;
                bool exponent = false;
                while (_position < _text.Length)
                {
                    char c = _text[_position];
                    if (char.IsDigit(c) || c == '.' || c == ',')
                    {
                        _position++;
                    }
                    else if ((c == 'e' || c == 'E') && !exponent)
                    {
                        exponent = true;
                        _position++;
                        if (_position < _text.Length && (_text[_position] == '+' || _text[_position] == '-'))
                            _position++;
                    }
                    else
                        break;
                }

                string token = _text.Substring(start, _position - start).Replace(',', '.');
                double number;
                if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                    throw Error("Некорректное число «" + token + "».");
                return delegate(double x) { return number; };
            }

            private Func<double, double> ParseIdentifier()
            {
                int start = _position;
                while (_position < _text.Length && (char.IsLetter(_text[_position]) || _text[_position] == 'π'))
                    _position++;
                string name = _text.Substring(start, _position - start).ToLowerInvariant();

                if (name == "x")
                    return delegate(double x) { return x; };
                if (name == "pi" || name == "π")
                    return delegate(double x) { return Math.PI; };
                if (name == "e")
                    return delegate(double x) { return Math.E; };

                SkipWhiteSpace();
                if (!Match('('))
                    throw Error("Для функции «" + name + "» укажите аргумент в скобках, например sin(x).");
                Func<double, double> argument = ParseExpression();
                SkipWhiteSpace();
                if (!Match(')'))
                    throw Error("После аргумента функции «" + name + "» ожидается ) .");

                switch (name)
                {
                    case "sin": return delegate(double x) { return Math.Sin(argument(x)); };
                    case "cos": return delegate(double x) { return Math.Cos(argument(x)); };
                    case "tan":
                    case "tg": return delegate(double x) { return Math.Tan(argument(x)); };
                    case "cot":
                    case "ctg": return delegate(double x) { return 1.0 / Math.Tan(argument(x)); };
                    case "asin":
                    case "arcsin": return delegate(double x) { return Math.Asin(argument(x)); };
                    case "acos":
                    case "arccos": return delegate(double x) { return Math.Acos(argument(x)); };
                    case "atan":
                    case "arctan": return delegate(double x) { return Math.Atan(argument(x)); };
                    case "sqrt": return delegate(double x) { return Math.Sqrt(argument(x)); };
                    case "abs": return delegate(double x) { return Math.Abs(argument(x)); };
                    case "ln": return delegate(double x) { return Math.Log(argument(x)); };
                    case "log":
                    case "lg":
                    case "log10": return delegate(double x) { return Math.Log10(argument(x)); };
                    case "exp": return delegate(double x) { return Math.Exp(argument(x)); };
                    case "sinh": return delegate(double x) { return Math.Sinh(argument(x)); };
                    case "cosh": return delegate(double x) { return Math.Cosh(argument(x)); };
                    case "tanh": return delegate(double x) { return Math.Tanh(argument(x)); };
                    case "floor": return delegate(double x) { return Math.Floor(argument(x)); };
                    case "ceil": return delegate(double x) { return Math.Ceiling(argument(x)); };
                    default: throw Error("Неизвестная функция «" + name + "».");
                }
            }

            private bool StartsImplicitFactor()
            {
                SkipWhiteSpace();
                if (_position >= _text.Length)
                    return false;
                char c = _text[_position];
                return c == '(' || char.IsLetter(c) || c == 'π';
            }

            private bool Match(char expected)
            {
                SkipWhiteSpace();
                if (_position < _text.Length && _text[_position] == expected)
                {
                    _position++;
                    return true;
                }
                return false;
            }

            private void SkipWhiteSpace()
            {
                while (_position < _text.Length && char.IsWhiteSpace(_text[_position]))
                    _position++;
            }

            private FormatException Error(string message)
            {
                return new FormatException(message + " Позиция: " + (_position + 1) + ".");
            }
        }
    }

    internal enum IntegralQuadratureKind
    {
        MidpointRectangles,
        Trapezoids,
        Simpson
    }

    internal sealed class IntegralPlotPanel : Panel
    {
        private Func<double, double> _function;
        private double _a;
        private double _b = 1.0;
        private int _steps = 1;
        private IntegralQuadratureKind _kind;

        public IntegralPlotPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.FromArgb(34, 37, 29);
            ResizeRedraw = true;
        }

        public void SetPlot(Func<double, double> function, double a, double b, int steps, IntegralQuadratureKind kind)
        {
            _function = function;
            _a = a;
            _b = b;
            _steps = Math.Max(1, steps);
            _kind = kind;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            Rectangle plot = new Rectangle(66, 22, Math.Max(20, ClientSize.Width - 92), Math.Max(20, ClientSize.Height - 64));
            if (_function == null || _a == _b)
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(190, 190, 195, 168)))
                using (Font font = new Font("Tahoma", 10))
                    g.DrawString("Введите функцию и выполните расчёт", font, brush, 18, 18);
                return;
            }

            double minX = Math.Min(_a, _b);
            double maxX = Math.Max(_a, _b);
            if (maxX - minX < 1e-14)
            {
                minX -= 1.0;
                maxX += 1.0;
            }

            int samples = Math.Max(250, Math.Min(1600, plot.Width * 2));
            double[] sampleValues = new double[samples + 1];
            double minY = 0.0;
            double maxY = 0.0;
            for (int i = 0; i <= samples; i++)
            {
                double x = minX + (maxX - minX) * i / samples;
                double y;
                try
                {
                    y = _function(x);
                    if (double.IsNaN(y) || double.IsInfinity(y) || Math.Abs(y) > 1e100)
                        y = double.NaN;
                }
                catch
                {
                    y = double.NaN;
                }
                sampleValues[i] = y;
                if (!double.IsNaN(y))
                {
                    minY = Math.Min(minY, y);
                    maxY = Math.Max(maxY, y);
                }
            }

            if (double.IsNaN(minY) || double.IsNaN(maxY) || minY == maxY)
            {
                minY = -1.0;
                maxY = 1.0;
            }
            double yPadding = Math.Max((maxY - minY) * 0.12, 0.5);
            minY -= yPadding;
            maxY += yPadding;

            Func<double, float> mapX = delegate(double x)
            {
                return (float)(plot.Left + (x - minX) / (maxX - minX) * plot.Width);
            };
            Func<double, float> mapY = delegate(double y)
            {
                return (float)(plot.Bottom - (y - minY) / (maxY - minY) * plot.Height);
            };

            DrawGrid(g, plot, minX, maxX, minY, maxY, mapX, mapY);
            DrawMethodArea(g, plot, mapX, mapY);
            DrawPartitions(g, plot, mapX);
            DrawFunction(g, plot, sampleValues, samples, mapX, mapY);
            DrawAxes(g, plot, minX, maxX, minY, maxY, mapX, mapY);
            DrawLegend(g);
        }

        private void DrawGrid(Graphics g, Rectangle plot, double minX, double maxX, double minY, double maxY,
            Func<double, float> mapX, Func<double, float> mapY)
        {
            using (Pen gridPen = new Pen(Color.FromArgb(60, 112, 120, 91), 1))
            using (Pen borderPen = new Pen(Color.FromArgb(150, 112, 120, 91), 1))
            using (Font font = new Font("Tahoma", 8))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(190, 190, 195, 168)))
            {
                for (int i = 0; i <= 8; i++)
                {
                    float y = plot.Top + plot.Height * i / 8f;
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    double value = maxY - (maxY - minY) * i / 8.0;
                    g.DrawString(value.ToString("G4", CultureInfo.CurrentCulture), font, textBrush, 5, y - 7);
                }
                for (int i = 0; i <= 10; i++)
                {
                    float x = plot.Left + plot.Width * i / 10f;
                    g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
                    double value = minX + (maxX - minX) * i / 10.0;
                    string label = value.ToString("G4", CultureInfo.CurrentCulture);
                    SizeF size = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, x - size.Width / 2f, plot.Bottom + 5);
                }
                g.DrawRectangle(borderPen, plot);
            }
        }

        private void DrawMethodArea(Graphics g, Rectangle plot, Func<double, float> mapX, Func<double, float> mapY)
        {
            double h = (_b - _a) / _steps;
            float baseline = mapY(0.0);
            int visualSteps = Math.Min(_steps, 600);
            int stride = Math.Max(1, (int)Math.Ceiling(_steps / (double)visualSteps));
            if (_kind == IntegralQuadratureKind.Simpson && stride % 2 != 0)
                stride++;

            Color fillColor = _kind == IntegralQuadratureKind.MidpointRectangles
                ? Color.FromArgb(95, 110, 170, 235)
                : (_kind == IntegralQuadratureKind.Trapezoids
                    ? Color.FromArgb(90, 120, 200, 140)
                    : Color.FromArgb(95, 235, 175, 85));
            using (Brush fill = new SolidBrush(fillColor))
            using (Pen outline = new Pen(Color.FromArgb(175, fillColor), 1))
            {
                if (_kind == IntegralQuadratureKind.MidpointRectangles)
                {
                    for (int i = 0; i < _steps; i += stride)
                    {
                        int endIndex = Math.Min(_steps, i + stride);
                        double x0 = _a + i * h;
                        double x1 = _a + endIndex * h;
                        double mid = (x0 + x1) / 2.0;
                        double y = SafePlotValue(mid);
                        if (double.IsNaN(y)) continue;
                        PointF[] polygon =
                        {
                            new PointF(mapX(x0), baseline),
                            new PointF(mapX(x0), mapY(y)),
                            new PointF(mapX(x1), mapY(y)),
                            new PointF(mapX(x1), baseline)
                        };
                        g.FillPolygon(fill, polygon);
                        g.DrawPolygon(outline, polygon);
                    }
                }
                else if (_kind == IntegralQuadratureKind.Trapezoids)
                {
                    for (int i = 0; i < _steps; i += stride)
                    {
                        int endIndex = Math.Min(_steps, i + stride);
                        double x0 = _a + i * h;
                        double x1 = _a + endIndex * h;
                        double y0 = SafePlotValue(x0);
                        double y1 = SafePlotValue(x1);
                        if (double.IsNaN(y0) || double.IsNaN(y1)) continue;
                        PointF[] polygon =
                        {
                            new PointF(mapX(x0), baseline), new PointF(mapX(x0), mapY(y0)),
                            new PointF(mapX(x1), mapY(y1)), new PointF(mapX(x1), baseline)
                        };
                        g.FillPolygon(fill, polygon);
                        g.DrawPolygon(outline, polygon);
                    }
                }
                else
                {
                    for (int i = 0; i < _steps; i += stride)
                    {
                        int endIndex = Math.Min(_steps, i + stride);
                        if (endIndex - i < 2) continue;
                        if ((endIndex - i) % 2 != 0) endIndex--;
                        double x0 = _a + i * h;
                        double x2 = _a + endIndex * h;
                        double xm = (x0 + x2) / 2.0;
                        double y0 = SafePlotValue(x0);
                        double ym = SafePlotValue(xm);
                        double y2 = SafePlotValue(x2);
                        if (double.IsNaN(y0) || double.IsNaN(ym) || double.IsNaN(y2)) continue;

                        List<PointF> polygon = new List<PointF>();
                        polygon.Add(new PointF(mapX(x0), baseline));
                        const int curveSamples = 18;
                        for (int q = 0; q <= curveSamples; q++)
                        {
                            double t = 2.0 * q / curveSamples;
                            double y = y0 * (t - 1.0) * (t - 2.0) / 2.0
                                - ym * t * (t - 2.0)
                                + y2 * t * (t - 1.0) / 2.0;
                            double x = x0 + t * (x2 - x0) / 2.0;
                            polygon.Add(new PointF(mapX(x), mapY(y)));
                        }
                        polygon.Add(new PointF(mapX(x2), baseline));
                        if (polygon.Count >= 3)
                        {
                            g.FillPolygon(fill, polygon.ToArray());
                            g.DrawPolygon(outline, polygon.ToArray());
                        }
                    }
                }
            }
        }

        private void DrawPartitions(Graphics g, Rectangle plot, Func<double, float> mapX)
        {
            int displayed = Math.Min(_steps, 400);
            int stride = Math.Max(1, (int)Math.Ceiling(_steps / (double)displayed));
            using (Pen pen = new Pen(Color.FromArgb(70, 140, 151, 113), 1))
            {
                for (int i = 0; i <= _steps; i += stride)
                {
                    double x = _a + (_b - _a) * i / _steps;
                    float px = mapX(x);
                    g.DrawLine(pen, px, plot.Top, px, plot.Bottom);
                }
                float lastX = mapX(_b);
                g.DrawLine(pen, lastX, plot.Top, lastX, plot.Bottom);
            }
        }

        private void DrawFunction(Graphics g, Rectangle plot, double[] values, int samples,
            Func<double, float> mapX, Func<double, float> mapY)
        {
            using (Pen functionPen = new Pen(Color.FromArgb(255, 94, 151, 255), 2.4f))
            {
                PointF? previous = null;
                double minX = Math.Min(_a, _b);
                double maxX = Math.Max(_a, _b);
                for (int i = 0; i <= samples; i++)
                {
                    double y = values[i];
                    if (double.IsNaN(y))
                    {
                        previous = null;
                        continue;
                    }
                    double x = minX + (maxX - minX) * i / samples;
                    PointF current = new PointF(mapX(x), mapY(y));
                    if (previous.HasValue && Math.Abs(current.Y - previous.Value.Y) < plot.Height * 4)
                        g.DrawLine(functionPen, previous.Value, current);
                    previous = current;
                }
            }
        }

        private void DrawAxes(Graphics g, Rectangle plot, double minX, double maxX, double minY, double maxY,
            Func<double, float> mapX, Func<double, float> mapY)
        {
            using (Pen axisPen = new Pen(Color.FromArgb(170, 190, 197, 158), 1.4f))
            using (Font font = new Font("Tahoma", 8, FontStyle.Bold))
            using (Brush brush = new SolidBrush(Color.FromArgb(200, 190, 195, 168)))
            {
                if (minY <= 0.0 && maxY >= 0.0)
                    g.DrawLine(axisPen, plot.Left, mapY(0.0), plot.Right, mapY(0.0));
                if (minX <= 0.0 && maxX >= 0.0)
                    g.DrawLine(axisPen, mapX(0.0), plot.Top, mapX(0.0), plot.Bottom);
                g.DrawString("x", font, brush, plot.Right - 8, plot.Bottom + 22);
                g.DrawString("f(x)", font, brush, 7, plot.Top - 15);
            }
        }

        private void DrawLegend(Graphics g)
        {
            string method = _kind == IntegralQuadratureKind.MidpointRectangles
                ? "Средние прямоугольники"
                : (_kind == IntegralQuadratureKind.Trapezoids ? "Трапеции" : "Симпсон");
            Color color = _kind == IntegralQuadratureKind.MidpointRectangles
                ? Color.FromArgb(110, 170, 235)
                : (_kind == IntegralQuadratureKind.Trapezoids ? Color.FromArgb(120, 200, 140) : Color.FromArgb(235, 175, 85));
            using (Brush brush = new SolidBrush(color))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(215, 215, 190)))
            using (Font font = new Font("Tahoma", 8.5f, FontStyle.Bold))
            {
                g.FillRectangle(brush, 76, 5, 12, 9);
                g.DrawString(method + ", N = " + _steps.ToString(CultureInfo.CurrentCulture), font, textBrush, 94, 1);
            }
        }

        private double SafePlotValue(double x)
        {
            try
            {
                double value = _function(x);
                return double.IsNaN(value) || double.IsInfinity(value) || Math.Abs(value) > 1e100 ? double.NaN : value;
            }
            catch
            {
                return double.NaN;
            }
        }
    }
}
