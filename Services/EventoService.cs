using GestaoEventos.Models;
using GestaoEventos.Settings;
using GestaoEventos.Models;
using GestaoEventos.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GestaoEventos.Services
{
    public class EventoService
    {
        private readonly IMongoCollection<Evento> _eventos;

        public EventoService(IOptions<MongoDbSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.DatabaseName);
            _eventos = database.GetCollection<Evento>(mongoSettings.Value.EventoCollectionName);
        }

        public async Task<List<Evento>> GetAllAsync() => await _eventos.Find(_ => true).ToListAsync();

        public async Task<Evento?> GetByIdAsync(string id) =>
            await _eventos.Find(e => e.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Evento evento) =>
            await _eventos.InsertOneAsync(evento);

        public async Task UpdateAsync(string id, Evento evento) =>
            await _eventos.ReplaceOneAsync(e => e.Id == id, evento);

        public async Task DeleteAsync(string id) =>
            await _eventos.DeleteOneAsync(e => e.Id == id);
    }
}
