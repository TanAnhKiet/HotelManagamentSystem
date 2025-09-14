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
using HotelManagamentSystem.DAO;

namespace HotelManagamentSystem
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        #region methods
        // Hàm kiểm tra đăng nhập
        
        void Check_Login()
        {

            string username = txtUserName.Text;
            string password = txtPassword.Text;
            HMACMD5 hmac = new HMACMD5(Encoding.UTF8.GetBytes("hotel"));
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            password = Convert.ToBase64String(hash);
            if ((string.IsNullOrWhiteSpace(username)) || (string.IsNullOrWhiteSpace(password)))
            {
                lbNotice2.Visible = true;
                txtPassword.Clear();
                txtUserName.Clear();
                lbNotice1.Visible = false;
            }
            else
            {
                lbNotice2.Visible = false;
                bool Account=AccountDAO.Instance.TakeAccount(username, password);
                if (Account)
                {

                    Home main = new Home();
                    this.Hide();
                    main.ShowDialog();
                    txtPassword.Clear();
                    txtUserName.Clear();
                }
                else
                {
                    lbNotice1.Visible = true;
                    txtPassword.Clear();
                    txtUserName.Clear();
                }
            }
        }
        #endregion
        #region events
        private void btnLogin_Click(object sender, EventArgs e)// Sự kiện click button Login
        {
            Check_Login();
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e) // Sự kiện check/uncheck hiện mật khẩu
        {
            txtPassword.UseSystemPasswordChar =!guna2CheckBox1.Checked;
        }
        #endregion
    }
}