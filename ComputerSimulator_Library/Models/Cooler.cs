using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel; 
using System.Runtime.CompilerServices; 

namespace ComputerSimulator_Library.Models
{
    public class Cooler : Component
    {

        private string _coolingType = string.Empty;
        private int _fanSizeMM;
        private string _socketCompatibility = string.Empty;
        private int _heightMM;
        private bool _hasRGB;
        private int _powerConsumptionWatt; 
        public string CoolingType
        {
            get { return _coolingType; }
            set
            {
                if (_coolingType != value)
                {
                    _coolingType = value;
                    OnPropertyChanged();
                }
            }
        }
        public int FanSizeMM
        {
            get { return _fanSizeMM; }
            set
            {
                if (_fanSizeMM != value)
                {
                    _fanSizeMM = value;
                    OnPropertyChanged();
                }
            }
        }
        public string SocketCompatibility
        {
            get { return _socketCompatibility; }
            set
            {
                if (_socketCompatibility != value)
                {
                    _socketCompatibility = value;
                    OnPropertyChanged();
                }
            }
        }
        public int HeightMM
        {
            get { return _heightMM; }
            set
            {
                if (_heightMM != value)
                {
                    _heightMM = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool HasRGB
        {
            get { return _hasRGB; }
            set
            {
                if (_hasRGB != value)
                {
                    _hasRGB = value;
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

        public Cooler() : base() { }
    }
}