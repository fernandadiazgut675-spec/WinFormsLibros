using System.ComponentModel;
using WinFormsLibros.Models;
using WinFormsLibros.Controller;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsLibros
{
    public partial class Form1 : Form
    {
        private readonly APIController.LibroApiClient _api = new();
        public Form1()
        {
            InitializeComponent();
        }

        // Map designer control name to the field name used in code
        private DataGridView dgDatos => dataGridView1;

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            await LoadLibrosAsync();
        }

        private async Task LoadLibrosAsync()
        {
            btnMostrar.Enabled = false;
            try
            {
                var libros = await _api.GetLibrosAsync();

                // Ensure grid is reset before rebinding
                dgDatos.DataSource = null;

                if (libros == null || libros.Count == 0)
                {
                    MessageBox.Show("No se obtuvieron libros o la lista está vacía.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var bindList = new BindingList<LibroModel>(libros);
                    var bs = new BindingSource { DataSource = bindList };

                    dgDatos.AutoGenerateColumns = true;
                    dgDatos.DataSource = bs;

                    bs.ResetBindings(false);
                    dgDatos.Refresh();
                    dgDatos.AutoResizeColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error llamando a la API:\n{ex.GetType().Name}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnMostrar.Enabled = true;
            }
        }

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            using var form = new LibroForm();
            if (form.ShowDialog(this) != DialogResult.OK) return;

            var libro = form.Libro;
            try
            {
                var ok = await _api.AddLibroAsync(libro);
                MessageBox.Show(ok ? "Libro agregado correctamente." : "Error al agregar libro.", "Resultado", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (ok) await LoadLibrosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar libro:\n{ex.GetType().Name}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgDatos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un libro para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgDatos.CurrentRow.DataBoundItem is not LibroModel libro) return;

            var confirm = MessageBox.Show($"¿Eliminar el libro '{libro.Titulo}' (ID: {libro.Identificador})?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var ok = await _api.DeleteLibroAsync(libro.Identificador);
                MessageBox.Show(ok ? "Libro eliminado correctamente." : "Error al eliminar libro.", "Resultado", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (ok) await LoadLibrosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar libro:\n{ex.GetType().Name}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            // Use Consultar as 'Editar' here
            if (dgDatos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un libro para actualizar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgDatos.CurrentRow.DataBoundItem is not LibroModel libro) return;

            using var form = new LibroForm(libro);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            var actualizado = form.Libro;
            try
            {
                var ok = await _api.UpdateLibroAsync(actualizado);
                MessageBox.Show(ok ? "Libro actualizado correctamente." : "Error al actualizar libro.", "Resultado", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (ok) await LoadLibrosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar libro:\n{ex.GetType().Name}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
    }
}
