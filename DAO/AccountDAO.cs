using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagamentSystem.DAO
{
    public class AccountDAO
    {
        private static AccountDAO instance;// Singleton pattern
        public static AccountDAO Instance
        {
            get { if (instance == null) instance = new AccountDAO(); return instance; }
            private set { instance = value; }
        }
        private AccountDAO() { }//Constructor 

        // Method
        //Method thêm tài khoản
        public bool InsertAccount(int id_staff, string username, string password)
        {
            string query = "INSERT INTO Account VALUES ( @id_Staff , @username , @password )";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { id_staff, username, password });
            return result > 0;
        }
        //Method lấy danh sách tài khoản
        public DataTable GetListAccount()
        {
            return DataProvider.Instance.ExcuteQuery("SELECT * FROM Account");
        }
        //Method xóa tài khoản
        public bool DeleteAccount(int id)
        {
            string query = "DELETE Account WHERE id_Staff = @id";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { id });
            return result > 0;
        }
        //Method sửa tài khoản
        public bool UpdateAccount(int id_staff, string username, string password)
        {
            string query = "UPDATE Account SET username = @username , password = @password WHERE id_Staff = @id_Staff";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { username, password, id_staff });
            return result > 0;
        }
        //Method tìm kiếm tài khoản theo Căn cước nhân viên
        public DataTable SearchAccountByIdStaff(int idnumber)
        {
            string query = "SELECT * FROM Account join Staff on Account.Id_Staff = Staff.Id_Staff WHERE Staff.Id_Number = @idnumber";
            return DataProvider.Instance.ExcuteQuery(query, new object[] { idnumber });
        }
        public bool TakeAccount(string username, string passoword)
        {
            string query = "SELECT * FROM Account WHERE UserName = @username AND Password = @password";
            DataTable result = DataProvider.Instance.ExcuteQuery(query, new object[] { username, passoword });
            if (result.Rows.Count > 0)
            {
                return true;
            }
            return false;
        }
    }
}
