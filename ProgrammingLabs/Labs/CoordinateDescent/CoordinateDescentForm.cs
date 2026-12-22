using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProgrammingLabs.Labs.CoordinateDescent
{
    public partial class CoordinateDescentForm : Form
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

        private readonly List<PathPoint> _path = new List<PathPoint>();

        private sealed class PathPoint
        {
            public double X { get; set; }
            public double Y { get; set; }
            public double Value { get; set; }
        }

        public CoordinateDescentForm()
        {
            InitializeComponent();
            WireEvents();
            ApplyPalette();
            ConfigureGrid();
            LoadExample();
        }

        private void WireEvents()
        {
            mnuCalculate.Click += delegate { Calculate(); };
            mnuClear.Click += delegate { ClearAll(); };
            mnuExample.Click += delegate { LoadExample(); };
            mnuExit.Click += delegate { Close(); };
            plotPanel.Paint += PlotPanel_Paint;
            plotPanel.Resize += delegate { plotPanel.Invalidate(); };
        }

        private void ApplyPalette()
        {
            BackColor = Background;
            ForeColor = Foreground;
            menuStrip1.BackColor = GridHeader;
            menuStrip1.ForeColor = Accent;
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new MenuColors());

            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                item.ForeColor = Accent;
                item.BackColor = GridHeader;
                foreach (ToolStripItem sub in item.DropDownItems)
                {
                    sub.ForeColor = Accent;
                    sub.BackColor = Surface;
                }
            }

            rootLayout.BackColor = Background;
            inputPanel.BackColor = Surface;
            resultPanel.BackColor = Surface;
            plotPanel.BackColor = InputBack;

            foreach (Label lbl in new[] { lblFunction, lblX0, lblY0, lblStep, lblEps, lblLimit, lblHint, lblStatus, lblPathTitle })
                lbl.ForeColor = lbl == lblHint || lbl == lblStatus || lbl == lblPathTitle ? Accent : Foreground;

            foreach (TextBox tb in new[] { txtFunction, txtX0, txtY0, txtStep, txtEps, txtLimit })
            {
                tb.BackColor = InputBack;
                tb.ForeColor = Foreground;
                tb.BorderStyle = BorderStyle.FixedSingle;
            }

            StyleGrid(gridPath);
        }

        private static void StyleGrid(DataGridView grid)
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

        private void ConfigureGrid()
        {
            gridPath.AllowUserToAddRows = false;
            gridPath.AllowUserToDeleteRows = false;
            gridPath.AllowUserToResizeRows = false;
            gridPath.ReadOnly = true;
            gridPath.RowHeadersVisible = false;
            gridPath.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridPath.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridPath.MultiSelect = false;
            gridPath.ColumnHeadersHeight = 30;
            gridPath.RowTemplate.Height = 26;
        }

        private void LoadExample()
        {
            txtFunction.Text = "(x-2)^2 + (y+1)^2";
            txtX0.Text = "-5";
            txtY0.Text = "4";
            txtStep.Text = "0.5";
            txtEps.Text = "0.0001";
            txtLimit.Text = "500";
            lblStatus.Text = "Пример загружен. Нажмите «Рассчитать».";
        }

        private void ClearAll()
        {
            txtFunction.Text = string.Empty;
            txtX0.Text = string.Empty;
            txtY0.Text = string.Empty;
            txtStep.Text = "0.5";
            txtEps.Text = "0.0001";
            txtLimit.Text = "500";
            gridPath.Rows.Clear();
            _path.Clear();
            lblStatus.Text = "Очищено.";
            plotPanel.Invalidate();
        }

        private void Calculate()
        {
            try
            {
                string formula = txtFunction.Text.Trim();
                if (string.IsNullOrWhiteSpace(formula))
                    throw new ArgumentException("Введите функцию f(x, y).");

                Func<double, double, double> f = Function2DParser.Compile(formula);
                double x = ReadDouble(txtX0.Text, "x0");
                double y = ReadDouble(txtY0.Text, "y0");
                double step = ReadDouble(txtStep.Text, "начальный шаг");
                double eps = ReadDouble(txtEps.Text, "точность ε");
                int limit = (int)ReadDouble(txtLimit.Text, "лимит итераций");

                if (step <= 0) throw new ArgumentException("Начальный шаг должен быть > 0.");
                if (eps <= 0) throw new ArgumentException("Точность ε должна быть > 0.");
                if (limit < 1 || limit > 100000) throw new ArgumentException("Лимит итераций: от 1 до 100000.");

                double value = SafeEval(f, x, y);

                _path.Clear();
                gridPath.Rows.Clear();
                _path.Add(new PathPoint { X = x, Y = y, Value = value });
                gridPath.Rows.Add("0", "старт", Format(x), Format(y), Format(value), Format(step));

                int iteration = 0;
                int guard = 0;
                while (step > eps && iteration < limit && guard < limit * 20)
                {
                    guard++;
                    bool improved = false;

                    // шаг по X
                    double xPlus = SafeEval(f, x + step, y);
                    double xMinus = SafeEval(f, x - step, y);
                    if (xPlus < value - 1e-15)
                    {
                        x += step;
                        value = xPlus;
                        improved = true;
                    }
                    else if (xMinus < value - 1e-15)
                    {
                        x -= step;
                        value = xMinus;
                        improved = true;
                    }

                    if (improved)
                    {
                        iteration++;
                        _path.Add(new PathPoint { X = x, Y = y, Value = value });
                        gridPath.Rows.Add(iteration.ToString(CultureInfo.CurrentCulture), "x", Format(x), Format(y), Format(value), Format(step));
                        if (iteration >= limit) break;
                    }

                    // шаг по Y
                    bool improvedY = false;
                    double yPlus = SafeEval(f, x, y + step);
                    double yMinus = SafeEval(f, x, y - step);
                    if (yPlus < value - 1e-15)
                    {
                        y += step;
                        value = yPlus;
                        improvedY = true;
                    }
                    else if (yMinus < value - 1e-15)
                    {
                        y -= step;
                        value = yMinus;
                        improvedY = true;
                    }

                    if (improvedY)
                    {
                        iteration++;
                        _path.Add(new PathPoint { X = x, Y = y, Value = value });
                        gridPath.Rows.Add(iteration.ToString(CultureInfo.CurrentCulture), "y", Format(x), Format(y), Format(value), Format(step));
                    }

                    if (!improved && !improvedY)
                        step /= 2.0;
                }

                lblStatus.Text = "Готово. Минимум: x = " + Format(x) + ", y = " + Format(y) + ", f = " + Format(value) +
                    ". Итераций: " + iteration + ", шаг: " + Format(step) + ".";
                plotPanel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Ошибка: " + ex.Message;
            }
        }

        private static double SafeEval(Func<double, double, double> f, double x, double y)
        {
            double v = f(x, y);
            if (double.IsNaN(v) || double.IsInfinity(v))
                throw new ArithmeticException("Функция не определена в точке (" + Format(x) + "; " + Format(y) + ").");
            return v;
        }

        private static double ReadDouble(string text, string name)
        {
            text = (text ?? string.Empty).Trim();
            if (text.Length == 0)
                throw new ArgumentException("Поле \"" + name + "\" пустое.");
            string normalized = text.Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentException("Некорректное значение в поле \"" + name + "\": " + text);
            return value;
        }

        private static string Format(double value)
        {
            return value.ToString("0.######", CultureInfo.CurrentCulture);
        }

        private void PlotPanel_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(InputBack);

            Rectangle r = plotPanel.ClientRectangle;
            if (r.Width < 40 || r.Height < 40) return;

            if (_path.Count == 0)
            {
                using (var brush = new SolidBrush(Accent))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    e.Graphics.DrawString("Нажмите «Рассчитать», чтобы увидеть путь спуска", new Font("Tahoma", 10F), brush, r, sf);
                }
                return;
            }

            double minX = _path.Min(p => p.X);
            double maxX = _path.Max(p => p.X);
            double minY = _path.Min(p => p.Y);
            double maxY = _path.Max(p => p.Y);
            double padX = Math.Max(1.0, (maxX - minX) * 0.2);
            double padY = Math.Max(1.0, (maxY - minY) * 0.2);
            if (Math.Abs(maxX - minX) < 1e-9) { padX = 1; }
            if (Math.Abs(maxY - minY) < 1e-9) { padY = 1; }
            minX -= padX; maxX += padX; minY -= padY; maxY += padY;

            int left = 45;
            int top = 15;
            int width = r.Width - left - 20;
            int height = r.Height - top - 35;
            if (width < 20 || height < 20) return;

            Func<double, float> sx = x => left + (float)((x - minX) / (maxX - minX) * width);
            Func<double, float> sy = y => top + height - (float)((y - minY) / (maxY - minY) * height);

            using (var penAxis = new Pen(Color.FromArgb(90, 98, 74), 1f))
            using (var penGrid = new Pen(Color.FromArgb(70, 76, 58), 1f))
            using (var penPath = new Pen(Color.FromArgb(220, 180, 90), 2f))
            using (var brushPoint = new SolidBrush(Color.FromArgb(220, 180, 90)))
            using (var brushStart = new SolidBrush(Color.FromArgb(120, 170, 220)))
            using (var brushEnd = new SolidBrush(Color.FromArgb(140, 220, 120)))
            using (var brushText = new SolidBrush(Accent))
            {
                // grid
                for (int i = 0; i <= 5; i++)
                {
                    float gx = left + i * width / 5f;
                    float gy = top + i * height / 5f;
                    e.Graphics.DrawLine(penGrid, gx, top, gx, top + height);
                    e.Graphics.DrawLine(penGrid, left, gy, left + width, gy);
                }

                // axes 0
                if (minX <= 0 && maxX >= 0)
                    e.Graphics.DrawLine(penAxis, sx(0), top, sx(0), top + height);
                if (minY <= 0 && maxY >= 0)
                    e.Graphics.DrawLine(penAxis, left, sy(0), left + width, sy(0));

                e.Graphics.DrawRectangle(penAxis, left, top, width, height);
                e.Graphics.DrawString("x", new Font("Tahoma", 8F), brushText, left + width - 10, top + height + 4);
                e.Graphics.DrawString("y", new Font("Tahoma", 8F), brushText, 5, top - 2);

                PointF[] pts = _path.Select(p => new PointF(sx(p.X), sy(p.Y))).ToArray();
                if (pts.Length > 1)
                    e.Graphics.DrawLines(penPath, pts);

                for (int i = 0; i < pts.Length; i++)
                {
                    Brush b = i == 0 ? brushStart : (i == pts.Length - 1 ? brushEnd : brushPoint);
                    float size = (i == 0 || i == pts.Length - 1) ? 7f : 4f;
                    e.Graphics.FillEllipse(b, pts[i].X - size / 2, pts[i].Y - size / 2, size, size);
                }

                PointF last = pts[pts.Length - 1];
                string label = "min (" + Format(_path[_path.Count - 1].X) + "; " + Format(_path[_path.Count - 1].Y) + ")";
                e.Graphics.DrawString(label, new Font("Tahoma", 8F), brushEnd, last.X + 6, last.Y - 16);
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
namespace ProgrammingLabs.Labs.CoordinateDescent
{
    public partial class CoordinateDescentForm
    {
        private sealed class Function2DParser
        {
            private readonly string _text;
            private int _pos;

            private Function2DParser(string text)
            {
                _text = text ?? string.Empty;
                _pos = 0;
            }

            public static Func<double, double, double> Compile(string expression)
            {
                var parser = new Function2DParser(expression);
                Func<double, double, double> func = parser.ParseExpression();
                parser.SkipSpaces();
                if (!parser.End)
                    throw new ArgumentException("Неожиданный символ в позиции " + (parser._pos + 1) + ".");
                double test = func(1.0, 1.0);
                if (double.IsNaN(test) || double.IsInfinity(test))
                {
                    // допустимо, просто проверка компиляции
                }
                return func;
            }

            private bool End => _pos >= _text.Length;

            private void SkipSpaces()
            {
                while (!End && char.IsWhiteSpace(_text[_pos])) _pos++;
            }

            private bool Match(char c)
            {
                SkipSpaces();
                if (!End && _text[_pos] == c)
                {
                    _pos++;
                    return true;
                }
                return false;
            }

            private Func<double, double, double> ParseExpression()
            {
                Func<double, double, double> left = ParseTerm();
                while (true)
                {
                    SkipSpaces();
                    if (Match('+')) { Func<double, double, double> right = ParseTerm(); var l = left; left = (x, y) => l(x, y) + right(x, y); }
                    else if (Match('-')) { Func<double, double, double> right = ParseTerm(); var l = left; left = (x, y) => l(x, y) - right(x, y); }
                    else break;
                }
                return left;
            }

            private Func<double, double, double> ParseTerm()
            {
                Func<double, double, double> left = ParseUnary();
                while (true)
                {
                    SkipSpaces();
                    if (Match('*')) { Func<double, double, double> right = ParseUnary(); var l = left; left = (x, y) => l(x, y) * right(x, y); }
                    else if (Match('/')) { Func<double, double, double> right = ParseUnary(); var l = left; left = (x, y) => l(x, y) / right(x, y); }
                    else break;
                }
                return left;
            }

            private Func<double, double, double> ParseUnary()
            {
                SkipSpaces();
                if (Match('+')) return ParseUnary();
                if (Match('-')) { Func<double, double, double> v = ParseUnary(); return (x, y) => -v(x, y); }
                return ParsePower();
            }

            private Func<double, double, double> ParsePower()
            {
                Func<double, double, double> left = ParsePrimary();
                SkipSpaces();
                if (Match('^'))
                {
                    Func<double, double, double> right = ParseUnary(); // right associative
                    var l = left;
                    return (x, y) => Math.Pow(l(x, y), right(x, y));
                }
                return left;
            }

            private Func<double, double, double> ParsePrimary()
            {
                SkipSpaces();
                if (End) throw new ArgumentException("Неожиданный конец выражения.");

                if (Match('('))
                {
                    Func<double, double, double> inner = ParseExpression();
                    if (!Match(')')) throw new ArgumentException("Ожидалась закрывающая скобка.");
                    return inner;
                }

                if (char.IsDigit(_text[_pos]) || _text[_pos] == '.')
                    return ParseNumber();

                if (char.IsLetter(_text[_pos]))
                    return ParseIdentifierOrFunction();

                throw new ArgumentException("Неожиданный символ '" + _text[_pos] + "' в позиции " + (_pos + 1) + ".");
            }

            private Func<double, double, double> ParseNumber()
            {
                SkipSpaces();
                int start = _pos;
                while (!End && (char.IsDigit(_text[_pos]) || _text[_pos] == '.')) _pos++;
                if (!End && (_text[_pos] == 'e' || _text[_pos] == 'E'))
                {
                    int ePos = _pos;
                    _pos++;
                    if (!End && (_text[_pos] == '+' || _text[_pos] == '-')) _pos++;
                    int digits = _pos;
                    while (!End && char.IsDigit(_text[_pos])) _pos++;
                    if (digits == _pos) _pos = ePos; // rollback
                }
                string token = _text.Substring(start, _pos - start);
                if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                    throw new ArgumentException("Некорректное число: " + token);
                return (x, y) => value;
            }

            private Func<double, double, double> ParseIdentifierOrFunction()
            {
                int start = _pos;
                while (!End && (char.IsLetterOrDigit(_text[_pos]) || _text[_pos] == '_')) _pos++;
                string name = _text.Substring(start, _pos - start).ToLowerInvariant();

                if (name == "x") return (x, y) => x;
                if (name == "y") return (x, y) => y;
                if (name == "pi") return (x, y) => Math.PI;
                if (name == "e") return (x, y) => Math.E;

                if (Match('('))
                {
                    Func<double, double, double> arg = ParseExpression();
                    // support functions with optional second arg? not needed; allow pow(a,b)
                    if (Match(','))
                    {
                        Func<double, double, double> arg2 = ParseExpression();
                        if (!Match(')')) throw new ArgumentException("Ожидалась ')' после аргументов функции " + name + ".");
                        return name switch
                        {
                            "pow" => (x, y) => Math.Pow(arg(x, y), arg2(x, y)),
                            "min" => (x, y) => Math.Min(arg(x, y), arg2(x, y)),
                            "max" => (x, y) => Math.Max(arg(x, y), arg2(x, y)),
                            "atan2" => (x, y) => Math.Atan2(arg(x, y), arg2(x, y)),
                            _ => throw new ArgumentException("Неизвестная функция двух аргументов: " + name)
                        };
                    }
                    if (!Match(')')) throw new ArgumentException("Ожидалась ')' после аргумента функции " + name + ".");
                    return name switch
                    {
                        "sin" => (x, y) => Math.Sin(arg(x, y)),
                        "cos" => (x, y) => Math.Cos(arg(x, y)),
                        "tan" or "tg" => (x, y) => Math.Tan(arg(x, y)),
                        "abs" => (x, y) => Math.Abs(arg(x, y)),
                        "sqrt" => (x, y) => Math.Sqrt(arg(x, y)),
                        "ln" => (x, y) => Math.Log(arg(x, y)),
                        "log" or "lg" => (x, y) => Math.Log10(arg(x, y)),
                        "exp" => (x, y) => Math.Exp(arg(x, y)),
                        _ => throw new ArgumentException("Неизвестная функция: " + name)
                    };
                }

                throw new ArgumentException("Неизвестный идентификатор: " + name);
            }
        }
    }
}
