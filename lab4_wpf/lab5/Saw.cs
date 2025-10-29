using lab4_wpf.lab4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_wpf.lab5
{
    public class Saw : Tool
    {
        public string ClassName => "Saw";
        private string _bladeMaterial = "";

        public string AdditionalInfo
        {
            get => _bladeMaterial;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Матеріал ручки не може бути пустим");
                _bladeMaterial = value;
            }
        }

        public Saw(string bladeMaterial, string purpuse, double weight, int serviceLife)
            : base(purpuse, weight, serviceLife)
        {
            AdditionalInfo = bladeMaterial;
        }

        public override void Use()
        {
            if (ServiceLife > 0)
                ServiceLife -= 1;
        }

        public override void Sharpen()
        {
            if (this.Weight > 1)
            {
                this.Weight -= 0.05;
                ServiceLife = Math.Max(ServiceLife, 10);
            }
            else
                throw new InvalidOperationException("Заточення пили далі неможливе.");
        }

        public override void PerformMaintenance()
        {
            if (this.RequiresService)
            {
                this.Weight += 0.1;
                this.ServiceLife += 5;
            }
            else
                throw new InvalidOperationException("Пила ще не потребує додаткового обслуговування");
        }
    }
}
