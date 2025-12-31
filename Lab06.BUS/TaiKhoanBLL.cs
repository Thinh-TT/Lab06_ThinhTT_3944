using Lab06.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06.BUS
{
    public class TaiKhoanBLL
    {
        private Model1 db = new Model1();

        public List<TaiKhoan> GetAll()
        {
            return db.TaiKhoans.ToList();
        }
    }
}
