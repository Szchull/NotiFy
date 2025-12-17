using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Opera
{
    public class TelegramSettings
    {
        
        private readonly CancellationTokenSource cts;
       
        public TelegramSettings()
        {

            

            // İptal isteği için CancellationTokenSource oluşturun
            cts = new CancellationTokenSource();
        }

        public bool IsListening;
        public bool GetlisteningDurum() => IsListening;
        public void StartListening(string Token,long chatId,string PcName)
        {
            IsListening = true;
            TelegramBotClient botClient = new TelegramBotClient(Token);
            // StartReceiving, çağrıyı bloke etmez. Alım ThreadPool üzerinde yapılır.
            ReceiverOptions receiverOptions = new ReceiverOptions()
            {
                AllowedUpdates = Array.Empty<UpdateType>()
            };

           
            botClient.StartReceiving(
                HandleUpdateAsync,
                HandlePollingErrorAsync,
                receiverOptions,
                cts.Token
            );

            // Bot bilgileri
            var me = botClient.GetMeAsync().Result;
            
             botClient.SendTextMessageAsync(chatId, $"[ NotiFy ] BİLRİDİRM SİSTEMİ   •  •  | OH DarkLooN  \n\nAKTİF OLAN PC :{PcName}\n\n TÜM KOMUTLAR İÇİN => /KOMUTLAR");
            MessageBox.Show($"@{me.Username} için dinleme başlatıldı");
        }

        public async Task SendMessage(long chatId, string messageText,string Token)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            TelegramBotClient botClient = new TelegramBotClient(Token);
            // Belirtilen sohbet ID'sine mesaj gönder
            await botClient.SendTextMessageAsync(chatId, messageText);
        }
      

        public void StopListening()
        {
            // Mesaj dinlemeyi durdur
            cts.Cancel();
        }
        

        private async Task HandleUpdateAsync(ITelegramBotClient client, Update update, CancellationToken cancellationToken)
        {
            
            if (update.Message != null && update.Message.Text != null)
            {
                // 1) Alınan mesajları aktif ettiğimde sohbet penceresindeki eski mesajları okumasın.
                var messageDate = update.Message.Date;
                if (DateTime.Now - messageDate > TimeSpan.FromSeconds(5))
                {
                   
                    await HandleReceivedMessage(update.Message);
                }
            }

            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // TelegramBotClient içindeki HttpClient'in güvenlik ayarlarını da yap
            var httpClientField = typeof(TelegramBotClient).GetField("_httpClient", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var httpClient = (HttpClient)httpClientField.GetValue(client);

            if (httpClient != null)
            {
                httpClient.DefaultRequestHeaders.ConnectionClose = false; // Opsiyonel
                httpClient.DefaultRequestHeaders.ExpectContinue = true;
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            }
        }

        private Task HandlePollingErrorAsync(ITelegramBotClient client, Exception exception, CancellationToken cancellationToken)
        {
           
            var errorMessage = exception is ApiRequestException apiRequestException
                ? $"Telegram API Hatası:\n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}"
                : exception.ToString();

            Console.WriteLine(errorMessage);
            return Task.CompletedTask;
        }

        private async Task HandleReceivedMessage(Telegram.Bot.Types.Message message)
        {         
            string messageText = message.Text;                 
            sendText = messageText;
        }
           
         public string sendText;
        public string ReceivedText() { return sendText; }
       
       
    }
}
