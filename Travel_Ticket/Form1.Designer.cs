namespace Travel_Ticket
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
            groupBox1 = new System.Windows.Forms.GroupBox();
            textBox1 = new System.Windows.Forms.TextBox();
            label5 = new System.Windows.Forms.Label();
            maskedTextBox2 = new System.Windows.Forms.MaskedTextBox();
            label4 = new System.Windows.Forms.Label();
            maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            label3 = new System.Windows.Forms.Label();
            button1 = new System.Windows.Forms.Button();
            comboBox2 = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            comboBox1 = new System.Windows.Forms.ComboBox();
            label1 = new System.Windows.Forms.Label();
            groupBox2 = new System.Windows.Forms.GroupBox();
            button2 = new System.Windows.Forms.Button();
            label9 = new System.Windows.Forms.Label();
            textBox3 = new System.Windows.Forms.TextBox();
            label8 = new System.Windows.Forms.Label();
            textBox2 = new System.Windows.Forms.TextBox();
            maskedTextBox4 = new System.Windows.Forms.MaskedTextBox();
            label6 = new System.Windows.Forms.Label();
            maskedTextBox3 = new System.Windows.Forms.MaskedTextBox();
            label7 = new System.Windows.Forms.Label();
            panel1 = new System.Windows.Forms.Panel();
            listBox1 = new System.Windows.Forms.ListBox();
            button3 = new System.Windows.Forms.Button();
            button4 = new System.Windows.Forms.Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(maskedTextBox2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(maskedTextBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new System.Drawing.Point(12, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(326, 259);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Marşurut";
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(98, 217);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(169, 32);
            textBox1.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(50, 214);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(42, 25);
            label5.TabIndex = 9;
            label5.Text = "Yer:";
            // 
            // maskedTextBox2
            // 
            maskedTextBox2.Location = new System.Drawing.Point(98, 174);
            maskedTextBox2.Mask = "00:00";
            maskedTextBox2.Name = "maskedTextBox2";
            maskedTextBox2.Size = new System.Drawing.Size(169, 32);
            maskedTextBox2.TabIndex = 8;
            maskedTextBox2.ValidatingType = typeof(System.DateTime);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(41, 174);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(52, 25);
            label4.TabIndex = 7;
            label4.Text = "Saat:";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new System.Drawing.Point(98, 133);
            maskedTextBox1.Mask = "00/00/0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new System.Drawing.Size(169, 32);
            maskedTextBox1.TabIndex = 6;
            maskedTextBox1.ValidatingType = typeof(System.DateTime);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(37, 133);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(55, 25);
            label3.TabIndex = 5;
            label3.Text = "Tarix:";
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(281, 44);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(39, 78);
            button1.TabIndex = 4;
            button1.Text = "<\r\n>\r\n";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "İstanbul", "Bakı", "Berlin", "Praqa", "Tehran" });
            comboBox2.Location = new System.Drawing.Point(98, 94);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new System.Drawing.Size(169, 33);
            comboBox2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(18, 97);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(75, 25);
            label2.TabIndex = 2;
            label2.Text = "Haraya:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "İstanbul", "Bakı", "Berlin", "Praqa", "Tehran" });
            comboBox1.Location = new System.Drawing.Point(98, 44);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(169, 33);
            comboBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(4, 47);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(88, 25);
            label1.TabIndex = 0;
            label1.Text = "Haradan:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(maskedTextBox4);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(maskedTextBox3);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new System.Drawing.Point(378, 36);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(318, 259);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sərnişin məlumatları";
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(130, 214);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(169, 30);
            button2.TabIndex = 19;
            button2.Text = "Bilet al";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(7, 35);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(117, 25);
            label9.TabIndex = 18;
            label9.Text = "Ad və soyad:";
            // 
            // textBox3
            // 
            textBox3.Location = new System.Drawing.Point(130, 32);
            textBox3.Name = "textBox3";
            textBox3.Size = new System.Drawing.Size(169, 32);
            textBox3.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(62, 160);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(62, 25);
            label8.TabIndex = 16;
            label8.Text = "Email:";
            // 
            // textBox2
            // 
            textBox2.Location = new System.Drawing.Point(130, 160);
            textBox2.Name = "textBox2";
            textBox2.Size = new System.Drawing.Size(169, 32);
            textBox2.TabIndex = 15;
            // 
            // maskedTextBox4
            // 
            maskedTextBox4.Location = new System.Drawing.Point(130, 117);
            maskedTextBox4.Mask = "(999) 000-0000";
            maskedTextBox4.Name = "maskedTextBox4";
            maskedTextBox4.Size = new System.Drawing.Size(169, 32);
            maskedTextBox4.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(47, 117);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(77, 25);
            label6.TabIndex = 13;
            label6.Text = "Telefon:";
            // 
            // maskedTextBox3
            // 
            maskedTextBox3.Location = new System.Drawing.Point(130, 76);
            maskedTextBox3.Mask = "00000-9999";
            maskedTextBox3.Name = "maskedTextBox3";
            maskedTextBox3.Size = new System.Drawing.Size(169, 32);
            maskedTextBox3.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(39, 76);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(85, 25);
            label7.TabIndex = 11;
            label7.Text = "ŞV/seria:";
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.FromArgb(255, 128, 128);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(708, 27);
            panel1.TabIndex = 2;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new System.Drawing.Point(12, 301);
            listBox1.Name = "listBox1";
            listBox1.Size = new System.Drawing.Size(684, 129);
            listBox1.TabIndex = 3;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(20, 453);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(244, 38);
            button3.TabIndex = 4;
            button3.Text = "Siyahıdan silmək";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(499, 453);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(197, 38);
            button4.TabIndex = 5;
            button4.Text = "Proqramdan çıxış";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(255, 128, 0);
            ClientSize = new System.Drawing.Size(708, 503);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(listBox1);
            Controls.Add(panel1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Travel ticket";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MaskedTextBox maskedTextBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.MaskedTextBox maskedTextBox4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.MaskedTextBox maskedTextBox3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}
