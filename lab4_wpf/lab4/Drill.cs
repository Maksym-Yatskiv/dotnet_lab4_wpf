using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_wpf.lab4
{
    public enum ChuckType
    {
        Keyed,
        Keyless,
        SDS,
        Magnetic,
    }

    public class Drill : Tool
    {
        public string ClassName => "Drill";

        public ChuckType AdditionalInfo { get; set; }

        public Drill(ChuckType chuck, string purpuse, double weight, int serviceLife) : base(purpuse, weight, serviceLife)
        {
            AdditionalInfo = chuck;
        }

        public override void Sharpen()
        {
            ServiceLife = Math.Max(ServiceLife, 10);
        }
        public override void Use()
        {
            if (ServiceLife > 0)
                ServiceLife -= 2;
        }

        public int CalcilateDrillingSpeed()
        {
            int baseRpm;

            switch (AdditionalInfo)
            {
                case ChuckType.Keyed:
                    baseRpm = 1000;
                    break;
                case ChuckType.Keyless:
                    baseRpm = 1200;
                    break;
                case ChuckType.SDS:
                    baseRpm = 800;
                    break;
                case ChuckType.Magnetic:
                    baseRpm = 1500;
                    break;
                default:
                    baseRpm = 1000;
                    break;
            }
            return baseRpm;
        }
    }
}
