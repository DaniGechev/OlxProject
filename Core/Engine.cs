using olx.DTOs;
using olx.Services;
using System;

namespace olx.Core
{
    public class Engine
    {
        private readonly AdService adService;

        public Engine()
        {
            this.adService = new AdService();
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- OLX МЕНЮ ---");
                Console.WriteLine("1. Списък на всички обяви");
                Console.WriteLine("2. Добави нова обява");
                Console.WriteLine("3. Изход");
                Console.Write("Избор: ");

                string input = Console.ReadLine();

                if (input == "1")
                {
                    ShowAllAds();
                }
                else if (input == "2")
                {
                    AddNewAd();
                }
                else if (input == "3")
                {
                    break;
                }
            }
        }

        private void ShowAllAds()
        {
            var ads = adService.GetAllAds();
            Console.WriteLine("\n--- ВСИЧКИ ОБЯВИ ---");
            foreach (var ad in ads)
            {
                Console.WriteLine($"ID: {ad.Id} | {ad.Title} - {ad.Price} лв.");
                Console.WriteLine($"Описание: {ad.Description}");
                Console.WriteLine("--------------------");
            }
            Console.WriteLine("\nНатисни клавиш за връщане...");
            Console.ReadKey();
        }

        private void AddNewAd()
        {
            Console.Write("Заглавие: ");
            string title = Console.ReadLine();
            Console.Write("Описание: ");
            string description = Console.ReadLine();
            Console.Write("Цена: ");
            decimal price = decimal.Parse(Console.ReadLine());

            var dto = new AddDto
            {
                Title = title,
                Description = description,
                Price = price
            };

            adService.AddAd(dto);
            Console.WriteLine("Готово! Натисни клавиш...");
            Console.ReadKey();
        }
    }
}