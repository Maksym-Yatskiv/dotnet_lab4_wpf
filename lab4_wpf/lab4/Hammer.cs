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
            ServiceLife = Math.Max(ServiceLife, 12);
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
    }
}