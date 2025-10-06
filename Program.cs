// See https://aka.ms/new-console-template for more information
using System;

namespace Lab
{
    internal class Program
    {
        public static List<Sea> seas = new List<Sea>();
        public static List<Sailor> sailors = new List<Sailor>();
        public static List<Captain> captains = new List<Captain>();
        public static string MSea(List<Sea> value)
        {
            string val = "";
            foreach (var item in value)
            {
                val += $"{item.Name}, {item.Deep}, {item.Sault};";
            }
            return val;
        }
        public static void NewSea()
        {
            Console.WriteLine("Введите название моря:");
            string nameSea = Console.ReadLine();

            Console.WriteLine("Введите глубину моря:");
            double deepSea = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите соленость моря:");
            double saulSea = Convert.ToDouble(Console.ReadLine());

            seas.Add(new Sea { Name = nameSea, Deep = deepSea, Sault = saulSea });
        }
        public static void SaveDataToFile()
        {
            using (StreamWriter writer = new StreamWriter("list.txt"))
                    {
                        writer.WriteLine($"Seas: {MSea(seas)}");
                        writer.WriteLine($"Sailor: {MSailor(sailors)}");
                        writer.WriteLine($"Sailor: {MCaptains(captains)}");
                    }
        }
        public static void NewSailor()
        {
            Console.WriteLine("Введите имя моряка:");
            string nameSailor = Console.ReadLine();

            Console.WriteLine("Введите стаж работы моряка:");
            int exSailor = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите специализацию моряка:");
            string specSailor = Console.ReadLine();

            Console.WriteLine("Имеет ли море сертификаты на работу?(1-да/0-нет)");
            bool cirSailor = Console.ReadLine() == "1";

            sailors.Add(new Sailor(nameSailor, exSailor, specSailor, cirSailor));
        }
        public static void NewCaptain()
        {
            Console.WriteLine("Введите имя капитана:");
            string nameCaptain = Console.ReadLine();

            Console.WriteLine("Введите стаж работы капитана:");
            int exCaptain = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите кол-во судов капитана:");
            int shipsCaptain = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Уровень сертификации");
            string cirLevelCaptain = Console.ReadLine();

            captains.Add(new Captain(nameCaptain, exCaptain, shipsCaptain, cirLevelCaptain));
        }
        public static string MSailor(List<Sailor> value)
        {
            string val = "";
            foreach (var item in value)
            {
                val += $"{item.Name}, {item.Experience}, {item.Specialization}, {item.IsCertified};";
            }
            return val;
        }
        public static string MCaptains(List<Captain> value) {
            string val = "";
            foreach (var item in value) {
                val += $"{item.Name}, {item.Experience}, {item.ShipsCommanded}, {item.CertificationLevel};";
            }
            return val;
        }
        public static void PrintDataFromFile()
        {
            foreach (var item in File.ReadLines("list.txt"))
            {
                string[] parts = item.Split(':');
                if (parts.Length == 2)
                {
                    Console.WriteLine($"{parts[0]}: {parts[1]}");
                }
            }
        }
        public static void MainProcess()
        {
            while (true)
            {
                Console.WriteLine("Чтобы загрузить информацию о море, нажмите 1\n Чтобы загрузить информацию о моряке, нажмите 2\nЧтобы загрузить информацию о капитане, нажмите 3\nЧтобы сохранить данные, нажмите 4 \n Чтобы получить данные из файла и вывести на экран, нажмите 5");
                string val = Console.ReadLine();
                if (val == "1")
                {
                    NewSea();
                }
                else if (val == "2")
                {
                    NewSailor();
                }
                else if (val == "3")
                {
                    NewCaptain();
                }
                else if (val == "4")
                {
                    SaveDataToFile();
                }
                else if (val == "5")
                {
                    PrintDataFromFile();
                }

                else
                {
                    break;
                }
            }
        }
        static void Main(string[] args)
        {
            MainProcess();
        }
    }
}
