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
        public static string MSeaman(List<Seaman> value) {
            string val = "";
            foreach (var item in value) {
                val += $"{item.Name}, {item.Experience};";
            }
            return val;
        }
        static void Main(string[] args)
        {
            List<Sea> seas = new List<Sea>();
            List<Seaman> seamen = new List<Seaman>();
            while (true)
            {
                Console.WriteLine("Чтобы загрузить информацию о море, нажмите 1\n Чтобы загрузить информацию о моряке, нажмите 2\nЧтобы сохранить данные, нажмите 3 \n Чтобы получить данные из файла и вывести на экран, нажмите 4");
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
                    string nameSeaman = Console.ReadLine();

                    Console.WriteLine("Введите стаж работы моряка:");
                    double exSeaman = Convert.ToDouble(Console.ReadLine());

                    seamen.Add(new Seaman { Name = nameSeaman, Experience = exSeaman });
                }
                else if (val == "3")
                {
                    using (StreamWriter writer = new StreamWriter("list.txt"))
                    {
                        writer.WriteLine($"Seas: {MSea(seas)}");
                        writer.WriteLine($"Seamen: {MSeaman(seamen)}");
                    }
                }
                else if (val == "4")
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
