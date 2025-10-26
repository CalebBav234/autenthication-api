using Autenthication.Models;
using Autenthication.Models.Dtos;
using Autenthication.Repositories;

namespace Autenthication.Services
{
    public class hospitalService : IHospitalService
    {
        private readonly IHospitalRepository _repo;
        public hospitalService(IHospitalRepository repo)
        {
            _repo = repo;
        }
        public async Task<Hospital> CreateHospital(CreateHospitalDto dto)
        {
            var hospital = new Hospital
            {
                Id = dto.Id,
                Name = dto.Name,
                Address = dto.Address,
                Type=dto.Type,
            };
            await _repo.add(hospital);
            return hospital;
        }

        public async Task<Hospital> Get(Guid id)
        {
            return await _repo.Get(id);
        }

        public async Task<IEnumerable<Hospital>> GetAll()
        {
            return await _repo.GetAll();
        }
        public async Task<Hospital?> UpdateHospital(Guid id, UpdateHospitalDto dto)
        {
            var existingHospital = await _repo.Get(id);
            if (existingHospital == null)
            {
                return null;
            }
            existingHospital.Name = dto.Name;
            existingHospital.Address = dto.Address;
            existingHospital.Type = dto.Type;
            await _repo.Update(existingHospital);
            return existingHospital;
        }
        public async Task DeleteHospital(Guid id)
        {
            var hospital = await _repo.Get(id);
            if (hospital != null)
            {
                await _repo.Delete(hospital);
            }
        }
    }
}