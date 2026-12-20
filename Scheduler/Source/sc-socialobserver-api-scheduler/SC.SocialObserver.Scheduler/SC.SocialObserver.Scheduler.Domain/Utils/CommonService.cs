using Microsoft.Extensions.Configuration;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using SC.SocialObserver.Scheduler.Domain.Properties;
using System;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace SC.SocialObserver.Scheduler.Domain.Utils
{
    /// <summary>
    /// The class for gathering common business rules methods/processes.
    /// </summary>
    public class CommonService
    {
        internal readonly Lazy<IBaseUnitOfWork> _baseUnitOfWork;

        private readonly string _botToken;
        private readonly string _chatId;
        private TelegramBotClient botClient;

        /// <summary>
        /// The <see cref="CommonService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="configuration">Scheduler settings, including the optional Telegram information bot.</param>
        public CommonService(Lazy<IBaseUnitOfWork> baseUnitOfWork, IConfiguration configuration)
        {
            BusinessErrorMessages.Culture = CultureInfo.CurrentCulture;
            BusinessInfoMessages.Culture = CultureInfo.CurrentCulture;

            _baseUnitOfWork = baseUnitOfWork ?? throw new ArgumentNullException(nameof(baseUnitOfWork));

            ArgumentNullException.ThrowIfNull(configuration);
            _botToken = configuration["Telegram:InfoBotToken"];
            _chatId = configuration["Telegram:ChatId"];

            if (!string.IsNullOrWhiteSpace(_botToken) && !string.IsNullOrWhiteSpace(_chatId))
                StartInfoMonitor();
        }

        /// <summary>
        /// The method that starts the Info Monitor.
        /// </summary>
        private void StartInfoMonitor()
        {
            SetUpClient();
        }

        /// <summary>
        /// The method that sets up the client for the Info Monitor.
        /// </summary>
        private void SetUpClient()
        {
            try
            {
                botClient = new TelegramBotClient(_botToken);

                User userGroup = botClient.GetMe().GetAwaiter().GetResult();

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                if (CultureInfo.CurrentCulture.Name == "pt-BR")
                    Console.WriteLine($"Bot iniciado: @{userGroup.Username}");
                else
                    Console.WriteLine($"Started bot: @{userGroup.Username}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SetUpClient - Exception: {ex.Message.Replace(_botToken, "[redacted]")}");
                throw;
            }
        }

        /// <summary>
        /// The method that sends the alerts to the Telegram Group.
        /// </summary>
        public async Task SendAlert(string message)
        {
            if (botClient == null)
                return;

            string infoMessage = string.Empty;

            if (CultureInfo.CurrentCulture.Name == "pt-BR")
                infoMessage = "SC.SocialObserver Scheduler realizou uma ação";
            else
                infoMessage = "SC.SocialObserver Scheduler performed an action";

            StringBuilder sbMessage = new();
            sbMessage.AppendLine($"ℹ️ℹ️ℹ️ {infoMessage} ℹ️ℹ️ℹ️");
            sbMessage.AppendLine();
            sbMessage.AppendLine($"→ {message}");

            await botClient.SendMessage(_chatId, message);
        }

        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        public void Dispose()
        {
            if (botClient != null)
            {
                User userGroup = botClient.GetMe().GetAwaiter().GetResult();

                botClient.Close();

                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.Green;
                if (CultureInfo.CurrentCulture.Name == "pt-BR")
                    Console.WriteLine($"Bot encerrado: @{userGroup.Username}");
                else
                    Console.WriteLine($"Closed bot: @{userGroup.Username}");
            }

            _baseUnitOfWork.Value.Dispose();
        }
    }
}
