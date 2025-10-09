using GestaoEventos.Models;
using GestaoEventos.Settings;
using GestaoEventos.Models;
using GestaoEventos.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GestaoEventos.Services
{
    public class UsuarioService
    {
        private readonly IMongoCollection<Usuario> _usuarios;

        public UsuarioService(IOptions<MongoDbSettings> mongoSettings)
        {
            var client = new MongoClient(mongoSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoSettings.Value.DatabaseName);
            _usuarios = database.GetCollection<Usuario>(mongoSettings.Value.UsuarioCollectionName);
        }

        public async Task<Usuario?> GetByUsernameAsync(string username) =>
            await _usuarios.Find(u => u.Username == username).FirstOrDefaultAsync();
    }
}
