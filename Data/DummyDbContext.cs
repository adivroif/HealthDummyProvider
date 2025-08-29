using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HealthDummyProvider.Data
{
    public class DummyDbContext
    {

        public List<HealthProviderPatient> Patients { get; set; }

      
        public DummyDbContext()
            {
            Console.WriteLine("DummyDbContext constructor called");
            LoadPatients();
            }

        private void LoadPatients()
            {
            Console.WriteLine($"Path is -------> {AppContext.BaseDirectory}");
            var filePath = Path.Combine(AppContext.BaseDirectory, "Data\\patients.json");
            if (File.Exists(filePath))
                {
                var json = File.ReadAllText(filePath);
                Patients = JsonSerializer.Deserialize<List<HealthProviderPatient>>(json) ?? new List<HealthProviderPatient>();
                }

            }
        }


    }
    
