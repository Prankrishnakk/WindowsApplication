using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp.Interfaces;
using WinFormsApp.Models;
using WinFormsApp.Utils;

namespace WinFormsApp.Repositories
{
    public class UserRepository :  IUserRepository
    {
        private readonly string spName = "sp_Users";

        public List<User> GetAll()
        {
            var list = new List<User>();
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 1);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new User
                {
                    Id = (int)reader["Id"],
                    Username = reader["Username"].ToString(),
                    PasswordHash = reader["PasswordHash"].ToString(),
                    Role = reader["Role"].ToString()
                });
            }
            return list;
        }

        public void Insert(User user)
        {
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 2);
            cmd.Parameters.AddWithValue("@JsonData", JsonConvert.SerializeObject(user));
            conn.Open();
            cmd.ExecuteNonQuery();
        }


        public void Delete(int id)
        {
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 5);
            cmd.Parameters.AddWithValue("@JsonData", JsonConvert.SerializeObject(new { Id = id }));
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public User GetById(int id)
        {
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 4);
            cmd.Parameters.AddWithValue("@JsonData", JsonConvert.SerializeObject(new { Id = id }));
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = (int)reader["Id"],
                    Username = reader["Username"].ToString(),
                    PasswordHash = reader["PasswordHash"].ToString(),
                    Role = reader["Role"].ToString()
                };
            }
            return null;
        }
    }
}
