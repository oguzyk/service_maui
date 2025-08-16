using Grpc.Net.Client;
using GrpcServerSample;
using Microsoft.Maui.Controls;
using System.Runtime.CompilerServices;

namespace Case
{
    public partial class AnswerPage : ContentPage
    {
        private NotificationProto.NotificationProtoClient client;
        private CancellationTokenSource CancellationTokenOne;
        private CancellationTokenSource CancellationTokenTwo;

        public AnswerPage()
        {
            InitializeComponent();

            var defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 1);
            defaultInterpolatedStringHandler.AppendLiteral("http://localhost:");
            defaultInterpolatedStringHandler.AppendFormatted<int>(GrpcHelper.Port);

            this.client = new NotificationProto.NotificationProtoClient(
                GrpcChannel.ForAddress(defaultInterpolatedStringHandler.ToStringAndClear()));
        }

        private async void btnStartEmpty_Click(object sender, EventArgs e)
        {
            if (CancellationTokenOne != null && !CancellationTokenOne.IsCancellationRequested)
            {
                await DisplayAlert("Uyarý", "Ýzleme zaten baþlatýlmýþ", "Tamam");
                return;
            }

            CancellationTokenOne = new CancellationTokenSource();
            _ = StartEmptyMonitoring();
        }

        private async Task StartEmptyMonitoring()
        {
            try
            {
                using var call = client.StartEmpty(new EmptyRequest(),
                    cancellationToken: CancellationTokenOne.Token);

                await foreach (var response in call.ResponseStream.ReadAllAsync(CancellationTokenOne.Token))
                {
                    lblNotification1.Text = response.Message;
                    await AppendListBox(response.Message);
                }
            }
            catch (OperationCanceledException)
            {
                lblNotification1.Text = "Ýzleme durduruldu";
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }

        private void btnStopEmpty_Click(object sender, EventArgs e)
        {
            CancellationTokenOne?.Cancel();
            lblNotification1.Text = "Ýzleme durduruldu";
        }

        private async Task AppendListBox(string value)
        {
            if (listBox1.ItemsSource == null)
            {
                listBox1.ItemsSource = new List<string>();
            }

            var items = ((List<string>)listBox1.ItemsSource);
            items.Insert(0, value);

            // Keep only last 10 items
            if (items.Count > 10)
            {
                items.RemoveAt(10);
            }

            listBox1.ItemsSource = null;
            listBox1.ItemsSource = items;
        }

        private async void btnStartWithTitle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txValue.Text))
            {
                await DisplayAlert("Uyarý", "Deðer boþ olamaz", "Tamam");
                return;
            }

            if (CancellationTokenTwo != null && !CancellationTokenTwo.IsCancellationRequested)
            {
                await DisplayAlert("Uyarý", "Ýzleme zaten baþlatýlmýþ", "Tamam");
                return;
            }

            CancellationTokenTwo = new CancellationTokenSource();
            _ = StartWithTitleMonitoring();
        }

        private async Task StartWithTitleMonitoring()
        {
            try
            {
                var request = new TitleRequest { Title = txValue.Text };

                using var call = client.StartWithTitle(request,
                    cancellationToken: CancellationTokenTwo.Token);

                await foreach (var response in call.ResponseStream.ReadAllAsync(CancellationTokenTwo.Token))
                {
                    lblNotification2.Text = response.Message;
                    await AppendListBox(response.Message);
                }
            }
            catch (OperationCanceledException)
            {
                lblNotification2.Text = "Ýzleme durduruldu";
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", ex.Message, "Tamam");
            }
        }

        private void btnStopWithTitle_Click(object sender, EventArgs e)
        {
            CancellationTokenTwo?.Cancel();
            lblNotification2.Text = "Ýzleme durduruldu";
        }

        private async void btnCut_Click(object sender, EventArgs e)
        {
            bool isStreamOneRunning = CancellationTokenOne != null && !CancellationTokenOne.IsCancellationRequested;
            bool isStreamTwoRunning = CancellationTokenTwo != null && !CancellationTokenTwo.IsCancellationRequested;

            if (isStreamOneRunning || isStreamTwoRunning)
            {
                await DisplayAlert("Uyarý", "Lütfen önce akýþlarý durdurun!", "Tamam");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNumberInput.Text))
            {
                await DisplayAlert("Uyarý", "Lütfen bir index deðeri girin!", "Tamam");
                return;
            }

            if (!int.TryParse(txtNumberInput.Text, out int index))
            {
                await DisplayAlert("Hata", "Geçersiz index deðeri!", "Tamam");
                return;
            }

            if (index < 0 || index > 9)
            {
                await DisplayAlert("Hata", "Index deðeri 0-9 arasýnda olmalýdýr!", "Tamam");
                return;
            }

            if (listBox1.ItemsSource == null || ((List<string>)listBox1.ItemsSource).Count <= index)
            {
                await DisplayAlert("Hata", "Belirtilen index'te öðe bulunamadý!", "Tamam");
                return;
            }

            var items = (List<string>)listBox1.ItemsSource;
            items.RemoveAt(index);
            listBox1.ItemsSource = null;
            listBox1.ItemsSource = items;

            await DisplayAlert("Bilgi", $"{index}. index'teki öðe silindi.", "Tamam");
        }
    }
}