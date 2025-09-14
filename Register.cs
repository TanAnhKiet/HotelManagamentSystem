using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using HotelManagamentSystem.DAO;
using System.Text.RegularExpressions;
namespace HotelManagamentSystem
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }
        int id;


        public int Id { get => id; set => id = value; }


        public Register(int id_Room)// tạo constructor nhận id phòng từ form trước
        {
            InitializeComponent();
            id = id_Room;

        }
        #region method
        // Hàm thêm đăng ký
        void InsertRegister()
        {
            string trueName = txtTrueName.Text;
            string name = txtName.Text;
            string gender = cbGender.SelectedItem.ToString();
            int phone = int.Parse(txtPhone.Text);
            string gmail = txtGmail.Text;
            string nationality = txtNationality.Text;
            string idCard = txtID.Text;
            string Checkin = dtpCheckin.Value.ToString("yyyy-MM-dd");
            int idRoom = id;
            int deposit = int.Parse(txtDeposit.Text.Replace(",", "").Replace(".", ""));//Xóa dấu phẩy và dấu chấm trước khi chuyển đổi sang int
            string Note = txtNote.Text;
            if (string.IsNullOrEmpty(trueName) || string.IsNullOrEmpty(name) || phone <= 0 || string.IsNullOrEmpty(gmail) || string.IsNullOrEmpty(nationality) || string.IsNullOrEmpty(idCard) || deposit <= 0)//Kiểm tra nếu có trường nào rỗng hoặc số điện thoại, tiền đặt cọc <=0
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                int result = RegisterDAO.Instance.InsertRegister(idRoom, trueName, name, gender, nationality, phone, gmail, idCard, Checkin, deposit, Note);
                if (result > 0)
                {
                    MessageBox.Show("Thêm đăng ký thành công");
                    Home home = new Home();
                    home.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Thêm đăng ký thất bại");
                }
            }
        }

        #endregion
        #region event
        // Sự kiện nút thêm đăng ký
        private void btnAccept_Click(object sender, EventArgs e)
        {
            InsertRegister();
        }

        private void txtDeposit_TextChanged(object sender, EventArgs e)// Sự kiện định dạng tiền tệ cho textbox tiền đặt cọc
        {
            string price = txtDeposit.Text.Replace(",", "").Replace(".", "");
            if (int.TryParse(price, out int value))
            {
                txtDeposit.Text = string.Format("{0:N0}", value);
                txtDeposit.SelectionStart = txtDeposit.Text.Length; // Đặt con trỏ về cuối chuỗi
            }
            else
            {
                txtDeposit.Text = "";
            }
        }
        #endregion

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();

            // Chỉ kiểm tra khi đủ 10 ký tự
            if (phone.Length == 10)
            {
                Regex regex = new Regex(@"^0\d{9}$");
                if (!regex.IsMatch(phone))
                {
                    MessageBox.Show("Vui lòng nhập số điện thoại hợp lệ (10 chữ số, bắt đầu bằng 0)", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPhone.Text = "";
                }
            }
        }
    }
}
