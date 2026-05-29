using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace GymEquipmentBorrowingApp
{
    public partial class ReturnPage : ContentPage
    {
        public ObservableCollection<BorrowedEquipmentDisplay> BorrowedList { get; set; }

        public ReturnPage()
        {
            InitializeComponent();
            LoadBorrowedEquipments();
        }

        private void LoadBorrowedEquipments()
        {
            var borrowed = DatabaseHelper.GetAllBorrowedEquipment();

            BorrowedList = new ObservableCollection<BorrowedEquipmentDisplay>(
                borrowed.Select(item => new BorrowedEquipmentDisplay
                {
                    Id = item.Id,
                    StudentName = item.BorrowerName,
                    StudentID = item.BorrowerStudentId,
                    EquipmentName = item.EquipmentId.ToString(),
                    Quantity = item.Quantity,
                    BorrowedDate = item.BorrowedDate,
                    ReturnDate = item.ReturnDate,
                    BackgroundColor = (item.ReturnDate - DateTime.Now).TotalDays <= 1 ? Colors.LightCoral : Colors.White
                }));

            BorrowedCollectionView.ItemsSource = BorrowedList;
        }

        private async void OnReturnClicked(object sender, EventArgs e)
        {
            if (sender is ImageButton button && button.BindingContext is BorrowedEquipmentDisplay entry)
            {
                bool confirm = await DisplayAlert("Confirm Return", $"Are you sure you want to return {entry.EquipmentName}?", "Yes", "No");
                if (confirm)
                {
                    DatabaseHelper.DeleteBorrowedEquipment(entry.Id);
                    await DisplayAlert("Returned", $"{entry.EquipmentName} returned successfully.", "OK");
                    LoadBorrowedEquipments(); // Refresh the list
                }
            }
        }
    }

    public class BorrowedEquipmentDisplay
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string StudentID { get; set; }
        public string EquipmentName { get; set; }
        public int Quantity { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public Color BackgroundColor { get; set; }
    }
}
