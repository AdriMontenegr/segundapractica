using CitizenRegistryApi.DTOs;
using CitizenRegistryApi.Models;
using CitizenRegistryApi.Repositories;

namespace CitizenRegistryApi.Services
{
    public class CitizenService
    {
        private readonly CitizenFileRepository _repository;
        private readonly ExternalObjectService _externalObjectService;
        private readonly ILogger<CitizenService> _logger;

        private readonly List<string> _bloodGroups = new()
        {
            "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-"
        };

        public CitizenService(
            CitizenFileRepository repository,
            ExternalObjectService externalObjectService,
            ILogger<CitizenService> logger)
        {
            _repository = repository;
            _externalObjectService = externalObjectService;
            _logger = logger;
        }

        public List<Citizen> GetAll()
        {
            return _repository.GetAll();
        }

        public Citizen? GetByCi(string ci)
        {
            return _repository.GetAll().FirstOrDefault(c => c.CI == ci);
        }

        public async Task<Citizen> CreateAsync(CreateCitizenDto dto)
        {
            var citizens = _repository.GetAll();

            if (citizens.Any(c => c.CI == dto.CI))
                throw new Exception("Citizen with this CI already exists");

            var random = new Random();

            var citizen = new Citizen
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CI = dto.CI,
                BloodGroup = _bloodGroups[random.Next(_bloodGroups.Count)],
                PersonalAsset = await _externalObjectService.GetRandomObjectNameAsync()
            };

            citizens.Add(citizen);
            _repository.SaveAll(citizens);

            _logger.LogInformation("Citizen created");

            return citizen;
        }

        public Citizen Update(string ci, UpdateCitizenDto dto)
        {
            var citizens = _repository.GetAll();

            var citizen = citizens.FirstOrDefault(c => c.CI == ci);

            if (citizen == null)
                throw new Exception("Citizen not found");

            citizen.FirstName = dto.FirstName;
            citizen.LastName = dto.LastName;

            _repository.SaveAll(citizens);

            _logger.LogInformation("Citizen updated");

            return citizen;
        }

        public void Delete(string ci)
        {
            var citizens = _repository.GetAll();

            var citizen = citizens.FirstOrDefault(c => c.CI == ci);

            if (citizen == null)
                throw new Exception("Citizen not found");

            citizens.Remove(citizen);
            _repository.SaveAll(citizens);

            _logger.LogInformation("Citizen deleted");
        }
    }
}