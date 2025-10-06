using MonApiCore.Model;

namespace MonApiCore.Interface
{
    public interface IIncidentService
    {
        /// <summary>
        /// Crée et enregistre un nouvel incident dans la base de données.
        /// </summary>
        /// <param name="incident">L'incident à enregistrer.</param>
        /// <returns>L'incident enregistré (avec son Id).</returns>
        Task<Incident> CreateIncidentAsync(Incident incident);

        // Tu peux ajouter d'autres méthodes selon les besoins métier :
        // Task<Incident> GetIncidentByIdAsync(int id);
        // Task<IEnumerable<Incident>> GetAllIncidentsAsync();
        // Task UpdateIncidentAsync(Incident incident);
        // Task DeleteIncidentAsync(int id);

    }
}