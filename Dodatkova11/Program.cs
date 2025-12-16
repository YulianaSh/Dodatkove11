using System;

namespace AnimalEventsConsole
{
    class Program
    {
        // Клас, що представляє тварину
        public class Animal
        {
            public string Name { get; set; }         // Кличка тварини
            public int CurrentSpeed { get; set; }    // Поточна швидкість (км/год)
            public int MaxSpeed { get; set; }        // Максимальна швидкість
            public int Fatigue { get; set; }         // Рівень втоми (0–100)
            private bool isAsleep;                   // Чи заснула тварина

            // Статичне поле — загальна відстань, пройдена всіма тваринами
            public static double TotalDistance { get; private set; } = 0;

            // Конструктори
            public Animal()
            {
                MaxSpeed = 30;
                Fatigue = 0;
            }

            public Animal(string name, int maxSpeed, int currentSpeed)
            {
                Name = name;
                MaxSpeed = maxSpeed;
                CurrentSpeed = currentSpeed;
                Fatigue = 0;
            }

            // Делегат для обробки подій
            public delegate void AnimalEventHandler(string message);

            // Список обробників (делегатів)
            private AnimalEventHandler eventHandlers;

            // Метод для реєстрації обробника події
            public void RegisterHandler(AnimalEventHandler handler)
            {
                eventHandlers += handler;
            }

            // Метод прискорення (біг)
            public void Run(int speedIncrease)
            {
                if (isAsleep)
                {
                    if (eventHandlers != null)
                        eventHandlers($"Собачка {Name} спить і не може бігти...");
                    return;
                }

                // За 10 хвилин (0.1667 години) тварина проходить відстань
                TotalDistance += CurrentSpeed * 0.1667;

                CurrentSpeed += speedIncrease;
                Fatigue += speedIncrease * 2; // Втома росте швидше при прискоренні

                // Перевірка на критичну втому
                if (Fatigue >= 100)
                {
                    isAsleep = true;
                    CurrentSpeed = 0;
                    if (eventHandlers != null)
                        eventHandlers($"Собачка {Name} дуже втомилася і заснула!");
                    return;
                }

                // Попередження про наближення до межі втоми
                if (Fatigue >= 80 && eventHandlers != null)
                {
                    eventHandlers($"Увага! {Name} дуже втомлений! Рівень втоми: {Fatigue}");
                }
                else if (eventHandlers != null)
                {
                    eventHandlers($"{Name}: біжить зі швидкістю {CurrentSpeed} км/год. Втома: {Fatigue}");
                }

                // Додаткова інформація про загальну відстань
                if (eventHandlers != null)
                {
                    eventHandlers($"Загальна пройдена відстань: {TotalDistance:F1} км");
                }
            }
        }

        // Перший обробник — виводить основні повідомлення про стан тварини
        static void OnAnimalEvent_Basic(string msg)
        {
            Console.WriteLine("→ " + msg);
        }

        // Другий обробник — додатково підкреслює відстань
        static void OnAnimalEvent_Distance(string msg)
        {
            if (msg.Contains("Загальна пройдена відстань"))
            {
                Console.WriteLine("*** " + msg + " ***");
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Створюємо тварину
            Animal fox = new Animal("Рейчик", 40, 10);

            // Реєструємо обробники подій
            fox.RegisterHandler(OnAnimalEvent_Basic);
            fox.RegisterHandler(OnAnimalEvent_Distance);

            // Початкове повідомлення
            Console.WriteLine($"Починаємо біг з собачкою: {fox.Name}\n");

            // Симулюємо біг (прискорюємо 12 разів)
            for (int i = 0; i < 12; i++)
            {
                fox.Run(5); // Прискорюємося на 5 км/год
                Console.WriteLine(); // Порожній рядок для розділення
            }

            Console.WriteLine("\nБіг завершено.");
            Console.ReadKey();
        }
    }
}