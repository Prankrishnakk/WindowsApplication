using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp.Models;

namespace WinFormsApp.Interfaces
{
    public interface IMenuRepository
    {
        List<Menu> GetAll();
    }
}
