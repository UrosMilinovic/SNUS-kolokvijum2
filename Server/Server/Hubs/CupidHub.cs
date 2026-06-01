using Cupid.Shared.Models;
using Microsoft.AspNetCore.SignalR;
using Server.Services;

namespace Server.Hubs
{
    public class CupidHub : Hub
    {
        private readonly CupidService _cupidService;

        public CupidHub(CupidService cupidService)
        {
            _cupidService = cupidService;
        }

        public async Task InitSinglePerson(Person person)
        {
            person.ConnectionId = Context.ConnectionId;

            bool added = _cupidService.AddPerson(person);

            if (!added)
            {
                await Clients.Caller.SendAsync(
                    "ReceiveSystemMessage",
                    "Korisnicko ime vec postoji."
                );

                return;
            }

            await Clients.Caller.SendAsync(
                "ReceiveSystemMessage",
                $"Uspeno ste se registrovali {person.Username}!"
            );
        }

        public async Task ConfirmLetter()
        {
            bool success =
                _cupidService.ConfirmLetter(
                    Context.ConnectionId
                );

            await Clients.Caller.SendAsync(
                "ReceiveSystemMessage",
                success
                    ? "Potvrdjeno primanje pisma."
                    : "Potvrda nije uspela."
            );
        }
        public async Task BlockUser(
      string blockedUsername
  )
        {
            bool success =
                _cupidService.BlockUser(
                    Context.ConnectionId,
                    blockedUsername
                );

            await Clients.Caller.SendAsync(
                "ReceiveSystemMessage",
                success
                    ? $"{blockedUsername} uspesno blokiran."
                    : "Blokiranje nije uspelo."
            );
        }

        public override async Task OnDisconnectedAsync(
    Exception? exception
)
        {
            _cupidService.RemovePerson(
                Context.ConnectionId
            );

            await base.OnDisconnectedAsync(
                exception
            );
        }
    }
}