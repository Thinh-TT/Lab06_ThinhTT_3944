using Lab06.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06.BUS
{
    public class GiaoDichBUS
    {
        Model1 db = new Model1();

        public List<GiaoDichView> GetAll()
        {
            return db.GiaoDiches.Select(gd => new GiaoDichView
            {
                ID = gd.Id,
                LoaiGD = gd.SoTien > 0 ? "Nhận tiền" : "Rút tiền",
                SoTien = Math.Abs(gd.SoTien),
                NoiDung = gd.NoiDung
            }).ToList();
        }

        public string GetSTKByGiaoDichID(int id)
        {
            return db.GiaoDiches
                     .Where(x => x.Id == id)
                     .Select(x => x.STK)
                     .FirstOrDefault();
        }
        public decimal GetSoDuCuoiKy(string stk)
        {
            // Số dư đầu kỳ
            decimal soDuDauKy = db.TaiKhoans
                                  .Where(t => t.STK == stk)
                                  .Select(t => t.SoDuDauKy)
                                  .FirstOrDefault();

            // Tổng giao dịch
            decimal tongGiaoDich = db.GiaoDiches
                                     .Where(g => g.STK == stk)
                                     .Sum(g => (decimal?)g.SoTien) ?? 0;

            return soDuDauKy + tongGiaoDich;
        }
        public void Add(GiaoDich gd)
        {
            db.GiaoDiches.Add(gd);
            db.SaveChanges();
        }
    }
}
