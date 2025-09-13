using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp.Models;
using WinFormsApp.Utils;

namespace WinFormsApp.Repositories
{
    public class PurchaseRepository
    {
        private readonly string spName = "sp_Purchases";

        public List<Purchase> GetAll()
        {
            var list = new List<Purchase>();
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 1);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Purchase
                {
                    Id = (int)reader["Id"],
                    ItemId = (int)reader["ItemId"],
                    Quantity = (int)reader["Quantity"],
                    Price = (decimal)reader["Price"],
                    PurchaseDate = (DateTime)reader["PurchaseDate"]
                });
            }
            return list;
        }

        public void Insert(Purchase purchase)
        {
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 2);
            cmd.Parameters.AddWithValue("@JsonData", JsonConvert.SerializeObject(purchase));
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Purchase purchase)
        {
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 3);
            cmd.Parameters.AddWithValue("@JsonData", JsonConvert.SerializeObject(purchase));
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

        public Purchase GetById(int id)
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
                return new Purchase
                {
                    Id = (int)reader["Id"],
                    ItemId = (int)reader["ItemId"],
                    Quantity = (int)reader["Quantity"],
                    Price = (decimal)reader["Price"],
                    PurchaseDate = (DateTime)reader["PurchaseDate"]
                };
            }
            return null;
        }
    }
}
