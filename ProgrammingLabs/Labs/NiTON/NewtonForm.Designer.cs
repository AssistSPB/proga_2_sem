namespace ProgrammingLabs.Labs.Newton
{
    partial class NewtonForm
    {
        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.TextBox txtFunction = null!;
        private System.Windows.Forms.TextBox txtA = null!;
        private System.Windows.Forms.TextBox txtB = null!;
        private System.Windows.Forms.TextBox txtEpsilon = null!;
        private System.Windows.Forms.ComboBox cmbMode = null!;
        private System.Windows.Forms.Button btnCalculate = null!;
        private System.Windows.Forms.Button btnBack = null!;
        private System.Windows.Forms.Button btnStep = null!;
        private System.Windows.Forms.Button btnPlay = null!;
        private System.Windows.Forms.Button btnAll = null!;
        private System.Windows.Forms.Panel graphPanel = null!;
        private System.Windows.Forms.Label lblResult = null!;
        private System.Windows.Forms.Label lblStep = null!;
        private System.Windows.Forms.Label lblTitle = null!;
        private System.Windows.Forms.Label lblFx = null!;
        private System.Windows.Forms.Label lblA = null!;
        private System.Windows.Forms.Label lblB = null!;
        private System.Windows.Forms.Label lblEps = null!;
        private System.Windows.Forms.Label lblHint = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtFunction = new System.Windows.Forms.TextBox();
            txtA = new System.Windows.Forms.TextBox();
            txtB = new System.Windows.Forms.TextBox();
            txtEpsilon = new System.Windows.Forms.TextBox();
            cmbMode = new System.Windows.Forms.ComboBox();
            btnCalculate = new System.Windows.Forms.Button();
            btnBack = new System.Windows.Forms.Button();
            btnStep = new System.Windows.Forms.Button();
            btnPlay = new System.Windows.Forms.Button();
            btnAll = new System.Windows.Forms.Button();
            graphPanel = new System.Windows.Forms.Panel();
            lblResult = new System.Windows.Forms.Label();
            lblStep = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            lblFx = new System.Windows.Forms.Label();
            lblA = new System.Windows.Forms.Label();
            lblB = new System.Windows.Forms.Label();
            lblEps = new System.Windows.Forms.Label();
            lblHint = new System.Windows.Forms.Label();
            SuspendLayout();

            BackColor = System.Drawing.Color.FromArgb(34, 37, 29);
            ForeColor = System.Drawing.Color.FromArgb(207, 211, 187);
            Font = new System.Drawing.Font("Tahoma", 9F);
            ClientSize = new System.Drawing.Size(1040, 660);
            MinimumSize = new System.Drawing.Size(1060, 700);
            Text = "Newton";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(190, 198, 150);
            lblTitle.Location = new System.Drawing.Point(20, 14);
            lblTitle.Text = "NEWTON";

            lblFx.AutoSize = true;
            lblFx.Location = new System.Drawing.Point(20, 57);
            lblFx.Text = "Функция f(x)";
            txtFunction.Location = new System.Drawing.Point(20, 78);
            txtFunction.Size = new System.Drawing.Size(285, 22);
            StyleTextBox(txtFunction);

            lblA.AutoSize = true;
            lblA.Location = new System.Drawing.Point(325, 57);
            lblA.Text = "A";
            txtA.Location = new System.Drawing.Point(325, 78);
            txtA.Size = new System.Drawing.Size(82, 22);
            StyleTextBox(txtA);

            lblB.AutoSize = true;
            lblB.Location = new System.Drawing.Point(420, 57);
            lblB.Text = "B";
            txtB.Location = new System.Drawing.Point(420, 78);
            txtB.Size = new System.Drawing.Size(82, 22);
            StyleTextBox(txtB);

            lblEps.AutoSize = true;
            lblEps.Location = new System.Drawing.Point(515, 57);
            lblEps.Text = "EPS";
            txtEpsilon.Location = new System.Drawing.Point(515, 78);
            txtEpsilon.Size = new System.Drawing.Size(105, 22);
            StyleTextBox(txtEpsilon);

            cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMode.Location = new System.Drawing.Point(635, 77);
            cmbMode.Size = new System.Drawing.Size(175, 24);
            cmbMode.BackColor = System.Drawing.Color.FromArgb(55, 59, 47);
            cmbMode.ForeColor = System.Drawing.Color.FromArgb(220, 222, 203);
            cmbMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            btnCalculate.Location = new System.Drawing.Point(830, 75);
            btnCalculate.Size = new System.Drawing.Size(180, 29);
            btnCalculate.Text = "РАССЧИТАТЬ";
            StyleButton(btnCalculate);

            graphPanel.Location = new System.Drawing.Point(20, 125);
            graphPanel.Size = new System.Drawing.Size(650, 485);
            graphPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            graphPanel.BackColor = System.Drawing.Color.FromArgb(34, 37, 29);
            graphPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            lblResult.Location = new System.Drawing.Point(695, 132);
            lblResult.Size = new System.Drawing.Size(315, 170);
            lblResult.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Bold);
            lblResult.ForeColor = System.Drawing.Color.FromArgb(218, 222, 197);
            lblResult.Text = "Результат появится здесь";
            lblResult.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            lblStep.Location = new System.Drawing.Point(695, 320);
            lblStep.Size = new System.Drawing.Size(315, 155);
            lblStep.Font = new System.Drawing.Font("Consolas", 10F);
            lblStep.ForeColor = System.Drawing.Color.FromArgb(190, 198, 165);
            lblStep.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

            btnBack.Location = new System.Drawing.Point(695, 500);
            btnBack.Size = new System.Drawing.Size(70, 34);
            btnBack.Text = "НАЗАД";
            StyleButton(btnBack);
            btnBack.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            btnStep.Location = new System.Drawing.Point(772, 500);
            btnStep.Size = new System.Drawing.Size(70, 34);
            btnStep.Text = "ШАГ";
            StyleButton(btnStep);
            btnStep.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            btnPlay.Location = new System.Drawing.Point(849, 500);
            btnPlay.Size = new System.Drawing.Size(78, 34);
            btnPlay.Text = "АВТО";
            StyleButton(btnPlay);
            btnPlay.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            btnAll.Location = new System.Drawing.Point(934, 500);
            btnAll.Size = new System.Drawing.Size(76, 34);
            btnAll.Text = "ВСЁ";
            StyleButton(btnAll);
            btnAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            lblHint.Location = new System.Drawing.Point(20, 620);
            lblHint.Size = new System.Drawing.Size(990, 22);
            lblHint.Font = new System.Drawing.Font("Tahoma", 8.5F);
            lblHint.ForeColor = System.Drawing.Color.FromArgb(151, 160, 128);
            lblHint.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            Controls.Add(lblTitle);
            Controls.Add(lblFx); Controls.Add(txtFunction);
            Controls.Add(lblA); Controls.Add(txtA);
            Controls.Add(lblB); Controls.Add(txtB);
            Controls.Add(lblEps); Controls.Add(txtEpsilon);
            Controls.Add(cmbMode); Controls.Add(btnCalculate);
            Controls.Add(graphPanel); Controls.Add(lblResult); Controls.Add(lblStep);
            Controls.Add(btnBack); Controls.Add(btnStep); Controls.Add(btnPlay); Controls.Add(btnAll);
            Controls.Add(lblHint);
            ResumeLayout(false);
            PerformLayout();
        }

        private void StyleTextBox(System.Windows.Forms.TextBox box)
        {
            box.BackColor = System.Drawing.Color.FromArgb(55, 59, 47);
            box.ForeColor = System.Drawing.Color.FromArgb(225, 227, 207);
            box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            box.Font = new System.Drawing.Font("Consolas", 10F);
        }

        private void StyleButton(System.Windows.Forms.Button button)
        {
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(105, 112, 88);
            button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(86, 93, 69);
            button.BackColor = System.Drawing.Color.FromArgb(67, 72, 57);
            button.ForeColor = System.Drawing.Color.FromArgb(225, 227, 207);
            button.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            button.Cursor = System.Windows.Forms.Cursors.Hand;
        }
    }
}