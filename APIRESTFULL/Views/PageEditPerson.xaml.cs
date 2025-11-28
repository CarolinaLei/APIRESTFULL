namespace APIRESTFULL.Views
{
    public partial class PageEditPerson : ContentPage
    {
        Models.Personas personas;

        public PageEditPerson(Models.Personas persona)
        {
            InitializeComponent();
            personas = persona;

            Nombres.Text = personas.nombres;
            Apellidos.Text = personas.apellidos;
            Telefono.Text = personas.telefono;
            Direccion.Text = personas.direccion;
        }

        private async void Editar_Clicked(object sender, EventArgs e)
        {
            personas.nombres = Nombres.Text;
            personas.apellidos = Apellidos.Text;
            personas.telefono = Telefono.Text;
            personas.direccion = Direccion.Text;

            var result = await Controllers.PersonasController.UpdatePerson(personas);

            await DisplayAlert("Aviso", result.message, "OK");
            await Navigation.PopAsync();
        }
    }
}
