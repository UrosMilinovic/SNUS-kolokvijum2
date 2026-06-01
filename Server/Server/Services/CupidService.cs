using Cupid.Shared.Models;
using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace Server.Services
{
    public class CupidService
    {
        private readonly ConcurrentDictionary<string, Person> _persons = new();

        private readonly string[] _messages =
        [
            "Radujem se našem susretu!",
            "Želim da se upoznamo.",
            "Nisam zainteresovan/a za upoznavanje."
        ];

        public bool AddPerson(Person person)
        {
            bool added = _persons.TryAdd(
                person.Username,
                person
            );

            if (added)
            {
                Console.WriteLine($"Korisnik {person.Username} se registrovao.");
            }

            return added;
        }

        public List<Person> GetAllPersons()
        {
            return _persons.Values.ToList();
        }

        public Person? FindBestMatch(Person receiver)
        {
            List<Person> candidates = _persons
                .Values
                .Where(p =>
                    p.Username != receiver.Username &&
                    !receiver.BlockedUsers.Contains(p.Username) &&
                    !p.BlockedUsers.Contains(receiver.Username)
                )
                .ToList();

            Person? bestMatch = null;

            int bestScore = -1;

            foreach (Person candidate in candidates)
            {
                int score = CalculateScore(
                    receiver,
                    candidate
                );

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMatch = candidate;
                }
            }

            return bestMatch;
        }

        private int CalculateScore(
            Person receiver,
            Person candidate
        )
        {
            int score = 0;

            if (receiver.City == candidate.City)
            {
                score += 30;
            }

            if (Math.Abs(receiver.Age - candidate.Age) <= 2)
            {
                score += 20;
            }

            score += GetSecureRandomNumber(0, 101);

            return score;
        }

        private static int GetSecureRandomNumber(
        int minInclusive,
        int maxExclusive)
        {
            using RNGCryptoServiceProvider rng =
                new RNGCryptoServiceProvider();

            byte[] bytes = new byte[4];

            rng.GetBytes(bytes);

            int value = Math.Abs(
                BitConverter.ToInt32(bytes, 0)
            );

            return (value % (maxExclusive - minInclusive))
                   + minInclusive;
        }

        public LoveLetter CreateLoveLetter(Person sender)
        {
            string randomMessage =
                _messages[
                    GetSecureRandomNumber(
    0,
    _messages.Length
)
                ];

            bool interested =
                randomMessage !=
                "Nisam zainteresovan/a za upoznavanje.";

            return new LoveLetter
            {
                SenderUsername = sender.Username,
                SenderCity = sender.City,
                SenderAge = sender.Age,
                PhoneNumber = interested
                    ? sender.PhoneNumber
                    : null,
                Message = randomMessage
            };
        }

        public bool ConfirmLetter(string connectionId)
        {
            Person? person = _persons
                .Values
                .FirstOrDefault(
                    p => p.ConnectionId == connectionId
                );

            if (person is null)
            {
                return false;
            }

            person.HasPendingLetter = false;

            Console.WriteLine( $"Korisnik {person.Username} je potvrdio pismo.");

            return true;
        }

        public bool RemovePerson(string connectionId)
        {
            Person? person = _persons
                .Values
                .FirstOrDefault(
                    p => p.ConnectionId == connectionId
                );

            if (person is null)
            {
                return false;
            }

            Console.WriteLine($"Korisnik {person.Username} diskonektovan.");

            return _persons.TryRemove(
                person.Username,
                out _
            );
        }

        public bool BlockUser(
            string connectionId,
            string blockedUsername
        )
        {
            Person? blocker = _persons
                .Values
                .FirstOrDefault(
                    p => p.ConnectionId == connectionId
                );

            if (blocker is null)
            {
                return false;
            }

            if (!_persons.ContainsKey(blockedUsername))
            {
                return false;
            }

            blocker.BlockedUsers.Add(
                blockedUsername
            );
            Console.WriteLine($"Korisnik {blocker.Username} je blokirao {blockedUsername}");

            return true;
        }

    }
}