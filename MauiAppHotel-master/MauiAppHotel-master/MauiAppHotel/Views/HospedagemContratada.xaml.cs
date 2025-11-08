namespace MauiAppHotel.Views;

public partial class HospedagemContratada : ContentPage
{
    public HospedagemContratada()
    {
        InitializeComponent();
    }

    // --- NOVO MÉTODO PARA O BOTÃO "FINALIZAR CONTRATAÇÃO" ---
    private async void OnFinalizarContratacaoClicked(object sender, EventArgs e)
    {
        // Navega para a nova tela de pagamento
        await Navigation.PushAsync(new PagamentoFinalizado());
    }
    // --------------------------------------------------------
}