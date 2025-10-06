using System;

namespace Lab
{
    internal class Sailor : Seaman
    {
        public string Specialization { get; set; } // Специализация (например, механик, радист, повар)
        public bool IsCertified { get; set; } // Есть ли сертификаты для работы
        public Sailor(string name, int age, string specialization, bool isCertified) : base(name, age) // Вызов конструктора базового класса
        {
            Specialization = specialization;
            IsCertified = isCertified;
        }
    }
}
