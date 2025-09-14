using HotelManagamentSystem.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace HotelManagamentSystem
{
    public partial class ServiceBill : Form
    {
        public ServiceBill()
        {
            InitializeComponent();
        }
        private int id_Room;

        public int Id_Room { get => id_Room; set => id_Room = value; }
        public ServiceBill(int id)// Hàm khởi tạo với tham số id phòng
        {
            InitializeComponent();
            this.Id_Room = id;
            loadServiceBill();
        }
        int id_service;
        #region methods

        // Hàm load hóa đơn dịch vụ
        void loadServiceBill()
        {
            
            DataTable data = DAO.ServiceBillDAO.Instance.LoadServiceBillById(this.Id_Room);
            guna2DataGridView1.DataSource = data;
            DataTable data1 = DAO.ServiceDAO.Instance.ServiceLoad();
            foreach (DataRow item in data1.Rows)
            {
                cbService.Items.Add(item["NameService"].ToString());// Thêm tên dịch vụ vào ComboBox
            }
        }
        // Hàm hiện giá dịch vụ
        void ShowPrice(string name)
        {
            DataTable dt = ServiceDAO.Instance.GetServiceByName(name);
            txtPrice.Text = dt.Rows[0]["ServicePrice"].ToString();
            id_service = Convert.ToInt32(dt.Rows[0]["Id_Service"]);
        }
        /// Hàm thêm hóa đơn dịch vụ
        void InsertServiceBill(int idRoom, int idService, DateTime date ,int price)
        { 
            bool result = DAO.ServiceBillDAO.Instance.InsertSericeBill(idRoom, idService, date, price);
            if (result)
            {
                MessageBox.Show("Thêm dịch vụ thành công ", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadServiceBill();
            }
            else
            {
                MessageBox.Show("Thêm dịch vụ thất bại", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// Hàm sửa hóa đơn dịch vụ
        void EditServiceBill()
        {
            int idRoom = this.Id_Room;
            int idService = id_Service;
            DateTime date = dtpDate.Value;
            int price = int.Parse(txtBillPrice.Text.Replace(",", "").Replace(".", ""));
            string note = txtBillPrice.Text;
            if (check == 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần sửa", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (price <= 0)
            {
                MessageBox.Show("Vui lòng nhập giá dịch vụ", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                bool result = DAO.ServiceBillDAO.Instance.EditServiceBill(idRoom, idService, date, price);
                if (result)
                {
                    MessageBox.Show("Sửa dịch vụ thành công ", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtBillPrice.Clear();
                    txtQuantity.Clear();
                    txtPrice.Clear();
                    loadServiceBill();
                }
                else
                {
                    MessageBox.Show("Sửa dịch vụ thất bại", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /// Hàm xóa dịch vụ
        void DeleteServiceBill()
        {
            int idRoom = this.Id_Room;
            int idService = id_Service;
            bool result = DAO.ServiceBillDAO.Instance.DeleteServiceBill(idRoom, idService);
            if (result)
            {
                MessageBox.Show("Xóa dịch vụ thành công ", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loadServiceBill();
            }
            else
            {
                MessageBox.Show("Xóa dịch vụ thất bại", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Hàm hiện tổng tiền dịch vụ
        void ShowBillPrice()
        {
            if (int.TryParse(txtPrice.Text, out int price) && int.TryParse(txtQuantity.Text, out int quantity))
            {
                int total = price * quantity;
                txtBillPrice.Text = total.ToString("N0"); // Hiển thị có dấu phân cách hàng nghìn
            }
            else
            {
                txtBillPrice.Text =""; // Xóa nếu nhập sai
            }
        }
        #endregion
        #region events
        //Sự kiện Lấy tên dich vụ và hiện giá
        private void cbService_SelectedIndexChanged(object sender, EventArgs e)
        { string name = cbService.SelectedItem.ToString();
            ShowPrice(name);
        }
        //Sự kiện thêm hóa đơn dịch vụ
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int idRoom = this.Id_Room;
            int idService = id_service;
            DateTime date = dtpDate.Value;
            string priceText = txtBillPrice.Text.Replace(",", "").Replace(".", "");// Loại bỏ dấu phẩy và dấu chấm
            if (!int.TryParse(priceText, out int price) || idService <= 0 || price <= 0)// Kiểm tra nếu giá không hợp lệ
            {
                MessageBox.Show("Vui lòng chọn dịch vụ", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                InsertServiceBill(idRoom, idService, date, price);
                txtBillPrice.Clear();
                txtQuantity.Clear();
                txtPrice.Clear();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }
        int id_Service;// Biến lưu trữ id dịch vụ được chọn
        int check = 0;// Biến kiểm tra xem đã chọn dịch vụ để sửa chưa
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            check = 1;
            if (index >= 0)// Kiểm tra nếu chỉ số hàng hợp lệ
            {
                id_Service= Convert.ToInt32(guna2DataGridView1.Rows[index].Cells["Id_Service"].Value);
                txtBillPrice.Text = guna2DataGridView1.Rows[index].Cells["BillPrice"].Value.ToString();
                cbService.Text = guna2DataGridView1.Rows[index].Cells["NameService"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(guna2DataGridView1.Rows[index].Cells["Date"].Value);
                txtBillPrice.Text = guna2DataGridView1.Rows[index].Cells["BillPrice"].Value.ToString();
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)// Sự kiện sửa hóa đơn dịch vụ
        {   
            EditServiceBill();
        }

        private void btnDelete_Click(object sender, EventArgs e)// Sự kiện xóa hóa đơn dịch vụ
        {
           
            DeleteServiceBill();
        }

        private void guna2DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)// Ẩn cột id dịch vụ
        {
            guna2DataGridView1.Columns["id_Service"].Visible = false;
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)// Sự kiện hiện tổng tiền dịch vụ khi thay đổi số lượng
        {
            ShowBillPrice();
        }
        #endregion
    }
}
