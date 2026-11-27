using ShootOnohov.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace ShootOnohov
{
    public class DatabaseService
    {
        private string _connectionString = ConfigurationManager.ConnectionStrings["MyDbConn"].ConnectionString;

        public List<Tovar> GetAllTovars()
        {
            List<Tovar> tovars = new List<Tovar>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {               
                string query = @"
                    SELECT id, Артикул, Наименование_товара, Единица_измерения, Цена, 
                           Поставщик, Производитель, Категория_товара, Действующая_скидка, 
                           Кол_во_на_складе, Описание_товара, Фото 
                    FROM Tovars";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Tovar tovar = new Tovar
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Article = reader["Артикул"].ToString(),
                                Name = reader["Наименование_товара"].ToString(),
                                Unit = reader["Единица_измерения"].ToString(),                            
                                Price = Convert.ToDecimal(reader["Цена"]),
                                Supplier = reader["Поставщик"].ToString(),
                                Manufacturer = reader["Производитель"].ToString(),
                                Category = reader["Категория_товара"].ToString(),
                                Discount = Convert.ToInt32(reader["Действующая_скидка"]),
                                StockQuantity = Convert.ToInt32(reader["Кол_во_на_складе"]),
                                Description = reader["Описание_товара"].ToString(),           
                                Photo = reader["Фото"] == DBNull.Value ? null : reader["Фото"].ToString()
                            };

                            tovars.Add(tovar);
                        }
                    }
                }
            }
            return tovars;
        }



        public void AddUser(Users user)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
               
                string query = "INSERT INTO Users (Роль_сотрудника, ФИО, Логин, Пароль) VALUES (@role, @name, @login, @pass)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {                  
                    command.Parameters.AddWithValue("@role", user.Role);
                    command.Parameters.AddWithValue("@name", user.FullName);
                    command.Parameters.AddWithValue("@login", user.Login);
                    command.Parameters.AddWithValue("@pass", user.Password);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        public List<Service> GetAllServices()
        {
            List<Service> services = new List<Service>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"SELECT id, Номер_заказа, Дата_заказа, Дата_доставки, 
                                 Адрес_пункта_выдачи, id_user, Код_для_получения, Статус_заказа 
                                 FROM Services";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Service srv = new Service
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                OrderNumber = Convert.ToInt32(reader["Номер_заказа"]),                               
                                OrderDate = Convert.ToDateTime(reader["Дата_заказа"]),
                                DeliveryDate = Convert.ToDateTime(reader["Дата_доставки"]),
                                PickupPointId = Convert.ToInt32(reader["Адрес_пункта_выдачи"]),
                                UserId = Convert.ToInt32(reader["id_user"]),
                                PickupCode = Convert.ToInt32(reader["Код_для_получения"]),
                                Status = reader["Статус_заказа"].ToString()
                            };
                            services.Add(srv);
                        }
                    }
                }
            }
            return services;
        }
        public List<OrderDetail> GetAllOrderDetails()
        {
            List<OrderDetail> details = new List<OrderDetail>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT id, Service_id, Tovar_id, Quantity FROM OrderDetails";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            OrderDetail detail = new OrderDetail
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                ServiceId = Convert.ToInt32(reader["Service_id"]),
                                TovarId = Convert.ToInt32(reader["Tovar_id"]),
                                Quantity = Convert.ToInt32(reader["Quantity"])
                            };
                            details.Add(detail);
                        }
                    }
                }
            }
            return details;
        }
    
        public void PrintOrderContent(int serviceId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {               
                string query = @"
                    SELECT t.Наименование_товара, t.Цена, od.Quantity, (t.Цена * od.Quantity) AS Total_Sum
                    FROM OrderDetails od
                    JOIN Tovars t ON od.Tovar_id = t.id
                    WHERE od.Service_id = @serviceId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {                   
                    command.Parameters.AddWithValue("@serviceId", serviceId);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        Console.WriteLine($"--- Состав заказа №{serviceId} ---");
                        while (reader.Read())
                        {
                            string name = reader["Наименование_товара"].ToString();
                            decimal price = Convert.ToDecimal(reader["Цена"]);
                            int qty = Convert.ToInt32(reader["Quantity"]);
                            decimal total = Convert.ToDecimal(reader["Total_Sum"]);

                            Console.WriteLine($"Товар: {name} | Цена: {price} руб. | Кол-во: {qty} шт. | Сумма: {total} руб.");
                        }
                    }
                }
            }
        }

        public List<PickupPoint> GetAllPickupPoints()
        {
            List<PickupPoint> points = new List<PickupPoint>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
              
                string query = "SELECT id, Artichy, City, Street, Queqly FROM [Пункты выдачи]";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PickupPoint pt = new PickupPoint
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Artichy = Convert.ToInt32(reader["Artichy"]),
                                City = reader["City"].ToString(),
                                Street = reader["Street"].ToString(),                           
                                Queue = reader["Queqly"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["Queqly"])
                            };
                            points.Add(pt);
                        }
                    }
                }
            }
            return points;
        }
      
        public Users AuthenticateUser(string login, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                
                string query = "SELECT id, Роль_сотрудника, ФИО, Логин FROM Users WHERE Логин = @login AND Пароль = @password";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            
                            return new Users
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Role = reader["Роль_сотрудника"].ToString(),
                                FullName = reader["ФИО"].ToString(),
                                Login = reader["Логин"].ToString()
                            };
                        }
                    }
                }
            }
            return null; 
        }

 
        public bool RegisterUser(string fullName, string login, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

  
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Логин = @login";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                {
                    checkCmd.Parameters.AddWithValue("@login", login);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        return false; 
                    }
                }
    
                string insertQuery = "INSERT INTO Users (Роль_сотрудника, ФИО, Логин, Пароль) VALUES (@role, @fullName, @login, @password)";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                {
                    insertCmd.Parameters.AddWithValue("@role", "Авторизированный клиент");
                    insertCmd.Parameters.AddWithValue("@fullName", fullName);
                    insertCmd.Parameters.AddWithValue("@login", login);
                    insertCmd.Parameters.AddWithValue("@password", password);

                    insertCmd.ExecuteNonQuery();
                    return true; 
                }
            }
        }
  
        public void AddTovar(Tovar tovar)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                
                string query = @"
            INSERT INTO Tovars (Артикул, Наименование_товара, Единица_измерения, Цена, Поставщик, 
                                Производитель, Категория_товара, Действующая_скидка, Кол_во_на_складе, Описание_товара, Фото) 
            VALUES (@article, @name, 'шт.', @price, 'Неизвестен', 
                    @manufacturer, @category, 0, @quantity, @desc, @photo)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@article", "ART-" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper()); 
                    command.Parameters.AddWithValue("@name", tovar.Name);
                    command.Parameters.AddWithValue("@price", tovar.Price);
                    command.Parameters.AddWithValue("@manufacturer", tovar.Manufacturer ?? ""); 
                    command.Parameters.AddWithValue("@category", tovar.Category ?? "");
                    command.Parameters.AddWithValue("@quantity", tovar.StockQuantity);
                    command.Parameters.AddWithValue("@desc", tovar.Description ?? "");
                    command.Parameters.AddWithValue("@photo", string.IsNullOrWhiteSpace(tovar.Photo) ? (object)DBNull.Value : tovar.Photo);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateTovar(Tovar tovar)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            UPDATE Tovars 
            SET Наименование_товара = @name, 
                Цена = @price, 
                Производитель = @manufacturer, 
                Категория_товара = @category, 
                Кол_во_на_складе = @quantity, 
                Описание_товара = @desc, 
                Фото = @photo
            WHERE id = @id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", tovar.Id);
                    command.Parameters.AddWithValue("@name", tovar.Name);
                    command.Parameters.AddWithValue("@price", tovar.Price);
                    command.Parameters.AddWithValue("@manufacturer", tovar.Manufacturer ?? "");
                    command.Parameters.AddWithValue("@category", tovar.Category ?? "");
                    command.Parameters.AddWithValue("@quantity", tovar.StockQuantity);
                    command.Parameters.AddWithValue("@desc", tovar.Description ?? "");
                    command.Parameters.AddWithValue("@photo", string.IsNullOrWhiteSpace(tovar.Photo) ? (object)DBNull.Value : tovar.Photo);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        public void DeleteTovar(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Tovars WHERE id = @id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}