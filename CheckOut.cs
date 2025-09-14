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
    public partial class CheckOut : Form
    {
         private int id_room;
        int id_Register;
        int? id_ServiceBill; // Sử dụng nullable int để xử lý trường hợp không có dịch vụ
        public CheckOut()
        {
            InitializeComponent();
        }
        // Constructor nhận id phòng từ form trước
        public CheckOut(int id)
        {
            InitializeComponent();
            this.id_room = id;
            LoadCheckOut(id);
        }
        public int Id_room { get => id_room; set => id_room = value; }
        public int Id_Register { get => id_Register; set => id_Register = value; }


        #region methods
        // Các hàm để tách logic ra khỏi UI
        // Hàm load hóa dơn thanh toán
        void LoadCheckOut(int id_room)
        {
            DataTable result1 = CheckOutDAO.Instance.TakeRoomAndCutomer(id_room);// Lấy thông tin phòng và khách hàng
            if (result1.Rows.Count > 0)// Kiểm tra nếu có dữ liệu trả về
            {
                id_Register = Convert.ToInt32(result1.Rows[0]["Id_Register"]);// Lấy id_Register để sử dụng khi insert bill
                string ho = result1.Rows[0]["SureName"].ToString();
                string ten = result1.Rows[0]["Name"].ToString();
                txtCustomer.Text = ho + " " + ten;// Hiển thị tên khách hàng gộp ho và tên
                txtRoom.Text = result1.Rows[0]["RoomNumber"].ToString();
                int DepositValue= int.Parse( result1.Rows[0]["Deposit"].ToString());//Chuyen đổi deposit sang int để format tiền
                txtDeposit.Text = DepositValue.ToString("c0");
                dtpCheckIn.Value = Convert.ToDateTime(result1.Rows[0]["CheckIn"]);// Hiển thị ngày check-in
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin phòng hoặc khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy dịch vụ
            DataTable result2 = CheckOutDAO.Instance.TakeInforService(id_room);// Lấy thông tin dịch vụ theo id phòng
            dtgService.DataSource = result2;// Hiển thị dịch vụ lên DataGridView

            // Tính tổng tiền dịch vụ
            decimal tongTienDichVu = 0;
            foreach (DataRow row in result2.Rows)
            {
                if (decimal.TryParse(row["BillPrice"].ToString(), out decimal gia)) // tính tổng tiền dịch vụ
                {
                    tongTienDichVu += gia;
                }
            }

            // Tính số ngày ở
            DateTime now = dtpCheckOut.Value;
            DateTime checkin;
            if (!DateTime.TryParse(result1.Rows[0]["CheckIn"].ToString(), out checkin))// Lấy ngày check-in từ cơ sở dữ liệu
            {
                MessageBox.Show("Ngày check-in không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int soNgayO = (now - checkin).Days;// Tính số ngày ở
            if (soNgayO <= 0) soNgayO = 1; // Tối thiểu 1 ngày

            // Tính tiền phòng
            if (!int.TryParse(result1.Rows[0]["Price"].ToString(), out int giaPhong))// Lấy giá phòng từ cơ sở dữ liệu
            {
                MessageBox.Show("Giá phòng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            decimal tienPhong = giaPhong * soNgayO;// Tính tiền phòng
            txtRoomPrice.Text = tienPhong.ToString("c0");// Hiển thị tiền phòng

            // Tổng tiền = dịch vụ + tiền phòng
            decimal tongTien = tongTienDichVu + tienPhong;
            txtTotal.Text = tongTien.ToString("c0");

            // Tính tiền phải trả (net)
            if (decimal.TryParse(txtDeposit.Text, out decimal datCoc))//Chuyen đổi deposit sang decimal để tính toán
            {
                decimal net = tongTien - datCoc;
                txtNet.Text = net.ToString("c0");
            }
            else
            {
                txtNet.Text = tongTien.ToString("c0"); // Nếu không có đặt cọc
            }
            // Lấy id_ServiceBill để sử dụng khi insert bill
            id_ServiceBill = null;
            if (result2.Rows.Count > 0 )
            {
                id_ServiceBill = Convert.ToInt32(result2.Rows[0]["Id_ServiceBill"]);
            }
            else
            {
                id_ServiceBill = null; // Không có dịch vụ
            }
        }
        // Hàm tạo hóa đơn
        void InsertBill()
        {
            DateTime CheckOut = DateTime.Now;
            int Total = int.Parse(txtTotal.Text, NumberStyles.Currency);// Chuyển đổi chuỗi tiền tệ sang int
            int AmountDue = int.Parse(txtNet.Text,NumberStyles.Currency);
            string Status = "Đã thanh toán";
            float RoomPrice = float.Parse(txtRoomPrice.Text, NumberStyles.Currency);
            string Note = "null";
            bool result = CheckOutDAO.Instance.InsertBill(id_Register, id_ServiceBill, CheckOut, Total, AmountDue, Status, Note, RoomPrice);
            if (result)
            {
                MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RoomDAO.Instance.UpdateRoomStatus(id_room);
                this.Close();
            }
            else
            {
                MessageBox.Show("Thanh toán thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
        #region events
        private void guna2Button1_Click(object sender, EventArgs e)// Nút thanh toán
        {
            InsertBill();
        }

        private void dtgService_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)// Ẩn cột không cần thiết và định dạng tiền
        {
            dtgService.Columns["Id_ServiceBill"].Visible = false;
            dtgService.Columns["Id_Service"].Visible = false;
            dtgService.Columns["BillPrice"].DefaultCellStyle.Format = "N0";

        }
        #endregion
    }
}
