using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using HotelManagamentSystem.DAO;

namespace HotelManagamentSystem
{
    public partial class ReportUC : UserControl
    {
        public ReportUC()
        {
            InitializeComponent();
            LoadRegister();
        }
        private void ReportUC_Load(object sender, EventArgs e)
        { 
        }
        #region event and methods cho tab control
        void ShowUc()
        {
            if (tabControl1.SelectedTab == TabRegister)
            {
                LoadRegister();
            }
            else if (tabControl1.SelectedTab == TabCheckOut)
            {
                LoadBill();
            }
            else if (tabControl1.SelectedTab == TabRevenue)
            {
            }
            else
            {
            }
        }
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowUc();
        }

        #endregion


        //Register User Control
        #region methods and events cho Registe
        #region methods
        //Hàm xóa trắng các textbox trong Register User Control
        void ClearRegister() 
        {
            txtId.Text = "";
            txtPhone.Text = "";
            dtpBegin.Value = DateTime.Now;
            dtpEnd.Value = DateTime.Now;
            dtpBegin.Checked = false;
            dtpEnd.Checked = false;
        }
        //Hàm load dữ liệu lên datagridview trong Register User Control
        void LoadRegister()
        {
            DataTable dt = RegisterDAO.Instance.TakeAllRegister();
            dtgvRegister.DataSource = dt;
            dtgvRegister.Columns["Deposit"].DefaultCellStyle.Format = "c0";
            dtgvRegister.AutoResizeColumns();
        }
        //Hàm tìm kiếm trong Register User Control
        void searchRegister()
        {
            string id = txtId.Text;
            int phone = 0;
            bool isPhone = int.TryParse(txtPhone.Text, out phone);
            DateTime? begin = null;//nullable DateTime
            DateTime? end = null;//nullable DateTime
            if (dtpBegin.Checked)//nếu checkbox được check thì gán giá trị ngày tháng vào biến begin
                begin = dtpBegin.Value.Date;
            if (dtpEnd.Checked)//nếu checkbox được check thì gán giá trị ngày tháng vào biến end
                end = dtpEnd.Value;

            if (!string.IsNullOrWhiteSpace(id) || isPhone)//nếu id khác rỗng hoặc phone là số sẽ tìm kiếm theo id hoặc phone
            {
                DataTable dt = RegisterDAO.Instance.SearchRegisterByIdOrPhone(id, phone);
                dtgvRegister.DataSource = dt;
                dtgvRegister.AutoResizeColumns();
                ClearRegister();

            }
            else if (begin != null && end != null)//nếu begin và end khác null sẽ tìm kiếm theo khoảng thời gian
            {
                MessageBox.Show("Ngày bắt đầu : " + begin.ToString());
                MessageBox.Show("Ngày Kết Thúc " + end.ToString());
                DataTable dt = RegisterDAO.Instance.SearchRegisterByDate(begin, end);
                dtgvRegister.DataSource = dt;
                dtgvRegister.AutoResizeColumns();
                ClearRegister();

            }
            else if (begin != null && end == null)//nếu begin khác null và end null sẽ tìm kiếm từ begin đến hiện tại
            {
                MessageBox.Show("Ngày : " + begin.ToString());
                DataTable dt = RegisterDAO.Instance.SearchRegisterByDate1(begin);
                dtgvRegister.DataSource = dt;
                dtgvRegister.AutoResizeColumns();
                ClearRegister();

            }
            else//nếu không chọn điều kiện tìm kiếm sẽ hiện thông báo
            {
                MessageBox.Show("Vui lòng chọn ngày bắt đầu");
                return;
            }
        }
        #endregion
        #region events
        private void btnSearch_Click(object sender, EventArgs e)//Sư kiện click nút tìm kiếm Register
        {

            searchRegister();
        }
        private void dtgvRegister_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)//Ẩn cột Id_Register và Id_Room trong datagridview Register
        {
            dtgvRegister.Columns["Id_Register"].Visible = false;
            dtgvRegister.Columns["Id_Room"].Visible = false;
        }
        #endregion
        #endregion
        // End Register User Control



        // Bill User Control
        #region events và methods cho Bill User Control
        #region methods
        //Hàm xóa trắng các textbox trong Bill User Control
        void ClearBill()
        {
            txtId2.Text = "";
            txtRoom2.Text = "";
            dtpBegin2.Value = DateTime.Now;
            dtpEnd2.Value = DateTime.Now;
            dtpBegin2.Checked = false;
            dtpEnd2.Checked = false;
        }
        //Hàm load dữ liệu lên datagridview trong Bill User Control
        void LoadBill()
        {
            DataTable dt = CheckOutDAO.Instance.TakeAllBill();
            dgvBill.DataSource = dt;
            if (dgvBill.Columns["btnDetail"] == null) // kiểm tra đã có cột chưa
            {
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                btn.HeaderText = "Chi tiết";
                btn.Text = "Xem";
                btn.Name = "btnDetail";
                btn.UseColumnTextForButtonValue = true;
                dgvBill.Columns.Add(btn);
                dgvBill.Columns["TotalAmount"].DefaultCellStyle.Format = "c0";
                dgvBill.Columns["AmountDue"].DefaultCellStyle.Format = "c0";
                dgvBill.Columns["RoomPrice"].DefaultCellStyle.Format = "c0";
            }
            dgvBill.AutoResizeColumns();//Tự động điều chỉnh kích thước cột
        }
        //Hàm tìm kiếm trong Bill User Control
        void SearchBill()
        {
            string id = txtId2.Text;
            String IdRoom = txtRoom2.Text;
            bool IsRoom = int.TryParse(IdRoom, out int roomNumber);
            DateTime? begin = null;
            DateTime? end;
            if (dtpBegin2.Checked)
                begin = dtpBegin2.Value.Date;
            if (!dtpEnd2.Checked)
                end = null;
            else {
                end = dtpEnd2.Value;
            }
            if (!string.IsNullOrWhiteSpace(id) || IsRoom)//nếu id khác rỗng hoặc room là số sẽ tìm kiếm theo id hoặc room
            {
                DataTable dt = CheckOutDAO.Instance.SearchBillByIdOrRoom(id, roomNumber);
                dgvBill.DataSource = dt;
                dgvBill.AutoResizeColumns();
                ClearBill();
            }
            else if (begin != null && end != null)//nếu begin và end khác null sẽ tìm kiếm theo khoảng thời gian
            {
                MessageBox.Show("Begin: " + begin.ToString());
                MessageBox.Show("End: " + end.ToString());
                DataTable dt = CheckOutDAO.Instance.SearchBillByDate1(begin,end);
                dgvBill.DataSource = dt;
                dgvBill.AutoResizeColumns();
                ClearBill();
            }
            else if (begin != null && end == null)//nếu begin khác null và end null sẽ tìm kiếm từ begin
            {
                MessageBox.Show("Begin: " + begin.ToString());
                DataTable dt = CheckOutDAO.Instance.SearchBillByDate(begin);
                dgvBill.DataSource = dt;
                dgvBill.AutoResizeColumns();
                ClearBill();
            }
            else//nếu không chọn điều kiện tìm kiếm sẽ hiện thông báo
            {
                MessageBox.Show("Vui lòng chọn ngày bắt đầu");
                return;
            }
        }
        #endregion
        #region events
        private void dgvBill_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvBill.Columns["Id_Bill"].Visible = false;
            dgvBill.Columns["Id_Register"].Visible = false;
            dgvBill.Columns["Id_ServiceBill"].Visible=false;

        }
        private void txtSearch2_Click(object sender, EventArgs e)
        {
            SearchBill();
        }
        #endregion
        #endregion

        private void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)//event thừa
        {
        }
        // Regiser User Control End

        // Revenue User Control
        #region events and methods cho Revenue 
        #region methods
        //Hàm xóa trắng các textbox trong Revenue User Control
        void ClearRevenue()
        {
            cbFilter.SelectedIndex = -1;
            dtpBegin3.Value = DateTime.Now;
            dtpEnd3.Value = DateTime.Now;
            dtpBegin3.Checked = false;
            dtpEnd3.Checked = false;
        }
        //Hàm định dạng tiền tệ trong datagridview Revenue
        void FormatCurrency(DataTable dt) { 
            dgvRevenue.DataSource = dt;
            dgvRevenue.Columns["AmountDue"].DefaultCellStyle.Format = "N0";
            dgvRevenue.Columns["AverageRevenue"].DefaultCellStyle.Format = "N0";
            dgvRevenue.Columns["HighestInvoice"].DefaultCellStyle.Format = "N0";
            dgvRevenue.AutoResizeColumns();
        }
        DateTime? begin1 = null;//nullable DateTime truyền sang Report
        DateTime? end1 = null;//nullable DateTime truyền sang Report

        //Hàm tìm kiếm trong Revenue User Control
        void SearchRevenue()
        {
            if (dtpBegin3.Checked)
                begin1 = dtpBegin3.Value.Date;
            if (dtpEnd3.Checked)
                end1 = dtpEnd3.Value.Date;
            if (begin1 != null && end1 != null)//nếu begin và end khác null sẽ tìm kiếm theo khoảng thời gian
            {
                MessageBox.Show("Begin: " + begin1.ToString());
                MessageBox.Show("End: " + end1.ToString());
                DataTable dt = CheckOutDAO.Instance.ShowRevenueByDate1(begin1,end1);
                FormatCurrency(dt);
                ClearRegister();
            } else if(begin1 != null && end1 == null)//nếu begin khác null và end null sẽ tìm kiếm từ begin
            {
                MessageBox.Show("Begin: " + begin1.ToString());
                DataTable dt = CheckOutDAO.Instance.ShowRevenueByDate(begin1);
                FormatCurrency(dt);
                ClearRegister();
            } else
            {
                MessageBox.Show("Vui lòng chọn điều kiện báo cáo");
                return;
            }
        }
        //Hàm hiển thị doanh thu theo lựa chọn trong combobox
        void RevenueByOption()
        {
            string option = cbFilter.SelectedItem.ToString();
            if (option == "Day")
            {
                DataTable dt = CheckOutDAO.Instance.ShowRevenueByDay();
                FormatCurrency(dt);
            }
            else if (option == "Month")
            {
                DataTable dt = CheckOutDAO.Instance.ShowRevenueByMonth();
                FormatCurrency(dt);
            }
            else { return; }
        }
        #endregion
        #region Events
        private void btnReport_Click(object sender, EventArgs e) // Sự kiện báo cáo
        {
            SearchRevenue();
        }
        string option = null;
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)//Sự kiện lựa chọn trong combobox
        {
            RevenueByOption();
        }
        private void BtnPrint_Click(object sender, EventArgs e)//Sự kiện in báo cáo
        {
            if (option == null && begin1 == null && end1 == null)
            {
                MessageBox.Show("Vui lòng chọn điều kiện báo cáo");
                return;
            }
            else
            {
                RPRevenue f = new RPRevenue(option, begin1, end1);
                f.Show();
            }
        }
        #endregion
        #endregion
        // End Revenue User Control

        //Tab Revenue Service
        #region events and methods cho Revenue Service
        #region methods

        //Hàm xóa trắng các textbox trong Revenue Service User Control
        void ClearService()
        {
            guna2ComboBox3.SelectedIndex = -1;
            dtpBegin4.Value = DateTime.Now;
            dtpEnd4.Value = DateTime.Now;
            dtpBegin4.Checked = false;
            dtpEnd4.Checked = false;
        }

        //Hàm định dạng tiền tệ trong datagridview Revenue Service
        void FormatCurrency1(DataTable dt)
        {
            guna2DataGridView3.DataSource = dt;
            guna2DataGridView3.Columns["AmountDue"].DefaultCellStyle.Format = "N0";
            guna2DataGridView3.Columns["AverageRevenue"].DefaultCellStyle.Format = "N0";
            guna2DataGridView3.Columns["HighestInvoice"].DefaultCellStyle.Format = "N0";
            guna2DataGridView3.AutoResizeColumns();
        }

        //Hàm hiển thị doanh thu dịch vụ theo ngày hoặc tháng
        void ShowRevenueServiceByDate()
        {
            DateTime? begin = null;
            DateTime? end = null;
            if (dtpBegin3.Checked)
                begin = dtpBegin4.Value.Date;
            if (dtpEnd3.Checked)
                end = dtpEnd4.Value.Date;
            if (begin != null && end != null)//nếu begin và end khác null sẽ tìm kiếm theo khoảng thời gian
            {
                MessageBox.Show("Begin: " + begin.ToString());
                MessageBox.Show("End: " + end.ToString());
                DataTable dt =ServiceBillDAO.Instance.ShowRevenueServiceByDayToDay(begin, end);
                FormatCurrency1(dt);
                ClearService();
            }
            else if (begin != null && end == null)//nếu begin khác null và end null sẽ tìm kiếm từ begin
            {
                MessageBox.Show("Begin: " + begin.ToString());
                DataTable dt = ServiceBillDAO.Instance.ShowRevenueServiceOfDay(begin);
                FormatCurrency1(dt);
                ClearService();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn điều kiện báo cáo");
                return;
            }
        }
        #endregion
        #region events
        private void guna2ComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (guna2ComboBox3.SelectedItem == null) return;
            string option = guna2ComboBox3.SelectedItem.ToString();
            if (option == "Day")
            {
                
                DataTable dt = ServiceBillDAO.Instance.ShowRevenueServiceByDay();
                FormatCurrency1(dt);
                ClearService();
            }
            else if (option == "Month")
            {
                
                DataTable dt = ServiceBillDAO.Instance.ShowRevenueServiceByMonth();
                FormatCurrency1(dt);
                ClearService();
            }
            else { return; }
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            ShowRevenueServiceByDate();
        }
        #endregion
        #endregion
        // End Revenue Service User Control
    }
}
        

