using Cupid.Shared.Models;
using Microsoft.AspNetCore.SignalR.Client;

namespace Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            HubConnection connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7193/cupidHub")
                .WithAutomaticReconnect()
                .Build();

            connection.On<string>(
                "ReceiveSystemMessage",
                message =>
                {
                    Console.WriteLine(message);
                });

            connection.On<LoveLetter>(
                "ReceiveLoveLetter",
                letter =>
                {
                    Console.WriteLine();
                    Console.WriteLine("=== PRIMLJENO LJUBAVNO PISMO ===");

                    Console.WriteLine($"Od: {letter.SenderUsername}");

                    Console.WriteLine($"Grad: {letter.SenderCity}");

                    Console.WriteLine($"Gosdine: {letter.SenderAge}");

                    if (letter.PhoneNumber is not null)
                    {
                        Console.WriteLine(
                            $"Broj telefona: {letter.PhoneNumber}"
                        );
                    }

                    Console.WriteLine(
                        $"Poruka: {letter.Message}"
                    );

                    Console.WriteLine("============================");
                    Console.WriteLine();
                });

            await connection.StartAsync();

            Console.WriteLine("Konektovani na server.");

            string username = ReadRequiredString("username");

            string city = ReadRequiredString("city");

            int age = ReadValidAge();

            string phoneNumber = ReadRequiredString("phone number");

            Person person = new()
            {
                Username = username,
                City = city,
                Age = age,
                PhoneNumber = phoneNumber
            };

            await connection.InvokeAsync(
                "InitSinglePerson",
                person
            );

            while (true)
            {
                string? input = Console.ReadLine();

                if (input == "/confirm")
                {
                    await connection.InvokeAsync(
                        "ConfirmLetter"
                    );
                }
                else if (
    input is not null &&
    input.StartsWith("/block")
)
                {
                    string blockedUsername =
                        input.Replace("/block", "")
                             .Trim();

                    if (string.IsNullOrWhiteSpace(blockedUsername))
                    {
                        Console.WriteLine(
                            "Morate uneti username korisnika kog blokirate."
                        );

                        continue;
                    }

                    if (
                        blockedUsername.Equals(
                            username,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    {
                        Console.WriteLine(
                            "Ne mozete blokirati sami sebe."
                        );

                        continue;
                    }

                    try
                    {
                        await connection.InvokeAsync(
                            "BlockUser",
                            blockedUsername
                        );
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(
                            $"Greska: {ex.Message}"
                        );
                    }
                }
            }
        }

        static string ReadRequiredString(string fieldName)
        {
            while (true)
            {
                Console.Write($"Enter {fieldName}: ");

                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine(
                        $"{fieldName} ne moze biti prazno."
                    );

                    continue;
                }

                return input;
            }
        }

        static int ReadValidAge()
        {
            while (true)
            {
                Console.Write("Unesite svoje godine: ");

                bool success = int.TryParse(
                    Console.ReadLine(),
                    out int age
                );

                if (!success)
                {
                    Console.WriteLine(
                        "Godine moraju biti broj."
                    );

                    continue;
                }

                if (age < 0)
                {
                    Console.WriteLine(
                        "Broj godina ne sme biti manji od 0."
                    );

                    continue;
                }

                return age;
            }
        }
    }
}