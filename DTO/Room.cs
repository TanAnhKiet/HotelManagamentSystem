using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagamentSystem.DTO
{
    //Tạo class Room để lưu trữ thông tin phòng
    public class Room
    {
        private int id;
        private string RoomNumber;
        private string Type;
        private string Status;
        private int Price;
        private string Note;
        public Room(int id, string roomNumber, string type, string status, int price, string note)
        {
            this.Id = id;
            this.RoomNumber1 = roomNumber;
            this.Type1 = type;
            this.Status1 = status;
            this.Price1 = price;
            this.Note1 = note;
        }
        //Hàm khởi tạo để lấy dữ liệu từ database
        public Room(DataRow row) {
            this.Id = (int)row["Id_Room"];
            this.RoomNumber1 = row["RoomNumber"].ToString();
            this.Type1 = row["Type"].ToString();
            this.Status1 = row["Status"].ToString();
            this.Price1 = (int)row["Price"];
            this.Note1 = row["Note"].ToString();
        }

        public int Id { get => id; set => id = value; }//Tạo các thuộc tính để truy cập dữ liệu
        public string RoomNumber1 { get => RoomNumber; set => RoomNumber = value; }
        public string Type1 { get => Type; set => Type = value; }
        public string Status1 { get => Status; set => Status = value; }
        public int Price1 { get => Price; set => Price = value; }
        public string Note1 { get => Note; set => Note = value; }
    }
    
}
