namespace Kalkulator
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.result = new System.Windows.Forms.TextBox();
            this.number2 = new System.Windows.Forms.TextBox();
            this.number1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_tambah = new System.Windows.Forms.Button();
            this.btn_kurang = new System.Windows.Forms.Button();
            this.btn_kali = new System.Windows.Forms.Button();
            this.btn_bagi = new System.Windows.Forms.Button();
            this.btn_new = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, -2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Data Bilangan";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.result);
            this.panel1.Controls.Add(this.number2);
            this.panel1.Controls.Add(this.number1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(541, 207);
            this.panel1.TabIndex = 2;
            // 
            // result
            // 
            this.result.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.result.Location = new System.Drawing.Point(201, 148);
            this.result.Name = "result";
            this.result.Size = new System.Drawing.Size(260, 22);
            this.result.TabIndex = 7;
            this.result.TextChanged += new System.EventHandler(this.result_TextChanged);
            // 
            // number2
            // 
            this.number2.Location = new System.Drawing.Point(201, 99);
            this.number2.Name = "number2";
            this.number2.Size = new System.Drawing.Size(260, 22);
            this.number2.TabIndex = 6;
            this.number2.TextChanged += new System.EventHandler(this.number2_TextChanged);
            this.number2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.number2_KeyPress);
            // 
            // number1
            // 
            this.number1.Location = new System.Drawing.Point(201, 54);
            this.number1.Name = "number1";
            this.number1.Size = new System.Drawing.Size(260, 22);
            this.number1.TabIndex = 5;
            this.number1.TextChanged += new System.EventHandler(this.number1_TextChanged);
            this.number1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.number1_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(45, 149);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 18);
            this.label4.TabIndex = 4;
            this.label4.Text = "Hasil";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(45, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Bilangan Kedua";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(45, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Bilangan Kesatu";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btn_tambah
            // 
            this.btn_tambah.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.btn_tambah.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_tambah.Location = new System.Drawing.Point(12, 235);
            this.btn_tambah.Name = "btn_tambah";
            this.btn_tambah.Size = new System.Drawing.Size(60, 45);
            this.btn_tambah.TabIndex = 3;
            this.btn_tambah.Text = "+";
            this.btn_tambah.UseVisualStyleBackColor = false;
            this.btn_tambah.Click += new System.EventHandler(this.btn_tambah_Click);
            // 
            // btn_kurang
            // 
            this.btn_kurang.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.btn_kurang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_kurang.Location = new System.Drawing.Point(89, 235);
            this.btn_kurang.Name = "btn_kurang";
            this.btn_kurang.Size = new System.Drawing.Size(60, 45);
            this.btn_kurang.TabIndex = 4;
            this.btn_kurang.Text = "-";
            this.btn_kurang.UseVisualStyleBackColor = false;
            this.btn_kurang.Click += new System.EventHandler(this.btn_kurang_Click);
            // 
            // btn_kali
            // 
            this.btn_kali.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.btn_kali.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_kali.Location = new System.Drawing.Point(166, 235);
            this.btn_kali.Name = "btn_kali";
            this.btn_kali.Size = new System.Drawing.Size(60, 45);
            this.btn_kali.TabIndex = 5;
            this.btn_kali.Text = "*";
            this.btn_kali.UseVisualStyleBackColor = false;
            this.btn_kali.Click += new System.EventHandler(this.btn_kali_Click);
            // 
            // btn_bagi
            // 
            this.btn_bagi.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.btn_bagi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_bagi.Location = new System.Drawing.Point(242, 235);
            this.btn_bagi.Name = "btn_bagi";
            this.btn_bagi.Size = new System.Drawing.Size(60, 45);
            this.btn_bagi.TabIndex = 6;
            this.btn_bagi.Text = "/";
            this.btn_bagi.UseVisualStyleBackColor = false;
            this.btn_bagi.Click += new System.EventHandler(this.btn_bagi_Click);
            // 
            // btn_new
            // 
            this.btn_new.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.btn_new.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_new.Location = new System.Drawing.Point(321, 235);
            this.btn_new.Name = "btn_new";
            this.btn_new.Size = new System.Drawing.Size(97, 45);
            this.btn_new.TabIndex = 7;
            this.btn_new.Text = "New";
            this.btn_new.UseVisualStyleBackColor = false;
            this.btn_new.Click += new System.EventHandler(this.btn_new_Click);
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.btn_close.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.Location = new System.Drawing.Point(455, 235);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(98, 45);
            this.btn_close.TabIndex = 8;
            this.btn_close.Text = "Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(567, 306);
            this.Controls.Add(this.btn_close);
            this.Controls.Add(this.btn_new);
            this.Controls.Add(this.btn_bagi);
            this.Controls.Add(this.btn_kali);
            this.Controls.Add(this.btn_kurang);
            this.Controls.Add(this.btn_tambah);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "APLIKASI KALKULATOR";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox result;
        private System.Windows.Forms.TextBox number2;
        private System.Windows.Forms.TextBox number1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_tambah;
        private System.Windows.Forms.Button btn_kurang;
        private System.Windows.Forms.Button btn_kali;
        private System.Windows.Forms.Button btn_bagi;
        private System.Windows.Forms.Button btn_new;
        private System.Windows.Forms.Button btn_close;
    }
}

