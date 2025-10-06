// See https://aka.ms/new-console-template for more information
using System;

namespace Lab
{
    internal class Seaman
    {
        public string Name { get; set; }
        public double Experience { get; set; }
        public Seaman(string name, int experience)
        {
            Name = name;
            Experience = experience;
        }
    }
}
