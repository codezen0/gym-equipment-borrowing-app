using System.Collections.ObjectModel;
using SQLite;

namespace GymEquipmentBorrowingApp
{
    public partial class HistoryPage : ContentPage
    {
        public ObservableCollection<HistoryItem> HistoryItems { get; set; }

        public HistoryPage()
        {
            InitializeComponent();

            HistoryItems = new ObservableCollection<HistoryItem>();
            BindingContext = this;

            LoadHistory();
        }

        private async void LoadHistory()
        {
            try
            {
                // Open the database connection
                using var connection = new SQLiteConnection(App.DatabasePath);

                // Query the BorrowedEquipment table
                var borrowedEquipment = connection.Table<BorrowedEquipment>().ToList();

                // Populate the HistoryItems collection
                foreach (var item in borrowedEquipment)
                {
                    HistoryItems.Add(new HistoryItem
                    {
                        StudentName = item.BorrowerName,
                        StudentID = item.BorrowerStudentId,
                        EquipmentName = GetEquipmentNameById(item.EquipmentId, connection),
                        Quantity = item.Quantity,
                        BorrowedDate = item.BorrowedDate,
                        ReturnDate = item.ReturnDate
                    });
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load history: {ex.Message}", "OK");
            }
        }

        private string GetEquipmentNameById(int equipmentId, SQLiteConnection connection)
        {
            // Query the GymEquipment table to get the equipment name
            var equipment = connection.Find<GymEquipment>(equipmentId);
            return equipment?.Name ?? "Unknown Equipment";
        }
    }

    public class HistoryItem
    {
        public string StudentName { get; set; }
        public string StudentID { get; set; }
        public string EquipmentName { get; set; }
        public int Quantity { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}
