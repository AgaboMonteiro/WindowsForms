namespace HelloWindowsForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double peso = double.Parse(txtPeso.Text);
            double altura = double.Parse(txtAltura.Text);
            double imc = peso / (altura * altura);

            string classificacao = "";

            if (imc < 18.5)
            {
                classificacao = "Abaixo do peso";
            }
            else if (imc >= 18.5 && imc < 25)
            {
                classificacao = "Peso normal";
            }
            else if (imc >= 25 && imc < 30)
            {
                classificacao = "Sobrepeso";
            }
            else if (imc >= 30 && imc < 35)
            {
                classificacao = "Obesidade grau I";
            }
            else if (imc >= 35 && imc < 40)
            {
                classificacao = "Obesidade grau II";
            }
            else
            {
                classificacao = "Obesidade grau III";
            }

            lblResultado.Text = $"IMC calculado: {imc:F2} - {classificacao}";

        } 
    }
}
