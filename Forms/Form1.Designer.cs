namespace PollutionMap1
{
    partial class Autentificare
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Autentificare));
            this.btn_logare = new System.Windows.Forms.Button();
            this.btn_ContNou = new System.Windows.Forms.Button();
            this.txt_Nume = new System.Windows.Forms.TextBox();
            this.txt_parola = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_logare
            // 
            this.btn_logare.ForeColor = System.Drawing.Color.Teal;
            this.btn_logare.Location = new System.Drawing.Point(133, 275);
            this.btn_logare.Name = "btn_logare";
            this.btn_logare.Size = new System.Drawing.Size(149, 40);
            this.btn_logare.TabIndex = 0;
            this.btn_logare.Text = "Logare";
            this.btn_logare.UseVisualStyleBackColor = true;
            this.btn_logare.Click += new System.EventHandler(this.btn_logare_Click);
            // 
            // btn_ContNou
            // 
            this.btn_ContNou.ForeColor = System.Drawing.Color.Teal;
            this.btn_ContNou.Location = new System.Drawing.Point(288, 275);
            this.btn_ContNou.Name = "btn_ContNou";
            this.btn_ContNou.Size = new System.Drawing.Size(146, 40);
            this.btn_ContNou.TabIndex = 1;
            this.btn_ContNou.Text = "Cont nou";
            this.btn_ContNou.UseVisualStyleBackColor = true;
            this.btn_ContNou.Click += new System.EventHandler(this.btn_ContNou_Click);
            // 
            // txt_Nume
            // 
            this.txt_Nume.Location = new System.Drawing.Point(133, 83);
            this.txt_Nume.Name = "txt_Nume";
            this.txt_Nume.Size = new System.Drawing.Size(301, 20);
            this.txt_Nume.TabIndex = 2;
            // 
            // txt_parola
            // 
            this.txt_parola.Location = new System.Drawing.Point(133, 162);
            this.txt_parola.Name = "txt_parola";
            this.txt_parola.Size = new System.Drawing.Size(301, 20);
            this.txt_parola.TabIndex = 3;
            this.txt_parola.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(130, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nume";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(130, 143);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Parola";
            // 
            // Autentificare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(591, 439);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_parola);
            this.Controls.Add(this.txt_Nume);
            this.Controls.Add(this.btn_ContNou);
            this.Controls.Add(this.btn_logare);
            this.Name = "Autentificare";
            this.Text = "Autentificare";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_logare;
        private System.Windows.Forms.Button btn_ContNou;
        private System.Windows.Forms.TextBox txt_Nume;
        private System.Windows.Forms.TextBox txt_parola;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

