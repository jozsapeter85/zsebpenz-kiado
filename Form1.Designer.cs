namespace zsebpenz_kiado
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
            nudbugdet = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            nudamount = new NumericUpDown();
            tbname = new TextBox();
            cbcategory = new ComboBox();
            lbxexpenses = new ListBox();
            btnadd = new Button();
            btnnewweek = new Button();
            btnexit = new Button();
            lblremaining = new Label();
            lblfood = new Label();
            lblcount = new Label();
            lblspent = new Label();
            ((System.ComponentModel.ISupportInitialize)nudbugdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudamount).BeginInit();
            SuspendLayout();
            // 
            // nudbugdet
            // 
            nudbugdet.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            nudbugdet.Location = new Point(131, 111);
            nudbugdet.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudbugdet.Name = "nudbugdet";
            nudbugdet.Size = new Size(226, 23);
            nudbugdet.TabIndex = 0;
            nudbugdet.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // label1
            // 
            label1.Location = new Point(29, 147);
            label1.Name = "label1";
            label1.Size = new Size(96, 17);
            label1.TabIndex = 1;
            label1.Text = "megnevezés:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Location = new Point(29, 117);
            label2.Name = "label2";
            label2.Size = new Size(96, 17);
            label2.TabIndex = 1;
            label2.Text = "heti keret:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Location = new Point(29, 208);
            label3.Name = "label3";
            label3.Size = new Size(96, 17);
            label3.TabIndex = 1;
            label3.Text = "kategória:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Location = new Point(29, 180);
            label4.Name = "label4";
            label4.Size = new Size(96, 17);
            label4.TabIndex = 1;
            label4.Text = "összeg (ft):";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nudamount
            // 
            nudamount.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudamount.Location = new Point(131, 176);
            nudamount.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
            nudamount.Name = "nudamount";
            nudamount.Size = new Size(226, 23);
            nudamount.TabIndex = 0;
            nudamount.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // tbname
            // 
            tbname.Location = new Point(131, 140);
            tbname.Name = "tbname";
            tbname.PlaceholderText = "mire költöttél?";
            tbname.Size = new Size(226, 23);
            tbname.TabIndex = 2;
            // 
            // cbcategory
            // 
            cbcategory.FormattingEnabled = true;
            cbcategory.Items.AddRange(new object[] { "étel", "közlekedés", "szórakozás", "egyéb" });
            cbcategory.Location = new Point(131, 205);
            cbcategory.Name = "cbcategory";
            cbcategory.Size = new Size(226, 23);
            cbcategory.TabIndex = 3;
            cbcategory.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lbxexpenses
            // 
            lbxexpenses.FormattingEnabled = true;
            lbxexpenses.Location = new Point(87, 279);
            lbxexpenses.Name = "lbxexpenses";
            lbxexpenses.ScrollAlwaysVisible = true;
            lbxexpenses.Size = new Size(270, 184);
            lbxexpenses.TabIndex = 4;
            // 
            // btnadd
            // 
            btnadd.Location = new Point(282, 250);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(75, 23);
            btnadd.TabIndex = 5;
            btnadd.Text = "rögzítés";
            btnadd.UseVisualStyleBackColor = true;
            // 
            // btnnewweek
            // 
            btnnewweek.Location = new Point(87, 565);
            btnnewweek.Name = "btnnewweek";
            btnnewweek.Size = new Size(75, 23);
            btnnewweek.TabIndex = 5;
            btnnewweek.Text = "új hét";
            btnnewweek.UseVisualStyleBackColor = true;
            // 
            // btnexit
            // 
            btnexit.Location = new Point(282, 565);
            btnexit.Name = "btnexit";
            btnexit.Size = new Size(75, 23);
            btnexit.TabIndex = 5;
            btnexit.Text = "kilépés";
            btnexit.UseVisualStyleBackColor = true;
            // 
            // lblremaining
            // 
            lblremaining.BackColor = Color.SkyBlue;
            lblremaining.BorderStyle = BorderStyle.FixedSingle;
            lblremaining.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblremaining.ForeColor = Color.Navy;
            lblremaining.Location = new Point(87, 516);
            lblremaining.Name = "lblremaining";
            lblremaining.Size = new Size(126, 19);
            lblremaining.TabIndex = 1;
            lblremaining.Text = "maradt: ";
            // 
            // lblfood
            // 
            lblfood.BackColor = Color.SkyBlue;
            lblfood.BorderStyle = BorderStyle.FixedSingle;
            lblfood.ForeColor = Color.Navy;
            lblfood.Location = new Point(231, 514);
            lblfood.Name = "lblfood";
            lblfood.Size = new Size(126, 19);
            lblfood.TabIndex = 1;
            lblfood.Text = "ebből étel: ";
            // 
            // lblcount
            // 
            lblcount.BackColor = Color.SkyBlue;
            lblcount.BorderStyle = BorderStyle.FixedSingle;
            lblcount.ForeColor = Color.Navy;
            lblcount.Location = new Point(87, 486);
            lblcount.Name = "lblcount";
            lblcount.Size = new Size(126, 19);
            lblcount.TabIndex = 1;
            lblcount.Text = "kiadások száma: 0";
            // 
            // lblspent
            // 
            lblspent.BackColor = Color.SkyBlue;
            lblspent.BorderStyle = BorderStyle.FixedSingle;
            lblspent.ForeColor = Color.Navy;
            lblspent.Location = new Point(231, 486);
            lblspent.Name = "lblspent";
            lblspent.Size = new Size(126, 19);
            lblspent.TabIndex = 1;
            lblspent.Text = "elköltve: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(442, 600);
            Controls.Add(btnexit);
            Controls.Add(btnnewweek);
            Controls.Add(btnadd);
            Controls.Add(lbxexpenses);
            Controls.Add(cbcategory);
            Controls.Add(tbname);
            Controls.Add(lblspent);
            Controls.Add(label4);
            Controls.Add(lblcount);
            Controls.Add(label2);
            Controls.Add(lblfood);
            Controls.Add(lblremaining);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(nudamount);
            Controls.Add(nudbugdet);
            Name = "Form1";
            Text = "zsebpénz-napló";
            ((System.ComponentModel.ISupportInitialize)nudbugdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudamount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudbugdet;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private NumericUpDown nudamount;
        private TextBox tbname;
        private ComboBox cbcategory;
        private ListBox lbxexpenses;
        private Button btnadd;
        private Button btnnewweek;
        private Button btnexit;
        private Label lblremaining;
        private Label lblfood;
        private Label lblcount;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lblspent;
    }
}
