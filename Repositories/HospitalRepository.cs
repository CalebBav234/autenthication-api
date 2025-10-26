using Autenthication.Data;
using Autenthication.Models;
using Microsoft.EntityFrameworkCore;
namespace Autenthication.Repositories
{
    public class HospitalRepository : IHospitalRepository
    {
        private readonly AppDbContext _db;
        public HospitalRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task add(Hospital hospital)
        {
            await _db.Hospitals.AddAsync(hospital);
            await _db.SaveChangesAsync();
        }

        public async Task<Hospital> Get(Guid id)
        {
            return await _db.Hospitals.FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<List<Hospital>> GetAll()
        {
            return await _db.Hospitals.ToListAsync();

        }
        public async Task Update(Hospital hospital)
        {
            _db.Hospitals.Update(hospital);
            await _db.SaveChangesAsync();
        }
        public async Task Delete(Hospital hospital)
        {
            _db.Hospitals.Remove(hospital);
            await _db.SaveChangesAsync();
        }
    }
}