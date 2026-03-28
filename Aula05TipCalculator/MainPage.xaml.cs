using System.Diagnostics;

namespace Aula05TipCalculator
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
           InitializeComponent();
        }

        private void CalcularConta_Clicked(object sender, EventArgs e)
        {
            try
            {
                double valorRefeicao = Convert.ToDouble(RefeicaoEntry.Text);
                double PorcentagemGorjeta = Convert.ToDouble(PorcentagemEntry.Text);
                int qtdPessoas = Int32.Parse(QtdPessoasEntry.Text);

                double valorGorjeta = valorRefeicao * (PorcentagemGorjeta / 100);
                double valorTotal = valorRefeicao + valorGorjeta;
                double valorPorPessoa = valorTotal / qtdPessoas;

                GorjetaEntry.Text = valorGorjeta.ToString("C");
                ValoTotalContaEntry.Text = valorTotal.ToString("C");
                ValorTotalPessoaEntry.Text = valorPorPessoa.ToString("C");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
            
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            double value = e.NewValue;
            PorcentagemEntry.Text = value.ToString();
        }
        


            
    }
}
