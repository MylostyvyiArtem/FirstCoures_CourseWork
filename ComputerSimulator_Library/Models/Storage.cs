using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel; 
using System.Runtime.CompilerServices; 

namespace ComputerSimulator_Library.Models
{
    public class Storage : Component
    {

        private string _type = string.Empty;
        private string _interface = string.Empty;
        private string _formFactor = string.Empty;
        private int _capacityGB;
        private int _readSpeedMBs;
        private int _writeSpeedMBs;
        private int _powerConsumptionWatt; 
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
        public string Interface
        {
            get { return _interface; }
            set
            {
                if (_interface != value)
                {
                    _interface = value;
                    OnPropertyChanged();
                }
            }
        }
        public string FormFactor
        {
            get { return _formFactor; }
            set
            {
                if (_formFactor != value)
                {
                    _formFactor = value;
                    OnPropertyChanged();
                }
            }
        }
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
        public int ReadSpeedMBs
        {
            get { return _readSpeedMBs; }
            set
            {
                if (_readSpeedMBs != value)
                {
                    _readSpeedMBs = value;
                    OnPropertyChanged();
                }
            }
        }
        public int WriteSpeedMBs
        {
            get { return _writeSpeedMBs; }
            set
            {
                if (_writeSpeedMBs != value)
                {
                    _writeSpeedMBs = value;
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

        public Storage() : base() { }
    }
}