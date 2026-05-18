using Examen_App_1.Services;
using System;

namespace Examen_App_1
{
    public partial class MainPage : ContentPage
    {
        private LicenciaService _licenciaService;

        public MainPage()
        {
            InitializeComponent();
            _licenciaService = new LicenciaService();
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            var nuevaLicencia = _licenciaService.Create(
                int.Parse(txtId.Text),
                int.Parse(txtPuntos.Text),
                txtNombre.Text,
                txtTipo.Text,
                pickerFecha.Date.Value,
                switchActiva.IsToggled
            );

            DisplayAlert("Licencia creada", $"Se ha creado la licencia de {nuevaLicencia.NombreConductor} con ID {nuevaLicencia.Id}", "OK");
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            var licencia = _licenciaService.ReadById(int.Parse(txtId.Text));
            if (licencia != null)
            {
                txtPuntos.Text = licencia.PuntosLicencia.ToString();
                txtNombre.Text = licencia.NombreConductor;
                txtTipo.Text = licencia.TipoLicencia;
                pickerFecha.Date = licencia.FechaCaducidad;
                switchActiva.IsToggled = licencia.Activa;
            }
            else
            {
                DisplayAlert("Licencia no encontrada", $"No se encontró una licencia con ID {txtId.Text}", "OK");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                _licenciaService.Update(
                    int.Parse(txtId.Text),
                    int.Parse(txtPuntos.Text),
                    txtNombre.Text,
                    txtTipo.Text,
                    pickerFecha.Date.Value,
                    switchActiva.IsToggled
                );

                DisplayAlert("Licencia actualizada", $"Se ha actualizado la licencia con ID {txtId.Text}", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlert("Error al actualizar", ex.Message, "OK");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                // Guardamos el ID en una variable antes de limpiar la caja de texto para poder mostrarlo en el mensaje final
                string idEliminado = txtId.Text;

                _licenciaService.Delete(int.Parse(txtId.Text));

                txtId.Text = "";
                txtPuntos.Text = "";
                txtNombre.Text = "";
                txtTipo.Text = "";
                pickerFecha.Date = DateTime.Now;
                switchActiva.IsToggled = true;

                DisplayAlert("Licencia eliminada", $"Se ha eliminado la licencia con ID {idEliminado}", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlert("Error al eliminar", ex.Message, "OK");
            }
        }
    }
}
