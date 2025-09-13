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
    public class ItemRepository : IItemRepository
    {
        private readonly string spName = "sp_Items";

        public List<Item> GetAll()
        {
            var list = new List<Item>();
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 1);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Item
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Department = reader["Department"].ToString(),
                    Price = (decimal)reader["Price"],
                    Cost = (decimal)reader["Cost"],
                    Number = (int)reader["Number"]
                });
            }
            return list;
        }

        public void Insert(Item item)
        {
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 2);
            cmd.Parameters.AddWithValue("@JsonData", JsonConvert.SerializeObject(item));
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Item item)
        {
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 3);
            cmd.Parameters.AddWithValue("@JsonData", JsonConvert.SerializeObject(item));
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

        public Item GetById(int id)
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
                return new Item
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Department = reader["Department"].ToString(),
                    Price = (decimal)reader["Price"],
                    Cost = (decimal)reader["Cost"],
                    Number = (int)reader["Number"]
                };
            }
            return null;
        }

    }
}
