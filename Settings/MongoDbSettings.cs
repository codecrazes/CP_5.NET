namespace GestaoEventos.Settings
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string UsuarioCollectionName { get; set; } = "Usuarios";
        public string EventoCollectionName { get; set; } = "Eventos";
    }
}
