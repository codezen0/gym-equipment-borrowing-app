using SQLite;

namespace GymEquipmentBorrowingApp
{
    public class Instructor
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class GymEquipment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsAvailable { get; set; }

        public string Image { get; set; }
        public bool IsSelected { get; set; }
        public int Quantity { get; set; }
    }

    public class BorrowedEquipment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int EquipmentId { get; set; } // Reference to the equipment borrowed
        public string BorrowerName { get; set; }
        public string BorrowerMajor { get; set; }
        public string BorrowerStudentId { get; set; }
        public string BorrowerEmail { get; set; }
        public int Quantity { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime ReturnDate { get; set; }


    }


    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
        public string Username { get; set; }

        public string Password { get; set; }
    }

}