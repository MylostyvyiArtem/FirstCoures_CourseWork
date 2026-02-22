using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ComputerSimulator_Library.Models;
using Microsoft.EntityFrameworkCore; // Для Find() та FirstOrDefault()

namespace ComputerSimulator_Library.Services
{
    public class ComponentService
    {
        private readonly ApplicationDbContext _context;

        public ComponentService(ApplicationDbContext context)
        {
            _context = context;
        }
        public void AddCPU(CPU cpu) { _context.Components.Add(cpu); _context.SaveChanges(); }
        public void AddRAM(RAM ram) { _context.Components.Add(ram); _context.SaveChanges(); }
        public void AddMotherboard(Motherboard motherboard) { _context.Components.Add(motherboard); _context.SaveChanges(); }
        public void AddGPU(GPU gpu) { _context.Components.Add(gpu); _context.SaveChanges(); }
        public void AddCase(Case @case) { _context.Components.Add(@case); _context.SaveChanges(); }
        public void AddStorage(Storage storage) { _context.Components.Add(storage); _context.SaveChanges(); }
        public void AddPSU(PSU psu) { _context.Components.Add(psu); _context.SaveChanges(); }
        public void AddCooler(Cooler cooler) { _context.Components.Add(cooler); _context.SaveChanges(); }
        public List<CPU> GetAllCPUs() { return _context.Components.OfType<CPU>().ToList(); }
        public List<RAM> GetAllRAMs() { return _context.Components.OfType<RAM>().ToList(); }
        public List<Motherboard> GetAllMotherboards() { return _context.Components.OfType<Motherboard>().ToList(); }
        public List<GPU> GetAllGPUs() { return _context.Components.OfType<GPU>().ToList(); }
        public List<Case> GetAllCases() { return _context.Components.OfType<Case>().ToList(); }
        public List<Storage> GetAllStorages() { return _context.Components.OfType<Storage>().ToList(); }
        public List<PSU> GetAllPSUs() { return _context.Components.OfType<PSU>().ToList(); }
        public List<Cooler> GetAllCoolers() { return _context.Components.OfType<Cooler>().ToList(); }
        public void DeleteCPU(int id)
        {
            var cpuToRemove = _context.Components.Find(id) as CPU;
            if (cpuToRemove != null) { _context.Components.Remove(cpuToRemove); _context.SaveChanges(); }
        }
        public void DeleteRAM(int id) { var ramToRemove = _context.Components.Find(id) as RAM; if (ramToRemove != null) { _context.Components.Remove(ramToRemove); _context.SaveChanges(); } }
        public void DeleteMotherboard(int id) { var mbToRemove = _context.Components.Find(id) as Motherboard; if (mbToRemove != null) { _context.Components.Remove(mbToRemove); _context.SaveChanges(); } }
        public void DeleteGPU(int id) { var gpuToDelete = _context.Components.Find(id) as GPU; if (gpuToDelete != null) { _context.Components.Remove(gpuToDelete); _context.SaveChanges(); } }
        public void DeleteCase(int id) { var caseToDelete = _context.Components.Find(id) as Case; if (caseToDelete != null) { _context.Components.Remove(caseToDelete); _context.SaveChanges(); } }
        public void DeleteStorage(int id) { var storageToDelete = _context.Components.Find(id) as Storage; if (storageToDelete != null) { _context.Components.Remove(storageToDelete); _context.SaveChanges(); } }
        public void DeletePSU(int id) { var psuToDelete = _context.Components.Find(id) as PSU; if (psuToDelete != null) { _context.Components.Remove(psuToDelete); _context.SaveChanges(); } }
        public void DeleteCooler(int id) { var coolerToDelete = _context.Components.Find(id) as Cooler; if (coolerToDelete != null) { _context.Components.Remove(coolerToDelete); _context.SaveChanges(); } }
        public void UpdateCPU(CPU cpuDataFromForm)
        {
            var existingCpu = _context.Components.Find(cpuDataFromForm.Id) as CPU;
            if (existingCpu != null)
            {
                _context.Entry(existingCpu).CurrentValues.SetValues(cpuDataFromForm);
                _context.SaveChanges();
            }
            else { throw new InvalidOperationException($"CPU з Id {cpuDataFromForm.Id} не знайдено для оновлення."); }
        }
        public void UpdateRAM(RAM ramDataFromForm)
        {
            var existingRam = _context.Components.Find(ramDataFromForm.Id) as RAM;
            if (existingRam != null)
            {
                _context.Entry(existingRam).CurrentValues.SetValues(ramDataFromForm);
                _context.SaveChanges();
            }
            else { throw new InvalidOperationException($"RAM з Id {ramDataFromForm.Id} не знайдено для оновлення."); }
        }
        public void UpdateMotherboard(Motherboard motherboardDataFromForm)
        {
            var existingMotherboard = _context.Components.Find(motherboardDataFromForm.Id) as Motherboard;
            if (existingMotherboard != null)
            {
                _context.Entry(existingMotherboard).CurrentValues.SetValues(motherboardDataFromForm);
                _context.SaveChanges();
            }
            else { throw new InvalidOperationException($"Материнську плату з Id {motherboardDataFromForm.Id} не знайдено для оновлення."); }
        }
        public void UpdateGPU(GPU gpuDataFromForm)
        {
            var existingGpu = _context.Components.Find(gpuDataFromForm.Id) as GPU;
            if (existingGpu != null)
            {
                _context.Entry(existingGpu).CurrentValues.SetValues(gpuDataFromForm);
                _context.SaveChanges();
            }
            else { throw new InvalidOperationException($"GPU з Id {gpuDataFromForm.Id} не знайдено для оновлення."); }
        }
        public void UpdateCase(Case caseDataFromForm)
        {
            var existingCase = _context.Components.Find(caseDataFromForm.Id) as Case;
            if (existingCase != null)
            {
                _context.Entry(existingCase).CurrentValues.SetValues(caseDataFromForm);
                _context.SaveChanges();
            }
            else { throw new InvalidOperationException($"Корпус з Id {caseDataFromForm.Id} не знайдено для оновлення."); }
        }
        public void UpdateStorage(Storage storageDataFromForm)
        {
            var existingStorage = _context.Components.Find(storageDataFromForm.Id) as Storage;
            if (existingStorage != null)
            {
                _context.Entry(existingStorage).CurrentValues.SetValues(storageDataFromForm);
                _context.SaveChanges();
            }
            else { throw new InvalidOperationException($"Накопичувач з Id {storageDataFromForm.Id} не знайдено для оновлення."); }
        }
        public void UpdatePSU(PSU psuDataFromForm)
        {
            var existingPsu = _context.Components.Find(psuDataFromForm.Id) as PSU;
            if (existingPsu != null)
            {
                _context.Entry(existingPsu).CurrentValues.SetValues(psuDataFromForm);
                _context.SaveChanges();
            }
            else { throw new InvalidOperationException($"Блок живлення з Id {psuDataFromForm.Id} не знайдено для оновлення."); }
        }
        public void UpdateCooler(Cooler coolerDataFromForm)
        {
            var existingCooler = _context.Components.Find(coolerDataFromForm.Id) as Cooler;
            if (existingCooler != null)
            {
                _context.Entry(existingCooler).CurrentValues.SetValues(coolerDataFromForm);
                _context.SaveChanges();
            }
            else { throw new InvalidOperationException($"Кулер з Id {coolerDataFromForm.Id} не знайдено для оновлення."); }
        }
        public Component? GetComponentById(int id, string componentType)
        {
            return _context.Components.AsNoTracking().FirstOrDefault(c => c.Id == id);
        }
    }
}