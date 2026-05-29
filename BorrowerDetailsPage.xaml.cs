using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace GymEquipmentBorrowingApp
{
    public partial class BorrowerDetailsPage : ContentPage
    {
        public List<Equipment> SelectedEquipments { get; set; }

        public BorrowerDetailsPage(List<Equipment> selectedEquipments)
        {
            InitializeComponent();

            // Bind selected equipment to the CollectionView
            SelectedEquipments = selectedEquipments;
            SelectedEquipmentCollectionView.ItemsSource = SelectedEquipments;
        }

        private async void OnConfirmBorrowClicked(object sender, EventArgs e)
        {
            // Gather the input values from the user
            var name = NameEntry.Text;
            var major = MajorEntry.Text;
            var studentId = StudentIdEntry.Text;
            var email = EmailEntry.Text;

            // Validate inputs
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(major) ||
                string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(email))
            {
                await DisplayAlert("Error", "Please fill in all the fields.", "OK");
                return;
            }

            // Process each selected equipment
            foreach (var equipment in SelectedEquipments)
            {
                // Fetch the corresponding AddedEquipment entry from the database
                var addedEquipment = DatabaseHelper.GetAddedEquipmentByName(equipment.Name);

                if (addedEquipment == null)
                {
                    await DisplayAlert("Error", $"Equipment '{equipment.Name}' not found in the database.", "OK");
                    return;
                }

                // Check if there is enough quantity available
                if (addedEquipment.Quantity < equipment.Quantity)
                {
                    await DisplayAlert("Error", $"Not enough quantity available for '{equipment.Name}'.", "OK");
                    return;
                }

                // Deduct the borrowed quantity from the available quantity
                addedEquipment.Quantity -= equipment.Quantity;

                // Update the AddedEquipment entry in the database
                DatabaseHelper.UpdateAddedEquipment(addedEquipment);
            }

            // Show confirmation and go back to the previous page
            await DisplayAlert("Success", "Your borrow request has been submitted.", "OK");
            await Navigation.PopAsync();
        }



    }
}
