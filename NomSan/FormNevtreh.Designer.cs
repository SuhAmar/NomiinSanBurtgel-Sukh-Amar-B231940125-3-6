namespace NomSan
{
    partial class FormNevtreh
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
            lblGarchig = new Label();
            lblNer = new Label();
            lblNuuts = new Label();
            txtNer = new TextBox();
            txtNuuts = new TextBox();
            btnNevtreh = new Button();
            SuspendLayout();
            lblGarchig.AutoSize = true;
            lblGarchig.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(30, 60, 114);
            lblGarchig.Location = new Point(75, 25);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "Номын сангийн систем";
            lblNer.AutoSize = true;
            lblNer.Font = new Font("Segoe UI", 11F);
            lblNer.Location = new Point(40, 95);
            lblNer.Name = "lblNer";
            lblNer.TabIndex = 1;
            lblNer.Text = "Нэвтрэх нэр:";
            txtNer.Font = new Font("Segoe UI", 11F);
            txtNer.Location = new Point(170, 92);
            txtNer.Name = "txtNer";
            txtNer.Size = new Size(220, 32);
            txtNer.TabIndex = 2;
            lblNuuts.AutoSize = true;
            lblNuuts.Font = new Font("Segoe UI", 11F);
            lblNuuts.Location = new Point(40, 140);
            lblNuuts.Name = "lblNuuts";
            lblNuuts.TabIndex = 3;
            lblNuuts.Text = "Нууц үг:";
            txtNuuts.Font = new Font("Segoe UI", 11F);
            txtNuuts.Location = new Point(170, 137);
            txtNuuts.Name = "txtNuuts";
            txtNuuts.PasswordChar = '*';
            txtNuuts.Size = new Size(220, 32);
            txtNuuts.TabIndex = 4;
            btnNevtreh.BackColor = Color.FromArgb(0, 120, 215);
            btnNevtreh.Cursor = Cursors.Hand;
            btnNevtreh.FlatAppearance.BorderSize = 0;
            btnNevtreh.FlatStyle = FlatStyle.Flat;
            btnNevtreh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNevtreh.ForeColor = Color.White;
            btnNevtreh.Location = new Point(170, 190);
            btnNevtreh.Name = "btnNevtreh";
            btnNevtreh.Size = new Size(220, 42);
            btnNevtreh.TabIndex = 5;
            btnNevtreh.Text = "Нэвтрэх";
            btnNevtreh.UseVisualStyleBackColor = false;
            btnNevtreh.Click += btnNevtreh_Click;
            AcceptButton = btnNevtreh;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 245, 250);
            ClientSize = new Size(440, 270);
            Controls.Add(lblGarchig);
            Controls.Add(lblNer);
            Controls.Add(txtNer);
            Controls.Add(lblNuuts);
            Controls.Add(txtNuuts);
            Controls.Add(btnNevtreh);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormNevtreh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Нэвтрэх";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGarchig;
        private Label lblNer;
        private Label lblNuuts;
        private TextBox txtNer;
        private TextBox txtNuuts;
        private Button btnNevtreh;
    }
}
