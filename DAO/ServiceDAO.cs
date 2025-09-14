using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagamentSystem.DAO
{
    public class ServiceDAO
    {
        private static ServiceDAO instance;
        public static ServiceDAO Instance // Singleton pattern
        {
            get { if (instance == null) instance = new ServiceDAO(); return instance; }
            private set { instance = value; }
        }
        private ServiceDAO() { } //Contructor 
        // Methods
        //Lấy tất cả dịch vụ
        public DataTable ServiceLoad() {
            string query = "SELECT * FROM Service";
            DataTable data = DataProvider.Instance.ExcuteQuery(query);
            return data;
        }
        //Thêm dịch vụ
        public bool ServiceInsert(string name, int price) {
            string query = "INSERT INTO Service (NameService, ServicePrice) VALUES ( @Name , @Price )";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { name, price });
            return result > 0;
        }
        //Sửa dịch vụ
        public bool ServiceUpdate(int id, string name, int price) {
            string query = "UPDATE Service SET NameService = @Name , ServicePrice = @Price WHERE ID_Service = @ID";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { name, price, id });
            return result > 0;
        }
        //Xóa dịch vụ
        public bool ServiceDelete(int id) {
            string query = "DELETE FROM Service WHERE ID_Service = @ID";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { id });
            return result > 0;
        }
        //Tìm kiếm dịch vụ theo tên
        public DataTable SearchServiceByName(string name) {
            string query = "SELECT * FROM Service WHERE NameService LIKE '%' + @Name + '%'";
            DataTable result = DataProvider.Instance.ExcuteQuery(query, new object[] { name });
            return result;
        }
        //Lấy dịch vụ theo tên
        public DataTable GetServiceByName(string name) {
            string query = "SELECT * FROM Service WHERE NameService = @Name";
            DataTable result = DataProvider.Instance.ExcuteQuery(query, new Object[] { name });
            return result;
        }
        //Kiểm tra dịch vụ có đang được sử dụng không
        public bool CheckServiceIsOnUse(int id) {
            string query = "SELECT COUNT(*) FROM ServiceBill WHERE ID_Service = @ID";
            int result = (int)DataProvider.Instance.ExcuteScalar(query, new object[] { id });
            return result > 0;
        }
    }
}
