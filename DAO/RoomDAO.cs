using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelManagamentSystem.DTO;

namespace HotelManagamentSystem.DAO
{
    public class RoomDAO
    {
        private static RoomDAO instance;
        public static RoomDAO Instance // Singleton pattern
        {
            get { if (instance == null) instance = new RoomDAO(); return instance; }
            private set { instance = value; }
        }
        private RoomDAO() { }//Contructor
        //Method
        //Lấy danh sách phòng
        public List<DTO.Room> GetListRoom()
        {
            List<Room> list = new List<Room>();
            string query = "SELECT * FROM Room";
            DataTable data = DataProvider.Instance.ExcuteQuery(query);
            foreach (DataRow item in data.Rows)
            {
                DTO.Room room = new Room(item);
                list.Add(room);
            }
            return list;
        }
        //Lấy phòng theo ID
        public Room GetRoomByID(int id)
        {
            Room room = null;
            string query = "SELECT * FROM Room WHERE Id_Room = @id ";
            DataTable data = DataProvider.Instance.ExcuteQuery(query,new Object[] {id});
            foreach (DataRow item in data.Rows)
            {
                room = new Room(item);
                return room;
            }
            return room;
        }
        //Cập nhật phòng
        public bool UpdateRoom(int id,string type, string status, int price)
        {
            string query = "UPDATE Room SET Status = @status , Type = @type , Price = @price WHERE Id_Room = @id ";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { status,type,price,id});
            return result > 0;
        }
        //Cập nhật trạng thái phòng khi trả phòng
        public void UpdateRoomStatus(int id)
        {
            try
            {
                MessageBox.Show("id nhận được"+id.ToString());
                string query = "UPDATE Room SET Room.Status = N'Trống' WHERE Id_Room = @id ";
                int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] {id});
            }
            catch (Exception ex)
            {
                
                Console.WriteLine("Error updating room status: " + ex.Message);
               
                throw;
            }
        }
    }
}
