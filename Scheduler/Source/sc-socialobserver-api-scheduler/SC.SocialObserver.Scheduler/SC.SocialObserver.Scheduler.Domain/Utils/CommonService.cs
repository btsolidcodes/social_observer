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

        private const string BotToken = "";
        private const string ChatId = "@SCSocialObserverBSB";

        private TelegramBotClient botClient;

        /// <summary>
        /// The <see cref="CommonService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        public CommonService(Lazy<IBaseUnitOfWork> baseUnitOfWork)
        {
            BusinessErrorMessages.Culture = CultureInfo.CurrentCulture;
            BusinessInfoMessages.Culture = CultureInfo.CurrentCulture;

            _baseUnitOfWork = baseUnitOfWork ?? throw new ArgumentNullException(nameof(baseUnitOfWork));

            if (botClient == null)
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
                botClient = new TelegramBotClient(BotToken);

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
                Console.WriteLine($"SetUpClient - Exception: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// The method that sends the alerts to the Telegram Group.
        /// </summary>
        public async Task SendAlert(string message)
        {
            string infoMessage = string.Empty;

            if (CultureInfo.CurrentCulture.Name == "pt-BR")
                infoMessage = "SC.SocialObserver Scheduler realizou uma ação";
            else
                infoMessage = "SC.SocialObserver Scheduler performed an action";

            StringBuilder sbMessage = new();
            sbMessage.AppendLine($"ℹ️ℹ️ℹ️ {infoMessage} ℹ️ℹ️ℹ️");
            sbMessage.AppendLine();
            sbMessage.AppendLine($"→ {message}");

            await botClient.SendMessage(ChatId, message);
        }

        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        public void Dispose()
        {
            User userGroup = botClient.GetMe().GetAwaiter().GetResult();

            botClient.Close();

            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            if (CultureInfo.CurrentCulture.Name == "pt-BR")
                Console.WriteLine($"Bot encerrado: @{userGroup.Username}");
            else
                Console.WriteLine($"Closed bot: @{userGroup.Username}");

            _baseUnitOfWork.Value.Dispose();
        }
    }
}
