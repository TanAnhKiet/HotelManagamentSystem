using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagamentSystem.DAO
{
    public class RegisterDAO
    {
        private static RegisterDAO instance;
        public static RegisterDAO Instance // Singleton pattern
        {
            get { if (instance == null) instance = new RegisterDAO(); return instance; }
            private set { instance = value; }
        }
        private RegisterDAO() { }//Contructor
        //Method
        //Thêm đăng ký
        public int InsertRegister(int id, string trueName, string name, string gender, string nationality, int phone, string gmail, string idCard, string trueDate, int deposit, string Note)
        { 
            string query = "INSERT dbo.Register VALUES ( @id_Room , @TrueName , @Name , @Gender , @Nationality , @Phone , @Gmail , @IdCard , @TrueDate , @Deposit , @Note )";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { id, trueName, name, gender, nationality, phone, gmail, idCard, trueDate, deposit, Note });
            return result;
        }
        //Lấy tất cả đăng ký chưa thanh toán
        public DataTable TakeAllRegister()
        {
            string query = "SELECT Register.*, Room.RoomNumber " +
                           " FROM  Room join Register on Room.Id_Room = Register.Id_Room left join Bill on Register.Id_Register = Bill.Id_Register " +
                           "where Bill.Id_Register is null ";
            DataTable result = DataProvider.Instance.ExcuteQuery(query);
            return result;
        }
        //Tìm kiếm đăng ký theo CMND hoặc SĐT
        public DataTable SearchRegisterByIdOrPhone(string id, int phone)
        {
            string query = "SELECT Register.*, Room.RoomNumber " +
                           " FROM  Room join Register on Room.Id_Room = Register.Id_Room left join Bill on Register.Id_Register = Bill.Id_Register " +
                           "where Bill.Id_Register is null ";
            DataTable result = new DataTable();
            if (!string.IsNullOrWhiteSpace(id))
            {
                query += "and Id_Number= @id_number ";
                 result = DataProvider.Instance.ExcuteQuery(query, new object[] {id});
            }
            else {
                query += "and Register.Phone = @phone ";
                result = DataProvider.Instance.ExcuteQuery(query, new object[] {phone});
            } 
                return result;
        }
        //Tìm kiếm đăng ký theo ngày nhận phòng
        public DataTable SearchRegisterByDate1(DateTime? begin)
        {
            string query = "SELECT Register.*, Room.RoomNumber " +
                           " FROM  Room join Register on Room.Id_Room = Register.Id_Room left join Bill on Register.Id_Register = Bill.Id_Register " +
                           "where Bill.Id_Register is null  and CheckIn= @begin "; 
            DataTable result = DataProvider.Instance.ExcuteQuery(query, new object[] { begin });
            return result;
        }
        //Tìm kiếm đăng ký theo khoảng ngày nhận phòng
        public DataTable SearchRegisterByDate(DateTime? begin, DateTime? end)
        {
            string query = "SELECT Register.*, Room.RoomNumber " +
                           " FROM  Room join Register on Room.Id_Room = Register.Id_Room left join Bill on Register.Id_Register = Bill.Id_Register " +
                           "where Bill.Id_Register is null  and CheckIn between @begin and @end" ;
            DataTable result = DataProvider.Instance.ExcuteQuery(query, new object[] { begin, end });
            return result;
        }
    }
}
