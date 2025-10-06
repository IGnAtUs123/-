// See https://aka.ms/new-console-template for more information
using System;

namespace Lab
{
    internal class Program
    {
        public static string MSea(List<Sea> value) {
            string val = "";
            foreach (var item in value) {
                val += $"{item.Name}, {item.Deep}, {item.Sault};";
            }
            return val;
        }
        public static string MSailor(List<Sailor> value) {
            string val = "";
            foreach (var item in value) {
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
        static void Main(string[] args)
        {
            List<Sea> seas = new List<Sea>();
            List<Sailor> sailors = new List<Sailor>();
            List<Captain> captains = new List<Captain>();
            while (true)
            {
                Console.WriteLine("Чтобы загрузить информацию о море, нажмите 1\n Чтобы загрузить информацию о моряке, нажмите 2\nЧтобы загрузить информацию о капитане, нажмите 3\nЧтобы сохранить данные, нажмите 4 \n Чтобы получить данные из файла и вывести на экран, нажмите 5");
                string val = Console.ReadLine();
                if (val == "1")
                {
                    Console.WriteLine("Введите название моря:");
                    string nameSea = Console.ReadLine();

                    Console.WriteLine("Введите глубину моря:");
                    double deepSea = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Введите соленость моря:");
                    double saulSea = Convert.ToDouble(Console.ReadLine());

                    seas.Add(new Sea { Name = nameSea, Deep = deepSea, Sault = saulSea });
                }
                else if (val == "2")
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
                else if (val == "3")
                {
                    Console.WriteLine("Введите имя капитана:");
                    string nameCaptain = Console.ReadLine();

                    Console.WriteLine("Введите стаж работы капитана:");
                    int exCaptain = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Введите специализацию моряка:");
                    int shipsCaptain = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Уровень сертификации");
                    string cirLevelCaptain = Console.ReadLine();

                    captains.Add(new Captain(nameCaptain, exCaptain, shipsCaptain, cirLevelCaptain));
                }
                else if (val == "4")
                {
                    using (StreamWriter writer = new StreamWriter("list.txt"))
                    {
                        writer.WriteLine($"Seas: {MSea(seas)}");
                        writer.WriteLine($"Sailor: {MSailor(sailors)}");
                        writer.WriteLine($"Sailor: {MCaptains(captains)}");
                    }
                }
                else if (val == "5")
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

                else
                {
                    break;
                }
            }
        }
    }
}
