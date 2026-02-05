namespace Test_Bruna
{
    partial class Form2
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
            this.kategorija = new System.Windows.Forms.ComboBox();
            this.iznos = new System.Windows.Forms.NumericUpDown();
            this.datumdospijeća = new System.Windows.Forms.DateTimePicker();
            this.placeno = new System.Windows.Forms.CheckBox();
            this.txtNapomena = new System.Windows.Forms.TextBox();
            this.spremi = new System.Windows.Forms.Button();
            this.zatvori = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.iznos)).BeginInit();
            this.SuspendLayout();
            // 
            // kategorija
            // 
            this.kategorija.FormattingEnabled = true;
            this.kategorija.Items.AddRange(new object[] {
            "Voda",
            "Struja",
            "Internet",
            "Mobitel",
            "Najam",
            "Ostalo"});
            this.kategorija.Location = new System.Drawing.Point(39, 51);
            this.kategorija.Name = "kategorija";
            this.kategorija.Size = new System.Drawing.Size(121, 24);
            this.kategorija.TabIndex = 0;
            this.kategorija.Text = "Kategorija";
            // 
            // iznos
            // 
            this.iznos.Location = new System.Drawing.Point(39, 100);
            this.iznos.Name = "iznos";
            this.iznos.Size = new System.Drawing.Size(120, 22);
            this.iznos.TabIndex = 1;
            // 
            // datumdospijeća
            // 
            this.datumdospijeća.Location = new System.Drawing.Point(39, 159);
            this.datumdospijeća.Name = "datumdospijeća";
            this.datumdospijeća.Size = new System.Drawing.Size(200, 22);
            this.datumdospijeća.TabIndex = 2;
            // 
            // placeno
            // 
            this.placeno.AutoSize = true;
            this.placeno.Location = new System.Drawing.Point(39, 227);
            this.placeno.Name = "placeno";
            this.placeno.Size = new System.Drawing.Size(79, 20);
            this.placeno.TabIndex = 3;
            this.placeno.Text = "Plaćeno";
            this.placeno.UseVisualStyleBackColor = true;
            // 
            // txtNapomena
            // 
            this.txtNapomena.Location = new System.Drawing.Point(39, 277);
            this.txtNapomena.Name = "txtNapomena";
            this.txtNapomena.Size = new System.Drawing.Size(100, 22);
            this.txtNapomena.TabIndex = 4;
            this.txtNapomena.Text = "Napomena";
            // 
            // spremi
            // 
            this.spremi.Location = new System.Drawing.Point(39, 339);
            this.spremi.Name = "spremi";
            this.spremi.Size = new System.Drawing.Size(81, 29);
            this.spremi.TabIndex = 5;
            this.spremi.Text = "Spremi";
            this.spremi.UseVisualStyleBackColor = true;
            this.spremi.Click += new System.EventHandler(this.spremi_Click);
            // 
            // zatvori
            // 
            this.zatvori.Location = new System.Drawing.Point(138, 339);
            this.zatvori.Name = "zatvori";
            this.zatvori.Size = new System.Drawing.Size(75, 29);
            this.zatvori.TabIndex = 6;
            this.zatvori.Text = "Zatvori";
            this.zatvori.UseVisualStyleBackColor = true;
            this.zatvori.Click += new System.EventHandler(this.zatvori_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.zatvori);
            this.Controls.Add(this.spremi);
            this.Controls.Add(this.txtNapomena);
            this.Controls.Add(this.placeno);
            this.Controls.Add(this.datumdospijeća);
            this.Controls.Add(this.iznos);
            this.Controls.Add(this.kategorija);
            this.Name = "Form2";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.iznos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox kategorija;
        private System.Windows.Forms.NumericUpDown iznos;
        private System.Windows.Forms.DateTimePicker datumdospijeća;
        private System.Windows.Forms.CheckBox placeno;
        private System.Windows.Forms.TextBox txtNapomena;
        private System.Windows.Forms.Button spremi;
        private System.Windows.Forms.Button zatvori;
    }
}