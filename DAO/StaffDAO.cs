using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagamentSystem.DAO
{
    public class StaffDAO
    {
        private static StaffDAO instance;
        public static StaffDAO Instance // Singleton pattern
        {
            get { if (instance == null) instance = new StaffDAO(); return instance; }
            private set { instance = value; }
        }
        private StaffDAO() { } //Contructor
        //Methods
        //Lấy danh sách nhân viên
        public DataTable GetStaff()
        {
            string query = "SELECT * FROM Staff"; // Example query
            DataTable data = DataProvider.Instance.ExcuteQuery(query);
            return data;
        }
        //Thêm nhan viên
        public bool AddStaff(string surename, string name, string gender, string idCard, string address, DateTime birthday, int phone, string position)
        {
            string query = "INSERT INTO Staff values ( @surename , @name , @gender , @birthday , @address , @idCard , @phone , @position , '' )";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { surename, name, gender, birthday, address, idCard, phone, position });
            return result > 0;
        }
        //Sửa thông tin nhân viên
        public bool EditStaff(string surename, string name, string gender ,DateTime birthday ,string address, string idCard,int phone, string position,int id_staff)
        {
            string query = "UPDATE Staff SET SureName = @surename , Name = @name ,Gender = @Gender , Birthday = @birthday , Address = @address , Id_Number = @idCard , phone = @phone , position = @position WHERE id_staff = @id_staff";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] {surename, name, gender ,birthday, address, idCard, phone, position,id_staff });
            return result > 0;
        }
        //Xóa nhân viên
        public bool DeleteStaff(int id_staff)
        {
            string query = "DELETE FROM Staff WHERE id_staff = @id_staff";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { id_staff });
            return result > 0;
        }
    }
}
