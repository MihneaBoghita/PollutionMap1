namespace PollutionMap1
{
    partial class Vizualizare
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Vizualizare));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.button_resfiltru = new System.Windows.Forms.Button();
            this.button_filtrare = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.comboBox_filtru = new System.Windows.Forms.ComboBox();
            this.comboBox_harti = new System.Windows.Forms.ComboBox();
            this.hartiBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.poluareDataSet = new PollutionMap1.PoluareDataSet();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.hartiTableAdapter = new PollutionMap1.PoluareDataSetTableAdapters.HartiTableAdapter();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hartiBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.poluareDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(764, 426);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tabPage1.BackgroundImage")));
            this.tabPage1.Controls.Add(this.button_resfiltru);
            this.tabPage1.Controls.Add(this.button_filtrare);
            this.tabPage1.Controls.Add(this.dateTimePicker1);
            this.tabPage1.Controls.Add(this.comboBox_filtru);
            this.tabPage1.Controls.Add(this.comboBox_harti);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.pictureBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(756, 400);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Harta";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // button_resfiltru
            // 
            this.button_resfiltru.Location = new System.Drawing.Point(174, 285);
            this.button_resfiltru.Name = "button_resfiltru";
            this.button_resfiltru.Size = new System.Drawing.Size(93, 43);
            this.button_resfiltru.TabIndex = 8;
            this.button_resfiltru.Text = "Resetare filtru";
            this.button_resfiltru.UseVisualStyleBackColor = true;
            this.button_resfiltru.Click += new System.EventHandler(this.button_resfiltru_Click);
            // 
            // button_filtrare
            // 
            this.button_filtrare.Location = new System.Drawing.Point(62, 285);
            this.button_filtrare.Name = "button_filtrare";
            this.button_filtrare.Size = new System.Drawing.Size(93, 43);
            this.button_filtrare.TabIndex = 7;
            this.button_filtrare.Text = "Filtrare";
            this.button_filtrare.UseVisualStyleBackColor = true;
            this.button_filtrare.Click += new System.EventHandler(this.button_filtrare_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(62, 188);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(217, 20);
            this.dateTimePicker1.TabIndex = 6;
            // 
            // comboBox_filtru
            // 
            this.comboBox_filtru.FormattingEnabled = true;
            this.comboBox_filtru.Items.AddRange(new object[] {
            "Niciun filtru",
            "Valoarea < 20",
            "20 <=Valoarea <= 40",
            "Valoarea > 40"});
            this.comboBox_filtru.Location = new System.Drawing.Point(62, 258);
            this.comboBox_filtru.Name = "comboBox_filtru";
            this.comboBox_filtru.Size = new System.Drawing.Size(217, 21);
            this.comboBox_filtru.TabIndex = 5;
            this.comboBox_filtru.Text = "Niciun filtru";
            // 
            // comboBox_harti
            // 
            this.comboBox_harti.DataSource = this.hartiBindingSource;
            this.comboBox_harti.DisplayMember = "NumeHarta";
            this.comboBox_harti.FormattingEnabled = true;
            this.comboBox_harti.Location = new System.Drawing.Point(62, 113);
            this.comboBox_harti.Name = "comboBox_harti";
            this.comboBox_harti.Size = new System.Drawing.Size(217, 21);
            this.comboBox_harti.TabIndex = 4;
            this.comboBox_harti.ValueMember = "NumeHarta";
            // 
            // hartiBindingSource
            // 
            this.hartiBindingSource.DataMember = "Harti";
            this.hartiBindingSource.DataSource = this.poluareDataSet;
            // 
            // poluareDataSet
            // 
            this.poluareDataSet.DataSetName = "PoluareDataSet";
            this.poluareDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(59, 242);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Filtru";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(62, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Data";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(62, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Harta";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PollutionMap1.Properties.Resources.default_harta;
            this.pictureBox1.Location = new System.Drawing.Point(310, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(440, 387);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.pictureBox2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(756, 400);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Traseu";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // hartiTableAdapter
            // 
            this.hartiTableAdapter.ClearBeforeFill = true;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::PollutionMap1.Properties.Resources.default_harta;
            this.pictureBox2.Location = new System.Drawing.Point(3, 7);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(747, 387);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox2_Paint);
            this.pictureBox2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox2_MouseClick);
            // 
            // Vizualizare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Vizualizare";
            this.Text = "Vizualizare";
            this.Load += new System.EventHandler(this.Vizualizare_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hartiBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.poluareDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ComboBox comboBox_filtru;
        private System.Windows.Forms.ComboBox comboBox_harti;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private PoluareDataSet poluareDataSet;
        private System.Windows.Forms.BindingSource hartiBindingSource;
        private PoluareDataSetTableAdapters.HartiTableAdapter hartiTableAdapter;
        private System.Windows.Forms.Button button_resfiltru;
        private System.Windows.Forms.Button button_filtrare;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}