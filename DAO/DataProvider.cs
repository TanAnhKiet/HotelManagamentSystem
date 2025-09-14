using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace HotelManagamentSystem.DAO
{
    public class DataProvider
    {
        private DataProvider() { }
        private static DataProvider instance;

        // Tạo đối tương duy nhất để truy cập từ bên ngoài tránh việc tạo nhiều đối tượng, tạo nhiều kết nối
        internal static DataProvider Instance
        {
            get { if (instance == null) instance = new DataProvider(); return instance; }
            set { DataProvider.instance = value; }
        }
        // Kết nối tới database
        //string connectionSTR = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        //String trong App.config giúp attach database động hơn
        string connectionSTR = @"Data Source=.\SQLEXPRESS;Initial Catalog=HotelManagement1;Integrated Security=True"; // Chuỗi kết nối
        // Thực thi câu lệnh query trả về bảng
        public DataTable ExcuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionSTR))// Sử dụng using để tự động giải phóng tài nguyên
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                if (parameter != null)// Thêm tham số nếu có
                {
                    string[] listPara = query.Split(' ');// Tách câu lệnh query thành các từ
                    int i = 0;
                    foreach (string item in listPara)// Duyệt qua từng từ
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);// Thêm tham số vào câu lệnh
                            i++;
                        }
                    }
                }
                SqlDataAdapter adapter = new SqlDataAdapter(command);// Lấy dữ liệu từ database
                adapter.Fill(data);//Đổ dữ liệu vào DataTable
                connection.Close();
            }
            return data;
        }
        // Thực thi câu lệnh query trả về số dòng bị ảnh hưởng
        public int ExcuteNonQuery(string query, object[] parameter = null)
         {
             int data = 0;
             using (SqlConnection connection = new SqlConnection(connectionSTR))
             {
                 connection.Open();
                 SqlCommand command = new SqlCommand(query, connection);
                 if (parameter != null)
                 {
                     string[] listPara = query.Split(' ');
                     int i = 0;
                     foreach (string item in listPara)
                     {
                         if (item.Contains('@'))
                         {
                             command.Parameters.AddWithValue(item, parameter[i]);
                             i++;
                         }
                     }
                 }
                data = command.ExecuteNonQuery();
                 connection.Close();
             }
             return data;
         }
        // Thực thi câu lệnh query trả về giá trị đầu tiên của cột đầu tiên trong bảng
        public object ExcuteScalar(string query, object[] parameter = null)
        {
            object data = 0;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }
                data = command.ExecuteScalar();
                connection.Close();
            }
            return data;
        }
    }
}
