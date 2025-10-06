using System;

namespace Lab
{
    internal class Captain : Seaman
    {
        public int ShipsCommanded { get; set; } // Количество судов, которыми командовал
        public string CertificationLevel { get; set; } // Уровень сертификации (например, международный)
        public Captain(string name, int age, int shipsCommanded, string certificationLevel) : base(name, age) // Вызов конструктора базового класса
        {
            ShipsCommanded = shipsCommanded;
            CertificationLevel = certificationLevel;
        }
    }
}
