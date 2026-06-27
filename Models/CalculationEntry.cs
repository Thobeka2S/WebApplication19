using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication19.Models
{
    public class CalculationEntry
    {
        public string Expression { get; set; }
        public string Result { get; set; }
        public DateTime Timestamp { get; set; }
        public string Mode { get; set; }
        public string AngleUnit { get; set; }

        public CalculationEntry()
        {
            Timestamp = DateTime.Now;
        }
    }
}