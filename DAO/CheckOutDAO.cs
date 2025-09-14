using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagamentSystem.DAO
{
    public class CheckOutDAO
    {
        private static CheckOutDAO instance;

        public static CheckOutDAO Instance// Singleton Pattern
        {
            get { if (instance == null) instance = new CheckOutDAO(); return instance; }
            set { CheckOutDAO.instance = value; }
        }
        private CheckOutDAO() { }// Constructor
        // Methods
        // Lấy thông tin phòng và khách hàng theo id phòng
        public DataTable TakeRoomAndCutomer(int id_Room)
        {
            string query = "exec TakeRoomAndCustomer @id_room ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query, new Object[] { id_Room });
            return dt;
        }
        // Lấy thông tin dịch vụ theo id phòng
        public DataTable TakeInforService(int id_Room)
        {
            string query = "exec TakeInforService @id_room ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query, new Object[] { id_Room });
            return dt;
        }

        // Thêm hóa đơn
        public bool InsertBill(int id_Register, int? id_ServiceBill, DateTime CheckOut, int Total, int AmountDue, string Status, string Note, float RoomPrice)
        {
            string query = "insert into Bill values( @id_register , @id_servicebill , @checkout , @total , @amountdue , @status , @note , @roomprice )";
            Object id_servicebill = id_ServiceBill.HasValue ? (object)id_ServiceBill.Value : DBNull.Value;
            int result = DataProvider.Instance.ExcuteNonQuery(query, new Object[] { id_Register, id_servicebill, CheckOut, Total, AmountDue, Status, Note, RoomPrice });
            return result > 0;
        }
        // Lấy tất cả hóa đơn
        public DataTable TakeAllBill()
        {
            string query = "select Register.SureName,Register.Name,Room.RoomNumber,Bill.* from Bill join Register on Bill.Id_Register = Register.Id_Register join Room on Register.Id_Room= Room.Id_Room ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query);
            return dt;
        }
        // Tìm kiếm hóa đơn theo số CMND hoặc số phòng
        public DataTable SearchBillByIdOrRoom(string id_Number, int RoomNumber)
        {
            DataTable dt = new DataTable();
            string query = "select Register.SureName,Register.Name,Room.RoomNumber,Bill.* from Bill join Register on Bill.Id_Register = Register.Id_Register join Room on Register.Id_Room= Room.Id_Room ";
            if (RoomNumber == 0)
            {
                query += "where Register.Id_Number = @id_number ";
                dt = DataProvider.Instance.ExcuteQuery(query, new object[] { id_Number });
            }
            else if (string.IsNullOrWhiteSpace(id_Number))
            {
                query += "where Room.RoomNumber = @RoomNumber ";
                dt = DataProvider.Instance.ExcuteQuery(query, new object[] { RoomNumber });
            }
            else
            {
                query += "where Register.Id_Number = @id_number and Room.RoomNumber = @RoomNumber ";
                dt = DataProvider.Instance.ExcuteQuery(query, new object[] { id_Number, RoomNumber });
            }
            return dt;
        }
        // Tìm kiếm hóa đơn theo ngày trả phòng
        public DataTable SearchBillByDate(DateTime? begin)
        {
            string query = "select Register.SureName,Register.Name,Room.RoomNumber,Bill.* from Bill join Register on Bill.Id_Register = Register.Id_Register join Room on Register.Id_Room= Room.Id_Room where Bill.CheckOut= @begin ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query, new object[] { begin });
            return dt;
        }
        // Tìm kiếm hóa đơn theo khoảng ngày trả phòng
        public DataTable SearchBillByDate1(DateTime? begin, DateTime? end)
        {
            string query = "select Register.SureName,Register.Name,Room.RoomNumber,Bill.* from Bill join Register on Bill.Id_Register = Register.Id_Register join Room on Register.Id_Room= Room.Id_Room where Bill.CheckOut between @begin and @end ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query, new object[] { begin, end });
            return dt;
        }
        // Thống kê doanh thu theo ngày
        public DataTable ShowRevenueByDay()
        {
            string query = "exec RevunueByDay";
            DataTable reslut = DataProvider.Instance.ExcuteQuery(query);
            return reslut;
        }
        // Thống kê doanh thu theo tháng
        public DataTable ShowRevenueByMonth()
        {
            string query = "exec RevunueByMonth";
            DataTable reslut = DataProvider.Instance.ExcuteQuery(query);
            return reslut;
        }
        // Thống kê doanh thu theo ngày cho trước
        public DataTable ShowRevenueByDate(DateTime? begin)
        {
            string query = "exec RevenueByDate @begin ";
            DataTable reslut = DataProvider.Instance.ExcuteQuery(query, new object[] { begin });
            return reslut;
        }
        // Thống kê doanh thu theo khoảng ngày cho trước
        public DataTable ShowRevenueByDate1(DateTime? begin, DateTime? end)
        {
            string query = "exec RevenueByDate1 @begin , @end ";
            DataTable reslut = DataProvider.Instance.ExcuteQuery(query, new object[] { begin, end });
            return reslut;
        }
    }
}
