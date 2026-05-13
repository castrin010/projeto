namespace projeto
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label6 = new Label();
            button1 = new Button();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            pictureBox1 = new PictureBox();
            button2 = new Button();
            listBox1 = new ListBox();
            label7 = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(651, 508);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Black;
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(textBox5);
            tabPage1.Controls.Add(textBox4);
            tabPage1.Controls.Add(textBox3);
            tabPage1.Controls.Add(textBox2);
            tabPage1.Controls.Add(textBox1);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(643, 480);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Inserir informações";
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(-67, 0);
            label6.Name = "label6";
            label6.Size = new Size(760, 75);
            label6.TabIndex = 23;
            label6.Text = "                                        -Sala de espera-\r\n                                    Aguarde pela sua vez\r\n";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaptionText;
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(534, 390);
            button1.Name = "button1";
            button1.Size = new Size(93, 49);
            button1.TabIndex = 22;
            button1.Text = "Inserir as informações";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(156, 324);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(329, 23);
            textBox5.TabIndex = 21;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(156, 275);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(329, 23);
            textBox4.TabIndex = 20;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(156, 224);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(329, 23);
            textBox3.TabIndex = 19;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(156, 173);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(329, 23);
            textBox2.TabIndex = 18;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(156, 122);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(329, 23);
            textBox1.TabIndex = 17;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI Light", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(20, 307);
            label5.Name = "label5";
            label5.Size = new Size(118, 60);
            label5.TabIndex = 16;
            label5.Text = "Nome do médico";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI Light", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 256);
            label4.Name = "label4";
            label4.Size = new Size(118, 51);
            label4.TabIndex = 15;
            label4.Text = "Telefone";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI Light", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(20, 205);
            label3.Name = "label3";
            label3.Size = new Size(118, 51);
            label3.TabIndex = 14;
            label3.Text = "NUS";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI Light", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 154);
            label2.Name = "label2";
            label2.Size = new Size(118, 51);
            label2.TabIndex = 13;
            label2.Text = "Morada";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Light", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 103);
            label1.Name = "label1";
            label1.Size = new Size(118, 51);
            label1.TabIndex = 12;
            label1.Text = "Nome";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Black;
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(pictureBox1);
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(listBox1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(643, 480);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Informações";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.curry_god;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(409, 17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 334);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Black;
            button2.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(280, 388);
            button2.Name = "button2";
            button2.Size = new Size(95, 55);
            button2.TabIndex = 1;
            button2.Text = "Atender o cliente";
            button2.UseVisualStyleBackColor = false;
            // 
            // listBox1
            // 
            listBox1.BackColor = SystemColors.MenuText;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(18, 17);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(360, 334);
            listBox1.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(417, 25);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 3;
            label7.Text = "label7";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(651, 508);
            Controls.Add(tabControl1);
            ForeColor = SystemColors.ControlLightLight;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "clinica";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label6;
        private Button button1;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button2;
        private ListBox listBox1;
        private PictureBox pictureBox1;
        private Label label7;
    }
}
