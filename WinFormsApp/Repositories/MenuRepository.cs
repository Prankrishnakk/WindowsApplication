using Microsoft.Data.SqlClient;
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
    public class MenuRepository : IMenuRepository
    {
        private readonly string spName = "sp_Menu";

        public List<Menu> GetAll()
        {
            var list = new List<Menu>();
            using var conn = DbHelper.GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Flag", 1);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Menu
                {
                    Id = (int)reader["Id"],
                    ParentId = reader["ParentId"] != DBNull.Value ? (int?)reader["ParentId"] : null,
                    Name = reader["Name"].ToString(),
                    FormName = reader["FormName"].ToString()
                });
            }
            return list;
        }
    }
}
