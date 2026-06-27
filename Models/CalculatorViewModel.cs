using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication19.Models
{
    public class CalculatorViewModel
    {
        public string Expression { get; set; } = "";
        public string Result { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
        public List<CalculationEntry> History { get; set; } = new List<CalculationEntry>();
        public string CurrentMode { get; set; } = "Basic";
        public string AngleUnit { get; set; } = "Degrees";

        public bool IsScientificMode => CurrentMode == "Scientific";
    }
}