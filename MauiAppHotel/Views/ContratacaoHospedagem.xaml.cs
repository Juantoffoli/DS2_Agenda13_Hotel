using MauiAppHotel.Models;

namespace MauiAppHotel.Views
{
    public partial class ContratacaoHospedagem : ContentPage
    {
        App PropriedadesApp;

        public ContratacaoHospedagem()
        {
            InitializeComponent();

            // Carrega lista de quartos do App
            PropriedadesApp = (App)Application.Current;
            pck_quarto.ItemsSource = PropriedadesApp.lista_quartos;

            // Configura datas de Check-in e Check-out
            dtpck_checkin.MinimumDate = DateTime.Now;
            dtpck_checkin.MaximumDate = DateTime.Now.AddMonths(1);

            dtpck_checkout.MinimumDate = dtpck_checkin.Date.AddDays(1);
            dtpck_checkout.MaximumDate = dtpck_checkin.Date.AddMonths(6);

            // Evento para atualizar datas de checkout quando checkin mudar
            dtpck_checkin.DateSelected += dtpck_checkin_DateSelected;
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                Hospedagem h = new Hospedagem
                {
                    QuartoSelecionado = (Quarto)pck_quarto.SelectedItem,
                    QntAdultos = Convert.ToInt32(stp_adultos.Value),
                    QntCriancas = Convert.ToInt32(stp_criancas.Value),
                    DataCheckIn = dtpck_checkin.Date,
                    DataCheckOut = dtpck_checkout.Date,
                };

                var parametros = new Dictionary<string, object>
                {
                    { "hospedagem", h }
                };

                await Shell.Current.GoToAsync(nameof(HospedagemContratada), parametros);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }

        private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
        {
            DateTime dataSelecionada = e.NewDate;
            dtpck_checkout.MinimumDate = dataSelecionada.AddDays(1);
            dtpck_checkout.MaximumDate = dataSelecionada.AddMonths(6);
        }

        private async void OnSobreClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(SobrePage));
        }
    }
}
