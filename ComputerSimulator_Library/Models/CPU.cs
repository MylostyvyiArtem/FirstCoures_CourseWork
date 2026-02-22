using System.ComponentModel; 
using System.Runtime.CompilerServices;
using ComputerSimulator_Library.Models; 

namespace ComputerSimulator_Library.Models
{
    public class CPU : Component
    {
        private int _cpuCores;
        public int CPUcores
        {
            get { return _cpuCores; }
            set
            {
                if (_cpuCores != value)
                {
                    _cpuCores = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _cpuThreads;
        public int CPUthreads
        {
            get { return _cpuThreads; }
            set
            {
                if (_cpuThreads != value)
                {
                    _cpuThreads = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _clockSpeed;
        public int ClockSpeed
        {
            get { return _clockSpeed; }
            set
            {
                if (_clockSpeed != value)
                {
                    _clockSpeed = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _socket = string.Empty; 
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
        private int _powerConsumptionWatt;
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

        public CPU() : base() { }
    }
}