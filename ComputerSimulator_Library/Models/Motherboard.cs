using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel; 
using System.Runtime.CompilerServices;
namespace ComputerSimulator_Library.Models
{
    public class Motherboard : Component
    {
        private string _socket = string.Empty; 
        private int _ramSlots;
        private string _supportedRamType = string.Empty;
        private string _formFactor = string.Empty;
        private string _chipset = string.Empty;
        private int _pcieSlots;
        private int _powerConsumptionWatt; 
        public string Socket
        {
            get { return _socket; }
            set
            {
                if (_socket != value)
                {
                    _socket = value;
                    OnPropertyChanged();
                }
            }
        }
        public int RamSlots
        {
            get { return _ramSlots; }
            set
            {
                if (_ramSlots != value)
                {
                    _ramSlots = value;
                    OnPropertyChanged();
                }
            }
        }
        public string SupportedRamType
        {
            get { return _supportedRamType; }
            set
            {
                if (_supportedRamType != value)
                {
                    _supportedRamType = value;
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
        public string Chipset
        {
            get { return _chipset; }
            set
            {
                if (_chipset != value)
                {
                    _chipset = value;
                    OnPropertyChanged();
                }
            }
        }
        public int PcieSlots
        {
            get { return _pcieSlots; }
            set
            {
                if (_pcieSlots != value)
                {
                    _pcieSlots = value;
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

        public Motherboard() : base() { }
    }
}