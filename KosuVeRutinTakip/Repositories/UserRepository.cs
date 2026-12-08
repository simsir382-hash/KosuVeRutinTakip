using System;
using KosuVeRutinTakip.Models;
using MySql.Data.MySqlClient;

namespace KosuVeRutinTakip.Repositories
{
    /// <summary>
    /// Veritabanındaki 'Users' tablosu üzerinde kullanıcı doğrulama (giriş) ve yeni kullanıcı kaydı (ekleme) 
    /// işlemlerini yürüten Repository sınıfıdır.
    /// </summary>
    public class UserRepository
    {
        /// <summary>
        /// Girilen kullanıcı adı, e-posta adresi veya telefon numarası ve şifre ile eşleşen bir kayıt varsa 
        /// ilgili User nesnesini döndürür; eşleşme bulunamazsa null döndürür.
        /// </summary>
        public User Login(string loginIdentifier, string password)
        {
            // using bloğu işlem bittiğinde veritabanı bağlantısını güvenli şekilde kapatır
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                // Kullanıcı adı, e-posta veya telefon numarasından herhangi biriyle giriş yapılmasına izin veren parametreli sorgu
                string query = @"SELECT * FROM Users 
                                 WHERE (Username = @identifier OR Email = @identifier OR PhoneNumber = @identifier) 
                                 AND PasswordHash = @password";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@identifier", loginIdentifier);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        // Veritabanından eşleşen kullanıcı satırı okunursa tüm alanlar User model nesnesine aktarılır
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                PasswordHash = reader["PasswordHash"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"]?.ToString(),
                                PhoneNumber = reader["PhoneNumber"]?.ToString()
                            };
                        }
                    }
                }
            }

            // Girilen kimlik bilgisi veya şifre hatalıysa null döner
            return null;
        }

        /// <summary>
        /// Yeni oluşturulan kullanıcı kaydını iletişim bilgileriyle (Email, PhoneNumber) birlikte 
        /// parametreli INSERT sorgusu kullanarak 'Users' tablosuna ekler.
        /// </summary>
        public void Add(User user)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO Users (Username, PasswordHash, FullName, Email, PhoneNumber) 
                                 VALUES (@username, @password, @fullName, @email, @phoneNumber)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@password", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@fullName", user.FullName);
                    cmd.Parameters.AddWithValue("@email", user.Email);
                    cmd.Parameters.AddWithValue("@phoneNumber", user.PhoneNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}