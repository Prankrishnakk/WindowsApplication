using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp.Models;

namespace WinFormsApp.Interfaces
{
    public interface IItemRepository
    {
        List<Item> GetAll();
        Item GetById(int id);
        void Insert(Item item);
        void Update(Item item);
        void Delete(int id);
    }
}
