using System;
using Microsoft.Maui.Controls;

namespace MauiAppHotel.Views
{
    public partial class ContratacaoHospedagem : ContentPage
    {
        public ContratacaoHospedagem()
        {
            InitializeComponent();
        }

        // --- NOVO MÉTODO PARA O BOTÃO "AVANÇAR" ---
        private async void OnAvancarClicked(object sender, EventArgs e)
        {
            // O Navigation.PushAsync abre a nova página (HospedagemContratada)
            // e adiciona um botão "voltar" automático na barra de navegação.
            await Navigation.PushAsync(new HospedagemContratada());
        }
        // ------------------------------------------

        private async void OnSobreClicked(object sender, EventArgs e)
        {
            await DisplayAlert(
                "Sobre",
                "App modificado por Fabiano Pereira em 08 de novembro de 2025",
                "OK");

        }
    }
}