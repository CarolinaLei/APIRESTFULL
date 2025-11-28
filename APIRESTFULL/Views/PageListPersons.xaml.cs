namespace APIRESTFULL.Views
{
    public partial class PageListPersons : ContentPage
    {
        public PageListPersons()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            ListaPersonas.ItemsSource = await Controllers.PersonasController.GetPersons();
        }

        private async void Eliminar_Clicked(object sender, EventArgs e)
        {
            var persona = (sender as Button).BindingContext as Models.Personas;

            if (await DisplayAlert("Confirmar", "¿Eliminar?", "Sí", "No"))
            {
                var result = await Controllers.PersonasController.DeletePerson(persona.id);
                await DisplayAlert("Aviso", result.message, "OK");
                ListaPersonas.ItemsSource = await Controllers.PersonasController.GetPersons();
            }
        }

        private async void Editar_Clicked(object sender, EventArgs e)
        {
            var persona = (sender as Button).BindingContext as Models.Personas;
            await Navigation.PushAsync(new PageEditPerson(persona));
        }
    }
}
