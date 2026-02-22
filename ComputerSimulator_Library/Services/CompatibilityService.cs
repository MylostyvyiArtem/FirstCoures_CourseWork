using System.Collections.Generic;
using System.Linq;
using ComputerSimulator_Library.Models;
namespace ComputerSimulator_Library.Services
{
    public class CompatibilityService
    {
        public List<string> CheckCompatibility(Build currentBuild)
        {
            List<string> issues = new List<string>();

            if (currentBuild == null)
            {
                issues.Add("Неможливо виконати перевірку сумісності: Збірка не визначена.");
                return issues;
            }
            if (currentBuild.SelectedCPU != null && currentBuild.SelectedMotherboard != null)
            {
                if (currentBuild.SelectedCPU.Socket != currentBuild.SelectedMotherboard.Socket)
                {
                    issues.Add($"Несумісність CPU та материнської плати: Сокет CPU ({currentBuild.SelectedCPU.Socket}) не відповідає сокету материнської плати ({currentBuild.SelectedMotherboard.Socket}).");
                }
            }
            if (currentBuild.SelectedGPU != null && currentBuild.SelectedMotherboard != null)
            {
                if (currentBuild.SelectedMotherboard.PcieSlots < 1)
                {
                    issues.Add($"Несумісність GPU та материнської плати: Материнська плата не має достатньої кількості PCIe слотів для відеокарти ({currentBuild.SelectedMotherboard.PcieSlots} доступно).");
                }
            }
            if (currentBuild.SelectedCooler != null && currentBuild.SelectedCPU != null)
            {
                if (!string.IsNullOrEmpty(currentBuild.SelectedCooler.SocketCompatibility))
                {
                    var supportedCoolerSockets = currentBuild.SelectedCooler.SocketCompatibility
                                                             .Split(new char[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries)
                                                             .Select(s => s.Trim())
                                                             .Contains(currentBuild.SelectedCPU.Socket, System.StringComparer.OrdinalIgnoreCase);

                    if (!supportedCoolerSockets)
                    {
                        issues.Add($"Несумісність кулера CPU та CPU: Кулер не підтримує сокет CPU ({currentBuild.SelectedCPU.Socket}). Підтримувані: {currentBuild.SelectedCooler.SocketCompatibility}.");
                    }
                }
                else
                {
                    issues.Add($"Кулер CPU: Не вказана сумісність сокетів для кулера.");
                }
            }
            if (currentBuild.SelectedCase != null && currentBuild.SelectedMotherboard != null)
            {
                if (string.IsNullOrEmpty(currentBuild.SelectedCase.SupportedMotherboardFormFactors))
                {
                    issues.Add($"Несумісність корпусу та материнської плати: У корпусу не вказані підтримувані форм-фактори материнських плат.");
                }
                else
                {
                    var supportedMbFormFactors = currentBuild.SelectedCase.SupportedMotherboardFormFactors
                                                                .Split(new char[] { ',', ';', ' ' }, System.StringSplitOptions.RemoveEmptyEntries)
                                                                .Select(s => s.Trim())
                                                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                                                .Distinct(System.StringComparer.OrdinalIgnoreCase)
                                                                .ToList();

                    bool isCompatible = supportedMbFormFactors.Any(s => s.Equals(currentBuild.SelectedMotherboard.FormFactor, System.StringComparison.OrdinalIgnoreCase));

                    if (!isCompatible)
                    {
                        issues.Add($"Несумісність корпусу та материнської плати: Корпус не підтримує форм-фактор материнської плати ({currentBuild.SelectedMotherboard.FormFactor}). Підтримувані: {currentBuild.SelectedCase.SupportedMotherboardFormFactors}.");
                    }
                }
            }
            if (currentBuild.SelectedCase != null && currentBuild.SelectedGPU != null)
            {
                if (currentBuild.SelectedGPU.LengthMM > currentBuild.SelectedCase.MaxGpuLengthMM)
                {
                    issues.Add($"Несумісність корпусу та відеокарти: Відеокарта ({currentBuild.SelectedGPU.LengthMM} мм) занадто довга для цього корпусу (макс. {currentBuild.SelectedCase.MaxGpuLengthMM} мм).");
                }
            }
            if (currentBuild.SelectedCase != null && currentBuild.SelectedCooler != null)
            {
                if (currentBuild.SelectedCooler.HeightMM > currentBuild.SelectedCase.MaxCpuCoolerHeightMM)
                {
                    issues.Add($"Несумісність корпусу та кулера CPU: Кулер CPU ({currentBuild.SelectedCooler.HeightMM} мм) занадто високий для цього корпусу (макс. {currentBuild.SelectedCase.MaxCpuCoolerHeightMM} мм).");
                }
            }
            if (currentBuild.SelectedStorage != null && currentBuild.SelectedCase != null)
            {
                if (currentBuild.SelectedStorage.FormFactor == "2.5\"")
                {
                    if (currentBuild.SelectedCase.DriveBays2_5 <= 0)
                    {
                        issues.Add($"Несумісність накопичувача ({currentBuild.SelectedStorage.FormFactor}) та корпусу: У корпусу немає 2.5\" відсіків.");
                    }
                }
                else if (currentBuild.SelectedStorage.FormFactor == "3.5\"")
                {
                    if (currentBuild.SelectedCase.DriveBays3_5 <= 0)
                    {
                        issues.Add($"Несумісність накопичувача ({currentBuild.SelectedStorage.FormFactor}) та корпусу: У корпусу немає 3.5\" відсіків.");
                    }
                }
            }
            if (currentBuild.SelectedPSU != null)
            {
                int requiredPower = currentBuild.TotalPowerConsumptionWatt;
                if (currentBuild.SelectedPSU.PowerOutputWatt * 0.8 < requiredPower) 
                {
                    issues.Add($"Недостатня потужність блоку живлення: Потрібно приблизно {requiredPower} Вт, а блок живлення дає {currentBuild.SelectedPSU.PowerOutputWatt} Вт (рекомендований запас 20%).");
                }
            }

            return issues;
        }
    }
}