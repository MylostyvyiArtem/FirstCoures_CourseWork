using System;
using System.ComponentModel; 
using System.Runtime.CompilerServices;
using ComputerSimulator_Library.Models; 

namespace ComputerSimulator_Library.Models 
{
    public class Build : INotifyPropertyChanged 
    {
        private CPU? _selectedCPU;
        private Motherboard? _selectedMotherboard;
        private RAM? _selectedRAM;
        private GPU? _selectedGPU;
        private Storage? _selectedStorage;
        private PSU? _selectedPSU;
        private Cooler? _selectedCooler;
        private Case? _selectedCase;
        private decimal _totalCost;
        private int _totalPowerConsumptionWatt;
        public CPU? SelectedCPU
        {
            get => _selectedCPU;
            set
            {
                _selectedCPU = value;
                OnPropertyChanged();
            }
        }
        public Motherboard? SelectedMotherboard
        {
            get => _selectedMotherboard;
            set
            {
                _selectedMotherboard = value;
                OnPropertyChanged();
            }
        }
        public RAM? SelectedRAM
        {
            get => _selectedRAM;
            set
            {
                _selectedRAM = value;
                OnPropertyChanged();
            }
        }
        public GPU? SelectedGPU
        {
            get => _selectedGPU;
            set
            {
                _selectedGPU = value;
                OnPropertyChanged();
            }
        }
        public Storage? SelectedStorage
        {
            get => _selectedStorage;
            set
            {
                _selectedStorage = value;
                OnPropertyChanged();
            }
        }
        public PSU? SelectedPSU
        {
            get => _selectedPSU;
            set
            {
                _selectedPSU = value;
                OnPropertyChanged();
            }
        }
        public Cooler? SelectedCooler
        {
            get => _selectedCooler;
            set
            {
                _selectedCooler = value;
                OnPropertyChanged();
            }
        }
        public Case? SelectedCase
        {
            get => _selectedCase;
            set
            {
                _selectedCase = value;
                OnPropertyChanged();
            }
        }

        public decimal TotalCost 
        {
            get => _totalCost;
            set
            {
                _totalCost = value;
                OnPropertyChanged(); 
            }
        }

        public int TotalPowerConsumptionWatt
        {
            get => _totalPowerConsumptionWatt;
            set
            {
                _totalPowerConsumptionWatt = value;
                OnPropertyChanged(); 
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}