using Microsoft.Maui.Controls;

namespace GymEquipmentBorrowingApp
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();


        }

        private async void OnHistoryClicked(object sender, EventArgs e)
        {
            // Navigate to the HistoryPage (replace with your actual page)
            await Navigation.PushAsync(new HistoryPage());
        }

        private async void OnReturnEquipmentClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ReturnPage());
        }


        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            // Navigate back to login page
            await Navigation.PushAsync(new LoginPage());

            // Optional: clear NavigationStack to prevent back button returning to Dashboard
            Navigation.RemovePage(this);
        }

        private async void OnBorrowClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BorrowPage());
        }






        private async void OnPageAppearing(object sender, EventArgs e)
        {
            // Fade and scale the equipment cards in when the page appears
            await AnimateCard(Card1);
            await AnimateCard(Card2);
        }



        private async void OnCardTapped(object sender, EventArgs e)
        {
            if (sender is Frame frame)
            {
                await frame.ScaleTo(1.1, 100);
                await frame.ScaleTo(1.0, 100);
            }
        }


        private async Task AnimateCard(Frame card)
        {
            // Initial animation for when the page loads
            await card.FadeTo(1, 1000);
            await card.ScaleTo(1.05, 1000);
        }

    }
}
