using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_wpf.lab4
{
    public static class MaintenanceAnalyze
    {
        public static double TotalWeightNeedingService(List<Tool> tools)
        {
            return tools.Where(t => t.RequiresService).Sum(t => t.Weight);
        }
    }
}
