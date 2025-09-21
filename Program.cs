using System.Threading.Channels;

namespace lab3class
{
    internal class Program
    { //    enum DayOfWeek
      //    {
      //        Monday,
      //        Tuesday,
      //        Wednesday,
      //        Thursday,
      //        Friday,
      //        Saturday,
      //        Sunday
      //    }
        //enum Hero { воин, маг, вор }
        //enum TimeOfDay { Утро, День, Вечер, Ночь }

        static void Main(string[] args)
        {
            //    for (int i = 1; i < 10; i++)
            //    {
            //        Console.WriteLine(i);
            //    }

            //int i = 1;
            //for(; ; )
            //{
            //    Console.WriteLine($"i={i}");
            //    i++;
            //}

            //    int sum = 0;
            //    for (int i = 1; i <= 10; i++)
            //    {
            //        sum += i;
            //        Console.WriteLine(sum);

            //        int i = 10;
            //        do
            //        {
            //            Console.WriteLine(l);
            //            i--;
            //        }
            //        while (i > 0);
            //    }

            //int i = 10;
            //while (i > 0)
            //{
            //    Console.WriteLine(i);
            //    i--;
            //}

            //string a = "hello";
            //foreach(char s in a) { 
            //    Console.WriteLine(s); 
            //}

            //for (int i = 1; i < 10; i++)
            //{
            //    for (int j = 1; j < 10; j++)
            //    {
            //      Console.Write($"{i*j}\t");
            //     }
            //     Console.WriteLine();
            //}

            //Console.WriteLine();
            //for (int i = 0; i < 10; i++)
            //{
            //    if (i == 5) break;
            //    Console.WriteLine(i);
            //}

            //for (int i = 0; i < 1; i+=0)
            //{
            //    string a = Console.ReadLine();
            //    Console.WriteLine(a);
            //}

            //string? input;
            //Console.WriteLine("Добро пожаловать в эхо-чат. напиши что-нибудь(или выход для заверщения");
            //while (true) {
            //    Console.WriteLine("> ");
            //    input = Console.ReadLine();
            //    if (input == null)
            //    {
            //        continue;
            //    }
            //    if (input.ToLower()=="выход")
            //    {
            //        Console.WriteLine("до встречи");
            //        break;
            //    }
            //    Console.WriteLine(input);


            //DayOfWeek today= DayOfWeek.Monday;
            //Console.WriteLine(today);


//            var times = Enum.GetValues(typeof(TimeOfDay));
//            var heroes = Enum.GetValues(typeof(Hero));
//            for (int i = 0; i < times.Length; i++)
//            {
//                TimeOfDay time = (TimeOfDay)times.GetValue(i);
//                Console.WriteLine($"Время сейчас {time}");
//                for (int j = 0; j < heroes.Length; j++)
//                {
//                    Hero h = (Hero)heroes.GetValue(j);
//                    Console.Write($"{h} - ");
//                    switch (time)
//                    {
//                        case TimeOfDay.Утро:
//                            Console.WriteLine(h switch
//                            {
//                                Hero.воин => "тренировка",
//                                Hero.маг => "изучает",
//                                Hero.вор => "прячется",
//                                _ => ""
//                            });
//                            break;
//                        case TimeOfDay.Вечер:
//                            Console.WriteLine(h switch
//                            {
//                                Hero.воин => "ест",
//                                Hero.маг => "создает",
//                                Hero.вор => "планирует",
//                                _ => ""
//                            });
//                            break;
//                        case TimeOfDay.Ночь:
//                            Console.WriteLine(h switch
//                            {
//                                Hero.воин => "спит",
//                                Hero.маг => "медитирует",
//                                Hero.вор => "ворует",
//                                _ => ""
//                            });
//                            break;



//                    }

//                }
//            }
//        }
//    }
//}


            



