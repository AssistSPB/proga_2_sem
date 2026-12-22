namespace ProgrammingLabs.Labs.CoordinateDescent
{
    partial class CoordinateDescentForm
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
            mnuCalculate = new ToolStripMenuItem();
            mnuClear = new ToolStripMenuItem();
            mnuExample = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            rootLayout = new TableLayoutPanel();
            inputPanel = new Panel();
            lblFunction = new Label();
            txtFunction = new TextBox();
            lblX0 = new Label();
            txtX0 = new TextBox();
            lblY0 = new Label();
            txtY0 = new TextBox();
            lblStep = new Label();
            txtStep = new TextBox();
            lblEps = new Label();
            txtEps = new TextBox();
            lblLimit = new Label();
            txtLimit = new TextBox();
            lblHint = new Label();
            lblStatus = new Label();
            split = new SplitContainer();
            plotPanel = new Panel();
            resultPanel = new Panel();
            lblPathTitle = new Label();
            gridPath = new DataGridView();
            colN = new DataGridViewTextBoxColumn();
            colAxis = new DataGridViewTextBoxColumn();
            colX = new DataGridViewTextBoxColumn();
            colY = new DataGridViewTextBoxColumn();
            colF = new DataGridViewTextBoxColumn();
            colStep = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            rootLayout.SuspendLayout();
            inputPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            resultPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPath).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.Top;
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuCalculate, mnuClear, mnuExample, mnuExit });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 3, 0, 3);
            menuStrip1.TabIndex = 0;
            // 
            // mnuCalculate
            // 
            mnuCalculate.Name = "mnuCalculate";
            mnuCalculate.Text = "Рассчитать";
            // 
            // mnuClear
            // 
            mnuClear.Name = "mnuClear";
            mnuClear.Text = "Очистить";
            // 
            // mnuExample
            // 
            mnuExample.Name = "mnuExample";
            mnuExample.Text = "Пример";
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
            rootLayout.Controls.Add(inputPanel, 0, 0);
            rootLayout.Controls.Add(split, 0, 1);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 28);
            rootLayout.Name = "rootLayout";
            rootLayout.Padding = new Padding(10);
            rootLayout.RowCount = 2;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.TabIndex = 1;
            // 
            // inputPanel
            // 
            inputPanel.Controls.Add(lblStatus);
            inputPanel.Controls.Add(lblHint);
            inputPanel.Controls.Add(txtLimit);
            inputPanel.Controls.Add(lblLimit);
            inputPanel.Controls.Add(txtEps);
            inputPanel.Controls.Add(lblEps);
            inputPanel.Controls.Add(txtStep);
            inputPanel.Controls.Add(lblStep);
            inputPanel.Controls.Add(txtY0);
            inputPanel.Controls.Add(lblY0);
            inputPanel.Controls.Add(txtX0);
            inputPanel.Controls.Add(lblX0);
            inputPanel.Controls.Add(txtFunction);
            inputPanel.Controls.Add(lblFunction);
            inputPanel.Dock = DockStyle.Fill;
            inputPanel.Location = new Point(13, 13);
            inputPanel.Name = "inputPanel";
            inputPanel.Padding = new Padding(10);
            inputPanel.Size = new Size(1138, 124);
            inputPanel.TabIndex = 0;
            // 
            // lblFunction
            // 
            lblFunction.AutoSize = true;
            lblFunction.Location = new Point(10, 12);
            lblFunction.Name = "lblFunction";
            lblFunction.Size = new Size(48, 15);
            lblFunction.TabIndex = 0;
            lblFunction.Text = "f(x, y) =";
            // 
            // txtFunction
            // 
            txtFunction.Font = new Font("Consolas", 10F);
            txtFunction.Location = new Point(70, 8);
            txtFunction.Name = "txtFunction";
            txtFunction.Size = new Size(420, 23);
            txtFunction.TabIndex = 1;
            // 
            // lblX0
            // 
            lblX0.AutoSize = true;
            lblX0.Location = new Point(510, 12);
            lblX0.Name = "lblX0";
            lblX0.Size = new Size(22, 15);
            lblX0.TabIndex = 2;
            lblX0.Text = "x0:";
            // 
            // txtX0
            // 
            txtX0.Font = new Font("Consolas", 10F);
            txtX0.Location = new Point(538, 8);
            txtX0.Name = "txtX0";
            txtX0.Size = new Size(80, 23);
            txtX0.TabIndex = 3;
            // 
            // lblY0
            // 
            lblY0.AutoSize = true;
            lblY0.Location = new Point(630, 12);
            lblY0.Name = "lblY0";
            lblY0.Size = new Size(22, 15);
            lblY0.TabIndex = 4;
            lblY0.Text = "y0:";
            // 
            // txtY0
            // 
            txtY0.Font = new Font("Consolas", 10F);
            txtY0.Location = new Point(658, 8);
            txtY0.Name = "txtY0";
            txtY0.Size = new Size(80, 23);
            txtY0.TabIndex = 5;
            // 
            // lblStep
            // 
            lblStep.AutoSize = true;
            lblStep.Location = new Point(10, 48);
            lblStep.Name = "lblStep";
            lblStep.Size = new Size(92, 15);
            lblStep.TabIndex = 6;
            lblStep.Text = "Начальный шаг:";
            // 
            // txtStep
            // 
            txtStep.Font = new Font("Consolas", 10F);
            txtStep.Location = new Point(110, 44);
            txtStep.Name = "txtStep";
            txtStep.Size = new Size(90, 23);
            txtStep.TabIndex = 7;
            // 
            // lblEps
            // 
            lblEps.AutoSize = true;
            lblEps.Location = new Point(220, 48);
            lblEps.Name = "lblEps";
            lblEps.Size = new Size(71, 15);
            lblEps.TabIndex = 8;
            lblEps.Text = "Точность ε:";
            // 
            // txtEps
            // 
            txtEps.Font = new Font("Consolas", 10F);
            txtEps.Location = new Point(297, 44);
            txtEps.Name = "txtEps";
            txtEps.Size = new Size(90, 23);
            txtEps.TabIndex = 9;
            // 
            // lblLimit
            // 
            lblLimit.AutoSize = true;
            lblLimit.Location = new Point(405, 48);
            lblLimit.Name = "lblLimit";
            lblLimit.Size = new Size(94, 15);
            lblLimit.TabIndex = 10;
            lblLimit.Text = "Лимит итераций:";
            // 
            // txtLimit
            // 
            txtLimit.Font = new Font("Consolas", 10F);
            txtLimit.Location = new Point(505, 44);
            txtLimit.Name = "txtLimit";
            txtLimit.Size = new Size(90, 23);
            txtLimit.TabIndex = 11;
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHint.AutoEllipsis = true;
            lblHint.Location = new Point(10, 78);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(1115, 18);
            lblHint.TabIndex = 12;
            lblHint.Text = "Минимизация f(x,y) покоординатным спуском: по очереди двигаемся по x и по y, при отсутствии улучшения шаг уменьшается.";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.Location = new Point(10, 98);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1115, 18);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Готово к вводу.";
            // 
            // split
            // 
            split.Dock = DockStyle.Fill;
            split.Location = new Point(13, 143);
            split.Name = "split";
            // 
            // split.Panel1
            // 
            split.Panel1.Controls.Add(plotPanel);
            // 
            // split.Panel2
            // 
            split.Panel2.Controls.Add(resultPanel);
            split.Size = new Size(1138, 565);
            split.SplitterDistance = 560;
            split.TabIndex = 1;
            // 
            // plotPanel
            // 
            plotPanel.Dock = DockStyle.Fill;
            plotPanel.Location = new Point(0, 0);
            plotPanel.Name = "plotPanel";
            plotPanel.Size = new Size(560, 565);
            plotPanel.TabIndex = 0;
            // 
            // resultPanel
            // 
            resultPanel.Controls.Add(gridPath);
            resultPanel.Controls.Add(lblPathTitle);
            resultPanel.Dock = DockStyle.Fill;
            resultPanel.Location = new Point(0, 0);
            resultPanel.Name = "resultPanel";
            resultPanel.Padding = new Padding(8);
            resultPanel.Size = new Size(574, 565);
            resultPanel.TabIndex = 0;
            // 
            // lblPathTitle
            // 
            lblPathTitle.Dock = DockStyle.Top;
            lblPathTitle.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblPathTitle.Location = new Point(8, 8);
            lblPathTitle.Name = "lblPathTitle";
            lblPathTitle.Size = new Size(558, 28);
            lblPathTitle.TabIndex = 0;
            lblPathTitle.Text = "Путь спуска (итерации)";
            // 
            // gridPath
            // 
            gridPath.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridPath.Columns.AddRange(new DataGridViewColumn[] { colN, colAxis, colX, colY, colF, colStep });
            gridPath.Dock = DockStyle.Fill;
            gridPath.Location = new Point(8, 36);
            gridPath.Name = "gridPath";
            gridPath.Size = new Size(558, 521);
            gridPath.TabIndex = 1;
            // 
            // colN
            // 
            colN.HeaderText = "№";
            colN.Name = "colN";
            colN.FillWeight = 35F;
            // 
            // colAxis
            // 
            colAxis.HeaderText = "Шаг по";
            colAxis.Name = "colAxis";
            colAxis.FillWeight = 45F;
            // 
            // colX
            // 
            colX.HeaderText = "x";
            colX.Name = "colX";
            // 
            // colY
            // 
            colY.HeaderText = "y";
            colY.Name = "colY";
            // 
            // colF
            // 
            colF.HeaderText = "f(x,y)";
            colF.Name = "colF";
            // 
            // colStep
            // 
            colStep.HeaderText = "шаг";
            colStep.Name = "colStep";
            colStep.FillWeight = 60F;
            // 
            // CoordinateDescentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(rootLayout);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(980, 640);
            Name = "CoordinateDescentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лабораторная — Покоординатный спуск";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            rootLayout.ResumeLayout(false);
            inputPanel.ResumeLayout(false);
            inputPanel.PerformLayout();
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            resultPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridPath).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuCalculate;
        private ToolStripMenuItem mnuClear;
        private ToolStripMenuItem mnuExample;
        private ToolStripMenuItem mnuExit;
        private TableLayoutPanel rootLayout;
        private Panel inputPanel;
        private Label lblFunction;
        private TextBox txtFunction;
        private Label lblX0;
        private TextBox txtX0;
        private Label lblY0;
        private TextBox txtY0;
        private Label lblStep;
        private TextBox txtStep;
        private Label lblEps;
        private TextBox txtEps;
        private Label lblLimit;
        private TextBox txtLimit;
        private Label lblHint;
        private Label lblStatus;
        private SplitContainer split;
        private Panel plotPanel;
        private Panel resultPanel;
        private Label lblPathTitle;
        private DataGridView gridPath;
        private DataGridViewTextBoxColumn colN;
        private DataGridViewTextBoxColumn colAxis;
        private DataGridViewTextBoxColumn colX;
        private DataGridViewTextBoxColumn colY;
        private DataGridViewTextBoxColumn colF;
        private DataGridViewTextBoxColumn colStep;
    }
}
