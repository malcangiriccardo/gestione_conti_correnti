namespace gestione_conti_correnti
{
    partial class Form_cambia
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
            this.btn_indietro = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_nome = new System.Windows.Forms.Button();
            this.txt_nome_conto = new System.Windows.Forms.TextBox();
            this.btn_conferma = new System.Windows.Forms.Button();
            this.txt_nome = new System.Windows.Forms.TextBox();
            this.txt_numero_conto = new System.Windows.Forms.TextBox();
            this.txt_saldo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_cognome = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_indietro
            // 
            this.btn_indietro.Location = new System.Drawing.Point(24, 31);
            this.btn_indietro.Name = "btn_indietro";
            this.btn_indietro.Size = new System.Drawing.Size(79, 47);
            this.btn_indietro.TabIndex = 0;
            this.btn_indietro.Text = "Torna indietro";
            this.btn_indietro.UseVisualStyleBackColor = true;
            this.btn_indietro.Click += new System.EventHandler(this.btn_indietro_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(202, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Inserisci il nome del conto da modificare";
            // 
            // btn_nome
            // 
            this.btn_nome.Enabled = false;
            this.btn_nome.Location = new System.Drawing.Point(262, 138);
            this.btn_nome.Name = "btn_nome";
            this.btn_nome.Size = new System.Drawing.Size(75, 23);
            this.btn_nome.TabIndex = 2;
            this.btn_nome.Text = "Cambia";
            this.btn_nome.UseVisualStyleBackColor = true;
            this.btn_nome.Click += new System.EventHandler(this.btn_nome_Click);
            // 
            // txt_nome_conto
            // 
            this.txt_nome_conto.Location = new System.Drawing.Point(249, 101);
            this.txt_nome_conto.Name = "txt_nome_conto";
            this.txt_nome_conto.Size = new System.Drawing.Size(100, 20);
            this.txt_nome_conto.TabIndex = 3;
            this.txt_nome_conto.TextChanged += new System.EventHandler(this.txt_nome_conto_TextChanged);
            // 
            // btn_conferma
            // 
            this.btn_conferma.Location = new System.Drawing.Point(262, 378);
            this.btn_conferma.Name = "btn_conferma";
            this.btn_conferma.Size = new System.Drawing.Size(75, 23);
            this.btn_conferma.TabIndex = 4;
            this.btn_conferma.Text = "Conferma";
            this.btn_conferma.UseVisualStyleBackColor = true;
            this.btn_conferma.Click += new System.EventHandler(this.btn_conferma_Click);
            // 
            // txt_nome
            // 
            this.txt_nome.Location = new System.Drawing.Point(51, 329);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(100, 20);
            this.txt_nome.TabIndex = 5;
            this.txt_nome.TextChanged += new System.EventHandler(this.txt_nome_TextChanged);
            // 
            // txt_numero_conto
            // 
            this.txt_numero_conto.Location = new System.Drawing.Point(317, 329);
            this.txt_numero_conto.Name = "txt_numero_conto";
            this.txt_numero_conto.Size = new System.Drawing.Size(100, 20);
            this.txt_numero_conto.TabIndex = 6;
            this.txt_numero_conto.TextChanged += new System.EventHandler(this.txt_numero_conto_TextChanged);
            // 
            // txt_saldo
            // 
            this.txt_saldo.Location = new System.Drawing.Point(450, 329);
            this.txt_saldo.Name = "txt_saldo";
            this.txt_saldo.Size = new System.Drawing.Size(100, 20);
            this.txt_saldo.TabIndex = 7;
            this.txt_saldo.TextChanged += new System.EventHandler(this.txt_saldo_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(83, 266);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Nome";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(343, 266);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Numero";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(482, 266);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Saldo";
            // 
            // txt_cognome
            // 
            this.txt_cognome.Location = new System.Drawing.Point(184, 329);
            this.txt_cognome.Name = "txt_cognome";
            this.txt_cognome.Size = new System.Drawing.Size(100, 20);
            this.txt_cognome.TabIndex = 11;
            this.txt_cognome.TextChanged += new System.EventHandler(this.txt_cognome_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(213, 266);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Cognome";
            // 
            // Form_cambia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 438);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_cognome);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_saldo);
            this.Controls.Add(this.txt_numero_conto);
            this.Controls.Add(this.txt_nome);
            this.Controls.Add(this.btn_conferma);
            this.Controls.Add(this.txt_nome_conto);
            this.Controls.Add(this.btn_nome);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_indietro);
            this.Name = "Form_cambia";
            this.Text = "Form_cambia";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_indietro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_nome;
        private System.Windows.Forms.TextBox txt_nome_conto;
        private System.Windows.Forms.Button btn_conferma;
        private System.Windows.Forms.TextBox txt_nome;
        private System.Windows.Forms.TextBox txt_numero_conto;
        private System.Windows.Forms.TextBox txt_saldo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_cognome;
        private System.Windows.Forms.Label label5;
    }
}