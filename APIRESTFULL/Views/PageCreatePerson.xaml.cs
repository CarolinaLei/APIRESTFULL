namespace APIRESTFULL.Views
{
    public partial class PageCreatePerson : ContentPage
    {
        public PageCreatePerson()
        {
            InitializeComponent();
        }

        private async void btnprocesor_Clicked(object sender, EventArgs e)
        {
            var persona = new Models.Personas
            {
                nombres = Nombres.Text,
                apellidos = Apellidos.Text,
                telefono = Telefono.Text,
                direccion = Direccion.Text,
                foto = "default.png"
            };

            var result = await Controllers.PersonasController.CreatePerson(persona);

            if (result.Issuccess)
                await DisplayAlert("Aviso", result.message, "OK");
            else
                await DisplayAlert("Error", result.message, "OK");

            await Navigation.PopAsync();
        }
    }
}
