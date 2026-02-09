namespace WinFormNoleggi
{
    partial class FormClienti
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
            listBox1 = new ListBox();
            btnRimuovi = new Button();
            btnAggiungi = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(337, 111);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(355, 199);
            listBox1.TabIndex = 21;
            // 
            // btnRimuovi
            // 
            btnRimuovi.Location = new Point(418, 316);
            btnRimuovi.Name = "btnRimuovi";
            btnRimuovi.Size = new Size(75, 23);
            btnRimuovi.TabIndex = 20;
            btnRimuovi.Text = "Rimuovi";
            btnRimuovi.UseVisualStyleBackColor = true;
            // 
            // btnAggiungi
            // 
            btnAggiungi.Location = new Point(337, 316);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(75, 23);
            btnAggiungi.TabIndex = 19;
            btnAggiungi.Text = "Aggiungi";
            btnAggiungi.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(196, 138);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 22;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(196, 196);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 23;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(196, 167);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(152, 141);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 25;
            label1.Text = "Nome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(127, 175);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 26;
            label2.Text = "Cognome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(152, 204);
            label3.Name = "label3";
            label3.Size = new Size(24, 15);
            label3.TabIndex = 27;
            label3.Text = "CF:";
            // 
            // FormClienti
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Controls.Add(btnRimuovi);
            Controls.Add(btnAggiungi);
            Name = "FormClienti";
            Text = "FormClienti";
            Load += FormClienti_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ListBox listBox1;
        private Button btnRimuovi;
        private Button btnAggiungi;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}