using Cupid.Shared.Models;
using Microsoft.AspNetCore.SignalR;
using Server.Hubs;
using Server.Services;

namespace Server.BackgroundServices
{
    public class CupidBackgroundService : BackgroundService
    {
        private readonly CupidService _cupidService;

        private readonly IHubContext<CupidHub> _hubContext;

        public CupidBackgroundService(
            CupidService cupidService,
            IHubContext<CupidHub> hubContext
        )
        {
            _cupidService = cupidService;
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken
        )
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await SendLoveLetters();

                await Task.Delay(
                    TimeSpan.FromMinutes(1),
                    stoppingToken
                );
            }
        }

        private async Task SendLoveLetters()
        {
            List<Person> persons = _cupidService.GetAllPersons();

            foreach (Person receiver in persons)
            {
                if (receiver.HasPendingLetter)
                {
                    continue;
                }

                Person? sender = _cupidService.FindBestMatch(receiver);

                if (sender is null)
                {
                    continue;
                }

                LoveLetter letter = _cupidService.CreateLoveLetter(sender);

                await _hubContext
                    .Clients
                    .Client(receiver.ConnectionId)
                    .SendAsync(
                     "ReceiveLoveLetter",
                     
                     letter
                     );

                Console.WriteLine( $"Korisnik {sender.Username} poslao pismo {receiver.Username}");

                receiver.HasPendingLetter = true;
            }
        }
    }
}