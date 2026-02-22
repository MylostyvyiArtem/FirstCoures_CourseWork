using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel; 
using System.Runtime.CompilerServices;

namespace ComputerSimulator_Library.Models
{
    public class GPU : Component
    {
        // Приватні поля
        private int _vram_GB;
        private string _memoryType = string.Empty;
        private int _coreClockMHz;
        private int _memoryBusBits;
        private int _lengthMM;
        private int _powerConsumptionWatt; 
        public int VRAM_GB
        {
            get { return _vram_GB; }
            set
            {
                if (_vram_GB != value)
                {
                    _vram_GB = value;
                    OnPropertyChanged();
                }
            }
        }
        public string MemoryType
        {
            get { return _memoryType; }
            set
            {
                if (_memoryType != value)
                {
                    _memoryType = value;
                    OnPropertyChanged();
                }
            }
        }
        public int CoreClockMHz
        {
            get { return _coreClockMHz; }
            set
            {
                if (_coreClockMHz != value)
                {
                    _coreClockMHz = value;
                    OnPropertyChanged();
                }
            }
        }
        public int MemoryBusBits
        {
            get { return _memoryBusBits; }
            set
            {
                if (_memoryBusBits != value)
                {
                    _memoryBusBits = value;
                    OnPropertyChanged();
                }
            }
        }
        public int LengthMM
        {
            get { return _lengthMM; }
            set
            {
                if (_lengthMM != value)
                {
                    _lengthMM = value;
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

        public GPU() : base() { }
    }
}