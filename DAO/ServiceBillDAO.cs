using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;

namespace HotelManagamentSystem.DAO
{
    public class ServiceBillDAO
    {
        private static ServiceBillDAO instance;
        public static ServiceBillDAO Instance // Singleton pattern
        {
            get { if (instance == null) instance = new ServiceBillDAO(); return instance; }
            private set { instance = value; }
        }
        private ServiceBillDAO() { } //constructor
        //methods
        // lây danh sách dịch vụ trong hóa đơn theo id phòng
        public DataTable LoadServiceBillById(int id )
        {
            string query = " exec ShowSeviceInSericeBill @id ";
            DataTable data = DataProvider.Instance.ExcuteQuery(query,new object[] { id});
            return data;
        }
        // thêm dich vụ vào hóa đơn
        public bool InsertSericeBill(int id_room,int id_service,DateTime date,int billprice)
        {
            string query = "INSERT INTO ServiceBill (Id_Room, Id_Service, Date, BillPrice, Note) VALUES ( @id_room , @id_service , @date , @billprice , '' )";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { id_room, id_service, date, billprice });
            return result > 0;
        }
        // sửa dịch vụ trong hóa đơn
        public bool EditServiceBill(int id_room, int id_service, DateTime date, int billprice)
            {
                string query = "UPDATE ServiceBill SET Date = @date , BillPrice = @billprice  WHERE Id_Room = @id_room AND Id_Service = @id_service ";
                int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { date, billprice, id_room, id_service });
                return result > 0;
        }
        // xóa dịch vụ trong hóa đơn
        public bool DeleteServiceBill(int id_room, int id_service)
        {
            string query = "DELETE FROM ServiceBill WHERE Id_Room = @id_room AND Id_Service = @id_service ";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { id_room, id_service });
            return result > 0;
        }
        // Chi tiết dịch vụ theo id hóa đơn
        public DataTable ShowDetailServiceById(int id_Bill)
        {
            string query = "exec ShowDetailServiceById @id_Bill ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query, new object[] { id_Bill });
            return dt;
        }
        // Thống kê doanh thu dịch vụ theo ngày
        public DataTable ShowRevenueServiceByDay()
        {
            string query = "exec ShowRevenueServiceByDay ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query);
            return dt;
        }
        // Thống kê doanh thu dịch vụ theo tháng
        public DataTable ShowRevenueServiceByMonth()
        {
            string query = "exec ShowRevenueServiceByMonth ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query);
            return dt;
        }
        // Thống kê doanh thu dịch vụ theo ngay cụ thể
        public DataTable ShowRevenueServiceOfDay(DateTime? day)
        {
            string query = "exec ShowRevenueServiceOfDay @day ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query, new object[] { day });
            return dt;
        }
        // Thống kê doanh thu dịch vụ theo tháng cụ thể
        public DataTable ShowRevenueServiceByDayToDay(DateTime? begin, DateTime? end)
        {
            string query = "exec ShowRevenueServiceByDayToDay @begin , @end ";
            DataTable dt = DataProvider.Instance.ExcuteQuery(query,new Object[] {begin,end});
            return dt;
        }
    }
}
