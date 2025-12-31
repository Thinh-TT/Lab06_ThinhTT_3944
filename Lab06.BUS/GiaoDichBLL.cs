using Lab06.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06.BUS
{
    public class GiaoDichBLL
    {
        private Model1 db = new Model1();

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
        public List<object> GetAllSortedByID(bool isAsc)
        {
            using (Model1 db = new Model1())
            {
                var query = db.GiaoDiches.Select(g => new
                {
                    ID = g.Id,
                    LoaiGD = g.SoTien > 0 ? "Nạp tiền" : "Rút tiền",
                    SoTien = Math.Abs(g.SoTien),
                    NoiDung = g.NoiDung
                });

                if (isAsc)
                    return query.OrderBy(g => g.ID).ToList<object>();
                else
                    return query.OrderByDescending(g => g.ID).ToList<object>();
            }
        }
        public List<TongTienNhanDTO> GetTongTienNhanTheoTaiKhoan()
        {
            using (Model1 db = new Model1())
            {
                // 1. Query DB (KHÔNG có index)
                var data = db.GiaoDiches
                    .Where(g => g.SoTien > 0)
                    .GroupBy(g => g.STK)
                    .Select(g => new
                    {
                        STK = g.Key,
                        TongTienNhan = g.Sum(x => x.SoTien)
                    })
                    .ToList();

                // 2. Đánh STT trong bộ nhớ
                var result = data
                    .Select((x, index) => new TongTienNhanDTO
                    {
                        STT = index + 1,
                        STK = x.STK,
                        TongTienNhan = x.TongTienNhan
                    })
                    .ToList();

                return result;
            }
        }
    }
}
