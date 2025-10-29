using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_wpf.lab4
{
    public class Hammer : Tool
    {
        public string ClassName => "Hammer";
        private string _materialOfHandle = "";

        public string AdditionalInfo
        {
            get => _materialOfHandle;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Матеріал ручки не може бути пустим");
                _materialOfHandle = value;
            }
        }

        public Hammer(string materialOfHandle, string purpuse, double weight, int serviceLife) : base(purpuse, weight, serviceLife)
        {
            AdditionalInfo = materialOfHandle;
        }

        public override void Sharpen()
        {
            if (this.Weight > 1)
            {
                this.Weight -= 0.05;
                ServiceLife = Math.Max(ServiceLife, 10);
            }
            else
                throw new InvalidOperationException("Заточення молотка далі неможливе.");
        }
        public override void Use()
        {
            if (ServiceLife > 0)
            {
                ServiceLife -= 1;
            }
        }
        public string CheckForWear()
        {
            return $"Молоток: Перевірка зносу. \nТермін служби: {ServiceLife} (використань) \nЧи потребує обслуговування: {RequiresService}\n";
        }

        public override void PerformMaintenance()
        {
            if (this.RequiresService)
            {
                this.Weight += 0.1;
                this.ServiceLife += 5;
            }
            else
                throw new InvalidOperationException("Молоток ще не потребує додаткового обслуговування");
        }
    }
}