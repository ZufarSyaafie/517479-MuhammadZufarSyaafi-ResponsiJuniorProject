namespace Responsi2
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
            lbl_Dev = new Label();
            lbl_Proj = new Label();
            lbl_Kontrak = new Label();
            groupBox1 = new GroupBox();
            cb_Kontrak = new ComboBox();
            cb_Proj = new ComboBox();
            tb_Dev = new TextBox();
            groupBox2 = new GroupBox();
            tb_Bug = new TextBox();
            tb_Fitur = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label8 = new Label();
            label9 = new Label();
            btn_Update = new Button();
            dgv_Dev = new DataGridView();
            groupBox3 = new GroupBox();
            btn_Delete = new Button();
            btn_Insert = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Dev).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_Dev
            // 
            lbl_Dev.AutoSize = true;
            lbl_Dev.Location = new Point(6, 41);
            lbl_Dev.Name = "lbl_Dev";
            lbl_Dev.Size = new Size(101, 15);
            lbl_Dev.TabIndex = 0;
            lbl_Dev.Text = "Nama Developer :";
            // 
            // lbl_Proj
            // 
            lbl_Proj.AutoSize = true;
            lbl_Proj.Location = new Point(6, 76);
            lbl_Proj.Name = "lbl_Proj";
            lbl_Proj.Size = new Size(49, 15);
            lbl_Proj.TabIndex = 1;
            lbl_Proj.Text = "Proyek :";
            // 
            // lbl_Kontrak
            // 
            lbl_Kontrak.AutoSize = true;
            lbl_Kontrak.Location = new Point(6, 115);
            lbl_Kontrak.Name = "lbl_Kontrak";
            lbl_Kontrak.Size = new Size(89, 15);
            lbl_Kontrak.TabIndex = 2;
            lbl_Kontrak.Text = "Status Kontrak :";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cb_Kontrak);
            groupBox1.Controls.Add(cb_Proj);
            groupBox1.Controls.Add(tb_Dev);
            groupBox1.Controls.Add(lbl_Dev);
            groupBox1.Controls.Add(lbl_Proj);
            groupBox1.Controls.Add(lbl_Kontrak);
            groupBox1.Location = new Point(42, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(364, 147);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "DATA DEVELOPER";
            // 
            // cb_Kontrak
            // 
            cb_Kontrak.FormattingEnabled = true;
            cb_Kontrak.Location = new Point(125, 107);
            cb_Kontrak.Name = "cb_Kontrak";
            cb_Kontrak.Size = new Size(121, 23);
            cb_Kontrak.TabIndex = 5;
            // 
            // cb_Proj
            // 
            cb_Proj.FormattingEnabled = true;
            cb_Proj.Location = new Point(125, 68);
            cb_Proj.Name = "cb_Proj";
            cb_Proj.Size = new Size(121, 23);
            cb_Proj.TabIndex = 4;
            // 
            // tb_Dev
            // 
            tb_Dev.Location = new Point(125, 33);
            tb_Dev.Name = "tb_Dev";
            tb_Dev.Size = new Size(121, 23);
            tb_Dev.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tb_Bug);
            groupBox2.Controls.Add(tb_Fitur);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Location = new Point(42, 184);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(364, 128);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "DATA KINERJA";
            // 
            // tb_Bug
            // 
            tb_Bug.Location = new Point(125, 75);
            tb_Bug.Name = "tb_Bug";
            tb_Bug.Size = new Size(62, 23);
            tb_Bug.TabIndex = 7;
            // 
            // tb_Fitur
            // 
            tb_Fitur.Location = new Point(125, 41);
            tb_Fitur.Name = "tb_Fitur";
            tb_Fitur.Size = new Size(62, 23);
            tb_Fitur.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(193, 78);
            label5.Name = "label5";
            label5.Size = new Size(153, 15);
            label5.TabIndex = 4;
            label5.Text = "(Jumlah bug yg ditemukan)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(193, 44);
            label4.Name = "label4";
            label4.Size = new Size(151, 15);
            label4.TabIndex = 3;
            label4.Text = "(Jumlah fitur yg dikerjakan)";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 44);
            label8.Name = "label8";
            label8.Size = new Size(75, 15);
            label8.TabIndex = 0;
            label8.Text = "Fitur Selesai :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 78);
            label9.Name = "label9";
            label9.Size = new Size(75, 15);
            label9.TabIndex = 1;
            label9.Text = "Jumlah Bug :";
            // 
            // btn_Update
            // 
            btn_Update.Location = new Point(167, 340);
            btn_Update.Name = "btn_Update";
            btn_Update.Size = new Size(114, 33);
            btn_Update.TabIndex = 11;
            btn_Update.Text = "UPDATE";
            btn_Update.UseVisualStyleBackColor = true;
            btn_Update.Click += btn_Update_Click;
            // 
            // dgv_Dev
            // 
            dgv_Dev.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Dev.Location = new Point(0, 22);
            dgv_Dev.Name = "dgv_Dev";
            dgv_Dev.RowTemplate.Height = 25;
            dgv_Dev.Size = new Size(592, 339);
            dgv_Dev.TabIndex = 12;
            dgv_Dev.CellClick += dgv_Dev_CellClick;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgv_Dev);
            groupBox3.Location = new Point(426, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(592, 361);
            groupBox3.TabIndex = 13;
            groupBox3.TabStop = false;
            groupBox3.Text = "DAFTAR PEFORMA TIM";
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(292, 340);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(114, 33);
            btn_Delete.TabIndex = 14;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click_1;
            // 
            // btn_Insert
            // 
            btn_Insert.Location = new Point(42, 340);
            btn_Insert.Name = "btn_Insert";
            btn_Insert.Size = new Size(114, 33);
            btn_Insert.TabIndex = 15;
            btn_Insert.Text = "INSERT";
            btn_Insert.UseVisualStyleBackColor = true;
            btn_Insert.Click += btn_Insert_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 450);
            Controls.Add(btn_Insert);
            Controls.Add(btn_Delete);
            Controls.Add(groupBox3);
            Controls.Add(btn_Update);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Dev).EndInit();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lbl_Dev;
        private Label lbl_Proj;
        private Label lbl_Kontrak;
        private GroupBox groupBox1;
        private ComboBox cb_Kontrak;
        private ComboBox cb_Proj;
        private TextBox tb_Dev;
        private GroupBox groupBox2;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button button1;
        private Button button2;
        private Button btn_Update;
        private DataGridView dgv_Dev;
        private GroupBox groupBox3;
        private TextBox tb_Bug;
        private TextBox tb_Fitur;
        private Button btn_Delete;
        private Button btn_Insert;
    }
}