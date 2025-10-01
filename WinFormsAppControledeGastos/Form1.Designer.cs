namespace WinFormsAppExercicioPreProva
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
            label2 = new Label();
            label1 = new Label();
            txbNome = new TextBox();
            label3 = new Label();
            txbValor = new TextBox();
            lblSaldo = new Label();
            btnExportar = new Button();
            txbData = new TextBox();
            label4 = new Label();
            btnCredito = new Button();
            btnDebito = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(102, 170);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(106, 62);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 5;
            label1.Text = "Nome";
            // 
            // txbNome
            // 
            txbNome.Location = new Point(206, 54);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(100, 23);
            txbNome.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(106, 118);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 7;
            label3.Text = "Valor";
            // 
            // txbValor
            // 
            txbValor.Location = new Point(206, 110);
            txbValor.Name = "txbValor";
            txbValor.Size = new Size(100, 23);
            txbValor.TabIndex = 8;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(332, 217);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(68, 15);
            lblSaldo.TabIndex = 9;
            lblSaldo.Text = "Saldo atual:";
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(435, 335);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(75, 23);
            btnExportar.TabIndex = 10;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // txbData
            // 
            txbData.Location = new Point(206, 167);
            txbData.Name = "txbData";
            txbData.Size = new Size(100, 23);
            txbData.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(108, 175);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 12;
            label4.Text = "Data";
            // 
            // btnCredito
            // 
            btnCredito.Location = new Point(108, 274);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(74, 37);
            btnCredito.TabIndex = 13;
            btnCredito.Text = "Crédito";
            btnCredito.UseVisualStyleBackColor = true;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnDebito
            // 
            btnDebito.Location = new Point(231, 274);
            btnDebito.Name = "btnDebito";
            btnDebito.Size = new Size(75, 37);
            btnDebito.TabIndex = 14;
            btnDebito.Text = "Débito";
            btnDebito.UseVisualStyleBackColor = true;
            btnDebito.Click += btnDebito_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDebito);
            Controls.Add(btnCredito);
            Controls.Add(label4);
            Controls.Add(txbData);
            Controls.Add(btnExportar);
            Controls.Add(lblSaldo);
            Controls.Add(txbValor);
            Controls.Add(label3);
            Controls.Add(txbNome);
            Controls.Add(label1);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label label1;
        private TextBox txbNome;
        private Label label3;
        private TextBox txbValor;
        private Label lblSaldo;
        private Button btnExportar;
        private TextBox txbData;
        private Label label4;
        private Button btnCredito;
        private Button btnDebito;
    }
}
