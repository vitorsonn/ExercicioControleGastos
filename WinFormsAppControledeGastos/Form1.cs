namespace WinFormsAppExercicioPreProva
{
    public partial class Form1 : Form
    {
        StreamWriter swe;
        float saldo = 0;
        public Form1()
        {
            InitializeComponent();
            swe = new StreamWriter("C:\\Users\\Aluno\\Downloads\\cadastro.csv");
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = txbNome.Text;
                string valorString = txbValor.Text;
                string data = txbData.Text;

                string linha = "Credito" + ";"+ nome + ";" + valorString + ";" + data;

                MessageBox.Show("Crédito adicionado com sucesso");

                float valor = float.Parse(valorString);

                saldo += valor;

                lblSaldo.Text = "R$" + saldo;



                swe.WriteLine(linha);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnDebito_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = txbNome.Text;
                string valorString = txbValor.Text;
                string data = txbData.Text;

                string linha = "Debito" + ";" + nome + ";" + "R$" + valorString + ";" + data;


                MessageBox.Show("Débito adicionado com sucesso");

                float valor = float.Parse(valorString);

                saldo -= valor;

                lblSaldo.Text = "R$" + saldo;


                swe.WriteLine(linha);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            swe.Close();
        }
    }

}
