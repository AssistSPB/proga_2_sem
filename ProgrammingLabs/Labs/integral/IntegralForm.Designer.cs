using System.Drawing;
using System.Windows.Forms;

namespace ProgrammingLabs.Labs.Integral
{
    partial class IntegralForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuCalculate;
        private ToolStripMenuItem mnuClear;
        private ToolStripMenuItem mnuGenerate;
        private ToolStripMenuItem mnuExit;
        private TableLayoutPanel rootLayout;
        private TableLayoutPanel inputLayout;
        private Label lblFunction;
        private TextBox txtFunction;
        private Label lblA;
        private TextBox txtA;
        private Label lblB;
        private TextBox txtB;
        private Label lblEpsilon;
        private TextBox txtEpsilon;
        private Label lblSteps;
        private TextBox txtSteps;
        private CheckBox chkRectangles;
        private CheckBox chkTrapezoids;
        private CheckBox chkSimpson;
        private CheckBox chkAuto;
        private Label lblInputHint;
        private SplitContainer splitContainer;
        private TableLayoutPanel graphLayout;
        private Label lblPlotTitle;
        private IntegralPlotPanel plotPanel;
        private TableLayoutPanel rightLayout;
        private GroupBox grpResults;
        private DataGridView gridResults;
        private GroupBox grpHistory;
        private DataGridView gridHistory;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            mnuCalculate = new ToolStripMenuItem();
            mnuClear = new ToolStripMenuItem();
            mnuGenerate = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            rootLayout = new TableLayoutPanel();
            inputLayout = new TableLayoutPanel();
            lblFunction = new Label();
            txtFunction = new TextBox();
            lblA = new Label();
            txtA = new TextBox();
            lblB = new Label();
            txtB = new TextBox();
            lblEpsilon = new Label();
            txtEpsilon = new TextBox();
            lblSteps = new Label();
            txtSteps = new TextBox();
            chkRectangles = new CheckBox();
            chkTrapezoids = new CheckBox();
            chkSimpson = new CheckBox();
            chkAuto = new CheckBox();
            lblInputHint = new Label();
            splitContainer = new SplitContainer();
            graphLayout = new TableLayoutPanel();
            lblPlotTitle = new Label();
            plotPanel = new IntegralPlotPanel();
            rightLayout = new TableLayoutPanel();
            grpResults = new GroupBox();
            gridResults = new DataGridView();
            grpHistory = new GroupBox();
            gridHistory = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();

            menuStrip1.SuspendLayout();
            rootLayout.SuspendLayout();
            inputLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            graphLayout.SuspendLayout();
            rightLayout.SuspendLayout();
            grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
            grpHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // MenuStrip: действия вынесены в меню, как требует методичка.
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuCalculate, mnuClear, mnuGenerate, mnuExit });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1280, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.BackColor = Surface;
            menuStrip1.ForeColor = Foreground;
            menuStrip1.Font = new Font("Tahoma", 9F);
            mnuCalculate.Name = "mnuCalculate";
            mnuCalculate.Text = "Рассчитать";
            mnuCalculate.ForeColor = Accent;
            mnuClear.Name = "mnuClear";
            mnuClear.Text = "Очистить";
            mnuClear.ForeColor = Accent;
            mnuGenerate.Name = "mnuGenerate";
            mnuGenerate.Text = "Сгенерировать пример";
            mnuGenerate.ForeColor = Accent;
            mnuExit.Name = "mnuExit";
            mnuExit.Text = "Закрыть";
            mnuExit.ForeColor = Accent;

            // Верхняя область ввода.
            inputLayout.ColumnCount = 8;
            inputLayout.RowCount = 4;
            inputLayout.Dock = DockStyle.Fill;
            inputLayout.Padding = new Padding(10, 8, 10, 8);
            inputLayout.BackColor = Surface;
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));

            lblFunction.Text = "Функция f(x):";
            lblFunction.TextAlign = ContentAlignment.MiddleLeft;
            lblFunction.Dock = DockStyle.Fill;
            lblFunction.ForeColor = Foreground;
            lblFunction.Font = new Font("Tahoma", 9F);
            txtFunction.Text = "sin(x)";
            txtFunction.Dock = DockStyle.Fill;
            txtFunction.Margin = new Padding(3, 5, 6, 3);
            StyleInput(txtFunction);

            lblA.Text = "Граница a:";
            lblB.Text = "Граница b:";
            lblEpsilon.Text = "Точность ε:";
            lblSteps.Text = "Шаги N:";
            Label[] labels = { lblA, lblB, lblEpsilon, lblSteps };
            foreach (Label label in labels)
            {
                label.Dock = DockStyle.Fill;
                label.TextAlign = ContentAlignment.MiddleLeft;
                label.ForeColor = Foreground;
                label.Font = new Font("Tahoma", 9F);
            }

            txtA.Text = "0";
            txtB.Text = "24,999";
            txtEpsilon.Text = "0,001";
            txtSteps.Text = "24";
            TextBox[] numberBoxes = { txtA, txtB, txtEpsilon, txtSteps };
            foreach (TextBox box in numberBoxes)
            {
                box.Dock = DockStyle.Fill;
                box.Margin = new Padding(3, 5, 8, 3);
                StyleInput(box);
            }
            txtSteps.MaxLength = 8;

            chkRectangles.Text = "Прямоугольники";
            chkTrapezoids.Text = "Трапеции";
            chkSimpson.Text = "Параболы (Симпсон)";
            chkAuto.Text = "Автоматически подбирать N по точности ε (с удвоением разбиений)";
            chkRectangles.Checked = true;
            chkTrapezoids.Checked = true;
            chkSimpson.Checked = true;
            chkAuto.Checked = true;
            chkRectangles.Dock = DockStyle.Fill;
            chkTrapezoids.Dock = DockStyle.Fill;
            chkSimpson.Dock = DockStyle.Fill;
            chkAuto.Dock = DockStyle.Fill;
            chkAuto.Margin = new Padding(4, 4, 3, 3);
            CheckBox[] checks = { chkRectangles, chkTrapezoids, chkSimpson, chkAuto };
            foreach (CheckBox check in checks)
            {
                check.ForeColor = Foreground;
                check.BackColor = Surface;
                check.Font = new Font("Tahoma", 9F);
                check.FlatStyle = FlatStyle.Flat;
            }

            lblInputHint.Text = "Функции: sin, cos, tan, sqrt, abs, ln, log, exp; константы pi и e; операции + - * / ^ и скобки. " +
                "Режим N: авто или фиксированный.";
            lblInputHint.Dock = DockStyle.Fill;
            lblInputHint.TextAlign = ContentAlignment.MiddleLeft;
            lblInputHint.ForeColor = Accent;
            lblInputHint.Font = new Font("Tahoma", 8F);
            lblInputHint.AutoEllipsis = true;

            inputLayout.Controls.Add(lblFunction, 0, 0);
            inputLayout.Controls.Add(txtFunction, 1, 0);
            inputLayout.SetColumnSpan(txtFunction, 7);
            inputLayout.Controls.Add(lblA, 0, 1);
            inputLayout.Controls.Add(txtA, 1, 1);
            inputLayout.Controls.Add(lblB, 2, 1);
            inputLayout.Controls.Add(txtB, 3, 1);
            inputLayout.Controls.Add(lblEpsilon, 4, 1);
            inputLayout.Controls.Add(txtEpsilon, 5, 1);
            inputLayout.Controls.Add(lblSteps, 6, 1);
            inputLayout.Controls.Add(txtSteps, 7, 1);
            inputLayout.Controls.Add(chkRectangles, 0, 2);
            inputLayout.SetColumnSpan(chkRectangles, 2);
            inputLayout.Controls.Add(chkTrapezoids, 2, 2);
            inputLayout.SetColumnSpan(chkTrapezoids, 2);
            inputLayout.Controls.Add(chkSimpson, 4, 2);
            inputLayout.SetColumnSpan(chkSimpson, 2);
            inputLayout.Controls.Add(chkAuto, 0, 3);
            inputLayout.SetColumnSpan(chkAuto, 5);
            inputLayout.Controls.Add(lblInputHint, 5, 3);
            inputLayout.SetColumnSpan(lblInputHint, 3);

            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 3;
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Padding = new Padding(0);
            rootLayout.BackColor = Background;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            rootLayout.Controls.Add(inputLayout, 0, 0);
            rootLayout.Controls.Add(splitContainer, 0, 1);
            rootLayout.Controls.Add(statusStrip1, 0, 2);

            // Левая часть — график и выбранное разбиение.
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Size = new Size(1280, 640);
            splitContainer.Orientation = Orientation.Vertical;
            splitContainer.SplitterDistance = 720;
            splitContainer.Panel1MinSize = 430;
            splitContainer.Panel2MinSize = 370;
            splitContainer.BackColor = Border;
            splitContainer.Panel1.BackColor = Background;
            splitContainer.Panel2.BackColor = Background;
            graphLayout.Dock = DockStyle.Fill;
            graphLayout.ColumnCount = 1;
            graphLayout.RowCount = 2;
            graphLayout.Padding = new Padding(9, 7, 7, 7);
            graphLayout.BackColor = Background;
            graphLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            graphLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblPlotTitle.Dock = DockStyle.Fill;
            lblPlotTitle.Text = "График функции и разбиения";
            lblPlotTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblPlotTitle.ForeColor = Accent;
            lblPlotTitle.TextAlign = ContentAlignment.MiddleLeft;
            plotPanel.Dock = DockStyle.Fill;
            plotPanel.Margin = new Padding(0);
            plotPanel.BackColor = Color.FromArgb(34, 37, 29);
            graphLayout.Controls.Add(lblPlotTitle, 0, 0);
            graphLayout.Controls.Add(plotPanel, 0, 1);
            splitContainer.Panel1.Controls.Add(graphLayout);

            // Правая часть — результаты методов и история подбора N.
            rightLayout.Dock = DockStyle.Fill;
            rightLayout.ColumnCount = 1;
            rightLayout.RowCount = 2;
            rightLayout.Padding = new Padding(4, 7, 9, 7);
            rightLayout.BackColor = Background;
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 43F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 57F));
            grpResults.Text = "Результаты методов";
            grpResults.Dock = DockStyle.Fill;
            grpResults.Padding = new Padding(7);
            grpResults.BackColor = Surface;
            grpResults.ForeColor = Accent;
            grpResults.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            grpHistory.Text = "История подбора разбиений";
            grpHistory.Dock = DockStyle.Fill;
            grpHistory.Padding = new Padding(7);
            grpHistory.BackColor = Surface;
            grpHistory.ForeColor = Accent;
            grpHistory.Font = new Font("Tahoma", 9F, FontStyle.Bold);

            ConfigureGrid(gridResults);
            gridResults.Columns.Add("method", "Метод");
            gridResults.Columns.Add("steps", "N");
            gridResults.Columns.Add("value", "Интеграл");
            gridResults.Columns.Add("error", "Оценка ошибки");
            gridResults.Columns.Add("status", "Состояние");
            gridResults.Columns[0].FillWeight = 115;
            gridResults.Columns[1].FillWeight = 35;
            gridResults.Columns[2].FillWeight = 85;
            gridResults.Columns[3].FillWeight = 80;
            gridResults.Columns[4].FillWeight = 100;
            grpResults.Controls.Add(gridResults);

            ConfigureGrid(gridHistory);
            gridHistory.Columns.Add("n", "N");
            gridHistory.Columns.Add("h", "Шаг h");
            gridHistory.Columns.Add("value", "I(N)");
            gridHistory.Columns.Add("error", "Оценка ошибки");
            gridHistory.Columns.Add("note", "Этап");
            gridHistory.Columns[0].FillWeight = 35;
            gridHistory.Columns[1].FillWeight = 55;
            gridHistory.Columns[2].FillWeight = 80;
            gridHistory.Columns[3].FillWeight = 75;
            gridHistory.Columns[4].FillWeight = 115;
            grpHistory.Controls.Add(gridHistory);
            rightLayout.Controls.Add(grpResults, 0, 0);
            rightLayout.Controls.Add(grpHistory, 0, 1);
            splitContainer.Panel2.Controls.Add(rightLayout);

            statusStrip1.Items.Add(lblStatus);
            statusStrip1.Dock = DockStyle.Fill;
            statusStrip1.SizingGrip = false;
            statusStrip1.BackColor = Surface;
            statusStrip1.ForeColor = Foreground;
            statusStrip1.Font = new Font("Tahoma", 8.5F);
            lblStatus.Text = "Выберите методы и нажмите «Рассчитать». Для просмотра разбиения выберите строку в истории.";
            lblStatus.ForeColor = Foreground;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Background;
            ForeColor = Foreground;
            Font = new Font("Tahoma", 9F);
            ClientSize = new Size(1280, 820);
            Controls.Add(rootLayout);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "IntegralForm";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(1120, 720);
            Text = "Лабораторная работа №5 — Вычисление определённого интеграла";

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            rootLayout.ResumeLayout(false);
            inputLayout.ResumeLayout(false);
            inputLayout.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            graphLayout.ResumeLayout(false);
            rightLayout.ResumeLayout(false);
            grpResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
            grpHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Surface;
            grid.GridColor = GridColor;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Foreground;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Foreground;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = InputBack;
            grid.DefaultCellStyle.ForeColor = Foreground;
            grid.DefaultCellStyle.Font = new Font("Consolas", 9F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(84, 96, 69);
            grid.DefaultCellStyle.SelectionForeColor = Foreground;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(54, 59, 45);
            grid.RowTemplate.Height = 25;
        }

        private static void StyleInput(TextBox box)
        {
            box.BackColor = InputBack;
            box.ForeColor = Foreground;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Font = new Font("Consolas", 10F);
        }
    }
}
