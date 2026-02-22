using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerSimulator_Library.Models
{
    public class PSU : Component
    {
        public int PowerOutputWatt { get; set; } 
        public string EfficiencyRating { get; set; } 
        public bool IsModular { get; set; }
        public string FormFactor { get; set; } 

      

    }
}