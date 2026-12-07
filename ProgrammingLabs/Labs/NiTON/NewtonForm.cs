using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ProgrammingLabs.Labs.Newton
{
    public partial class NewtonForm : Form
    {
        private enum SearchMode { Root, Minimum, Maximum }

        private const int MaxIterations = 100;
        private const int StartCount = 25;
        private const int GraphSamples = 1600;
        private const double MachineEpsilon = 2.2204460492503131e-16;

        private readonly List<IterationPoint> points = new();
        private readonly System.Windows.Forms.Timer animationTimer = new() { Interval = 320 };
        private Expression? expression;
        private double left, right, epsilon, resultX, resultY;
        private int shownStep;
        private bool selectedBoundary;
        private SearchMode mode = SearchMode.Root;

        public NewtonForm()
        {
            InitializeComponent();

            txtFunction.Text = "x^2-4";
            txtA.Text = "0";
            txtB.Text = "5";
            txtEpsilon.Text = "0,0001";

            cmbMode.Items.AddRange(new object[]
            {
                "Корень f(x) = 0",
                "Минимум f(x)",
                "Максимум f(x)"
            });
            cmbMode.SelectedIndex = 0;

            btnCalculate.Click += Calculate;
            btnBack.Click += BackStep;
            btnStep.Click += NextStep;
            btnAll.Click += ShowAll;
            btnPlay.Click += ToggleAnimation;
            animationTimer.Tick += AnimationTick;

            txtFunction.TextChanged += InputsChanged;
            txtA.TextChanged += InputsChanged;
            txtB.TextChanged += InputsChanged;
            txtEpsilon.TextChanged += InputsChanged;
            cmbMode.SelectedIndexChanged += ModeChanged;
            graphPanel.Paint += DrawGraph;
            FormClosed += (_, _) => animationTimer.Dispose();

            UpdateModeHint();
            UpdateStepButtons();
        }

        public NewtonForm(Form parent) : this()
        {
            parent.Hide();
            FormClosed += (_, _) => { if (!parent.IsDisposed) parent.Show(); };
        }

        private void InputsChanged(object? sender, EventArgs e)
        {
            StopAnimation();
            expression = null;
            points.Clear();
            shownStep = 0;
            selectedBoundary = false;
            lblResult.Text = "Результат появится здесь";
            lblStep.Text = "";
            UpdateStepButtons();
            graphPanel.Invalidate();
        }

        private void ModeChanged(object? sender, EventArgs e)
        {
            mode = cmbMode.SelectedIndex switch
            {
                1 => SearchMode.Minimum,
                2 => SearchMode.Maximum,
                _ => SearchMode.Root
            };
            UpdateModeHint();
            InputsChanged(sender, e);
        }

        private void UpdateModeHint()
        {
            lblHint.Text = mode switch
            {
                SearchMode.Root => "Корень: x(n+1) = x(n) - f(x)/f'(x). Старт из середины; при неудаче проверяются дополнительные старты.",
                SearchMode.Minimum => "Минимум: 25 стартов для f'(x) = 0; проверяется смена знака производной и f''(x).",
                _ => "Максимум: 25 стартов для f'(x) = 0; проверяется смена знака производной и f''(x)."
            };
        }

        private void Calculate(object? sender, EventArgs e)
        {
            StopAnimation();
            expression = null;
            points.Clear();
            shownStep = 0;
            selectedBoundary = false;
            UpdateStepButtons();

            try
            {
                string formula = NormalizeFormula(txtFunction.Text);
                if (formula.Length == 0)
                    throw new ArgumentException("Введите функцию f(x).");

                left = ReadNumber(txtA.Text, "A");
                right = ReadNumber(txtB.Text, "B");
                epsilon = ReadNumber(txtEpsilon.Text, "EPS");

                if (!(left < right))
                    throw new ArgumentException("Границы интервала должны удовлетворять A < B.");

                double span = right - left;
                if (!Finite(span))
                    throw new ArgumentException("Слишком широкий интервал: B - A переполняет тип double.");
                if (epsilon <= 0)
                    throw new ArgumentException("EPS должна быть положительным числом.");
                if (epsilon >= span)
                    throw new ArgumentException("EPS должна быть меньше длины интервала B - A.");

                double representableStep = 8.0 * MachineEpsilon * Math.Max(1.0, Math.Max(Math.Abs(left), Math.Abs(right)));
                if (epsilon < representableStep)
                    throw new ArgumentException("EPS слишком мала для точности типа double на выбранном интервале. Увеличьте EPS.");

                expression = Expression.Parse(formula);
                double x0 = left + span / 2.0;
                double scale = GetFunctionScale(x0);

                if (mode == SearchMode.Root)
                {
                    points.AddRange(FindRootWithFallback(x0, scale));
                    selectedBoundary = points.Count == 1 &&
                        (points[0].X == left || points[0].X == right);
                    resultX = points[^1].X;
                    resultY = points[^1].Value;
                    string title = selectedBoundary ? "КОРЕНЬ НА ГРАНИЦЕ" : "НАЙДЕН КОРЕНЬ f(x) = 0";
                    lblResult.Text =
                        $"{title}\r\n" +
                        $"x = {Format(resultX)}\r\n" +
                        $"f(x) = {Format(resultY)}\r\n" +
                        $"Старт x0 = {Format(points[0].X)}\r\n" +
                        $"Итераций: {Math.Max(0, points.Count - 1)}\r\n" +
                        $"Проверка: |f(x)| = {Format(Math.Abs(resultY))}";
                }
                else
                {
                    ExtremumCandidate best = FindExtremum(scale, mode == SearchMode.Minimum);
                    points.AddRange(best.Path);
                    selectedBoundary = best.IsBoundary;
                    resultX = best.X;
                    resultY = best.Value;
                    string title = selectedBoundary
                        ? (mode == SearchMode.Minimum ? "МИНИМУМ НА ГРАНИЦЕ" : "МАКСИМУМ НА ГРАНИЦЕ")
                        : (mode == SearchMode.Minimum ? "НАЙДЕН ЛОКАЛЬНЫЙ МИНИМУМ" : "НАЙДЕН ЛОКАЛЬНЫЙ МАКСИМУМ");
                    Jet final = Evaluate(resultX);
                    lblResult.Text =
                        $"{title}\r\n" +
                        $"x = {Format(resultX)}\r\n" +
                        $"f(x) = {Format(resultY)}\r\n" +
                        $"Итераций: {Math.Max(0, points.Count - 1)}\r\n" +
                        (selectedBoundary
                            ? "Проверка: одностороннее сравнение на границе"
                            : $"f'(x) = {Format(final.First)}\r\nf''(x) = {Format(final.Second)}") +
                        "\r\nСтартов: " + StartCount;
                }

                shownStep = 0;
                ShowCurrentStep();
                UpdateStepButtons();
                graphPanel.Invalidate();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException ||
                                       ex is ArithmeticException || ex is InvalidOperationException ||
                                       ex is OverflowException)
            {
                expression = null;
                points.Clear();
                shownStep = 0;
                selectedBoundary = false;
                lblResult.Text = "РАСЧЁТ НЕ ВЫПОЛНЕН";
                lblStep.Text = "";
                UpdateStepButtons();
                graphPanel.Invalidate();
                MessageBox.Show(this, ex.Message, "Метод Ньютона", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private List<IterationPoint> FindRootWithFallback(double x0, double scale)
        {
            Exception? firstFailure = null;
            try
            {
                return FindRoot(x0, scale);
            }
            catch (Exception ex) when (ex is ArithmeticException || ex is FormatException || ex is OverflowException)
            {
                firstFailure = ex;
            }

            // Newton depends on x0. If the midpoint is a poor start (for example f'(x0)=0),
            // retry from a small set of points spread across the interval.
            List<List<IterationPoint>> successfulPaths = new();
            double span = right - left;
            for (int i = 0; i < StartCount; i++)
            {
                double seed = left + span * (i + 0.5) / StartCount;
                if (seed == x0) continue;
                try
                {
                    List<IterationPoint> candidate = FindRoot(seed, scale);
                    if (candidate.Count > 0) successfulPaths.Add(candidate);
                }
                catch (Exception ex) when (ex is ArithmeticException || ex is FormatException || ex is OverflowException)
                {
                    // This seed did not converge; continue trying the remaining starts.
                }
            }

            if (successfulPaths.Count == 0)
            {
                string reason = firstFailure?.Message ?? "не удалось выполнить первый шаг";
                throw new ArithmeticException(
                    $"Старт из середины не сошёлся: {reason}\r\n" +
                    $"Дополнительные {StartCount} стартовых точек также не дали корень. " +
                    "Метод Ньютона зависит от начального приближения; измените интервал.");
            }

            successfulPaths.Sort((p1, p2) =>
            {
                int byDistance = Math.Abs(p1[^1].X - x0).CompareTo(Math.Abs(p2[^1].X - x0));
                if (byDistance != 0) return byDistance;
                return Math.Abs(p1[^1].Value).CompareTo(Math.Abs(p2[^1].Value));
            });
            return successfulPaths[0];
        }

        private List<IterationPoint> FindRoot(double x0, double scale)
        {
            double fA = TryValue(left, out double va) ? va : double.NaN;
            double fB = TryValue(right, out double vb) ? vb : double.NaN;

            if (Finite(fA) && fA == 0.0) return new List<IterationPoint> { MakePoint(left) };
            if (Finite(fB) && fB == 0.0) return new List<IterationPoint> { MakePoint(right) };

            bool hasBracket = Finite(fA) && Finite(fB) && Math.Sign(fA) != Math.Sign(fB);
            double bracketLeft = left, bracketRight = right;
            double bracketFLeft = fA, bracketFRight = fB;

            double x = x0;
            Jet current = Evaluate(x);
            List<IterationPoint> path = new() { MakePoint(x, current) };
            if (current.Value == 0.0 ||
                (Finite(current.First) && Math.Abs(current.Value) <= RootResidualTolerance(current, scale) &&
                 Math.Abs(current.Value / current.First) <= EffectiveXTolerance(x) * 0.1))
                return path;

            for (int iteration = 0; iteration < MaxIterations; iteration++)
            {
                current = Evaluate(x);
                double derivativeFloor = Math.Max(1e-300, 1e-14 * scale / Math.Max(1.0, right - left));
                if (!Finite(current.First) || Math.Abs(current.First) <= derivativeFloor)
                {
                    if (hasBracket)
                    {
                        double probe = ChooseBracketProbe(bracketLeft, bracketRight, x);
                        if (NearlyEqual(probe, x, 0.0))
                            throw new ArithmeticException("f'(x) близка к нулю, а текущая точка не позволяет сделать шаг Ньютона. Измените интервал.");
                        Jet probeValue = Evaluate(probe);
                        path[^1].NewtonTarget = double.NaN;
                        UpdateBracket(probe, probeValue.Value, ref bracketLeft, ref bracketRight,
                            ref bracketFLeft, ref bracketFRight);
                        path.Add(MakePoint(probe, probeValue));
                        x = probe;
                        if (probeValue.Value == 0.0) return path;
                        continue;
                    }
                    throw new ArithmeticException("Производная f'(x) близка к нулю. Деление в формуле Ньютона становится неустойчивым.");
                }

                double rawNewton = x - current.Value / current.First;
                if (!Finite(rawNewton))
                    throw new ArithmeticException("Шаг Ньютона получился NaN или Infinity. Метод расходится.");

                path[^1].NewtonTarget = rawNewton;
                double nextX = double.NaN;
                Jet next = default;
                bool accepted = false;

                if (hasBracket)
                {
                    if (rawNewton > bracketLeft && rawNewton < bracketRight &&
                        TryEvaluate(rawNewton, out Jet newtonValue) &&
                        (Math.Abs(newtonValue.Value) < Math.Abs(current.Value) || Math.Abs(newtonValue.Value) <= RootResidualTolerance(newtonValue, scale)))
                    {
                        nextX = rawNewton;
                        next = newtonValue;
                        accepted = true;
                    }

                    if (!accepted)
                    {
                        nextX = ChooseBracketProbe(bracketLeft, bracketRight, x);
                        if (NearlyEqual(nextX, x, 0.0))
                            throw new ArithmeticException("Интервал больше не уменьшается из-за ограничений точности double.");
                        next = Evaluate(nextX);
                        accepted = true;
                    }
                }
                else
                {
                    double factor = 1.0;
                    for (int backtrack = 0; backtrack < 48; backtrack++)
                    {
                        double candidate = x + (rawNewton - x) * factor;
                        if (candidate >= left && candidate <= right && !NearlyEqual(candidate, x, 0.0) &&
                            TryEvaluate(candidate, out Jet candidateValue) &&
                            (Math.Abs(candidateValue.Value) < Math.Abs(current.Value) ||
                             Math.Abs(candidateValue.Value) <= RootResidualTolerance(candidateValue, scale)))
                        {
                            nextX = candidate;
                            next = candidateValue;
                            accepted = true;
                            break;
                        }
                        factor *= 0.5;
                    }
                }

                if (!accepted)
                    throw new ArithmeticException("Не удалось подобрать шаг, который уменьшает |f(x)| и остаётся внутри [A; B]. Попробуйте другой интервал.");

                if (NearlyEqual(nextX, x, 0.0))
                    throw new ArithmeticException("Итерации остановились: следующий шаг меньше машинной точности double.");

                if (hasBracket)
                    UpdateBracket(nextX, next.Value, ref bracketLeft, ref bracketRight, ref bracketFLeft, ref bracketFRight);

                path.Add(MakePoint(nextX, next));
                double step = Math.Abs(nextX - x);
                double xTolerance = EffectiveXTolerance(nextX) * 0.1;
                double residualTolerance = RootResidualTolerance(next, scale);

                if (next.Value == 0.0 ||
                    (Math.Abs(next.Value) <= residualTolerance && step <= xTolerance))
                    return path;

                // For multiple roots, Newton can converge linearly: keep iterating if the
                // step is small but the residual has not reached its tolerance yet.

                x = nextX;
            }

            throw new ArithmeticException($"Метод не сошёлся за {MaxIterations} итераций. Попробуйте другой интервал или начальное приближение.");
        }

        private ExtremumCandidate FindExtremum(double scale, bool wantsMinimum)
        {
            List<ExtremumCandidate> stationaryCandidates = new();
            List<ExtremumCandidate> boundaryCandidates = new();
            AddBoundaryCandidate(boundaryCandidates, left, true, scale, wantsMinimum);
            AddBoundaryCandidate(boundaryCandidates, right, false, scale, wantsMinimum);

            double span = right - left;
            for (int i = 0; i < StartCount; i++)
            {
                double seed = left + span * (i + 0.5) / StartCount;
                if (!TryNewtonExtremum(seed, scale, out List<IterationPoint> path, out bool isMinimum, out bool isMaximum))
                    continue;
                if (wantsMinimum && !isMinimum) continue;
                if (!wantsMinimum && !isMaximum) continue;

                IterationPoint last = path[^1];
                AddCandidate(stationaryCandidates, new ExtremumCandidate(last.X, last.Value, false, path),
                    Math.Max(EffectiveXTolerance(last.X) * 4.0, span * 1e-8));
            }

            // Newton is a local method: prefer a stationary local extremum when one was found.
            // Only fall back to an interval endpoint when no suitable stationary point exists.
            List<ExtremumCandidate> candidates = stationaryCandidates.Count > 0
                ? stationaryCandidates
                : boundaryCandidates;

            if (candidates.Count == 0)
            {
                throw new ArithmeticException(wantsMinimum
                    ? "Не найден минимум. Функция может не иметь локального минимума на интервале, либо метод не смог найти стационарную точку."
                    : "Не найден максимум. Функция может не иметь локального максимума на интервале, либо метод не смог найти стационарную точку.");
            }

            ExtremumCandidate best = candidates[0];
            for (int i = 1; i < candidates.Count; i++)
            {
                if (wantsMinimum ? candidates[i].Value < best.Value : candidates[i].Value > best.Value)
                    best = candidates[i];
            }
            return best;
        }

        private bool TryNewtonExtremum(double start, double scale, out List<IterationPoint> path,
            out bool isMinimum, out bool isMaximum)
        {
            path = new List<IterationPoint>();
            isMinimum = false;
            isMaximum = false;

            if (!TryEvaluate(start, out Jet current)) return false;
            path.Add(MakePoint(start, current));
            double x = start;
            double span = right - left;
            double derivativeTolerance = Math.Max(1e-300,
                Math.Max(1e-14 * scale / Math.Max(1.0, span), epsilon * scale / Math.Max(1.0, span * span) * 0.05));
            double curvatureFloor = Math.Max(1e-300, 1e-14 * scale / Math.Max(1.0, span * span));

            for (int iteration = 0; iteration < MaxIterations; iteration++)
            {
                if (!Finite(current.First)) return false;
                if (current.First == 0.0 &&
                    ClassifyStationary(x, scale, out isMinimum, out isMaximum))
                    return true;

                if (Finite(current.Second) && Math.Abs(current.Second) > curvatureFloor &&
                    Math.Abs(current.First / current.Second) <= EffectiveXTolerance(x) * 0.1 &&
                    ClassifyStationary(x, scale, out isMinimum, out isMaximum))
                    return true;

                // A small f' alone is not enough: for a flat function such as x^4,
                // keep iterating until the x-step is also small and the local test passes.
                if (!Finite(current.Second) || Math.Abs(current.Second) <= curvatureFloor)
                    return false;

                double raw = x - current.First / current.Second;
                if (!Finite(raw)) return false;

                // A bounded Newton step prevents one bad curvature estimate from jumping across the interval.
                double maxStep = span / 3.0;
                double boundedRaw = x + Math.Max(-maxStep, Math.Min(maxStep, raw - x));
                double factor = 1.0;
                bool accepted = false;
                double nextX = x;
                Jet next = default;

                for (int backtrack = 0; backtrack < 40; backtrack++)
                {
                    double candidate = x + (boundedRaw - x) * factor;
                    if (candidate > left && candidate < right && !NearlyEqual(candidate, x, 0.0) &&
                        TryEvaluate(candidate, out Jet candidateValue) &&
                        (Math.Abs(candidateValue.First) < Math.Abs(current.First) ||
                         Math.Abs(candidateValue.First) <= derivativeTolerance))
                    {
                        nextX = candidate;
                        next = candidateValue;
                        accepted = true;
                        break;
                    }
                    factor *= 0.5;
                }

                if (!accepted) return false;
                path[^1].NewtonTarget = raw;
                path.Add(MakePoint(nextX, next));

                double step = Math.Abs(nextX - x);
                x = nextX;
                current = next;

                if (Math.Abs(current.First) <= derivativeTolerance && step <= EffectiveXTolerance(x) * 0.1)
                    return ClassifyStationary(x, scale, out isMinimum, out isMaximum);

                if (step <= EffectiveXTolerance(x) * 0.1 && Math.Abs(current.First) > derivativeTolerance)
                    return false;
            }
            return false;
        }

        private bool ClassifyStationary(double x, double scale, out bool isMinimum, out bool isMaximum)
        {
            isMinimum = false;
            isMaximum = false;
            if (!(x > left && x < right) || !TryEvaluate(x, out Jet point)) return false;

            double span = right - left;
            double curvatureTolerance = Math.Max(1e-300, 1e-13 * scale / Math.Max(1.0, span * span));
            // A true minimum changes f' from negative to positive; a maximum does the opposite.
            // This also rejects stationary inflection points such as x^3.
            double delta = Math.Min(span / 20.0,
                Math.Max(EffectiveXTolerance(x) * 8.0, 1e-5 * (1.0 + Math.Abs(x))));
            if (delta <= 0 || !TryEvaluate(x - delta, out Jet leftPoint) || !TryEvaluate(x + delta, out Jet rightPoint))
                return false;

            bool localMinimum = Finite(leftPoint.First) && Finite(rightPoint.First) &&
                                leftPoint.First < 0.0 && rightPoint.First > 0.0;
            bool localMaximum = Finite(leftPoint.First) && Finite(rightPoint.First) &&
                                leftPoint.First > 0.0 && rightPoint.First < 0.0;

            if (Finite(point.Second) && Math.Abs(point.Second) > curvatureTolerance)
            {
                isMinimum = point.Second > 0.0 && localMinimum;
                isMaximum = point.Second < 0.0 && localMaximum;
            }
            else
            {
                // Degenerate extrema (for example x^4) can have f''(x) = 0.
                isMinimum = localMinimum;
                isMaximum = localMaximum;
            }
            return isMinimum || isMaximum;
        }

        private void AddBoundaryCandidate(List<ExtremumCandidate> candidates, double x, bool isLeft,
            double scale, bool wantsMinimum)
        {
            if (!TryValue(x, out double value)) return;
            double span = right - left;
            double delta = Math.Min(span / 100.0, Math.Max(epsilon * 8.0, 1e-5 * (1.0 + Math.Abs(x))));
            if (delta <= 0) return;
            double nearbyX = isLeft ? Math.Min(right, x + delta) : Math.Max(left, x - delta);
            if (!TryValue(nearbyX, out double nearby)) return;
            double tolerance = Math.Max(1e-300, scale * 1e-11);
            bool isBoundaryExtremum = wantsMinimum
                ? value <= nearby + tolerance && value < nearby - tolerance
                : value >= nearby - tolerance && value > nearby + tolerance;
            if (isBoundaryExtremum)
                candidates.Add(new ExtremumCandidate(x, value, true, new List<IterationPoint> { MakePoint(x) }));
        }

        private static void AddCandidate(List<ExtremumCandidate> candidates, ExtremumCandidate candidate, double tolerance)
        {
            for (int i = 0; i < candidates.Count; i++)
            {
                if (Math.Abs(candidates[i].X - candidate.X) > tolerance) continue;
                if (candidate.Path.Count < candidates[i].Path.Count)
                    candidates[i] = candidate;
                return;
            }
            candidates.Add(candidate);
        }

        private double ChooseBracketProbe(double a, double b, double currentX)
        {
            double q1 = a + (b - a) * 0.25;
            double q3 = a + (b - a) * 0.75;
            if (NearlyEqual(q1, currentX, 0.0)) return q3;
            if (NearlyEqual(q3, currentX, 0.0)) return q1;
            bool ok1 = TryValue(q1, out double f1);
            bool ok3 = TryValue(q3, out double f3);
            if (ok1 && ok3) return Math.Abs(f1) <= Math.Abs(f3) ? q1 : q3;
            if (ok1) return q1;
            if (ok3) return q3;
            return a + (b - a) / 2.0;
        }

        private static void UpdateBracket(double x, double fx, ref double a, ref double b, ref double fa, ref double fb)
        {
            if (fx == 0.0) { a = x; b = x; fa = 0; fb = 0; return; }
            if (Math.Sign(fa) != Math.Sign(fx)) { b = x; fb = fx; }
            else { a = x; fa = fx; }
        }

        private Jet Evaluate(double x)
        {
            if (expression == null) throw new InvalidOperationException("Функция ещё не задана.");
            Jet value = expression.Evaluate(x);
            if (!Finite(value.Value))
                throw new ArithmeticException($"f(x) не определена или вернула NaN/Infinity при x = {Format(x)}.");
            return value;
        }

        private bool TryEvaluate(double x, out Jet value)
        {
            try { value = Evaluate(x); return true; }
            catch { value = default; return false; }
        }

        private bool TryValue(double x, out double value)
        {
            if (TryEvaluate(x, out Jet jet)) { value = jet.Value; return true; }
            value = double.NaN;
            return false;
        }

        private IterationPoint MakePoint(double x) => MakePoint(x, Evaluate(x));

        private static IterationPoint MakePoint(double x, Jet value) =>
            new(x, value.Value, value.First, value.Second);

        private double GetFunctionScale(double fallbackX)
        {
            List<double> values = new();
            for (int i = 0; i <= 256; i++)
            {
                double x = left + (right - left) * i / 256.0;
                if (TryValue(x, out double value)) values.Add(Math.Abs(value));
            }
            if (TryValue(fallbackX, out double fallback)) values.Add(Math.Abs(fallback));
            if (values.Count == 0)
                throw new ArithmeticException("Функция не определена в проверенных точках интервала [A; B]. Проверьте ОДЗ.");

            double maxAbs = values.Max();
            double range = values.Max() - values.Min();
            return Math.Max(Math.Max(range, maxAbs * 1e-12), 1e-300);
        }

        private double RootResidualTolerance(Jet point, double scale)
        {
            double slope = Finite(point.First) ? Math.Abs(point.First) : 0.0;
            // Residual tolerance follows the local slope; a flat non-root must not pass as a root.
            return Math.Max(scale * 1e-17, epsilon * slope * 1e-6);
        }

        private double EffectiveXTolerance(double x) =>
            Math.Max(epsilon, 8.0 * MachineEpsilon * Math.Max(1.0, Math.Abs(x)));

        private static bool NearlyEqual(double a, double b, double tolerance) =>
            a == b || (tolerance > 0 && Math.Abs(a - b) <= tolerance);

        private void BackStep(object? sender, EventArgs e)
        {
            StopAnimation();
            if (points.Count == 0 || shownStep == 0) return;
            shownStep--;
            ShowCurrentStep();
            graphPanel.Invalidate();
            UpdateStepButtons();
        }

        private void NextStep(object? sender, EventArgs e)
        {
            StopAnimation();
            AdvanceOneStep();
        }

        private void AdvanceOneStep()
        {
            if (points.Count == 0 || shownStep >= points.Count - 1) return;
            shownStep++;
            ShowCurrentStep();
            graphPanel.Invalidate();
            UpdateStepButtons();
        }

        private void ShowAll(object? sender, EventArgs e)
        {
            StopAnimation();
            if (points.Count == 0) return;
            shownStep = points.Count - 1;
            ShowCurrentStep();
            graphPanel.Invalidate();
            UpdateStepButtons();
        }

        private void ToggleAnimation(object? sender, EventArgs e)
        {
            if (animationTimer.Enabled)
            {
                StopAnimation();
                return;
            }
            if (points.Count < 2) return;
            if (shownStep >= points.Count - 1)
            {
                shownStep = 0;
                ShowCurrentStep();
                graphPanel.Invalidate();
            }
            animationTimer.Start();
            btnPlay.Text = "ПАУЗА";
            UpdateStepButtons();
        }

        private void AnimationTick(object? sender, EventArgs e)
        {
            if (shownStep >= points.Count - 1)
            {
                StopAnimation();
                return;
            }
            AdvanceOneStep();
            if (shownStep >= points.Count - 1) StopAnimation();
        }

        private void StopAnimation()
        {
            if (animationTimer.Enabled) animationTimer.Stop();
            if (btnPlay != null) btnPlay.Text = "АВТО";
        }

        private void UpdateStepButtons()
        {
            if (btnBack == null) return;
            btnBack.Enabled = points.Count > 0 && shownStep > 0;
            btnStep.Enabled = points.Count > 0 && shownStep < points.Count - 1;
            btnAll.Enabled = points.Count > 0 && shownStep < points.Count - 1;
            btnPlay.Enabled = points.Count > 1;
            if (!animationTimer.Enabled) btnPlay.Text = "АВТО";
        }

        private void ShowCurrentStep()
        {
            if (points.Count == 0) { lblStep.Text = ""; return; }
            IterationPoint p = points[shownStep];
            string residual = mode == SearchMode.Root
                ? $"|f(x)| = {Format(Math.Abs(p.Value))}"
                : $"f'(x) = {Format(p.First)}";
            lblStep.Text =
                $"Шаг {shownStep} / {points.Count - 1}\r\n" +
                $"x{shownStep} = {Format(p.X)}\r\n" +
                $"f(x{shownStep}) = {Format(p.Value)}\r\n" +
                residual +
                (selectedBoundary ? "\r\nГраничная точка" : "");
        }

        private void DrawGraph(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Rectangle bounds = graphPanel.ClientRectangle;
            using (LinearGradientBrush background = new(bounds,
                Color.FromArgb(38, 42, 32), Color.FromArgb(27, 30, 24), 90f))
                g.FillRectangle(background, bounds);

            Expression? graphExpression = expression;
            if (graphExpression == null)
            {
                try { graphExpression = Expression.Parse(NormalizeFormula(txtFunction.Text)); }
                catch { DrawGraphMessage(g, bounds, "Введите корректную функцию f(x)"); return; }
            }

            double a, b;
            try
            {
                a = ReadNumber(txtA.Text, "A");
                b = ReadNumber(txtB.Text, "B");
                if (!(a < b) || !Finite(b - a)) throw new FormatException();
            }
            catch { a = -5; b = 5; }

            int visibleLast = points.Count == 0 ? -1 : Math.Min(shownStep, points.Count - 1);
            List<int> visibleTangentIndices = new();
            if (mode == SearchMode.Root)
            {
                for (int i = 0; i < visibleLast; i++)
                {
                    IterationPoint candidate = points[i];
                    if (Finite(candidate.NewtonTarget) && Finite(candidate.Value) && Finite(candidate.First))
                        visibleTangentIndices.Add(i);
                }
            }
            int tangentCount = visibleTangentIndices.Count;
            int legendEntryCount = tangentCount > 4 ? 5 : tangentCount;
            int legendRows = legendEntryCount <= 0 ? 0 : (legendEntryCount <= 3 ? 1 : 2);

            const int padLeft = 58, padRight = 18, padBottom = 38;
            int padTop = legendRows == 0 ? 22 : (legendRows == 1 ? 42 : 56);
            float plotWidth = bounds.Width - padLeft - padRight;
            float plotHeight = bounds.Height - padTop - padBottom;
            if (plotWidth < 40 || plotHeight < 40) return;
            RectangleF plotRect = new(padLeft, padTop, plotWidth, plotHeight);

            List<double> yValues = new(GraphSamples + points.Count);
            GraphPoint?[] curve = new GraphPoint?[GraphSamples + 1];
            for (int i = 0; i <= GraphSamples; i++)
            {
                double x = a + (b - a) * i / GraphSamples;
                try
                {
                    double y = graphExpression.Evaluate(x).Value;
                    if (Finite(y) && Math.Abs(y) < 1e100)
                    {
                        curve[i] = new GraphPoint(x, y);
                        yValues.Add(y);
                    }
                }
                catch { curve[i] = null; }
            }

            // Include the complete path in the scale so the graph does not zoom/jump while stepping.
            for (int i = 0; i < points.Count; i++)
            {
                double y = points[i].Value;
                if (Finite(y) && Math.Abs(y) < 1e100) yValues.Add(y);
            }
            if (mode == SearchMode.Root) yValues.Add(0.0);
            if (yValues.Count == 0)
            {
                DrawGraphMessage(g, bounds, "Функция не определена на отображаемом интервале");
                return;
            }

            yValues.Sort();
            double yMin = yValues[(int)((yValues.Count - 1) * 0.015)];
            double yMax = yValues[(int)((yValues.Count - 1) * 0.985)];
            if (mode == SearchMode.Root)
            {
                yMin = Math.Min(yMin, 0.0);
                yMax = Math.Max(yMax, 0.0);
            }
            // Keep every already reached iterate visible, even if it is outside the curve percentile range.
            for (int i = 0; i < points.Count; i++)
            {
                yMin = Math.Min(yMin, points[i].Value);
                yMax = Math.Max(yMax, points[i].Value);
            }
            if (yMax - yMin < 1e-14 * Math.Max(1.0, Math.Max(Math.Abs(yMin), Math.Abs(yMax))))
            {
                double center = (yMin + yMax) / 2.0;
                double pad = Math.Max(1.0, Math.Abs(center) * 0.1);
                yMin = center - pad;
                yMax = center + pad;
            }
            double margin = (yMax - yMin) * 0.09;
            yMin -= margin;
            yMax += margin;

            float MapX(double x) => plotRect.Left + (float)((x - a) / (b - a) * plotRect.Width);
            float MapY(double y) => plotRect.Top + (float)((yMax - y) / (yMax - yMin) * plotRect.Height);

            using Pen borderPen = new(Color.FromArgb(92, 113, 96, 72), 1f);
            using Pen gridPen = new(Color.FromArgb(45, 181, 190, 155), 1f);
            using Pen axisPen = new(Color.FromArgb(155, 190, 197, 158), 1.2f);
            using Pen curveGlow = new(Color.FromArgb(42, 78, 145, 255), 6f);
            using Pen curvePen = new(Color.FromArgb(240, 94, 151, 255), 2.1f);
            using Pen trailPen = new(Color.FromArgb(205, 231, 153, 82), 1.7f);
            using Pen currentRingPen = new(Color.FromArgb(245, 255, 197, 105), 2.0f);
            using Pen guidePen = new(Color.FromArgb(105, 235, 185, 110), 1.0f) { DashStyle = DashStyle.Dot };
            using Brush labelBrush = new SolidBrush(Color.FromArgb(190, 190, 195, 168));
            using Brush currentBrush = new SolidBrush(Color.FromArgb(255, 244, 154, 76));
            using Brush titleBrush = new SolidBrush(Color.FromArgb(220, 201, 211, 170));
            using Font smallFont = new("Tahoma", 7.5f);
            using Font titleFont = new("Tahoma", 8.5f, FontStyle.Bold);

            g.DrawRectangle(borderPen, plotRect.X, plotRect.Y, plotRect.Width, plotRect.Height);
            for (int i = 0; i <= 10; i++)
            {
                float gx = plotRect.Left + plotRect.Width * i / 10f;
                float gy = plotRect.Top + plotRect.Height * i / 10f;
                g.DrawLine(gridPen, gx, plotRect.Top, gx, plotRect.Bottom);
                g.DrawLine(gridPen, plotRect.Left, gy, plotRect.Right, gy);
                if (i % 2 == 0)
                {
                    double xv = a + (b - a) * i / 10.0;
                    double yv = yMax - (yMax - yMin) * i / 10.0;
                    string xText = xv.ToString("G4", CultureInfo.CurrentCulture);
                    string yText = yv.ToString("G4", CultureInfo.CurrentCulture);
                    g.DrawString(xText, smallFont, labelBrush, gx - g.MeasureString(xText, smallFont).Width / 2f, plotRect.Bottom + 5);
                    g.DrawString(yText, smallFont, labelBrush, 3, gy - 7);
                }
            }

            if (a <= 0 && b >= 0)
                g.DrawLine(axisPen, MapX(0), plotRect.Top, MapX(0), plotRect.Bottom);
            if (yMin <= 0 && yMax >= 0)
                g.DrawLine(axisPen, plotRect.Left, MapY(0), plotRect.Right, MapY(0));

            GraphicsState state = g.Save();
            g.SetClip(plotRect);
            PointF? previous = null;
            for (int i = 0; i < curve.Length; i++)
            {
                if (!curve[i].HasValue)
                {
                    previous = null;
                    continue;
                }
                PointF p = new(MapX(curve[i]!.Value.X), MapY(curve[i]!.Value.Y));
                if (p.Y < plotRect.Top - plotRect.Height || p.Y > plotRect.Bottom + plotRect.Height)
                {
                    previous = null;
                    continue;
                }
                if (previous.HasValue && Math.Abs(p.Y - previous.Value.Y) < plotRect.Height * 0.65f)
                {
                    g.DrawLine(curveGlow, previous.Value, p);
                    g.DrawLine(curvePen, previous.Value, p);
                }
                previous = p;
            }

            if (visibleLast >= 0)
            {
                // Draw the complete tangent for every Newton step already reached.
                // Each step has its own color, and the line is clipped to the visible plot area.
                if (mode == SearchMode.Root)
                {
                    for (int i = 0; i < visibleLast; i++)
                    {
                        IterationPoint p = points[i];
                        if (!Finite(p.NewtonTarget) || !Finite(p.Value) || !Finite(p.First)) continue;

                        double yAtLeft = p.Value + p.First * (a - p.X);
                        double yAtRight = p.Value + p.First * (b - p.X);
                        if (!Finite(yAtLeft) || !Finite(yAtRight)) continue;

                        double dy = yAtRight - yAtLeft;
                        if (!Finite(dy)) continue;
                        double t0 = 0.0, t1 = 1.0;
                        if (Math.Abs(dy) < 1e-300)
                        {
                            if (yAtLeft < yMin || yAtLeft > yMax) continue;
                        }
                        else
                        {
                            double tAtMin = (yMin - yAtLeft) / dy;
                            double tAtMax = (yMax - yAtLeft) / dy;
                            double low = Math.Min(tAtMin, tAtMax);
                            double high = Math.Max(tAtMin, tAtMax);
                            t0 = Math.Max(0.0, low);
                            t1 = Math.Min(1.0, high);
                            if (t0 > t1) continue;
                        }

                        double x1 = a + (b - a) * t0;
                        double x2 = a + (b - a) * t1;
                        double tangentY1 = yAtLeft + dy * t0;
                        double tangentY2 = yAtLeft + dy * t1;
                        tangentY1 = Math.Max(yMin, Math.Min(yMax, tangentY1));
                        tangentY2 = Math.Max(yMin, Math.Min(yMax, tangentY2));
                        PointF tangentStart = new(MapX(x1), MapY(tangentY1));
                        PointF tangentEnd = new(MapX(x2), MapY(tangentY2));

                        Color tangentColor = GetTangentColor(i);
                        using Pen tangentGlow = new(Color.FromArgb(52, tangentColor), 5.0f);
                        using Pen tangentPen = new(Color.FromArgb(242, tangentColor), 2.1f);
                        g.DrawLine(tangentGlow, tangentStart, tangentEnd);
                        g.DrawLine(tangentPen, tangentStart, tangentEnd);

                        // Ring the point where this tangent touches the function.
                        if (p.X >= a && p.X <= b && p.Value >= yMin && p.Value <= yMax)
                        {
                            PointF touch = new(MapX(p.X), MapY(p.Value));
                            using Pen touchPen = new(Color.FromArgb(235, tangentColor), 1.5f);
                            g.DrawEllipse(touchPen, touch.X - 5f, touch.Y - 5f, 10f, 10f);
                        }

                        // Mark the tangent's intersection with the x-axis.
                        if (p.NewtonTarget >= a && p.NewtonTarget <= b && yMin <= 0 && yMax >= 0)
                        {
                            PointF intersection = new(MapX(p.NewtonTarget), MapY(0));
                            using Brush intersectionBrush = new SolidBrush(Color.FromArgb(245, tangentColor));
                            using Pen intersectionPen = new(Color.FromArgb(245, tangentColor), 1.2f);
                            g.FillEllipse(intersectionBrush, intersection.X - 3.5f, intersection.Y - 3.5f, 7f, 7f);
                            g.DrawEllipse(intersectionPen, intersection.X - 4.5f, intersection.Y - 4.5f, 9f, 9f);
                        }
                    }
                }

                PointF? previousIteration = null;
                for (int i = 0; i <= visibleLast; i++)
                {
                    IterationPoint p = points[i];
                    if (!Finite(p.Value) || p.Value < yMin || p.Value > yMax) continue;
                    PointF marker = new(MapX(p.X), MapY(p.Value));
                    if (previousIteration.HasValue)
                        g.DrawLine(trailPen, previousIteration.Value, marker);
                    if (i < visibleLast)
                    {
                        Color stepColor = GetTangentColor(i);
                        using Brush stepBrush = new SolidBrush(Color.FromArgb(245, stepColor));
                        using Pen stepPen = new(Color.FromArgb(245, stepColor), 1.2f);
                        g.FillEllipse(stepBrush, marker.X - 3.8f, marker.Y - 3.8f, 7.6f, 7.6f);
                        g.DrawEllipse(stepPen, marker.X - 4.8f, marker.Y - 4.8f, 9.6f, 9.6f);
                        g.DrawString($"{i}", smallFont, stepBrush, marker.X + 6, marker.Y - 12);
                    }
                    else
                    {
                        if (yMin <= 0 && yMax >= 0)
                            g.DrawLine(guidePen, marker.X, marker.Y, marker.X, MapY(0));
                        using Brush halo = new SolidBrush(Color.FromArgb(45, 255, 173, 86));
                        g.FillEllipse(halo, marker.X - 13, marker.Y - 13, 26, 26);
                        g.FillEllipse(currentBrush, marker.X - 5.5f, marker.Y - 5.5f, 11f, 11f);
                        g.DrawEllipse(currentRingPen, marker.X - 9, marker.Y - 9, 18, 18);
                        g.DrawString($"x{shownStep}", smallFont, currentBrush, marker.X + 11, marker.Y - 15);
                    }
                    previousIteration = marker;
                }
            }
            g.Restore(state);

            g.DrawString(mode == SearchMode.Root ? "Геометрический смысл метода Ньютона" : "f(x)  /  точки поиска экстремума",
                titleFont, titleBrush, plotRect.Left + 8, 4);

            // A compact color legend makes it clear which tangent belongs to each iteration.
            if (tangentCount > 0)
            {
                int actualLegendItems = Math.Min(tangentCount, 4);
                int totalLegendItems = tangentCount > 4 ? 5 : actualLegendItems;
                float columnWidth = plotRect.Width / 3f;
                for (int item = 0; item < totalLegendItems; item++)
                {
                    int row = item / 3;
                    int column = item % 3;
                    float legendX = plotRect.Left + 7 + column * columnWidth;
                    float legendY = 22 + row * 14;
                    string legendText;
                    Color legendColor;

                    if (tangentCount > 4 && item == 4)
                    {
                        legendText = $"ещё {tangentCount - 4} касат.";
                        legendColor = Color.FromArgb(185, 190, 195, 168);
                    }
                    else
                    {
                        int tangentIndex = visibleTangentIndices[item];
                        IterationPoint tangentPoint = points[tangentIndex];
                        legendText = BuildTangentLegendText(tangentIndex, tangentPoint);
                        legendColor = GetTangentColor(tangentIndex);
                    }

                    using Pen legendPen = new(Color.FromArgb(245, legendColor), 2.2f);
                    using Brush legendBrush = new SolidBrush(Color.FromArgb(225, legendColor));
                    g.DrawLine(legendPen, legendX, legendY + 5, legendX + 15, legendY + 5);
                    g.DrawString(legendText, smallFont, legendBrush,
                        new RectangleF(legendX + 20, legendY - 2, columnWidth - 24, 13));
                }
            }

            if (points.Count > 0)
            {
                string stepText = $"Шаг {shownStep}/{points.Count - 1}";
                SizeF size = g.MeasureString(stepText, smallFont);
                g.DrawString(stepText, smallFont, titleBrush, plotRect.Right - size.Width - 6, 5);
            }
        }

        private static string BuildTangentLegendText(int index, IterationPoint point)
        {
            double intercept = point.Value - point.First * point.X;
            if (!Finite(intercept)) return $"Касательная {index + 1}";
            string sign = intercept < 0 ? "-" : "+";
            return $"Касательная {index + 1} (y = {FormatGraphNumber(point.First)}x {sign} {FormatGraphNumber(Math.Abs(intercept))})";
        }

        private static string FormatGraphNumber(double value) => value.ToString("G4", CultureInfo.CurrentCulture);

        private static Color GetTangentColor(int index)
        {
            Color[] palette =
            {
                Color.FromArgb(245, 170, 78),
                Color.FromArgb(232, 82, 178),
                Color.FromArgb(75, 185, 238),
                Color.FromArgb(105, 205, 130),
                Color.FromArgb(177, 132, 245),
                Color.FromArgb(245, 112, 100),
                Color.FromArgb(226, 205, 80),
                Color.FromArgb(65, 205, 185),
                Color.FromArgb(235, 135, 65),
                Color.FromArgb(112, 155, 245),
                Color.FromArgb(218, 105, 218),
                Color.FromArgb(175, 210, 80)
            };
            if (index < palette.Length) return palette[index];

            // Continue with new hues rather than repeating colors on long iteration paths.
            double hue = ((index - palette.Length) * 137.508 + 23.0) % 360.0;
            return HsvToColor(hue, 0.76, 0.96);
        }

        private static Color HsvToColor(double hue, double saturation, double value)
        {
            double chroma = value * saturation;
            double x = chroma * (1.0 - Math.Abs((hue / 60.0) % 2.0 - 1.0));
            double m = value - chroma;
            double r = 0, green = 0, blue = 0;

            if (hue < 60) { r = chroma; green = x; }
            else if (hue < 120) { r = x; green = chroma; }
            else if (hue < 180) { green = chroma; blue = x; }
            else if (hue < 240) { green = x; blue = chroma; }
            else if (hue < 300) { r = x; blue = chroma; }
            else { r = chroma; blue = x; }

            return Color.FromArgb(
                (int)Math.Round((r + m) * 255),
                (int)Math.Round((green + m) * 255),
                (int)Math.Round((blue + m) * 255));
        }

        private static void DrawGraphMessage(Graphics g, Rectangle bounds, string message)
        {
            using Brush brush = new SolidBrush(Color.FromArgb(180, 193, 198, 164));
            using Font font = new("Tahoma", 9f);
            g.DrawString(message, font, brush, new RectangleF(12, 12, bounds.Width - 24, bounds.Height - 24));
        }

        private static string NormalizeFormula(string formula)
        {
            string text = (formula ?? "").Trim();
            if (text.StartsWith("f(x)", StringComparison.OrdinalIgnoreCase))
            {
                int equals = text.IndexOf('=');
                if (equals >= 0) text = text[(equals + 1)..].Trim();
            }
            return text;
        }

        private static double ReadNumber(string text, string name)
        {
            string normalized = (text ?? "").Trim().Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) || !Finite(value))
                throw new FormatException($"Параметр {name} должен быть конечным вещественным числом.");
            return value;
        }

        private static string Format(double value) => value.ToString("G17", CultureInfo.CurrentCulture);
        private static bool Finite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

        private readonly struct GraphPoint
        {
            public double X { get; }
            public double Y { get; }
            public GraphPoint(double x, double y) { X = x; Y = y; }
        }

        private sealed class IterationPoint
        {
            public double X { get; }
            public double Value { get; }
            public double First { get; }
            public double Second { get; }
            public double NewtonTarget { get; set; } = double.NaN;

            public IterationPoint(double x, double value, double first, double second)
            {
                X = x;
                Value = value;
                First = first;
                Second = second;
            }
        }

        private sealed class ExtremumCandidate
        {
            public double X { get; }
            public double Value { get; }
            public bool IsBoundary { get; }
            public List<IterationPoint> Path { get; }

            public ExtremumCandidate(double x, double value, bool isBoundary, List<IterationPoint> path)
            {
                X = x;
                Value = value;
                IsBoundary = isBoundary;
                Path = path;
            }
        }

        // A second-order automatic-differentiation value: function, first derivative, second derivative.
        private readonly struct Jet
        {
            public double Value { get; }
            public double First { get; }
            public double Second { get; }

            public Jet(double value, double first, double second)
            {
                Value = value;
                First = first;
                Second = second;
            }

            public static Jet Constant(double value) => new(value, 0.0, 0.0);
            public static Jet Variable(double value) => new(value, 1.0, 0.0);

            public static Jet operator +(Jet a, Jet b) =>
                new(a.Value + b.Value, a.First + b.First, a.Second + b.Second);

            public static Jet operator -(Jet a, Jet b) =>
                new(a.Value - b.Value, a.First - b.First, a.Second - b.Second);

            public static Jet operator -(Jet a) => new(-a.Value, -a.First, -a.Second);

            public static Jet operator *(Jet a, Jet b) =>
                new(a.Value * b.Value,
                    a.First * b.Value + a.Value * b.First,
                    a.Second * b.Value + 2.0 * a.First * b.First + a.Value * b.Second);

            public static Jet operator /(Jet a, Jet b)
            {
                if (b.Value == 0.0) return new Jet(double.NaN, double.NaN, double.NaN);
                double inv = 1.0 / b.Value;
                Jet reciprocal = new(inv, -b.First * inv * inv,
                    2.0 * b.First * b.First * inv * inv * inv - b.Second * inv * inv);
                return a * reciprocal;
            }

            public static Jet Power(Jet a, Jet b)
            {
                if (b.First == 0.0 && b.Second == 0.0)
                {
                    double n = b.Value;
                    if (n == 0.0) return Constant(1.0);
                    if (n == 1.0) return a;
                    double value = Math.Pow(a.Value, n);
                    double firstFactor = n * Math.Pow(a.Value, n - 1.0);
                    double secondFactor = n * (n - 1.0) * Math.Pow(a.Value, n - 2.0);
                    return new Jet(value,
                        firstFactor * a.First,
                        firstFactor * a.Second + secondFactor * a.First * a.First);
                }
                if (a.Value <= 0.0)
                    return new Jet(double.NaN, double.NaN, double.NaN);
                return Exp(b * Log(a));
            }

            public static Jet Sin(Jet a) => new(Math.Sin(a.Value),
                Math.Cos(a.Value) * a.First,
                Math.Cos(a.Value) * a.Second - Math.Sin(a.Value) * a.First * a.First);

            public static Jet Cos(Jet a) => new(Math.Cos(a.Value),
                -Math.Sin(a.Value) * a.First,
                -Math.Sin(a.Value) * a.Second - Math.Cos(a.Value) * a.First * a.First);

            public static Jet Tan(Jet a)
            {
                double value = Math.Tan(a.Value);
                double sec2 = 1.0 / (Math.Cos(a.Value) * Math.Cos(a.Value));
                return new Jet(value, sec2 * a.First,
                    sec2 * a.Second + 2.0 * sec2 * value * a.First * a.First);
            }

            public static Jet Sqrt(Jet a) => Power(a, Constant(0.5));

            public static Jet Abs(Jet a)
            {
                if (a.Value > 0) return a;
                if (a.Value < 0) return -a;
                return new Jet(0.0, double.NaN, double.NaN);
            }

            public static Jet Log(Jet a)
            {
                double value = Math.Log(a.Value);
                double first = a.First / a.Value;
                return new Jet(value, first, a.Second / a.Value - first * first);
            }

            public static Jet Log10(Jet a)
            {
                Jet ln = Log(a);
                double k = 1.0 / Math.Log(10.0);
                return new Jet(ln.Value * k, ln.First * k, ln.Second * k);
            }

            public static Jet Exp(Jet a)
            {
                double value = Math.Exp(a.Value);
                return new Jet(value, value * a.First, value * (a.Second + a.First * a.First));
            }

            public static Jet Asin(Jet a)
            {
                double q = 1.0 - a.Value * a.Value;
                double root = Math.Sqrt(q);
                double firstFactor = 1.0 / root;
                return new Jet(Math.Asin(a.Value), firstFactor * a.First,
                    firstFactor * a.Second + a.Value * a.First * a.First / (q * root));
            }

            public static Jet Acos(Jet a)
            {
                Jet asin = Asin(a);
                return new Jet(Math.Acos(a.Value), -asin.First, -asin.Second);
            }

            public static Jet Atan(Jet a)
            {
                double den = 1.0 + a.Value * a.Value;
                double firstFactor = 1.0 / den;
                return new Jet(Math.Atan(a.Value), firstFactor * a.First,
                    firstFactor * a.Second - 2.0 * a.Value * a.First * a.First / (den * den));
            }
        }

        private sealed class Expression
        {
            private readonly string source;
            private Expression(string source) { this.source = source; }

            public static Expression Parse(string text)
            {
                if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Введите формулу f(x).");
                Expression expression = new(text.Replace(',', '.'));
                // Parse once here to catch syntax errors before the iteration begins.
                new Parser(expression.source, 0.0).Parse();
                return expression;
            }

            public Jet Evaluate(double x)
            {
                Jet value = new Parser(source, x).Parse();
                if (!Finite(value.Value))
                    throw new ArithmeticException($"Функция не определена при x = {x.ToString("G10", CultureInfo.CurrentCulture)}. Проверьте ОДЗ.");
                return value;
            }

            private sealed class Parser
            {
                private readonly string text;
                private readonly double x;
                private int position;

                public Parser(string text, double x)
                {
                    this.text = text;
                    this.x = x;
                }

                public Jet Parse()
                {
                    Jet value = ReadExpression();
                    SkipWhitespace();
                    if (position != text.Length)
                        throw new FormatException("Лишний символ в формуле: «" + text[position..] + "».");
                    return value;
                }

                private Jet ReadExpression()
                {
                    Jet value = ReadTerm();
                    while (true)
                    {
                        if (Accept('+')) value += ReadTerm();
                        else if (Accept('-')) value -= ReadTerm();
                        else return value;
                    }
                }

                private Jet ReadTerm()
                {
                    Jet value = ReadUnary();
                    while (true)
                    {
                        if (Accept('*')) value *= ReadUnary();
                        else if (Accept('/')) value /= ReadUnary();
                        else if (StartsPrimary()) value *= ReadUnary();
                        else return value;
                    }
                }

                private Jet ReadUnary()
                {
                    if (Accept('+')) return ReadUnary();
                    if (Accept('-')) return -ReadUnary();
                    return ReadPower();
                }

                private Jet ReadPower()
                {
                    Jet value = ReadPrimary();
                    if (Accept('^')) value = Jet.Power(value, ReadUnary());
                    return value;
                }

                private Jet ReadPrimary()
                {
                    SkipWhitespace();
                    if (Accept('('))
                    {
                        Jet inner = ReadExpression();
                        Require(')');
                        return inner;
                    }

                    if (position < text.Length && (char.IsDigit(text[position]) || text[position] == '.'))
                        return Jet.Constant(ReadNumber());

                    string name = ReadWord().ToLowerInvariant();
                    if (name == "x") return Jet.Variable(x);
                    if (name == "pi" || name == "π") return Jet.Constant(Math.PI);
                    if (name == "e") return Jet.Constant(Math.E);

                    Require('(');
                    Jet argument = ReadExpression();
                    Require(')');
                    return name switch
                    {
                        "sin" => Jet.Sin(argument),
                        "cos" => Jet.Cos(argument),
                        "tan" or "tg" => Jet.Tan(argument),
                        "asin" or "arcsin" => Jet.Asin(argument),
                        "acos" or "arccos" => Jet.Acos(argument),
                        "atan" or "arctan" => Jet.Atan(argument),
                        "sqrt" => Jet.Sqrt(argument),
                        "abs" => Jet.Abs(argument),
                        "ln" => Jet.Log(argument),
                        "log" => Jet.Log10(argument),
                        "exp" => Jet.Exp(argument),
                        _ => throw new FormatException("Неизвестная функция: " + name)
                    };
                }

                private double ReadNumber()
                {
                    int start = position;
                    bool digits = false;
                    while (position < text.Length && char.IsDigit(text[position]))
                    {
                        position++;
                        digits = true;
                    }
                    if (position < text.Length && text[position] == '.')
                    {
                        position++;
                        while (position < text.Length && char.IsDigit(text[position]))
                        {
                            position++;
                            digits = true;
                        }
                    }
                    if (!digits) throw new FormatException("Некорректное число в формуле.");

                    if (position < text.Length && (text[position] == 'e' || text[position] == 'E'))
                    {
                        int exponentStart = position++;
                        if (position < text.Length && (text[position] == '+' || text[position] == '-')) position++;
                        int digitStart = position;
                        while (position < text.Length && char.IsDigit(text[position])) position++;
                        if (digitStart == position)
                        {
                            position = exponentStart;
                        }
                    }

                    string number = text[start..position];
                    if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                        throw new FormatException("Не удалось прочитать число «" + number + "».");
                    return value;
                }

                private string ReadWord()
                {
                    SkipWhitespace();
                    int start = position;
                    while (position < text.Length && (char.IsLetter(text[position]) || text[position] == 'π')) position++;
                    if (start == position)
                        throw new FormatException("Ожидалось число, переменная x или функция.");
                    return text[start..position];
                }

                private bool StartsPrimary()
                {
                    SkipWhitespace();
                    if (position >= text.Length) return false;
                    char c = text[position];
                    return c == '(' || c == '.' || char.IsDigit(c) || char.IsLetter(c) || c == 'π';
                }

                private bool Accept(char symbol)
                {
                    SkipWhitespace();
                    if (position < text.Length && text[position] == symbol)
                    {
                        position++;
                        return true;
                    }
                    return false;
                }

                private void Require(char symbol)
                {
                    if (!Accept(symbol)) throw new FormatException("Ожидался символ '" + symbol + "'.");
                }

                private void SkipWhitespace()
                {
                    while (position < text.Length && char.IsWhiteSpace(text[position])) position++;
                }
            }
        }
    }
}