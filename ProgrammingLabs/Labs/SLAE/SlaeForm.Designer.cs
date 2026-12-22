namespace ProgrammingLabs.Labs.SLAE
{
    partial class SlaeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuGauss = new ToolStripMenuItem();
            mnuJordan = new ToolStripMenuItem();
            mnuCramer = new ToolStripMenuItem();
            mnuGenerate = new ToolStripMenuItem();
            mnuLoadExcel = new ToolStripMenuItem();
            mnuLoadGoogle = new ToolStripMenuItem();
            mnuExportExcel = new ToolStripMenuItem();
            mnuClear = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            rootLayout = new TableLayoutPanel();
            topPanel = new Panel();
            lblSize = new Label();
            numSize = new NumericUpDown();
            lblHint = new Label();
            lblStatus = new Label();
            gridMatrix = new DataGridView();
            lblResult = new Label();
            gridResult = new DataGridView();
            menuStrip1.SuspendLayout();
            rootLayout.SuspendLayout();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridMatrix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridResult).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.Top;
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuGauss, mnuJordan, mnuCramer, mnuGenerate, mnuLoadExcel, mnuLoadGoogle, mnuExportExcel, mnuClear, mnuExit });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 3, 0, 3);
            menuStrip1.TabIndex = 0;
            // 
            // mnuGauss
            // 
            mnuGauss.Name = "mnuGauss";
            mnuGauss.Text = "Метод Гаусса";
            // 
            // mnuJordan
            // 
            mnuJordan.Name = "mnuJordan";
            mnuJordan.Text = "Жордана-Гаусса";
            // 
            // mnuCramer
            // 
            mnuCramer.Name = "mnuCramer";
            mnuCramer.Text = "Метод Крамера";
            // 
            // mnuGenerate
            // 
            mnuGenerate.Name = "mnuGenerate";
            mnuGenerate.Text = "Сгенерировать";
            // 
            // mnuLoadExcel
            // 
            mnuLoadExcel.Name = "mnuLoadExcel";
            mnuLoadExcel.Text = "Загрузить Excel";
            // 
            // mnuLoadGoogle
            // 
            mnuLoadGoogle.Name = "mnuLoadGoogle";
            mnuLoadGoogle.Text = "Загрузить Google Sheets";
            // 
            // mnuExportExcel
            // 
            mnuExportExcel.Name = "mnuExportExcel";
            mnuExportExcel.Text = "Экспорт в Excel";
            // 
            // mnuClear
            // 
            mnuClear.Name = "mnuClear";
            mnuClear.Text = "Очистить";
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Text = "Выход";
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(topPanel, 0, 0);
            rootLayout.Controls.Add(gridMatrix, 0, 1);
            rootLayout.Controls.Add(lblResult, 0, 2);
            rootLayout.Controls.Add(gridResult, 0, 3);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 28);
            rootLayout.Name = "rootLayout";
            rootLayout.Padding = new Padding(10);
            rootLayout.RowCount = 4;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            rootLayout.Size = new Size(1184, 733);
            rootLayout.TabIndex = 1;
            // 
            // topPanel
            // 
            topPanel.Controls.Add(lblStatus);
            topPanel.Controls.Add(lblHint);
            topPanel.Controls.Add(numSize);
            topPanel.Controls.Add(lblSize);
            topPanel.Dock = DockStyle.Fill;
            topPanel.Location = new Point(13, 13);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(10);
            topPanel.Size = new Size(1158, 86);
            topPanel.TabIndex = 0;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Font = new Font("Tahoma", 9F);
            lblSize.Location = new Point(10, 12);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(108, 14);
            lblSize.TabIndex = 0;
            lblSize.Text = "Размер системы N:";
            // 
            // numSize
            // 
            numSize.Font = new Font("Consolas", 10F);
            numSize.Location = new Point(124, 8);
            numSize.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numSize.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numSize.Name = "numSize";
            numSize.Size = new Size(70, 23);
            numSize.TabIndex = 1;
            numSize.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHint.AutoEllipsis = true;
            lblHint.Font = new Font("Tahoma", 9F);
            lblHint.ForeColor = Color.FromArgb(172, 185, 132);
            lblHint.Location = new Point(210, 12);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(935, 18);
            lblHint.TabIndex = 2;
            lblHint.Text = "Матрица A и вектор B: A·X + B = 0. Вводите числа в таблицу (разделитель дробной части — точка или запятая).";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.Font = new Font("Tahoma", 9F);
            lblStatus.Location = new Point(10, 44);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1135, 30);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Готово к вводу/генерации.";
            // 
            // gridMatrix
            // 
            gridMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridMatrix.Dock = DockStyle.Fill;
            gridMatrix.Location = new Point(13, 85);
            gridMatrix.Name = "gridMatrix";
            gridMatrix.Size = new Size(1158, 489);
            gridMatrix.TabIndex = 1;
            // 
            // lblResult
            // 
            lblResult.Dock = DockStyle.Fill;
            lblResult.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblResult.ForeColor = Color.FromArgb(215, 215, 190);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(1158, 32);
            lblResult.TabIndex = 0;
            lblResult.Text = "Вектор X (решение выбранного метода):";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // gridResult
            // 
            gridResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridResult.Dock = DockStyle.Fill;
            gridResult.Name = "gridResult";
            gridResult.Size = new Size(1158, 104);
            gridResult.TabIndex = 3;
            // 
            // SlaeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(rootLayout);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(980, 640);
            Name = "SlaeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лабораторная №6 — Решение СЛАУ";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            rootLayout.ResumeLayout(false);
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridMatrix).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuGauss;
        private ToolStripMenuItem mnuJordan;
        private ToolStripMenuItem mnuCramer;
        private ToolStripMenuItem mnuGenerate;
        private ToolStripMenuItem mnuLoadExcel;
        private ToolStripMenuItem mnuLoadGoogle;
        private ToolStripMenuItem mnuExportExcel;
        private ToolStripMenuItem mnuClear;
        private ToolStripMenuItem mnuExit;
        private TableLayoutPanel rootLayout;
        private Panel topPanel;
        private Label lblSize;
        private NumericUpDown numSize;
        private Label lblHint;
        private Label lblStatus;
        private DataGridView gridMatrix;
        private Label lblResult;
        private DataGridView gridResult;
    }
}
