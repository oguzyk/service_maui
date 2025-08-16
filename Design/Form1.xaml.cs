using Case.Services;
using Grpc.Core;
using GrpcServerSample;
using Microsoft.Maui.Controls;
using Microsoft.UI.Xaml;

namespace Case
{
    public partial class MainPage : ContentPage
    {
        private Server _server = null;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnStartServer_Click(object sender, EventArgs e)
        {
            if (_server != null)
            {
                await DisplayAlert("Uyarý", "Server zaten baþlatýlmýþ", "Tamam");
                return;
            }

            if (!int.TryParse(txPort.Text, out int port))
            {
                await DisplayAlert("Hata", "Port bilgisi sayý olmalýdýr", "Tamam");
                return;
            }

            GrpcHelper.Port = port;
            _server = new Server
            {
                Services = { NotificationProto.BindService(new NotificationService()) },
                Ports = { new ServerPort("localhost", port, ServerCredentials.Insecure) }
            };

            _server.Start();
            await DisplayAlert("Bilgi", $"Server {port} portunda baþlatýldý", "Tamam");
        }

        private async void btnStopServer_Click(object sender, EventArgs e)
        {
            if (_server == null)
            {
                await DisplayAlert("Uyarý", "Server zaten durdurulmuþ", "Tamam");
                return;
            }

            await _server.ShutdownAsync();
            _server = null;
            await DisplayAlert("Bilgi", "Server durduruldu", "Tamam");
        }

        private async void btnAnswer_Click(object sender, EventArgs e)
        {
            if (_server == null)
            {
                await DisplayAlert("Uyarý", "Önce Serveri çalýþtýrmalýsýnýz", "Tamam");
                return;
            }

            await Navigation.PushAsync(new AnswerPage());
        }
    }
}