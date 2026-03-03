using Agnus.ViewModels;

namespace Agnus
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new LoginViewModel(this);
        }

        private void Entry_Completed(object sender, EventArgs e)
        {
            LoginButton.SendClicked(); // Simula o clique no botão
        }

    }

}
