namespace MauiAppHotel.Views;

public partial class PagamentoFinalizado : ContentPage
{
    // Variável para armazenar o valor total final da contratação
    private double _valorTotalContratacao;

    // Construtor que recebe o valor total da tela anterior
    public PagamentoFinalizado(double valorTotal)
    {
        InitializeComponent();

        _valorTotalContratacao = valorTotal;

        // Chama o método para exibir o valor ao carregar a tela
        ExibirValorTotal();
    }

    // Construtor sem parâmetros (Necessário para o Visual Studio/XAML Preview)
    public PagamentoFinalizado() : this(0) { }

    private void ExibirValorTotal()
    {
        // Exibe o valor total na Label que nomeamos como lbl_total_final no XAML
        lbl_total_final.Text = $"Valor a Pagar: R$ {_valorTotalContratacao:N2}";
    }

    // Método conectado ao botão "Confirmar Pagamento" no XAML
    private async void OnConfirmarPagamentoClicked(object sender, EventArgs e)
    {
        // 1. Exibe a mensagem de confirmação
        await DisplayAlert(
            "Sucesso! 🎉",
            "Pagamento Confirmado. Obrigado por contratar nossos serviços!",
            "OK");

        // 2. Retorna para a tela inicial (ContratacaoHospedagem), removendo as telas do fluxo
        // (HospedagemContratada e PagamentoFinalizado) da pilha de navegação.
        await Navigation.PopToRootAsync();
    }
}