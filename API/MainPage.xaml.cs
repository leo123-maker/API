using System.Net.Http.Json;
using API.Models;
namespace API
{
    public partial class MainPage : ContentPage
    {
        private List<Columnas> columns = new();

        public MainPage()
        {
            InitializeComponent();
        }
        private async void consultar(object sender, EventArgs e)
        {
            try
            {
                var http = new HttpClient();
                var datos = await http.GetFromJsonAsync<List<Columnas>>("https://jsonplaceholder.typicode.com/users");

                columns = datos.Select(u => new Columnas
                {
                    Name = u.Name,
                    email = u.email
                }).ToList();

                listado.ItemsSource = columns;
            }
            catch(Exception a)
            {
                await DisplayAlert("Alerta","No se puede obtener los datos "+a.Message, "OK");
            }
        }
        private void filtro(object sender, EventArgs e)
        {
            var letra = filtrado.Text;
            if (string.IsNullOrWhiteSpace(letra) || letra.Length != 1)
            {
                DisplayAlert("Alerta", "Por favor ingrese una sola letra para filtrar.", "OK");
                return;
            }

            var filtrados = columns.Where(c => c.Name.StartsWith(letra, StringComparison.OrdinalIgnoreCase)).ToList();

            if(filtrados.Count  == 0)
            {
                DisplayAlert("Alerta", "No se encontraron resultados para la letra ingresada.", "OK");
            }
            listado.ItemsSource = filtrados;
        }

    }
}
