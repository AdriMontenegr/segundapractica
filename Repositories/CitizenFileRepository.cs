using CitizenRegistryApi.Models;

namespace CitizenRegistryApi.Repositories
{
    public class CitizenFileRepository
    {
        private readonly string _filePath;
        private readonly ILogger<CitizenFileRepository> _logger;

        public CitizenFileRepository(IConfiguration configuration, ILogger<CitizenFileRepository> logger)
        {
            _filePath = configuration["CitizenFilePath"] ?? "citizens.csv";
            _logger = logger;
        }

        public List<Citizen> GetAll()
        {
            var citizens = new List<Citizen>();

            try
            {
                if (!File.Exists(_filePath))
                    return citizens;

                var lines = File.ReadAllLines(_filePath);

                foreach (var line in lines)
                {
                    var values = line.Split(',');

                    if (values.Length == 5)
                    {
                        citizens.Add(new Citizen
                        {
                            FirstName = values[0],
                            LastName = values[1],
                            CI = values[2],
                            BloodGroup = values[3],
                            PersonalAsset = values[4]
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading citizens file");
                throw;
            }

            return citizens;
        }

        public void SaveAll(List<Citizen> citizens)
        {
            try
            {
                var lines = citizens.Select(c =>
                    string.Join(",", c.FirstName, c.LastName, c.CI, c.BloodGroup, c.PersonalAsset));

                File.WriteAllLines(_filePath, lines);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error writing citizens file");
                throw;
            }
        }
    }
}