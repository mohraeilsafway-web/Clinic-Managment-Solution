using Clinic_Managment.Contexts;
using Clinic_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinic_Managment.DataSeeding
{
    public class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDBContext dbContext, string filesPath, ILogger logger, CancellationToken ct=default)
        {
            if (!await dbContext.clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filesPath, "clinics.json");
                dbContext.clinics.AddRange(clinics);
                logger.LogInformation($"Seeded {clinics.Count} clinics");
            }

            if (!await dbContext.patiants.AnyAsync(ct))
            {
                var patients = LoadFromJson<Patient>(filesPath, "patients.json");
                dbContext.patiants.AddRange(patients);
                logger.LogInformation($"Seeded {patients.Count} patients");
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }
        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed file not found: {filePath}");

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
