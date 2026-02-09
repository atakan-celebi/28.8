namespace WinFormNoleggi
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
            btnNoleggi = new Button();
            btnClienti = new Button();
            button1 = new Button();
            listBox1 = new ListBox();
            label1 = new Label();
            btnVeicolo2 = new Button();
            btnCliente2 = new Button();
            btnNoleggio2 = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnNoleggi
            // 
            btnNoleggi.Location = new Point(12, 27);
            btnNoleggi.Name = "btnNoleggi";
            btnNoleggi.Size = new Size(75, 23);
            btnNoleggi.TabIndex = 0;
            btnNoleggi.Text = "Noleggi";
            btnNoleggi.UseVisualStyleBackColor = true;
            btnNoleggi.Click += btnNoleggi_Click;
            // 
            // btnClienti
            // 
            btnClienti.Location = new Point(12, 56);
            btnClienti.Name = "btnClienti";
            btnClienti.Size = new Size(75, 23);
            btnClienti.TabIndex = 1;
            btnClienti.Text = "Clienti";
            btnClienti.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(12, 85);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Veicoli";
            button1.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.Anchor = AnchorStyles.None;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(206, 9);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(180, 259);
            listBox1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(188, 15);
            label1.TabIndex = 4;
            label1.Text = "Cliccare i seguenti per visualizzare:";
            // 
            // btnVeicolo2
            // 
            btnVeicolo2.Location = new Point(415, 85);
            btnVeicolo2.Name = "btnVeicolo2";
            btnVeicolo2.Size = new Size(75, 23);
            btnVeicolo2.TabIndex = 7;
            btnVeicolo2.Text = "Veicoli";
            btnVeicolo2.UseVisualStyleBackColor = true;
            // 
            // btnCliente2
            // 
            btnCliente2.Location = new Point(415, 56);
            btnCliente2.Name = "btnCliente2";
            btnCliente2.Size = new Size(75, 23);
            btnCliente2.TabIndex = 6;
            btnCliente2.Text = "Clienti";
            btnCliente2.UseVisualStyleBackColor = true;
            btnCliente2.Click += btnCliente2_Click;
            // 
            // btnNoleggio2
            // 
            btnNoleggio2.Location = new Point(415, 27);
            btnNoleggio2.Name = "btnNoleggio2";
            btnNoleggio2.Size = new Size(75, 23);
            btnNoleggio2.TabIndex = 5;
            btnNoleggio2.Text = "Noleggi";
            btnNoleggio2.UseVisualStyleBackColor = true;
            btnNoleggio2.Click += btnNoleggio2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(415, 9);
            label2.Name = "label2";
            label2.Size = new Size(183, 15);
            label2.TabIndex = 8;
            label2.Text = "Cliccare i seguenti per modificare";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(637, 315);
            Controls.Add(label2);
            Controls.Add(btnVeicolo2);
            Controls.Add(btnCliente2);
            Controls.Add(btnNoleggio2);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(btnClienti);
            Controls.Add(btnNoleggi);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNoleggi;
        private Button btnClienti;
        private Button button1;
        private ListBox listBox1;
        private Label label1;
        private Button btnVeicolo2;
        private Button btnCliente2;
        private Button btnNoleggio2;
        private Label label2;
    }
}
