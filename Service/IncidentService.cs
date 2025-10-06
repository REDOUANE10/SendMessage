using MonApiCore.Data;
using MonApiCore.Model;

    namespace MonApiCore.Service
    {
        public class IncidentService
        {
            private readonly TetraDbContext _db;

        public IncidentService(TetraDbContext db)
        {
            _db = db;
        }

        public async Task<Incident> CreateIncidentAsync(Incident incident)
        {
            _db.Incidents.Add(incident);
            await _db.SaveChangesAsync();
            return incident;
        }

        }
    }