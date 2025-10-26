using Autenthication.Models;
namespace Autenthication.Repositories
{
    public interface IHospitalRepository
    {
        Task add(Hospital hospital);
        Task<Hospital> Get(Guid id);
        Task<List<Hospital>> GetAll();

        Task Update(Hospital hospital);

        Task Delete(Hospital hospital);
        
    }
}