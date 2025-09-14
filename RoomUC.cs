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
    public partial class RoomUC : UserControl
    {
        public RoomUC()
        {
            InitializeComponent();
            LoadRoom();
        }
        #region event
        private void btnRegister_Click(object sender, EventArgs e) // Sự kiện khi nhấn nút Đăng ký
        {
            if (check == 0)//Kiem tra đã chọn phòng chưa
            { MessageBox.Show("Vui lòng chọn phòng"); }
            else
            {
                if (status == "Có người")//Phòng đã được thuê ko thể đăng ký
                {
                    MessageBox.Show("Phòng đã được thuê");
                    return;
                }
                else//hioen form đăng ký
                {
                    Register register = new Register(id_Room);
                    register.FormClosed += Register_FormClosed;
                    register.Show();// Use ShowDialog for modal behavior
                }
            }
        }
        private void btnCheckOut_Click(object sender, EventArgs e) // Sự kiện khi nhấn nút Thanh toán
        {
           
            if (check == 0)//Kiem tra đã chọn phòng chưa
            {
                MessageBox.Show("Vui lòng chọn phòng");
            }
            else
            {
                if (status == "Trống")//Phòng chưa được thuê ko thể thanh toán
                {
                    MessageBox.Show("Phòng chưa được thuê");
                    return;
                }
                else //hioen form thanh toán
                {
                    CheckOut checkOut = new CheckOut(id_Room);
                    checkOut.FormClosed += CheckOut_FormClosed;
                    checkOut.Show();
                    check = 0;// Use ShowDialog for modal behavior
                }
            }
        }
        int check = 0;//Biến kiểm tra đã chọn phòng chưa
        int id_Room;//Biến lưu id phòng
        string status;//Biến lưu trạng thái phòng

        private void Btn_Click(object sender, EventArgs e) // Sự kiện khi nhấn vào  nút phòng
        {
            check = 1;//Đã chọn phòng
            Button btn = sender as Button;//Lấy button được nhấn
            id_Room = (btn.Tag as DTO.Room).Id;//Lấy id phòng
            status = (btn.Tag as DTO.Room).Status1;//Lấy trạng thái phòng
            ShowRoomInfo(id_Room);
        }
        private void btnService_Click(object sender, EventArgs e)// Sự kiện khi nhấn nút Dịch vụ
        {
            if (check == 0)//Kiem tra đã chọn phòng chưa
            {
                MessageBox.Show("Vui lòng chọn phòng");
            }
            else
            {
                if (status == "Trống")//Phòng chưa được thuê ko thể sử dụng dịch vụ
                {
                    MessageBox.Show("Phòng chưa được thuê");
                    return;
                }
                else//hiên thị form dịch vụ
                {
                    ServiceBill serviceBill = new ServiceBill(id_Room);
                    serviceBill.ShowDialog();
                    this.Show();
                }
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)// Sự kiện khi nhấn nút Sửa
        {
            if (check == 0)//Kiem tra đã chọn phòng chưa
            {
                MessageBox.Show("Vui lòng chọn phòng");
                return;
            }
            else//Sửa thông tin phòng
            {
                string type = CbType.SelectedItem.ToString();
                string status = CbStatus.SelectedItem.ToString();
                int price = int.Parse(txtPrice.Text, NumberStyles.Currency);
                if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(status) || string.IsNullOrEmpty(txtPrice.Text))//Kiểm tra nếu có trường nào rỗng
                {
                    MessageBox.Show("Vui lòng chọn thông tin đầy đủ");
                }
                else
                {
                    EditRoom(id_Room, type, status, price);
                    LoadRoom();
                }
            }
        }
        #endregion

        #region method
        //Hàm Load danh sách phòng
        void LoadRoom()
        { 
            flpRoom.Controls.Clear();
            List<DTO.Room> listRoom = DAO.RoomDAO.Instance.GetListRoom();
            foreach (DTO.Room item in listRoom)//Tạo button cho từng phòng
            {
                Button btn = new Button() { Width = 120, Height = 120};
                btn.Text = item.RoomNumber1 + Environment.NewLine + item.Status1;
                btn.Click += Btn_Click;
                btn.Tag = item;
                switch (item.Status1)
                {
                    case "Trống":
                        btn.BackColor = Color.Aqua; 
                        break;
                    case "Có người":
                        btn.BackColor = Color.LightGreen;
                        break;
                    default:
                        btn.BackColor = Color.LightPink;
                        break;
                }
                flpRoom.Controls.Add(btn);//Thêm button vào flowlayoutpanel
            }
        }
        //Hàm hiển thị thông tin phòng
        void ShowRoomInfo(int id)
        {
            DTO.Room room = DAO.RoomDAO.Instance.GetRoomByID(id);//Lấy thông tin phòng theo id
            txtNumber.Text = room.RoomNumber1;
            CbType.SelectedItem = room.Type1.ToString();
            CbStatus.SelectedItem = room.Status1.ToString();
            txtPrice.Text = room.Price1.ToString("c0");
            txtNote.Text = room.Note1;
        }
        //Hàm sửa thông tin phòng
        void EditRoom(int id,string type,string status,int price)
        {
            bool result = RoomDAO.Instance.UpdateRoom(id,type,status,price);
            if (result)
            {
                MessageBox.Show("Sửa thông tin thành công");
                LoadRoom();
            }
            else
            {
                MessageBox.Show("Sửa thông tin thất bại!");
            }
        }
        //Hàm xử lý sự kiện khi đóng form Register và CheckOut
        private void Register_FormClosed(object sender, FormClosedEventArgs e)
        {
            flpRoom.Controls.Clear();
            this.Show();
            LoadRoom();
        }
        private void CheckOut_FormClosed(object sender, FormClosedEventArgs e)
        {
            flpRoom.Controls.Clear();
            this.Show();
            LoadRoom();
        }
        #endregion
    }
}
