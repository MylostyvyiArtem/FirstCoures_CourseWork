using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using ComputerSimulator_Library.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace ComputerSimulator_Library
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Component> Components { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string kursovaDbFolder = @"C:\Users\Артем\Desktop\KURSOWA_DB";
                if (!Directory.Exists(kursovaDbFolder))
                {
                    Directory.CreateDirectory(kursovaDbFolder);
                }
                string dbPath = Path.Combine(kursovaDbFolder, "ComputerSimulator.db");
                Console.WriteLine($"Шлях до бази даних: {dbPath}");
                System.Diagnostics.Debug.WriteLine($"Шлях до бази даних: {dbPath}");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Component>().HasKey(c => c.Id);
            modelBuilder.Entity<Component>()
                .ToTable("Components")
                .HasDiscriminator<string>("ComponentType")
                .HasValue<CPU>("CPU")
                .HasValue<Motherboard>("Motherboard")
                .HasValue<RAM>("RAM")
                .HasValue<GPU>("GPU")
                .HasValue<Storage>("Storage")
                .HasValue<PSU>("PSU")
                .HasValue<Case>("Case")
                .HasValue<Cooler>("Cooler");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}