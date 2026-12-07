using System.Drawing;
using System.Windows.Forms;

namespace ProgrammingLabs.Labs.LeastSquares
{
    partial class LeastSquaresForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuCalculate;
        private ToolStripMenuItem mnuClear;
        private ToolStripMenuItem mnuGenerate;
        private ToolStripMenuItem mnuExcel;
        private ToolStripMenuItem mnuGoogle;
        private ToolStripMenuItem mnuExit;
        private TableLayoutPanel rootLayout;
        private GroupBox grpInput;
        private TableLayoutPanel inputLayout;
        private DataGridView gridPoints;
        private TableLayoutPanel inputInfo;
        private Label lblInputHint;
        private Label lblCount;
        private SplitContainer splitContainer;
        private TableLayoutPanel graphLayout;
        private Label lblPlotTitle;
        private LeastSquaresPlotPanel plotPanel;
        private TableLayoutPanel resultLayout;
        private GroupBox grpResults;
        private TableLayoutPanel resultContent;
        private DataGridView gridResults;
        private TextBox txtSummary;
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
            mnuExcel = new ToolStripMenuItem();
            mnuGoogle = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            rootLayout = new TableLayoutPanel();
            grpInput = new GroupBox();
            inputLayout = new TableLayoutPanel();
            gridPoints = new DataGridView();
            inputInfo = new TableLayoutPanel();
            lblInputHint = new Label();
            lblCount = new Label();
            splitContainer = new SplitContainer();
            graphLayout = new TableLayoutPanel();
            lblPlotTitle = new Label();
            plotPanel = new LeastSquaresPlotPanel();
            resultLayout = new TableLayoutPanel();
            grpResults = new GroupBox();
            resultContent = new TableLayoutPanel();
            gridResults = new DataGridView();
            txtSummary = new TextBox();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();

            menuStrip1.SuspendLayout();
            rootLayout.SuspendLayout();
            grpInput.SuspendLayout();
            inputLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPoints).BeginInit();
            inputInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            graphLayout.SuspendLayout();
            resultLayout.SuspendLayout();
            grpResults.SuspendLayout();
            resultContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuCalculate, mnuClear, mnuGenerate, mnuExcel, mnuGoogle, mnuExit });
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
            mnuGenerate.Text = "Сгенерировать данные…";
            mnuGenerate.ForeColor = Accent;
            mnuExcel.Name = "mnuExcel";
            mnuExcel.Text = "Загрузить из Excel…";
            mnuExcel.ForeColor = Accent;
            mnuGoogle.Name = "mnuGoogle";
            mnuGoogle.Text = "Загрузить из Google…";
            mnuGoogle.ForeColor = Accent;
            mnuExit.Name = "mnuExit";
            mnuExit.Text = "Закрыть";
            mnuExit.ForeColor = Accent;

            grpInput.Text = "Исходные точки (x, y)";
            grpInput.Dock = DockStyle.Fill;
            grpInput.Padding = new Padding(8);
            grpInput.BackColor = Surface;
            grpInput.ForeColor = Accent;
            grpInput.Font = new Font("Tahoma", 9F, FontStyle.Bold);

            inputLayout.ColumnCount = 2;
            inputLayout.RowCount = 1;
            inputLayout.Dock = DockStyle.Fill;
            inputLayout.BackColor = Surface;
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            ConfigurePointsGrid(gridPoints);
            gridPoints.Margin = new Padding(4, 6, 8, 4);
            inputLayout.Controls.Add(gridPoints, 0, 0);

            inputInfo.ColumnCount = 1;
            inputInfo.RowCount = 2;
            inputInfo.Dock = DockStyle.Fill;
            inputInfo.BackColor = Surface;
            inputInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            inputInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));

            lblInputHint.Text = "Введите пары x и y прямо в таблицу.\n" +
                "Чтобы добавить точку, заполните последнюю пустую строку.\n" +
                "Данные можно загрузить из Excel или Google-таблицы,\n" +
                "а также сгенерировать по модели с шумом.";
            lblInputHint.Dock = DockStyle.Fill;
            lblInputHint.ForeColor = Foreground;
            lblInputHint.Font = new Font("Tahoma", 8.5F);
            lblInputHint.TextAlign = ContentAlignment.TopLeft;
            lblInputHint.Margin = new Padding(0, 6, 0, 0);

            lblCount.Text = "Заполнено строк: 0";
            lblCount.Dock = DockStyle.Fill;
            lblCount.ForeColor = Accent;
            lblCount.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            lblCount.Margin = new Padding(0);

            inputInfo.Controls.Add(lblInputHint, 0, 0);
            inputInfo.Controls.Add(lblCount, 0, 1);
            inputLayout.Controls.Add(inputInfo, 1, 0);
            grpInput.Controls.Add(inputLayout);

            rootLayout.ColumnCount = 1;
            rootLayout.RowCount = 3;
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Padding = new Padding(0);
            rootLayout.BackColor = Background;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 225F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            rootLayout.Controls.Add(grpInput, 0, 0);
            rootLayout.Controls.Add(splitContainer, 0, 1);
            rootLayout.Controls.Add(statusStrip1, 0, 2);

            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Size = new Size(1280, 570);
            splitContainer.Orientation = Orientation.Vertical;
            splitContainer.SplitterDistance = 760;
            splitContainer.Panel1MinSize = 500;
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
            lblPlotTitle.Text = "Точки и аппроксимирующие функции";
            lblPlotTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblPlotTitle.ForeColor = Accent;
            lblPlotTitle.TextAlign = ContentAlignment.MiddleLeft;

            plotPanel.Dock = DockStyle.Fill;
            plotPanel.Margin = new Padding(0);
            plotPanel.BackColor = PlotBack;

            graphLayout.Controls.Add(lblPlotTitle, 0, 0);
            graphLayout.Controls.Add(plotPanel, 0, 1);
            splitContainer.Panel1.Controls.Add(graphLayout);

            resultLayout.Dock = DockStyle.Fill;
            resultLayout.ColumnCount = 1;
            resultLayout.RowCount = 1;
            resultLayout.Padding = new Padding(4, 7, 9, 7);
            resultLayout.BackColor = Background;
            resultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            grpResults.Text = "Результаты МНК";
            grpResults.Dock = DockStyle.Fill;
            grpResults.Padding = new Padding(7);
            grpResults.BackColor = Surface;
            grpResults.ForeColor = Accent;
            grpResults.Font = new Font("Tahoma", 9F, FontStyle.Bold);

            resultContent.ColumnCount = 1;
            resultContent.RowCount = 2;
            resultContent.Dock = DockStyle.Fill;
            resultContent.BackColor = Surface;
            resultContent.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            resultContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            ConfigureResultsGrid(gridResults);
            gridResults.Columns.Add("degree", "n");
            gridResults.Columns.Add("kind", "Вид");
            gridResults.Columns.Add("a0", "a0 (b)");
            gridResults.Columns.Add("a1", "a1 (k)");
            gridResults.Columns.Add("a2", "a2");
            gridResults.Columns.Add("sse", "S");
            gridResults.Columns.Add("r2", "R²");
            gridResults.Columns[0].FillWeight = 32;
            gridResults.Columns[1].FillWeight = 82;
            gridResults.Columns[2].FillWeight = 68;
            gridResults.Columns[3].FillWeight = 68;
            gridResults.Columns[4].FillWeight = 68;
            gridResults.Columns[5].FillWeight = 72;
            gridResults.Columns[6].FillWeight = 66;
            gridResults.Margin = new Padding(0, 0, 0, 6);

            txtSummary.Dock = DockStyle.Fill;
            txtSummary.Multiline = true;
            txtSummary.ReadOnly = true;
            txtSummary.WordWrap = true;
            txtSummary.ScrollBars = ScrollBars.Vertical;
            txtSummary.BorderStyle = BorderStyle.FixedSingle;
            txtSummary.BackColor = InputBack;
            txtSummary.ForeColor = Foreground;
            txtSummary.Font = new Font("Consolas", 9F);
            txtSummary.Margin = new Padding(0);
            txtSummary.Text = "Результаты появятся после нажатия «Рассчитать».";

            resultContent.Controls.Add(gridResults, 0, 0);
            resultContent.Controls.Add(txtSummary, 0, 1);
            grpResults.Controls.Add(resultContent);
            resultLayout.Controls.Add(grpResults, 0, 0);
            splitContainer.Panel2.Controls.Add(resultLayout);

            statusStrip1.Items.Add(lblStatus);
            statusStrip1.Dock = DockStyle.Fill;
            statusStrip1.SizingGrip = false;
            statusStrip1.BackColor = Surface;
            statusStrip1.ForeColor = Foreground;
            statusStrip1.Font = new Font("Tahoma", 8.5F);
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Text = "Введите точки и нажмите «Рассчитать» или загрузите данные из файла.";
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
            Name = "LeastSquaresForm";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(1200, 720);
            Text = "Лабораторная работа №3 — Метод наименьших квадратов";

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            rootLayout.ResumeLayout(false);
            grpInput.ResumeLayout(false);
            inputLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridPoints).EndInit();
            inputInfo.ResumeLayout(false);
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            graphLayout.ResumeLayout(false);
            resultLayout.ResumeLayout(false);
            grpResults.ResumeLayout(false);
            resultContent.ResumeLayout(false);
            resultContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigurePointsGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.AllowUserToAddRows = true;
            grid.AllowUserToDeleteRows = true;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = true;
            grid.RowHeadersWidth = 44;
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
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
            grid.RowHeadersDefaultCellStyle.BackColor = Surface;
            grid.RowHeadersDefaultCellStyle.ForeColor = Accent;
            grid.RowHeadersDefaultCellStyle.SelectionBackColor = Surface;
            grid.RowHeadersDefaultCellStyle.SelectionForeColor = Accent;
            grid.DefaultCellStyle.BackColor = InputBack;
            grid.DefaultCellStyle.ForeColor = Foreground;
            grid.DefaultCellStyle.Font = new Font("Consolas", 9.5F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(84, 96, 69);
            grid.DefaultCellStyle.SelectionForeColor = Foreground;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(53, 58, 45);
            grid.RowTemplate.Height = 24;

            var xColumn = new DataGridViewTextBoxColumn
            {
                Name = "colX",
                HeaderText = "x",
                FillWeight = 50,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            var yColumn = new DataGridViewTextBoxColumn
            {
                Name = "colY",
                HeaderText = "y",
                FillWeight = 50,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            grid.Columns.Add(xColumn);
            grid.Columns.Add(yColumn);
        }

        private static void ConfigureResultsGrid(DataGridView grid)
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
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(53, 58, 45);
            grid.RowTemplate.Height = 24;
        }
    }
}
