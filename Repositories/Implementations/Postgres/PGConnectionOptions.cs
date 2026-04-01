namespace DDDHibernate.Repositories.Implementations.Postgres
{
    public class PGConnectionOptions
    {
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 5432;
        public string Database { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool ShowSQL { get; set; } = false;
        public bool FormatSQL { get; set; } = false;
    }
}