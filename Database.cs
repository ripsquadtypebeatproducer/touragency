using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace TourAgency
{
    public class Database
    {
        private string connectionString = @"Data Source=DESKTOP-L7AN3QL\SQLEXPRESS;Initial Catalog=TourAgency;Integrated Security=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        public User Login(string username, string password)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT u.*, r.RoleName
                    FROM Users u
                    JOIN Roles r ON u.RoleId = r.RoleId
                    WHERE Username = @Username AND PasswordHash = @Password";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", HashPassword(password));
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = (int)reader["UserId"],
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Phone = reader["Phone"]?.ToString(),
                                RoleId = (int)reader["RoleId"],
                                RoleName = reader["RoleName"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool Register(string username, string password, string email, string fullname)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                using (var checkCmd = new SqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0) return false;
                }
                string query = @"
                    INSERT INTO Users (Username, PasswordHash, Email, FullName, RoleId)
                    VALUES (@Username, @Password, @Email, @FullName, 2)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", HashPassword(password));
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@FullName", fullname);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT u.*, r.RoleName
                    FROM Users u
                    JOIN Roles r ON u.RoleId = r.RoleId
                    ORDER BY u.UserId";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            UserId = (int)reader["UserId"],
                            Username = reader["Username"].ToString(),
                            Email = reader["Email"].ToString(),
                            FullName = reader["FullName"].ToString(),
                            Phone = reader["Phone"]?.ToString(),
                            RoleId = (int)reader["RoleId"],
                            RegistrationDate = (DateTime)reader["RegistrationDate"],
                            RoleName = reader["RoleName"].ToString()
                        });
                    }
                }
            }
            return users;
        }

        public bool UpdateUser(User user)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = @"
                    UPDATE Users
                    SET Username = @Username,
                        Email = @Email,
                        FullName = @FullName,
                        Phone = @Phone,
                        RoleId = @RoleId
                    WHERE UserId = @UserId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", user.UserId);
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@FullName", user.FullName);
                    command.Parameters.AddWithValue("@Phone", user.Phone ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@RoleId", user.RoleId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteUser(int userId)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Users WHERE UserId = @UserId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    try
                    {
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        throw new Exception("Нельзя удалить пользователя с активными бронированиями");
                    }
                }
            }
        }

        public List<Tour> GetAllTours()
        {
            var tours = new List<Tour>();
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT t.*, c.CountryName, tt.TypeName
                    FROM Tours t
                    JOIN Countries c ON t.CountryId = c.CountryId
                    JOIN TourTypes tt ON t.TypeId = tt.TypeId
                    WHERE t.IsActive = 1";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tours.Add(new Tour
                        {
                            TourId = (int)reader["TourId"],
                            TourName = reader["TourName"].ToString(),
                            Description = reader["Description"].ToString(),
                            DurationDays = (int)reader["DurationDays"],
                            Price = (decimal)reader["Price"],
                            MaxPeople = (int)reader["MaxPeople"],
                            CurrentPeople = (int)reader["CurrentPeople"],
                            CountryName = reader["CountryName"].ToString(),
                            TypeName = reader["TypeName"].ToString()
                        });
                    }
                }
            }
            return tours;
        }

        public bool BookTour(int userId, int tourId, int peopleCount)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                decimal price;
                string getPriceQuery = "SELECT Price FROM Tours WHERE TourId = @TourId";
                using (var cmd = new SqlCommand(getPriceQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@TourId", tourId);
                    price = (decimal)cmd.ExecuteScalar();
                }
                string query = @"
                    INSERT INTO Bookings (UserId, TourId, PeopleCount, TotalPrice, Status)
                    VALUES (@UserId, @TourId, @PeopleCount, @TotalPrice, 'Ожидание')";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@TourId", tourId);
                    command.Parameters.AddWithValue("@PeopleCount", peopleCount);
                    command.Parameters.AddWithValue("@TotalPrice", price * peopleCount);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Booking> GetUserBookings(int userId)
        {
            var bookings = new List<Booking>();
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT b.*, t.TourName
                    FROM Bookings b
                    JOIN Tours t ON b.TourId = t.TourId
                    WHERE b.UserId = @UserId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookings.Add(new Booking
                            {
                                BookingId = (int)reader["BookingId"],
                                TourId = (int)reader["TourId"],
                                TourName = reader["TourName"].ToString(),
                                BookingDate = (DateTime)reader["BookingDate"],
                                PeopleCount = (int)reader["PeopleCount"],
                                TotalPrice = (decimal)reader["TotalPrice"],
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }
            return bookings;
        }

        public List<Booking> GetAllBookings()
        {
            var bookings = new List<Booking>();
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT b.*, t.TourName, u.Username
                    FROM Bookings b
                    JOIN Tours t ON b.TourId = t.TourId
                    JOIN Users u ON b.UserId = u.UserId";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bookings.Add(new Booking
                        {
                            BookingId = (int)reader["BookingId"],
                            TourId = (int)reader["TourId"],
                            TourName = reader["TourName"].ToString(),
                            UserName = reader["Username"].ToString(),
                            BookingDate = (DateTime)reader["BookingDate"],
                            PeopleCount = (int)reader["PeopleCount"],
                            TotalPrice = (decimal)reader["TotalPrice"],
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }
            return bookings;
        }

        public bool UpdateBookingStatus(int bookingId, string status)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "UPDATE Bookings SET Status = @Status WHERE BookingId = @BookingId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Status", status);
                    command.Parameters.AddWithValue("@BookingId", bookingId);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Country> GetAllCountries()
        {
            var countries = new List<Country>();
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Countries ORDER BY CountryName";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        countries.Add(new Country
                        {
                            CountryId = (int)reader["CountryId"],
                            CountryName = reader["CountryName"].ToString(),
                            VisaRequired = (bool)reader["VisaRequired"]
                        });
                    }
                }
            }
            return countries;
        }

        public bool AddCountry(Country country)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO Countries (CountryName, VisaRequired) VALUES (@Name, @Visa)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", country.CountryName);
                    command.Parameters.AddWithValue("@Visa", country.VisaRequired);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateCountry(Country country)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "UPDATE Countries SET CountryName = @Name, VisaRequired = @Visa WHERE CountryId = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", country.CountryId);
                    command.Parameters.AddWithValue("@Name", country.CountryName);
                    command.Parameters.AddWithValue("@Visa", country.VisaRequired);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteCountry(int countryId)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Countries WHERE CountryId = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", countryId);
                    try
                    {
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        throw new Exception("Нельзя удалить страну, в которой есть города");
                    }
                }
            }
        }

        // ВРЕМЕННО ОТКЛЮЧЕН — таблица Hotels отсутствует или имеет другое имя
        public List<Hotel> GetAllHotels()
        {
            return new List<Hotel>();
        }

        public bool AddHotel(Hotel hotel)
        {
            return false;
        }

        public bool UpdateHotel(Hotel hotel)
        {
            return false;
        }

        public bool DeleteHotel(int hotelId)
        {
            return false;
        }

        public List<TourType> GetAllTourTypes()
        {
            var types = new List<TourType>();
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM TourTypes ORDER BY TypeName";
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        types.Add(new TourType
                        {
                            TypeId = (int)reader["TypeId"],
                            TypeName = reader["TypeName"].ToString()
                        });
                    }
                }
            }
            return types;
        }

        public bool AddTourType(string typeName)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "INSERT INTO TourTypes (TypeName) VALUES (@Name)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", typeName);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateTourType(int typeId, string typeName)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "UPDATE TourTypes SET TypeName = @Name WHERE TypeId = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", typeId);
                    command.Parameters.AddWithValue("@Name", typeName);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteTourType(int typeId)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM TourTypes WHERE TypeId = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", typeId);
                    try
                    {
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        throw new Exception("Нельзя удалить тип тура, который используется в турах");
                    }
                }
            }
        }

        public bool AddTour(Tour tour)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = @"
                    INSERT INTO Tours (TourName, Description, TypeId, CountryId, DurationDays, Price, MaxPeople)
                    VALUES (@Name, @Desc, @TypeId, @CountryId, @Days, @Price, @Max)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", tour.TourName);
                    command.Parameters.AddWithValue("@Desc", tour.Description ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@TypeId", tour.TypeId);
                    command.Parameters.AddWithValue("@CountryId", tour.CountryId);
                    command.Parameters.AddWithValue("@Days", tour.DurationDays);
                    command.Parameters.AddWithValue("@Price", tour.Price);
                    command.Parameters.AddWithValue("@Max", tour.MaxPeople);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateTour(Tour tour)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = @"
                    UPDATE Tours
                    SET TourName = @Name, Description = @Desc, TypeId = @TypeId,
                        CountryId = @CountryId, DurationDays = @Days, Price = @Price,
                        MaxPeople = @Max, IsActive = @Active
                    WHERE TourId = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", tour.TourId);
                    command.Parameters.AddWithValue("@Name", tour.TourName);
                    command.Parameters.AddWithValue("@Desc", tour.Description ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@TypeId", tour.TypeId);
                    command.Parameters.AddWithValue("@CountryId", tour.CountryId);
                    command.Parameters.AddWithValue("@Days", tour.DurationDays);
                    command.Parameters.AddWithValue("@Price", tour.Price);
                    command.Parameters.AddWithValue("@Max", tour.MaxPeople);
                    command.Parameters.AddWithValue("@Active", tour.IsActive);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteTour(int tourId)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Tours WHERE TourId = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", tourId);
                    try
                    {
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        throw new Exception("Нельзя удалить тур, на который есть бронирования");
                    }
                }
            }
        }
    }
}