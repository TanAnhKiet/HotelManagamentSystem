using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagamentSystem
{
    public partial class Account : Form
    {
        int id_staff;

        public int Id_staff { get => id_staff; set => id_staff = value; }

        public Account()
        {
            InitializeComponent();
        }
        // Constructor truyền vào id_staff
        public Account(int id_staff)
        {
            InitializeComponent();
            this.Id_staff = id_staff;
        }
        #region method
        // Hàm để tách code ra khỏi UI
        //Hàm thêm tài khoản
        void AddAccount()
        {
            int Id_staff = this.Id_staff;
            string username = txtUserName.Text;
            string password = txtPassWord.Text;
            HMACMD5 hmac = new HMACMD5(Encoding.UTF8.GetBytes("hotel"));//Khởi tạo HMACMD5 với khóa "hotel"
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));// Mã hóa mật khẩu
            password = Convert.ToBase64String(hash);// Chuyển đổi mảng byte thành chuỗi Base64 để lưu vào cơ sở dữ liệu

            if (username == "" || password == "")//Kiểm tra nếu có thông tin chưa được điền đầy đủ
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin");
                return;
            }
            else
            {
                bool result = DAO.AccountDAO.Instance.InsertAccount(Id_staff, username, password);
                if (result)
                {
                    MessageBox.Show("Thêm tài khoản thành công");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Thêm tài khoản thất bại");
                }
            }
        }
        #endregion
        #region event
        private void btnAccept_Click(object sender, EventArgs e) //Sự kiện khi nhấn nút thêm tài khoản
        {
            AddAccount();
        }
        #endregion
    }
}
