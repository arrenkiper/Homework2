using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.Unicode;
            Console.OutputEncoding = Encoding.Unicode;

            // 1. Запит числа від 0 до 100 та перевірка для "оцінювання"

            // P. S. Це умовно кажучи тестування яке ви пройшли
            // Воно складалося з 100 запитань та включало в себе лише два варіанти відповіді (правильне/неправильне)
            // І ви так би мовити просто кажете скільки ви отримали за це тестування
            // P. P. S. Я пишу це для розуміння мого "else"

            Console.Write("Введіть число що включно входить від 0 до 100: ");
            int userNumber = Convert.ToInt16(Console.ReadLine());

            if (0 > userNumber || 100 < userNumber)
            {  Console.WriteLine("Для продовження вам потрібно ввести число від 0 до 100"); }
            
            else
            {
                if (userNumber > 0 && userNumber < 50)
                { Console.WriteLine("Ваша оцінка - D"); }

                else if (userNumber >= 50 && userNumber < 70)
                { Console.WriteLine("Ваша оцінка - C"); }

                else if (userNumber >= 70 && userNumber < 90)
                { Console.WriteLine("Ваша оцінка - B"); }

                else if (userNumber >= 90)
                { Console.WriteLine("Ваша оцінка - A"); }

                else
                { Console.WriteLine("Ваша оцінка... - A, є питання?"); }
            } 

            // 1. Запит кількості користувачів та визначення вартості білету на кіносеанс.

            Console.Write("Введіть кількість осіб, які йдуть на сеанс: ");
            int userCount = Convert.ToInt32(Console.ReadLine());
            int totalCost = 0;

            for (int user = 1; user <= userCount; user++)
            {
                if (user == 1)
                    Console.Write("Введіть ваш вік: ");
                else
                    Console.Write($"Введіть вік {user}-ої особи: ");
                int userAge = Convert.ToInt16(Console.ReadLine());
            

                if (userAge <= 0 || userAge >= 100)
                { Console.WriteLine("Помилка"); }

                else if (userAge >= 18 && userAge <= 64)
                { Console.WriteLine("Дорослий квиток - 120 грн");
                    totalCost += 120; }

                else if (userAge <= 6 || userAge >= 65)
                { Console.WriteLine("Квиток - безкоштовний"); }

                else if (userAge >= 7 && userAge <= 12)
                { Console.WriteLine("Дитячий квиток - 50 грн");
                    totalCost += 50; }

                else
                { Console.WriteLine("Підлітковий квиток - 80 грн");
                    totalCost += 80; }
                Console.WriteLine(" ");
                Console.WriteLine("Загальна вартість ваших квитків - " + totalCost + " грн");
            } 

            // 3. Запит місяця у користувача (а саме - його номер) та назва сезону й кількості днів

            Console.Write("Введіть номер місяця: ");
            int monthNumber = Convert.ToInt16(Console.ReadLine());
            string season;

            if (monthNumber < 1 || monthNumber > 12)
            { Console.WriteLine("Введіть місяць (підказую: місяців - 12, та облік починається з 1)"); }

            else
            {

                if (monthNumber < 3 || monthNumber == 12)
                { season = "Зими"; }

                else if (monthNumber >= 3 && monthNumber < 6)
                { season = "Весни"; }

                else if (monthNumber >= 6 && monthNumber < 9)
                { season = "Літа"; }

                else
                { season = "Осені"; }

                switch (monthNumber) // 1 3 5 7 8 10 12 || 4 6 9 11 || 2
                {
                    case 1: case 3: case 5: case 7: case 8: case 10: case 12:
                        Console.WriteLine("В вашому місяці 31 день, та відноситься він до " + season);
                        break;
                    case 4: case 6: case 9: case 11:
                        Console.WriteLine("В вашому місяці 30 днів, та відноситься він до " + season);
                        break;
                    case 2:
                        Console.WriteLine("В вашому місяці 28 чи 29 днів, та відноситься він до " + season);
                        break;
                }
            }
            
            // 4. Логін та Пароль

            Console.WriteLine("Реєстрація");
            Console.Write("Введіть ваш вік: ");
            int userLoginAge = Convert.ToInt16(Console.ReadLine());
            if (userLoginAge < 18)
            { Console.WriteLine("Вибачте, але ви не можете зареєструватися на нашому сервісі"); }

            else
            {
                Console.WriteLine(" ");
                Console.Write("Введіть логін (пошту): ");
                string regLogin = Console.ReadLine();

                Console.Write("Введіть пароль: ");
                string regPassword = Console.ReadLine();

                Console.WriteLine("Ви успішно зареєстровані!");

                Console.Write("Бажаєте ввійти до аккаунту? Так/Ні: ");
                string answer = Console.ReadLine();
                if (answer == "Так" || answer == "так")
                {
                    Console.Write("Введіть ваш Логін");

                    string Login = Console.ReadLine();
                    Console.Write("Введіть ваш Пароль");
                    string Password = Console.ReadLine();

                    if (Login == regLogin && Password == regPassword)
                    { Console.WriteLine("Ви успішно ввійшли до аккаунту!"); }
                    else
                    { Console.WriteLine("Логін чи пароль неправильні"); }
                }
                else
                { Console.WriteLine("Кінець роботи"); }
            }
        }
    }
}
