using Microsoft.Maui.Controls;
using static DatabaseHelper;

namespace GymEquipmentBorrowingApp
{
    public partial class AddEquipmentPage : ContentPage
    {
        private string _selectedImagePath;
        private readonly BorrowPage _borrowPage;

        public AddEquipmentPage(BorrowPage borrowPage)
        {
            InitializeComponent();
            _borrowPage = borrowPage;
        }

        private async void OnSelectImageClicked(object sender, EventArgs e)
        {
            try
            {
                // Open the file picker to select an image
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Select an Image",
                    FileTypes = FilePickerFileType.Images // Allow only image files
                });

                if (result == null)
                {
                    await DisplayAlert("Info", "Image selection was canceled.", "OK");
                    return;
                }

                _selectedImagePath = result.FullPath;

                // Check if the file exists
                if (!File.Exists(_selectedImagePath))
                {
                    await DisplayAlert("Error", "The selected image file does not exist.", "OK");
                    return;
                }

                // Display the selected image
                SelectedImage.Source = ImageSource.FromFile(_selectedImagePath);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to select image: {ex.Message}", "OK");
            }
        }

        private async void OnAddEquipmentButtonClicked(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(NameEntry.Text) || string.IsNullOrWhiteSpace(QuantityEntry.Text))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            if (!int.TryParse(QuantityEntry.Text, out int quantity) || quantity <= 0)
            {
                await DisplayAlert("Error", "Quantity must be a positive number.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(_selectedImagePath))
            {
                await DisplayAlert("Error", "Please select an image.", "OK");
                return;
            }

            // Create a new AddedEquipment object
            var newEquipment = new AddedEquipment
            {
                Name = NameEntry.Text,
                Image = _selectedImagePath, // Store the image path
                Quantity = quantity,
                IsAvailable = true
            };

            try
            {
                // Save to the database
                DatabaseHelper.AddNewEquipmentToDatabase(newEquipment);

                // Optionally, pass the new equipment back to the BorrowPage
                _borrowPage.AddNewEquipment(new Equipment
                {
                    Name = newEquipment.Name,
                    Image = newEquipment.Image,
                    Quantity = newEquipment.Quantity,
                    IsAvailable = newEquipment.IsAvailable
                });

                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to add equipment: {ex.Message}", "OK");
            }
        }

    }
}
