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
    public partial class StaffUC : UserControl
    {
        public StaffUC()
        {
            InitializeComponent();
            LoadStaff();
        }
        #region event and method cho TabControl

        // Hàm load theo tab chọn
        void load()
        {
            if (tabControl1.SelectedTab == tabPage1)
            {
                LoadStaff();
            }
            else
            {
                LoadAccount();
            }
            LoadAccount();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)// Sự kiện chon tab
        {
            load();
        }
        #endregion

        #region event and methods cho Staff
        private void guna2Button6_Click(object sender, EventArgs e)// event thừa
        {}
        int id_staff;
        #region methods
        // Hàm dọn dẹp 
        void Clear1()
        {
            txtTrueName.Text = "";
            txtID.Text = "";
            CbGender.Text = "";
            txtID.Text = "";
            txtAddress.Text = "";
            dtpBirthday.Value = DateTime.Now;
            txtPhone.Text = "";
            txtPosition.Text = "";
        }
        // Hàm lấy danh sách nhân viên
        void LoadStaff()
        {
            DataTable data = DAO.StaffDAO.Instance.GetStaff();
            dgvStaff.DataSource = data;
        }
        // Hàm thêm nhân viên
        void AddStaff()
        {
            string surename = txtTrueName.Text;
            string name = txtID.Text;
            string gender = CbGender.Text;
            string idCard = txtID.Text;
            string address = txtAddress.Text;
            DateTime birthday = dtpBirthday.Value;
            int phone = int.Parse(txtPhone.Text);
            string position = txtPosition.Text;
            if (surename == "" || name == "" || gender == "" || idCard == "" || address == "" || phone == 0 || position == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin");
                return;
            }
            else
            {
                bool result = DAO.StaffDAO.Instance.AddStaff(surename, name, gender, idCard, address, birthday, phone, position);
                if (result)
                {
                    MessageBox.Show("Thêm nhân viên thành công");
                    Clear1();
                    LoadStaff();
                }
                else
                {
                    MessageBox.Show("Thêm nhân viên thất bại");
                }
            }
        }
        // Hàm chỉnh sửa thông tin nhân viên
        void EditStaff()
        {
            string surename = txtTrueName.Text;
            string name = txtID.Text;
            string gender = CbGender.Text;
            string idCard = txtID.Text;
            string address = txtAddress.Text;
            DateTime birthday = dtpBirthday.Value;
            int phone = int.Parse(txtPhone.Text);
            string position = txtPosition.Text;
            if (surename == "" || name == "" || gender == "" || idCard == "" || address == "" || phone == 0 || position == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin");
                return;
            }
            else
            {
                bool result = DAO.StaffDAO.Instance.EditStaff(surename, name, gender, birthday, address, idCard, phone, position, id_staff);
                if (result)
                {
                    MessageBox.Show("Sửa nhân viên thành công");
                    Clear1();
                    LoadStaff();
                }
                else
                {
                    MessageBox.Show("Sửa nhân viên thất bại");
                }
            }
        }
        // Hàm xóa nhân viên sẽ xóa luôn tài khoản
        void deleteStaff()
        {
            DialogResult choice = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này không?", "Xác nhận xóa", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (choice == DialogResult.Cancel)
            {
                return;
            }
            else
            {
                bool result = DAO.StaffDAO.Instance.DeleteStaff(id_staff);
                if (result)
                {
                    MessageBox.Show("Xóa nhân viên thành công");
                    LoadStaff();
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại");
                }
            }
        }

        #endregion
        #region events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddStaff();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            deleteStaff();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditStaff();
        }

        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvStaff.Rows[e.RowIndex];
                id_staff = int.Parse(row.Cells["id_staff"].Value.ToString());
                txtTrueName.Text = row.Cells["surename"].Value.ToString();
                txtID.Text = row.Cells["name"].Value.ToString();
                CbGender.Text = row.Cells["Gender"].Value.ToString();
                txtID.Text = row.Cells["Id_Number"].Value.ToString();
                txtAddress.Text = row.Cells["address"].Value.ToString();
                dtpBirthday.Value = DateTime.Parse(row.Cells["birthday"].Value.ToString());
                txtPhone.Text = row.Cells["phone"].Value.ToString();
                txtPosition.Text = row.Cells["position"].Value.ToString();

            }
        }
        private void dgvStaff_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)// Ẩn cột
        {
            dgvStaff.Columns["id_staff"].Visible = false;

        }

        private void btnAccount_Click(object sender, EventArgs e)//Sựu kiện thêm tài khoản 
        {
            if (id_staff == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để tạo tài khoản");
                return;
            }
            else
            {
                Account f = new Account(id_staff);
                f.ShowDialog();
            }
        }

        #endregion
        #endregion


        #region event and method cho Account
        // Account
        #region method
        // Hàm dọn dẹp
        void Clear2()
        {
            txtUserName.Text = "";
            txtPassword.Text = "";
            txtId2.Text = "";
        }
        // Hàm lấy danh sách tài khoản
        void LoadAccount()
        {
            DataTable data = DAO.AccountDAO.Instance.GetListAccount();
            dgvAccount.DataSource = data;
        }
        // Hàm sửa tài khoản
        void UpdateAccount()
        {
            if (id_staff2 == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để cập nhật");
                return;
            }
            else
            {
                string username = txtUserName.Text;
                string password = txtPassword.Text;
                if (username == "" || password == "")
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin");
                    return;
                }
                else
                {
                    bool result = DAO.AccountDAO.Instance.UpdateAccount(id_staff2, username, password);
                    if (result)
                    {
                        MessageBox.Show("Cập nhật tài khoản thành công");
                        Clear2();
                        LoadAccount();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật tài khoản thất bại");
                    }
                }
            }
        }
        // Hàm xóa tài khoản
        void deleteAccount()
        {
            if (id_staff2 == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa");
                return;
            }
            else
            {
                bool result = DAO.AccountDAO.Instance.DeleteAccount(id_staff2);
                if (result)
                {
                    MessageBox.Show("Xóa tài khoản thành công");
                    LoadAccount();
                }
                else
                {
                    MessageBox.Show("Xóa tài khoản thất bại");
                }
            }
        }
        // hàm tìm tài khoản theo CCCD
        void SearchAccountById(int idnumber)
        {
            idnumber = int.Parse(txtId2.Text);
            DataTable data = DAO.AccountDAO.Instance.SearchAccountByIdStaff(idnumber);
            dgvAccount.DataSource = data;
            Clear2();
        }
        #endregion
        #region event

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
        int id_staff2;
        private void dgvAccount_CellClick(object sender, DataGridViewCellEventArgs e)// Lấy Thông tin tài khoản được chọn
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvAccount.Rows[e.RowIndex];
                id_staff2 = int.Parse(row.Cells["Id_Staff"].Value.ToString());
                txtUserName.Text = row.Cells["UserName"].Value.ToString();
                txtPassword.Text = row.Cells["PassWord"].Value.ToString();
            }
        }

        private void btnEdit2_Click(object sender, EventArgs e)// sự kiện sửa tài khoản
        {
            UpdateAccount();
        }

        private void btnSearch_Click(object sender, EventArgs e)// sự khiện tìm tài khoản theo CCCD
        {
            int idnumber = int.Parse(txtId2.Text);
            SearchAccountById(idnumber);
        }

        private void btnDelete2_Click(object sender, EventArgs e)// Sự kiện xóa tài khoản
        {
            deleteAccount();
        }
        #endregion

        #endregion

        private void dgvAccount_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvAccount.Columns["Id_Acc"].Visible = false;
            dgvAccount.Columns["Id_Staff"].Visible=false;
        }
    }
}
