
namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                string marca = txt_marca.Text;
                string modelo = txt_modelo.Text;

                if (string.IsNullOrWhiteSpace(marca) ||
                    string.IsNullOrWhiteSpace(modelo))
                {
                    await DisplayAlert("Atenção",
                        "Preencha a marca e o modelo do veículo.",
                        "OK");
                    return;
                }

                if (!decimal.TryParse(txt_etanol.Text, out decimal etanol)
                    || etanol <= 0)
                {
                    await DisplayAlert("Atenção",
                        "Informe um preço válido para o etanol.",
                        "OK");
                    return;
                }

                if (!decimal.TryParse(txt_gasolina.Text, out decimal gasolina)
                    || gasolina <= 0)
                {
                    await DisplayAlert("Atenção",
                        "Informe um preço válido para a gasolina.",
                        "OK");
                    return;
                }

                decimal percentual = (etanol / gasolina) * 100;
                decimal limite = gasolina * 0.7m;

                string msg;

                if (etanol < limite)
                {
                    msg = "O ETANOL está compensando mais!";
                }
                else if (etanol > limite)
                {
                    msg = "A GASOLINA está compensando mais!";
                }
                else
                {
                    msg = "Os dois combustíveis são equivalentes!";
                }

                await DisplayAlert("Resultado",
                    $"Veículo: {marca} {modelo}\n\n" +
                    $"Etanol: R$ {etanol:F2}\n" +
                    $"Gasolina: R$ {gasolina:F2}\n\n" +
                    $"Relação entre os preços: {percentual:F2}%\n" +
                    $"Preço de equilíbrio: R$ {limite:F2}\n\n" +
                    msg, "OK");
            }
            catch (Exception)
            {
                await DisplayAlert("Ops!",
                    "Ocorreu um erro ao realizar o cálculo.",
                    "Fechar");
            }
        }

        // Botão para limpar os campos
        private void Limpar_Clicked(object sender, EventArgs e)
        {
            txt_marca.Text = string.Empty;
            txt_modelo.Text = string.Empty;
            txt_etanol.Text = string.Empty;
            txt_gasolina.Text = string.Empty;

            txt_marca.Focus();
        }
    }
}
