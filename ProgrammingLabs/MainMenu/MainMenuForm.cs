using System;
using System.Drawing;
using System.Windows.Forms;
using ProgrammingLabs.Labs.CoordinateDescent;
using ProgrammingLabs.Labs.Dichotomy;
using ProgrammingLabs.Labs.discriminant;
using ProgrammingLabs.Labs.GoldenSection;
using ProgrammingLabs.Labs.Integral;
using ProgrammingLabs.Labs.LeastSquares;
using ProgrammingLabs.Labs.Newton;
using ProgrammingLabs.Labs.SLAE;
using ProgrammingLabs.Labs.Sortix;

namespace ProgrammingLabs.MainMenu
{
    public partial class MainMenuForm : Form
    {
        private static readonly Color Bg = Color.FromArgb(49, 53, 39);
        private static readonly Color PanelColor = Color.FromArgb(60, 65, 48);
        private static readonly Color Border = Color.FromArgb(112, 120, 91);
        private static readonly Color TextColor = Color.FromArgb(215, 215, 190);
        private static readonly Color Accent = Color.FromArgb(172, 185, 132);

        public MainMenuForm()
        {
            InitializeComponent();
            Text = "Programming Labs";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(470, 696);
            Size = new Size(680, 756);
            BackColor = Bg;
            Font = new Font("Tahoma", 10F);
            KeyPreview = true;
            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1) Open(() => new SortixForm());
                else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2) Open(() => new DichotomyForm());
                else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3) Open(() => new GoldenSectionForm());
                else if (e.KeyCode == Keys.D4 || e.KeyCode == Keys.NumPad4) Open(() => new NewtonForm());
                else if (e.KeyCode == Keys.D5 || e.KeyCode == Keys.NumPad5) Open(() => new discrimForm());
                else if (e.KeyCode == Keys.D6 || e.KeyCode == Keys.NumPad6) Open(() => new IntegralForm());
                else if (e.KeyCode == Keys.D7 || e.KeyCode == Keys.NumPad7) Open(() => new LeastSquaresForm());
                else if (e.KeyCode == Keys.D8 || e.KeyCode == Keys.NumPad8) Open(() => new SlaeForm());
                else if (e.KeyCode == Keys.D9 || e.KeyCode == Keys.NumPad9) Open(() => new CoordinateDescentForm());
                else if (e.KeyCode == Keys.Escape) Close();
            };
            BuildInterface();
        }

        private static Label Label(string text, Font font, Color color) => new Label
        {
            Text = text,
            Font = font,
            ForeColor = color,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        private Button Button(string text, Action action)
        {
            var button = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = PanelColor,
                ForeColor = TextColor,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Tahoma", 11F),
                Padding = new Padding(15, 0, 0, 0)
            };
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Border;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(84, 96, 69);
            button.Click += (_, _) => action();
            return button;
        }

        private void BuildInterface()
        {
            var outer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12),
                BackColor = Bg
            };
            outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 33));
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

            var title = Label("Buldlabel", new Font("Tahoma", 11, FontStyle.Bold), TextColor);
            title.BackColor = Color.FromArgb(83, 91, 70);
            outer.Controls.Add(title, 0, 0);

            var list = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 11,
                BackColor = PanelColor,
                Padding = new Padding(15),
                Margin = new Padding(0, 8, 0, 8)
            };
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            list.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            list.Controls.Add(Label("Выберите программу", new Font("Tahoma", 10), Accent), 0, 0);
            list.Controls.Add(Button("1    Олимпиадные сортировки", () => Open(() => new SortixForm())), 0, 1);
            list.Controls.Add(Button("2    Метод дихотомии", () => Open(() => new DichotomyForm())), 0, 2);
            list.Controls.Add(Button("3    Метод золотого сечения", () => Open(() => new GoldenSectionForm())), 0, 3);
            list.Controls.Add(Button("4    Метод Ньютона", () => Open(() => new NewtonForm())), 0, 4);
            list.Controls.Add(Button("5    Контрольная работа - Дискрименант и Виета", () => Open(() => new discrimForm())), 0, 5);
            list.Controls.Add(Button("6    Вычисление определенного интеграла", () => Open(() => new IntegralForm())), 0, 6);
            list.Controls.Add(Button("7    Метод наименьших квадратов", () => Open(() => new LeastSquaresForm())), 0, 7);
            list.Controls.Add(Button("8    Методы решения СЛАУ", () => Open(() => new SlaeForm())), 0, 8);
            list.Controls.Add(Button("9    Метод покоординатного спуска", () => Open(() => new CoordinateDescentForm())), 0, 9);
            outer.Controls.Add(list, 0, 1);

            var close = Button("Закрыть", Close);
            close.Margin = new Padding(0, 2, 0, 2);
            outer.Controls.Add(close, 0, 2);
            outer.Controls.Add(Label("  1–9 — открыть     Esc — выход", new Font("Tahoma", 8), Accent), 0, 3);
            Controls.Add(outer);
        }

        private void Open(Func<Form> create)
        {
            Hide();
            try
            {
                using (var window = create())
                    window.ShowDialog();
            }
            finally
            {
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                }
            }
        }
    }
}