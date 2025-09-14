using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagamentSystem
{
    public partial class ServiceUC : UserControl
    {
        public ServiceUC()
        {
            InitializeComponent();
            LoadService();
            txtPrice.Text = string.Format("c0");// Đặt giá trị mặc định cho txtPrice là 0 với định dạng tiền tệ
        }
        int id;// Biến lưu trữ id dịch vụ được chọn

        int check = 0;// Biến kiểm tra xem đã chọn dịch vụ nào chưa
        #region methods
        // Hàm load dịch vụ
        void LoadService()
        {
            DataTable dt = new DataTable();
            dt = DAO.ServiceDAO.Instance.ServiceLoad();
            dgvService.DataSource = dt;
        }
        // Hàm thêm dịch vụ
        void AddService(string name, int price)
        {
            if (DAO.ServiceDAO.Instance.ServiceInsert(name, price))
            {
                MessageBox.Show("Thêm dịch vụ thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadService();
            }
            else
            {
                MessageBox.Show("Thêm dịch vụ thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Hàm sửa dịch vụ
        void EditService(int id, string name, int price)
        {

            if (DAO.ServiceDAO.Instance.ServiceUpdate(id, name, price))
            {
                MessageBox.Show("Sửa dịch vụ thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadService();
            }
            else
            {
                MessageBox.Show("Sửa dịch vụ thất bại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Hàm tìm kiếm dịch vụ
        void searchService(string name, string price)
        {
            if (string.IsNullOrEmpty(name)) // kiểm tra xem tên dịch vụ có trống
            {
                MessageBox.Show("Vui lòng nhập tên dịch vụ để tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if(!string.IsNullOrEmpty(price)) // Không tìm kiếm theo giá
            {
                MessageBox.Show("Vui lòng chỉ nhập tên dịch vụ để tìm kiếm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DataTable dt = new DataTable();
                dt = DAO.ServiceDAO.Instance.SearchServiceByName(name);
                if (dt.Rows.Count > 0)
                {
                    dgvService.AutoGenerateColumns = true;
                    dgvService.DataSource = dt;
                    dgvService.Columns["ServicePrice"].DefaultCellStyle.Format = "c0"; // Định dạng cột giá thành tiền
                    txtService.Clear();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dịch vụ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadService();
                }
            }
        }
        // Hàm kiểm tra dịch vụ có được dùng trước khi xóa
         bool CheckServiecIsOnUse(int id) 
        {
            return DAO.ServiceDAO.Instance.CheckServiceIsOnUse(id);
        }

        #endregion
        #region
        // Sự kiện thêm dich vụ
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtService.Text;
            int price = int.Parse(txtPrice.Text, NumberStyles.Currency);
            AddService(name, price);
            LoadService();
            txtPrice.Clear();
            txtService.Clear();
        }
        // Sự kiện khi click vào 1 ô trong datagridview
        private void dgvService_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            check = 1;
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = dgvService.Rows[e.RowIndex];
                id = Convert.ToInt32(row.Cells["Id_Service"].Value); // "ID" là tên cột trong DataTable
                txtPrice.Text = txtPrice.Text = Convert.ToDecimal(row.Cells["ServicePrice"].Value)
                 .ToString("c", CultureInfo.GetCultureInfo("vi-VN")); 
                txtService.Text = row.Cells["NameService"].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (check == 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ để sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string Name = txtService.Text;
                int Price = int.Parse(txtPrice.Text, NumberStyles.Currency);
                EditService(id, Name, Price);
            }
        }
        // Sự kiện xóa dịch vụ
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (check == 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if(CheckServiecIsOnUse(id))
            {
                MessageBox.Show("Dịch vụ đang được sử dụng, không thể xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    bool Result = DAO.ServiceDAO.Instance.ServiceDelete(id);

                    if (Result)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadService(); // Cập nhật lại bảng
                        txtPrice.Clear();
                        txtService.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }

        }
        private void brnSearch_Click(object sender, EventArgs e)
        {
            string name = txtService.Text;
            string  price = txtPrice.Text;
            searchService(name,price);
        }

        #endregion

        private void dgvService_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvService.Columns["ServicePrice"].DefaultCellStyle.Format = "c"; // Định dạng cột giá thành tiền
            dgvService.Columns["Id_Service"].Visible = false;
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)// nhập giá theo định dạng tiền
        {
            string priceText = txtPrice.Text.Replace(",", "").Replace(".", "");
            if (int.TryParse(priceText, out int value))
            {
                txtPrice.TextChanged -= txtPrice_TextChanged;
                txtPrice.Text = value.ToString("N0"); // Định dạng kiểu tiền cho int
                txtPrice.SelectionStart = txtPrice.Text.Length;
                txtPrice.TextChanged += txtPrice_TextChanged;
            }
        }
    }
}

