namespace Test_Bruna
{
    partial class Form3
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
            this.napomenaILIkategorija = new System.Windows.Forms.TextBox();
            this.lstBills = new System.Windows.Forms.ListBox();
            this.pretrazi = new System.Windows.Forms.Button();
            this.osvjezi = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Pretrazi po napomeni ili kategoriji:";
            // 
            // napomenaILIkategorija
            // 
            this.napomenaILIkategorija.Location = new System.Drawing.Point(250, 33);
            this.napomenaILIkategorija.Name = "napomenaILIkategorija";
            this.napomenaILIkategorija.Size = new System.Drawing.Size(100, 22);
            this.napomenaILIkategorija.TabIndex = 1;
            // 
            // lstBills
            // 
            this.lstBills.FormattingEnabled = true;
            this.lstBills.ItemHeight = 16;
            this.lstBills.Location = new System.Drawing.Point(40, 85);
            this.lstBills.Name = "lstBills";
            this.lstBills.Size = new System.Drawing.Size(321, 180);
            this.lstBills.TabIndex = 2;
            this.lstBills.SelectedIndexChanged += new System.EventHandler(this.lstBills_SelectedIndexChanged);
            this.lstBills.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstBills_MouseDoubleClick);
            // 
            // pretrazi
            // 
            this.pretrazi.Location = new System.Drawing.Point(403, 85);
            this.pretrazi.Name = "pretrazi";
            this.pretrazi.Size = new System.Drawing.Size(75, 23);
            this.pretrazi.TabIndex = 3;
            this.pretrazi.Text = "Pretraži";
            this.pretrazi.UseVisualStyleBackColor = true;
            this.pretrazi.Click += new System.EventHandler(this.pretrazi_Click);
            // 
            // osvjezi
            // 
            this.osvjezi.Location = new System.Drawing.Point(498, 85);
            this.osvjezi.Name = "osvjezi";
            this.osvjezi.Size = new System.Drawing.Size(75, 23);
            this.osvjezi.TabIndex = 4;
            this.osvjezi.Text = "Osvježi";
            this.osvjezi.UseVisualStyleBackColor = true;
            this.osvjezi.Click += new System.EventHandler(this.osvjezi_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(602, 85);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Izlaz";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.osvjezi);
            this.Controls.Add(this.pretrazi);
            this.Controls.Add(this.lstBills);
            this.Controls.Add(this.napomenaILIkategorija);
            this.Controls.Add(this.label1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox napomenaILIkategorija;
        private System.Windows.Forms.ListBox lstBills;
        private System.Windows.Forms.Button pretrazi;
        private System.Windows.Forms.Button osvjezi;
        private System.Windows.Forms.Button button1;
    }
}