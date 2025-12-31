using Lab06.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab06.BUS;

namespace Lab06.GUI
{
    public partial class Form1 : Form
    {
        TaiKhoanBLL tkBLL = new TaiKhoanBLL();
        GiaoDichBLL gdBLL = new GiaoDichBLL();
        GiaoDichBUS gdBUS = new GiaoDichBUS();
        private bool isSortAsc = true;
        Model1 db = new Model1();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            createdgv();
            LoadComboBoxSTK();
            LoadDataGridView();
        }

        private void createdgv()
        {
            dgvDSGD.AutoGenerateColumns = false;
            dgvDSGD.Columns.Clear();

            dgvDSGD.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ID",
                HeaderText = "ID",
                DataPropertyName = "ID"
            });

            dgvDSGD.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LoaiGD",
                HeaderText = "Loại GD",
                DataPropertyName = "LoaiGD"
            });

            dgvDSGD.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoTien",
                HeaderText = "Số tiền",
                DataPropertyName = "SoTien"
            });

            dgvDSGD.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NoiDung",
                HeaderText = "Nội dung",
                DataPropertyName = "NoiDung",
                Width = 200
            });
        }

        private void LoadDataGridView()
        {
            dgvDSGD.AutoGenerateColumns = false;
            dgvDSGD.DataSource = gdBLL.GetAll();
        }

        private void LoadComboBoxSTK()
        {
            var listTK = tkBLL.GetAll();

            cbbSoTK.DataSource = listTK;
            cbbSoTK.DisplayMember = "STK";
            cbbSoTK.ValueMember = "STK";

            if (listTK.Count > 0)
                cbbSoTK.SelectedIndex = 0;
        }

        private void dgvDSGD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDSGD.Rows[e.RowIndex];

            // 1. Loại giao dịch
            string loaiGD = row.Cells["LoaiGD"].Value.ToString();
            cbbGD.Text = loaiGD;

            // 2. Số tiền
            txtSoTien.Text = row.Cells["SoTien"].Value.ToString();

            // 3. Nội dung
            rtbNoiDung.Text = row.Cells["NoiDung"].Value?.ToString();

            // 4. Số tài khoản (cần lấy từ DB theo ID)
            int id = Convert.ToInt32(row.Cells["ID"].Value);

            // Gọi BUS để lấy STK
            string stk = gdBUS.GetSTKByGiaoDichID(id);
            cbbSoTK.SelectedValue = stk;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoTien.Text.Trim(), out int soTien)
        || soTien < 1 || soTien > 100000000)
            {
                MessageBox.Show("Vui lòng nhập số tiền từ 1-100000000!");
                return;
            }

            string stk = cbbSoTK.SelectedValue.ToString();
            string loaiGD = cbbGD.Text;

            // ===== 3.2 Kiểm tra rút tiền =====
            if (loaiGD == "Rút tiền")
            {
                decimal soDuCuoiKy = gdBUS.GetSoDuCuoiKy(stk);

                if (soTien > soDuCuoiKy)
                {
                    MessageBox.Show("Tài khoản không đủ số tiền để rút!");
                    return;
                }

                soTien = -soTien; // lưu số âm
            }

            // ===== 3.3 Thêm giao dịch =====
            GiaoDich gd = new GiaoDich
            {
                STK = stk,
                SoTien = soTien,
                NoiDung = rtbNoiDung.Text.Trim()
            };

            gdBUS.Add(gd);

            MessageBox.Show("Thêm mới giao dịch thành công!");

            // ===== 3.4 Reload & Reset =====
            LoadDataGridView();
            ResetForm();
        }

        private void ResetForm()
        {
            if (cbbSoTK.Items.Count > 0)
                cbbSoTK.SelectedIndex = 0;

            cbbGD.SelectedIndex = 0;
            txtSoTien.Clear();
            rtbNoiDung.Clear();
        }

        private void sapxepGDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvDSGD.DataSource = gdBLL.GetAllSortedByID(isSortAsc);

            sapxepGDToolStripMenuItem.Text = isSortAsc
                ? "Sắp xếp ID giảm dần"
                : "Sắp xếp ID tăng dần";

            isSortAsc = !isSortAsc;
        }

        private void tongtiennhanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var list = gdBLL.GetTongTienNhanTheoTaiKhoan();

            if (list.Count == 0)
            {
                MessageBox.Show("Chưa có giao dịch nhận tiền nào!");
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SỐ TIỀN ĐÃ NHẬN ĐƯỢC CỦA CÁC TÀI KHOẢN");
            sb.AppendLine("--------------------------------------");

            foreach (var item in list)
            {
                sb.AppendLine(
                    $"{item.STT}. STK: {item.STK} - Tổng tiền nhận: {item.TongTienNhan:N0} VNĐ"
                );
            }

            MessageBox.Show(sb.ToString(), "Thống kê tiền nhận");
        }
    }
}
