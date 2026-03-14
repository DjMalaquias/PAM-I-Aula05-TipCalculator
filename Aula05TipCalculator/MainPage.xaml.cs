namespace Aula05TipCalculator
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
           InitializeComponent();
        }

        public object PorcentagemGorjetaEntry { get; private set; }

        private void CalcularConta_Clicked(object sender, EventArgs e)
        {
            double valorRefeicao = Convert.ToDouble(RefeicaoEntry.Text);
            double PorcentagemGorjeta = Convert.ToDouble(PorcentagemEntry.Text);
            int qtdPessoas = Int32.Parse(QtdPessoasEntry.Text);

            double valorGorjeta = valorRefeicao * (PorcentagemGorjeta / 100);
            double valorTotal = valorRefeicao + valorGorjeta;
            double valorPorPessoa = valorTotal / qtdPessoas;

            GorjetaEntry.Text = GorjetaEntry.ToString();
            ValoTotalContaEntry.Text = valorTotal.ToString();
            ValorTotalPessoaEntry.Text = valorPorPessoa.ToString();
        }
        


            
        }
}
