using MauiAppHotel.Models;

namespace MauiAppHotel.Views
{
    [QueryProperty(nameof(Hospedagem), "hospedagem")]
    public partial class HospedagemContratada : ContentPage
    {
        private Hospedagem _hospedagem;

        public Hospedagem Hospedagem
        {
            get => _hospedagem;
            set
            {
                _hospedagem = value;
                BindingContext = _hospedagem;
            }
        }

        public HospedagemContratada()
        {
            InitializeComponent();
        }

        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(".."); // volta para a tela anterior
        }
    }
}
