using MySql.Data.MySqlClient;

namespace KosuVeRutinTakip.Repositories
{
    /// <summary>
    /// Uygulamanın yerel MySQL veritabanı sunucusuyla bağlantı kurmasını merkezi olarak yöneten yardımcı sınıftır.
    /// Tüm Repository sınıfları veritabanı bağlantısını tek merkezden bu sınıf üzerinden alır.
    /// </summary>
    public static class DbConnectionHelper
    {
        // Yerel WampServer MySQL sunucusu için sunucu adresi, port numarası, veritabanı adı ve kullanıcı bilgilerini içeren bağlantı cümlesi
        private static readonly string ConnectionString =
            "Server=localhost;Port=3306;Database=KosuVeRutinDB;Uid=root;Pwd=;";

        /// <summary>
        /// Tanımlı bağlantı cümlesini kullanarak yeni bir MySqlConnection nesnesi oluşturur ve döndürür.
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}