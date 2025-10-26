using Autenthication.Models;
using Autenthication.Models.Dtos;

namespace Autenthication.Services
{
    public interface IHospitalService
    {
        Task<IEnumerable<Hospital>> GetAll();
        Task<Hospital> Get(Guid id);

        Task<Hospital> CreateHospital(CreateHospitalDto dto);

        Task<Hospital?> UpdateHospital(Guid id, UpdateHospitalDto dto);

        Task DeleteHospital(Guid id);


    }
}