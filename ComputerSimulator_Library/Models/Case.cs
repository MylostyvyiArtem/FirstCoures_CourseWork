using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel; 
using System.Runtime.CompilerServices; 
namespace ComputerSimulator_Library.Models
{
    public class Case : Component
    {
        private string _caseType = string.Empty;
        private string _supportedMotherboardFormFactors = string.Empty;
        private int _maxGpuLengthMM;
        private int _maxCpuCoolerHeightMM;
        private int _driveBays2_5;
        private int _driveBays3_5;
        public string CaseType
        {
            get { return _caseType; }
            set
            {
                if (_caseType != value)
                {
                    _caseType = value;
                    OnPropertyChanged();
                }
            }
        }
        public string SupportedMotherboardFormFactors
        {
            get { return _supportedMotherboardFormFactors; }
            set
            {
                if (_supportedMotherboardFormFactors != value)
                {
                    _supportedMotherboardFormFactors = value;
                    OnPropertyChanged();
                }
            }
        }
        public int MaxGpuLengthMM
        {
            get { return _maxGpuLengthMM; }
            set
            {
                if (_maxGpuLengthMM != value)
                {
                    _maxGpuLengthMM = value;
                    OnPropertyChanged();
                }
            }
        }
        public int MaxCpuCoolerHeightMM
        {
            get { return _maxCpuCoolerHeightMM; }
            set
            {
                if (_maxCpuCoolerHeightMM != value)
                {
                    _maxCpuCoolerHeightMM = value;
                    OnPropertyChanged();
                }
            }
        }
        public int DriveBays2_5
        {
            get { return _driveBays2_5; }
            set
            {
                if (_driveBays2_5 != value)
                {
                    _driveBays2_5 = value;
                    OnPropertyChanged();
                }
            }
        }
        public int DriveBays3_5
        {
            get { return _driveBays3_5; }
            set
            {
                if (_driveBays3_5 != value)
                {
                    _driveBays3_5 = value;
                    OnPropertyChanged();
                }
            }
        }

        public Case() : base() { }
    }
}