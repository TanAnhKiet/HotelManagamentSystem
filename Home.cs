using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagamentSystem
{
    public partial class Home : Form
    {
        #region events
        public Home()
        {
            InitializeComponent();
            ShowUcerControl(roomUC);
            MovePanel(btnRoom);

        }
        RoomUC roomUC = new RoomUC();
        private void Home_Load(object sender, EventArgs e) { }//event thừa do ấn nhầm
        private void btnRoom_Click(object sender, EventArgs e)//event click button Room
        {
           
            ShowUcerControl(roomUC);
            MovePanel(btnRoom);
        }
        private void btnReport_Click(object sender, EventArgs e)//event click button Report
        {
            ReportUC reportUC = new ReportUC();
            ShowUcerControl(reportUC);
            MovePanel(btnReport);
        }

        private void btnStaff_Click(object sender, EventArgs e)//event click button Staff
        {
            StaffUC staffUC = new StaffUC();
            ShowUcerControl(staffUC);
            MovePanel(btnStaff);
        }

        private void btnLogOut_Click(object sender, EventArgs e)//event click button LogOut
        {
            CloseHome();
        }
        private void btnService_Click(object sender, EventArgs e)//event click button Service
        {
            ServiceUC serviceUC = new ServiceUC();
            ShowUcerControl(serviceUC);
            MovePanel(btnService);
        }
        #endregion
        #region methods
        //Hàm hiển thị UserControl 
        void ShowUcerControl(UserControl Uc)// Show UserControl
        {
            Uc.Dock = DockStyle.Fill;
            PlControl.Controls.Clear();
            PlControl.Controls.Add(Uc);
            Uc.BringToFront();
        }
        //Hàm di chuyển Panel
        void MovePanel(Guna2Button button)// Move Panel
        {
            PlMove.Width = button.Width;
            PlMove.Left = button.Left;
            PlMove.Top = button.Bottom+10; // đặt ngay dưới nút
            ;
        }
        void CloseHome()
        {
            DialogResult result = MessageBox.Show(
        "Bạn có chắc chắn muốn thoát không?",
        "Xác nhận thoát",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
        #endregion


    }
}
