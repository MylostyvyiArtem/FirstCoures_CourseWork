using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel; 
using System.Runtime.CompilerServices;

namespace ComputerSimulator_Library.Models
{
    public class RAM : Component
    {
        private int _capacityGB;
        private string _type = string.Empty;
        private int _frequencyMhz;
        private int _latencyCl;
        private int _powerConsumptionWatt;
        public int CapacityGB
        {
            get { return _capacityGB; }
            set
            {
                if (_capacityGB != value)
                {
                    _capacityGB = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Type
        {
            get { return _type; }
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged();
                }
            }
        }
        public int FrequencyMhz
        {
            get { return _frequencyMhz; }
            set
            {
                if (_frequencyMhz != value)
                {
                    _frequencyMhz = value;
                    OnPropertyChanged();
                }
            }
        }
        public int LatencyCl
        {
            get { return _latencyCl; }
            set
            {
                if (_latencyCl != value)
                {
                    _latencyCl = value;
                    OnPropertyChanged();
                }
            }
        }
        public int PowerConsumptionWatt
        {
            get { return _powerConsumptionWatt; }
            set
            {
                if (_powerConsumptionWatt != value)
                {
                    _powerConsumptionWatt = value;
                    OnPropertyChanged();
                }
            }
        }

        public RAM() : base() { }
    }
}