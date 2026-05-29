using GymEquipmentBorrowingApp;
using SQLite;
using System;
using System.IO;

public static class DatabaseHelper
{
    private static SQLiteConnection db;

    // Initialize the database
    public static void Init()
    {
        if (db != null)
            return;

        // Set the path for the SQLite database
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "GymApp.db");
        db = new SQLiteConnection(dbPath);

        // Create the User table if it doesn't exist
        db.CreateTable<User>();
        db.CreateTable<GymEquipment>();
        db.CreateTable<BorrowedEquipment>();
        db.CreateTable<AddedEquipment>();
    }

    public static List<AddedEquipment> GetAllAddedEquipment()
    {
        if (db == null)
            throw new InvalidOperationException("Database is not initialized. Call Init() first.");

        return db.Table<AddedEquipment>().ToList();
    }

    public static AddedEquipment GetAddedEquipmentByName(string name)
    {
        if (db == null)
            throw new InvalidOperationException("Database is not initialized. Call Init() first.");

        return db.Table<AddedEquipment>().FirstOrDefault(e => e.Name == name);
    }

    public static void UpdateAddedEquipment(AddedEquipment equipment)
    {
        if (db == null)
            throw new InvalidOperationException("Database is not initialized. Call Init() first.");

        db.Update(equipment);
    }





    public static List<GymEquipment> GetAllGymEquipment()
    {
        // Example implementation to fetch all gym equipment from the database  
        return db.Table<GymEquipment>().ToList();
    }

    public static void DeleteBorrowedEquipment(int id)
    {
        db.Delete<BorrowedEquipment>(id);
    }


    public static int SaveBorrowedEquipment(BorrowedEquipment borrowedEquipment)
    {
        return db.Insert(borrowedEquipment); // Insert borrowed equipment into the table
    }

    public static List<BorrowedEquipment> GetAllBorrowedEquipment()
    {
        return db.Table<BorrowedEquipment>().ToList(); // Get all borrowed equipment
    }

    // Register a new user
    public static bool RegisterUser(string username, string password)
    {
        var existingUser = db.Table<User>().FirstOrDefault(u => u.Username == username);
        if (existingUser != null)
            return false;

        var newUser = new User { Username = username, Password = password };
        db.Insert(newUser);
        return true;
    }

    // Attempt to log in a user
    public static bool LoginUser(string username, string password)
    {
        var user = db.Table<User>().FirstOrDefault(u => u.Username == username && u.Password == password);
        return user != null;
    }

    public static void AddNewEquipmentToDatabase(AddedEquipment equipment)
    {
        if (db == null)
            throw new InvalidOperationException("Database is not initialized. Call Init() first.");

        db.Insert(equipment);
    }


    public class AddedEquipment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public int Quantity { get; set; }
        public bool IsAvailable { get; set; }
    }


    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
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

}
