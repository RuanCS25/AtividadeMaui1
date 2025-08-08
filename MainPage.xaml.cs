using System.Collections.ObjectModel;

namespace AtividadeMaui1;

public partial class MainPage : ContentPage
{
    // Tabela de classificação do IMC
    public List<string> ImcTabela { get; } = new()
        {
            "Abaixo de 18,50 = Abaixo do Peso",
            "Entre 18,50 e 24,99 = Peso Ideal (parabéns)",
            "Entre 25 e 29,99 = Levemente acima do peso",
            "Entre 30 e 34,99 = Obesidade Grau I",
            "Entre 35 e 39,99 = Obesidade Grau II",
            "Acima de 40 = Obesidade Grau III"
        };

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    // Evento do botão para calcular o IMC
    private void OnCalcularIMCClicked(object sender, EventArgs e)
    {
        if (double.TryParse(PesoEntry.Text, out double peso) &&
            double.TryParse(AlturaEntry.Text, out double altura) &&
            peso > 0 && altura > 0)
        {
            double imc = peso / (altura * altura);
            string classificacao = ClassificarIMC(imc);

            ResultadoLabel.Text = $"IMC: {imc:F2}\nClassificação: {classificacao}";
        }
        else
        {
            ResultadoLabel.Text = "Por favor, insira valores válidos.";
        }
    }

    // Método para classificar o IMC calculado
    private string ClassificarIMC(double imc)
    {
        if (imc < 18.5)
            return "Abaixo do peso";
        else if (imc < 25)
            return "Peso normal";
        else if (imc < 30)
            return "Sobrepeso";
        else if (imc < 35)
            return "Obesidade grau I";
        else if (imc < 40)
            return "Obesidade grau II";
        else
            return "Obesidade grau III";
    }

}
