using lab4_wpf.lab5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_wpf.lab4
{
    public abstract class Tool : IUsable, ISharpenable, IMaintainable
    {
        public string Purpuse { get; set; }
        public double Weight { get; set; }
        public int ServiceLife { get; set; }
        public bool RequiresService
        {
            get { return ServiceLife <= 0; }
        }

        public Tool(string purpuse, double weight, int serviceLife)
        {
            if (weight <=0)
                throw new ArgumentException("Вага має бути більша за 0");
            if (serviceLife < 0)
                throw new ArgumentException("Термін придатності не може бути від'ємним");

            Purpuse = purpuse;
            Weight = weight;
            ServiceLife = serviceLife;
        }

        public abstract void Use();

        public abstract void Sharpen();

        public abstract void PerformMaintenance();
    }
}
