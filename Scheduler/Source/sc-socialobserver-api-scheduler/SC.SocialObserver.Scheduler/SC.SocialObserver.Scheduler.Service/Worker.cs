using Microsoft.Extensions.Configuration;
﻿using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SC.SocialObserver.Scheduler.Application.Interface.AppService.Admin;
using SC.SocialObserver.Scheduler.Service.Utils;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SC.SocialObserver.Scheduler.Service
{
    /// <summary>
    /// The class that inherits the hosted service and allows the implementation of the background services on the application.
    /// </summary>
    public class Worker : IHostedService
    {
        private readonly IHostApplicationLifetime _appLifeTime;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<Worker> _logger;

        private Timer _timer;
        private int count = 0;
        private string Culture;
        private string UserName;
        private string Password;
        private bool AccessGranted;
        private AlertMonitor AlertMonitor;

        /// <summary>
        /// The <see cref="Worker"/>'s constructor.
        /// </summary>
        /// <param name="serviceProvider">The interface surface of the service provider for access across multiple classes.</param>
        /// <param name="scopeFactory">The interface surface of the <see cref="IServiceScopeFactory"/> registered service for distributed access across other services/classes.</param>
        public Worker(IServiceProvider serviceProvider, IServiceScopeFactory scopeFactory)
        {
            _appLifeTime = serviceProvider.GetRequiredService<IHostApplicationLifetime>();
            _scopeFactory = scopeFactory;
            _logger = serviceProvider.GetRequiredService<ILogger<Worker>>();
            AlertMonitor = new(serviceProvider.GetRequiredService<IConfiguration>());
        }

        /// <summary>
        /// The starting method of the application.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel this action.</param>
        /// <returns>A <see cref="Task"/> for the result of the process.</returns>
        public Task StartAsync(CancellationToken cancellationToken)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("SC.SocialObserver Scheduler está iniciando.");

            _appLifeTime.ApplicationStarted.Register(OnStarted);
            _appLifeTime.ApplicationStopping.Register(OnStopping);

            return Task.CompletedTask;
        }

        /// <summary>
        /// The action that is called when the app has started completely.
        /// </summary>
        private void OnStarted()
        {
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.OutputEncoding = Encoding.Default;
            Console.WriteLine("SC.SocialObserver Scheduler foi iniciado.");

            while (!AccessGranted)
            {
                AlertMonitor.StartAlertMonitor();

                Culture = Menu.SelectCulture();
                UserName = Menu.EnterUserName();
                Password = Menu.EnterPassword();
                AccessGranted = PerformLoginAsync(UserName, Password).GetAwaiter().GetResult();
            }

            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Green;
            if (Culture == "pt-BR")
                Console.WriteLine("Acesso concedido. Os processos serão iniciados agora.");
            else
                Console.WriteLine("Access granted. The processes will start now.");

            _timer = new Timer(RunProcesses, null, TimeSpan.Zero, TimeSpan.FromHours(1));

            while (Console.ReadLine() != "Quit")
                Console.ReadLine();

            StopApp().GetAwaiter().GetResult();
        }

        /// <summary>
        /// The method for calling the stop of the application.
        /// </summary>
        /// <returns>A <see cref="Task"/> for the result of the process.</returns>
        public async Task StopApp()
        {
            await Task.Delay(1500);
            _appLifeTime.StopApplication();
        }

        /// <summary>
        /// The method that is called when the application is stopping.
        /// </summary>
        private void OnStopping()
        {
            Console.WriteLine("SC.SocialObserver Scheduler is stopping.");
        }

        /// <summary>
        /// The stopping method of the application.
        /// </summary>
        /// <param name="cancellationToken">The token used to cancel this action.</param>
        /// <returns>A <see cref="Task"/> for the result of the process.</returns>
        public Task StopAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("SC.SocialObserver Scheduler's stopped.");

            return Task.CompletedTask;
        }

        /// <summary>
        /// The method for performing the account login.
        /// </summary>
        /// <param name="userName">The user's username.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>A <see cref="Task{Result}"/> of <see cref="bool"/> type for the completion of the process.</returns>
        private async Task<bool> PerformLoginAsync(string userName, string password)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                IAccountAppService accountAppService = scope.ServiceProvider.GetRequiredService<IAccountAppService>();

                return await accountAppService.PerformLoginAsync(userName, password);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                _logger.LogError(ex.Message);
                await Task.Delay(5);

                return false;
            }
        }

        /// <summary>
        /// The method that triggers the execution of the SC.SocialObserver processes.
        /// </summary>
        /// <param name="state">The state of the process.</param>
        private void RunProcesses(object state)
        {
            try
            {
                DateTime dateNow = DateTime.Now;

                if (dateNow.Hour == 8 || dateNow.Hour == 14 || dateNow.Hour == 20 || dateNow.Hour == 10)
                {
                    using var scope = _scopeFactory.CreateScope();
                    IRunnerAppService runnerAppService = scope.ServiceProvider.GetRequiredService<IRunnerAppService>();

                    runnerAppService.RunSCSocialObserverInstagramProcesses(dateNow).GetAwaiter().GetResult();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                _logger.LogError(ex.Message);
                AlertMonitor.SendAlert(ex).GetAwaiter().GetResult();
            }
        }
    }
}
