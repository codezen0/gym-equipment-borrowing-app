using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace GymEquipmentBorrowingApp
{
    public partial class BorrowPage : ContentPage
    {
        // Sample data for equipment
        public ObservableCollection<Equipment> EquipmentList { get; set; }
        public ObservableCollection<Equipment> FilteredEquipment { get; set; }

        public BorrowPage()
        {
            InitializeComponent();

            // Load equipment data from the database
            var equipmentFromDb = DatabaseHelper.GetAllAddedEquipment();
            EquipmentList = new ObservableCollection<Equipment>(equipmentFromDb.Select(e => new Equipment
            {
                Name = e.Name,
                Image = e.Image,
                Quantity = e.Quantity,
                IsAvailable = e.IsAvailable
            }));

            // Bind the equipment list to the CollectionView
            FilteredEquipment = new ObservableCollection<Equipment>(EquipmentList);
            EquipmentCollectionView.ItemsSource = FilteredEquipment;
        }



        public void AddNewEquipment(Equipment newEquipment)
        {
            // Save the new equipment to the database
            DatabaseHelper.AddNewEquipmentToDatabase(new DatabaseHelper.AddedEquipment
            {
                Name = newEquipment.Name,
                Image = newEquipment.Image,
                Quantity = newEquipment.Quantity,
                IsAvailable = newEquipment.IsAvailable
            });

            // Reload the equipment list from the database
            var equipmentFromDb = DatabaseHelper.GetAllAddedEquipment();
            EquipmentList.Clear();
            foreach (var equipment in equipmentFromDb)
            {
                EquipmentList.Add(new Equipment
                {
                    Name = equipment.Name,
                    Image = equipment.Image,
                    Quantity = equipment.Quantity,
                    IsAvailable = equipment.IsAvailable
                });
            }

            // Refresh the filtered list
            FilteredEquipment.Clear();
            foreach (var equipment in EquipmentList)
            {
                FilteredEquipment.Add(equipment);
            }

            // Refresh the CollectionView
            EquipmentCollectionView.ItemsSource = null;
            EquipmentCollectionView.ItemsSource = FilteredEquipment;
        }



        private async void OnAddEquipmentClicked(object sender, EventArgs e)
{
    await Navigation.PushAsync(new AddEquipmentPage(this));
}



        // Handle search text changed
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var query = e.NewTextValue.ToLower();
            FilteredEquipment.Clear();
            foreach (var equipment in EquipmentList)
            {
                if (equipment.Name.ToLower().Contains(query))
                {
                    FilteredEquipment.Add(equipment);
                }
            }
        }

        // Enable the Borrow Button only if any equipment is selected
        private void OnCheckboxCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            BorrowButton.IsEnabled = FilteredEquipment.Any(equipment => equipment.IsSelected);
        }

        // Handle the borrow button click
        private async void OnBorrowButtonClicked(object sender, EventArgs e)
        {
            var selectedEquipments = FilteredEquipment.Where(e => e.IsSelected).ToList();
            if (selectedEquipments.Any())
            {
                // Display a modal dialog for borrower details
                await Navigation.PushAsync(new BorrowerDetailsPage(selectedEquipments));
            }
        }
    }

    // Model for equipment
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsAvailable { get; set; }

        public string Image { get; set; }
        public bool IsSelected { get; set; }
        public int Quantity { get; set; }
    }
}
