namespace ILC_project.presentacion
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            button1 = new Button();
            textBox2 = new TextBox();
            label7 = new Label();
            textBox1 = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            bindingSource1 = new BindingSource(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();

            // panel1
            panel1.BackColor = Color.Snow;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel1.Location = new Point(10, 7);
            panel1.Name = "panel1";
            panel1.Size = new Size(881, 564);
            panel1.TabIndex = 0;

            // button1
            button1.BackColor = SystemColors.Highlight;
            button1.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(296, 449);
            button1.Name = "button1";
            button1.Size = new Size(206, 70);
            button1.TabIndex = 10;
            button1.Text = "INGRESAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;  // CORREGIDO

            // textBox2
            textBox2.BackColor = SystemColors.InactiveBorder;
            textBox2.Location = new Point(233, 375);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(324, 31);
            textBox2.TabIndex = 9;
            textBox2.UseSystemPasswordChar = true;

            // label7
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.MidnightBlue;
            label7.Location = new Point(233, 335);
            label7.Name = "label7";
            label7.Size = new Size(117, 21);
            label7.TabIndex = 8;
            label7.Text = "CONTRASEÑA";

            // textBox1
            textBox1.BackColor = SystemColors.InactiveBorder;
            textBox1.Location = new Point(233, 280);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(324, 31);
            textBox1.TabIndex = 7;

            // label6
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.MidnightBlue;
            label6.Location = new Point(233, 241);
            label6.Name = "label6";
            label6.Size = new Size(81, 21);
            label6.TabIndex = 6;
            label6.Text = "USUARIO";

            // label5
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.MidnightBlue;
            label5.Location = new Point(313, 158);
            label5.Name = "label5";
            label5.Size = new Size(165, 32);
            label5.TabIndex = 5;
            label5.Text = "Iniciar sesion";

            // label4
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.RoyalBlue;
            label4.Location = new Point(256, 107);
            label4.Name = "label4";
            label4.Size = new Size(292, 28);
            label4.TabIndex = 4;
            label4.Text = "Centro de idiomas intensivos";

            // label3
            label3.AutoSize = true;
            label3.BackColor = Color.Red;
            label3.Font = new Font("Times New Roman", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(447, 13);
            label3.Name = "label3";
            label3.Size = new Size(87, 81);
            label3.TabIndex = 3;
            label3.Text = "C";

            // label2
            label2.AutoSize = true;
            label2.BackColor = Color.Lime;
            label2.Font = new Font("Times New Roman", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(348, 13);
            label2.Name = "label2";
            label2.Size = new Size(83, 81);
            label2.TabIndex = 2;
            label2.Text = "L";

            // label1
            label1.AutoSize = true;
            label1.BackColor = Color.Blue;
            label1.Font = new Font("Times New Roman", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(268, 13);
            label1.Name = "label1";
            label1.Size = new Size(63, 81);
            label1.TabIndex = 0;
            label1.Text = "I";

            // frmLogin
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 570);
            Controls.Add(panel1);
            Name = "frmLogin";
            Text = "frmLogin";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        private Panel panel1;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label5;
        private BindingSource bindingSource1;
        private Label label7;
        private TextBox textBox1;
        private Label label6;
        private TextBox textBox2;
        private Button button1;
    }
}