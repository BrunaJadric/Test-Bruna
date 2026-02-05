namespace Test_Bruna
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
            this.unos = new System.Windows.Forms.Button();
            this.prikaz = new System.Windows.Forms.Button();
            this.statistika = new System.Windows.Forms.Button();
            this.izlaz = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // unos
            // 
            this.unos.Location = new System.Drawing.Point(66, 58);
            this.unos.Name = "unos";
            this.unos.Size = new System.Drawing.Size(108, 23);
            this.unos.TabIndex = 0;
            this.unos.Text = "Unos računa";
            this.unos.UseVisualStyleBackColor = true;
            this.unos.Click += new System.EventHandler(this.unos_Click);
            // 
            // prikaz
            // 
            this.prikaz.Location = new System.Drawing.Point(66, 102);
            this.prikaz.Name = "prikaz";
            this.prikaz.Size = new System.Drawing.Size(110, 23);
            this.prikaz.TabIndex = 1;
            this.prikaz.Text = "Prikaz računa";
            this.prikaz.UseVisualStyleBackColor = true;
            this.prikaz.Click += new System.EventHandler(this.prikaz_Click);
            // 
            // statistika
            // 
            this.statistika.Location = new System.Drawing.Point(66, 146);
            this.statistika.Name = "statistika";
            this.statistika.Size = new System.Drawing.Size(154, 26);
            this.statistika.TabIndex = 2;
            this.statistika.Text = "Statistika kategorija";
            this.statistika.UseVisualStyleBackColor = true;
            this.statistika.Click += new System.EventHandler(this.statistika_Click);
            // 
            // izlaz
            // 
            this.izlaz.Location = new System.Drawing.Point(66, 188);
            this.izlaz.Name = "izlaz";
            this.izlaz.Size = new System.Drawing.Size(101, 22);
            this.izlaz.TabIndex = 3;
            this.izlaz.Text = "Izlaz";
            this.izlaz.UseVisualStyleBackColor = true;
            this.izlaz.Click += new System.EventHandler(this.izlaz_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.izlaz);
            this.Controls.Add(this.statistika);
            this.Controls.Add(this.prikaz);
            this.Controls.Add(this.unos);
            this.Name = "Form1";
            this.Text = "Evidencija računa";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button unos;
        private System.Windows.Forms.Button prikaz;
        private System.Windows.Forms.Button statistika;
        private System.Windows.Forms.Button izlaz;
    }
}

