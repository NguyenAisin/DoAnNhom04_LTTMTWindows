using System.Xml.Linq;

namespace QuanLyKhachSan.DAL.Models
{
    /// <summary>
    /// Cấu hình chuỗi kết nối SQL Server cho Entity Framework Core (DbContext.OnConfiguring - UseSqlServer),
    /// lưu tại DatabaseConfig.xml để hỗ trợ đổi Server Instance linh hoạt.
    /// </summary>
    public class DatabaseConfig
    {
        public const string FileName = "DatabaseConfig.xml";

        public string Server { get; set; } = "localhost";
        public string Database { get; set; } = "QLKhachSan";
        public bool IntegratedSecurity { get; set; } = true;
        public string UserId { get; set; } = "";
        public string Password { get; set; } = "";
        public bool TrustServerCertificate { get; set; } = true;
        public bool UseCustomConfig { get; set; } = false;

        public static string ConfigFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);

        public static bool HasCustomSavedConfig()
        {
            try
            {
                if (!File.Exists(ConfigFilePath)) return false;
                var doc = XDocument.Load(ConfigFilePath);
                return bool.TryParse(doc.Root?.Element("UseCustomConfig")?.Value, out bool custom) && custom;
            }
            catch
            {
                return false;
            }
        }

        public string BuildConnectionString(int timeoutSeconds = 15)
        {
            string server = string.IsNullOrWhiteSpace(Server) ? "localhost" : Server.Trim();
            string db = string.IsNullOrWhiteSpace(Database) ? "QLKhachSan" : Database.Trim();
            string trust = TrustServerCertificate ? "True" : "False";

            if (IntegratedSecurity)
            {
                return $"Server={server};Database={db};Trusted_Connection=True;TrustServerCertificate={trust};Connect Timeout={timeoutSeconds};";
            }

            string uid = (UserId ?? "").Replace(";", "");
            string pwd = (Password ?? "").Replace(";", "");
            return $"Server={server};Database={db};User Id={uid};Password={pwd};TrustServerCertificate={trust};Connect Timeout={timeoutSeconds};";
        }

        public static DatabaseConfig Load()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    var doc = XDocument.Load(ConfigFilePath);
                    var root = doc.Root;
                    if (root != null)
                    {
                        return new DatabaseConfig
                        {
                            Server = root.Element("Server")?.Value ?? "localhost",
                            Database = root.Element("Database")?.Value ?? "QLKhachSan",
                            IntegratedSecurity = !bool.TryParse(root.Element("IntegratedSecurity")?.Value, out bool isec) || isec,
                            UserId = root.Element("UserId")?.Value ?? "",
                            Password = root.Element("Password")?.Value ?? "",
                            TrustServerCertificate = !bool.TryParse(root.Element("TrustServerCertificate")?.Value, out bool tsc) || tsc,
                            UseCustomConfig = bool.TryParse(root.Element("UseCustomConfig")?.Value, out bool ucc) && ucc
                        };
                    }
                }
            }
            catch
            {
                // Fallback to safe defaults
            }
            return new DatabaseConfig();
        }

        public void Save()
        {
            UseCustomConfig = true;
            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement("DatabaseConfig",
                    new XElement("UseCustomConfig", true),
                    new XElement("Server", (Server ?? "localhost").Trim()),
                    new XElement("Database", (Database ?? "QLKhachSan").Trim()),
                    new XElement("IntegratedSecurity", IntegratedSecurity),
                    new XElement("UserId", UserId ?? ""),
                    new XElement("Password", Password ?? ""),
                    new XElement("TrustServerCertificate", TrustServerCertificate)
                ));
            doc.Save(ConfigFilePath);

            try
            {
                string uiSourceCfg = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\DatabaseConfig.xml"));
                if (File.Exists(uiSourceCfg))
                    doc.Save(uiSourceCfg);
            }
            catch
            {
                // Ignore outside dev tree
            }
        }
    }
}
