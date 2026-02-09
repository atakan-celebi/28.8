namespace WinFormNoleggi
{
    partial class FormNoleggi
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
            btnAggiungi = new Button();
            btnRimuovi = new Button();
            listBox1 = new ListBox();
            txtId = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            id = new Label();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // btnAggiungi
            // 
            btnAggiungi.Location = new Point(306, 282);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(75, 23);
            btnAggiungi.TabIndex = 0;
            btnAggiungi.Text = "Aggiungi";
            btnAggiungi.UseVisualStyleBackColor = true;
            btnAggiungi.Click += btnAggiungi_Click;
            // 
            // btnRimuovi
            // 
            btnRimuovi.Location = new Point(387, 282);
            btnRimuovi.Name = "btnRimuovi";
            btnRimuovi.Size = new Size(75, 23);
            btnRimuovi.TabIndex = 1;
            btnRimuovi.Text = "Rimuovi";
            btnRimuovi.UseVisualStyleBackColor = true;
            btnRimuovi.Click += btnRimuovi_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(306, 77);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(355, 199);
            listBox1.TabIndex = 2;
            // 
            // txtId
            // 
            txtId.Location = new Point(168, 77);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 3;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(168, 164);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 6;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(168, 193);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 7;
            // 
            // id
            // 
            id.AutoSize = true;
            id.Location = new Point(141, 80);
            id.Name = "id";
            id.Size = new Size(21, 15);
            id.TabIndex = 8;
            id.Text = "ID:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 114);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 9;
            label1.Text = "Inzio noleggio:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(168, 108);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(97, 23);
            dateTimePicker1.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(118, 172);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 13;
            label3.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(117, 201);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 14;
            label2.Text = "Veicolo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(124, 143);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 15;
            label4.Text = "Costo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(168, 143);
            label5.Name = "label5";
            label5.Size = new Size(132, 15);
            label5.TabIndex = 16;
            label5.Text = "selezionare un noleggio";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(118, 225);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 18;
            label6.Text = "Giorni:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(168, 222);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 17;
            // 
            // FormNoleggi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(textBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(dateTimePicker1);
            Controls.Add(label1);
            Controls.Add(id);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(txtId);
            Controls.Add(listBox1);
            Controls.Add(btnRimuovi);
            Controls.Add(btnAggiungi);
            Name = "FormNoleggi";
            Text = "FormNoleggi";
            Load += FormNoleggi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAggiungi;
        private Button btnRimuovi;
        private ListBox listBox1;
        private TextBox txtId;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label id;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBox1;
    }
}