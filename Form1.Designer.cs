namespace appTinhSHCN
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblKetqua = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNhapR = new System.Windows.Forms.TextBox();
            this.txtNhapD = new System.Windows.Forms.TextBox();
            this.btnDienTich = new System.Windows.Forms.Button();
            this.btnChuVi = new System.Windows.Forms.Button();
            this.btnTatapp = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblKetqua
            // 
            this.lblKetqua.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblKetqua.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKetqua.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKetqua.Location = new System.Drawing.Point(0, 0);
            this.lblKetqua.Name = "lblKetqua";
            this.lblKetqua.Size = new System.Drawing.Size(800, 126);
            this.lblKetqua.TabIndex = 8;
            this.lblKetqua.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblKetqua.Click += new System.EventHandler(this.label1_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-3, 182);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(242, 38);
            this.label1.TabIndex = 7;
            this.label1.Text = "Nhập chiều rộng :";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(-3, 252);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(242, 38);
            this.label2.TabIndex = 6;
            this.label2.Text = "Nhập chiều dài :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtNhapR
            // 
            this.txtNhapR.Location = new System.Drawing.Point(265, 182);
            this.txtNhapR.Name = "txtNhapR";
            this.txtNhapR.Size = new System.Drawing.Size(236, 22);
            this.txtNhapR.TabIndex = 0;
            this.txtNhapR.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtNhapD
            // 
            this.txtNhapD.Location = new System.Drawing.Point(265, 252);
            this.txtNhapD.Name = "txtNhapD";
            this.txtNhapD.Size = new System.Drawing.Size(236, 22);
            this.txtNhapD.TabIndex = 1;
            this.txtNhapD.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // btnDienTich
            // 
            this.btnDienTich.BackColor = System.Drawing.Color.PeachPuff;
            this.btnDienTich.Location = new System.Drawing.Point(2, 330);
            this.btnDienTich.Name = "btnDienTich";
            this.btnDienTich.Size = new System.Drawing.Size(236, 42);
            this.btnDienTich.TabIndex = 2;
            this.btnDienTich.Text = "Diện tích";
            this.btnDienTich.UseVisualStyleBackColor = false;
            this.btnDienTich.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnChuVi
            // 
            this.btnChuVi.BackColor = System.Drawing.Color.PeachPuff;
            this.btnChuVi.Location = new System.Drawing.Point(265, 330);
            this.btnChuVi.Name = "btnChuVi";
            this.btnChuVi.Size = new System.Drawing.Size(236, 42);
            this.btnChuVi.TabIndex = 3;
            this.btnChuVi.Text = "Chu vi";
            this.btnChuVi.UseVisualStyleBackColor = false;
            this.btnChuVi.Click += new System.EventHandler(this.btnChuVi_Click);
            // 
            // btnTatapp
            // 
            this.btnTatapp.BackColor = System.Drawing.Color.PeachPuff;
            this.btnTatapp.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnTatapp.Location = new System.Drawing.Point(552, 330);
            this.btnTatapp.Name = "btnTatapp";
            this.btnTatapp.Size = new System.Drawing.Size(236, 42);
            this.btnTatapp.TabIndex = 4;
            this.btnTatapp.Text = "Thoát";
            this.btnTatapp.UseVisualStyleBackColor = false;
            this.btnTatapp.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.PeachPuff;
            this.btnReset.Location = new System.Drawing.Point(265, 406);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(235, 39);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnTatapp;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnTatapp);
            this.Controls.Add(this.btnChuVi);
            this.Controls.Add(this.btnDienTich);
            this.Controls.Add(this.txtNhapD);
            this.Controls.Add(this.txtNhapR);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblKetqua);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giao diện tính hình chữ nhật";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKetqua;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNhapR;
        private System.Windows.Forms.TextBox txtNhapD;
        private System.Windows.Forms.Button btnDienTich;
        private System.Windows.Forms.Button btnChuVi;
        private System.Windows.Forms.Button btnTatapp;
        private System.Windows.Forms.Button btnReset;
    }
}

