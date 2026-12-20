using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace SC.SocialObserver.Scheduler.Service.Utils
{
    /// <summary>
    /// The class that gathers the methods for sending alerts after monitoring the application.
    /// </summary>
    public class AlertMonitor
    {
        private const string BotToken = "";
        private const string ChatId = "@SCSocialObserverBSB";

        private TelegramBotClient botClient;

        /// <summary>
        /// The method for starting the Alert Monitor.
        /// </summary>
        public void StartAlertMonitor()
        {
            SetUpClient();
        }

        private void SetUpClient()
        {
            try
            {
                botClient = new TelegramBotClient(BotToken);

                User userGroup = botClient.GetMe().GetAwaiter().GetResult();

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Bot iniciado: @{userGroup.Username}");

                OnStart().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SetUpClient - Exception: {ex.Message}");
                throw;
            }
        }

        private async Task OnStart()
        {
            try
            {
                string message = string.Empty;

                if (CultureInfo.CurrentCulture.Name == "pt-BR")
                    message = "A aplicação SC.SocialObserver Scheduler foi iniciada.";
                else
                    message = "The SC.SocialObserver Scheduler application has started.";

                string directory = Directory.GetCurrentDirectory();
                directory += "\\wwwroot\\Image\\01.png";
                byte[] imagemBytes = File.ReadAllBytes(directory);
                using (var stream = new MemoryStream(imagemBytes))
                {
                    var inputFile = InputFile.FromStream(stream, directory);

                    await botClient.SendPhoto(
                        chatId: ChatId,
                        photo: inputFile,
                        caption: message
                    );
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// The method that sends the alerts to the Telegram Group.
        /// </summary>
        public async Task SendAlert(Exception ex)
        {
            string alertMessage = string.Empty;
            string exceptionMessage = string.Empty;

            if (CultureInfo.CurrentCulture.Name == "pt-BR")
            {
                alertMessage = "Falha no SC.SocialObserver Scheduler";
                exceptionMessage = "Exceção:";
            }
            else
            {
                alertMessage = "SC.SocialObserver Scheduler failed";
                exceptionMessage = "Exception:";
            }

            StringBuilder sbMessage = new();
            sbMessage.AppendLine($"⚠️⚠️⚠️ {alertMessage} ⚠️⚠️⚠️");
            sbMessage.AppendLine();
            sbMessage.AppendLine($"→ {exceptionMessage} {ex.Message}");
            string message = sbMessage.ToString();

            await botClient.SendMessage(ChatId, message);
        }
    }
}
