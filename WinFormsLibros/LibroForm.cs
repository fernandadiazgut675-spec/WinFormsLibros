using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsLibros.Models;

namespace WinFormsLibros
{
    public class LibroForm : Form
    {
        private TextBox txtTitulo;
        private TextBox txtAutor;
        private TextBox txtEditorial;
        private TextBox txtAno;
        private TextBox txtGenero;
        private CheckBox chkEstado;
        private Button btnOk;
        private Button btnCancel;

        public LibroModel Libro { get; private set; }

        public LibroForm()
            : this(new LibroModel())
        {
        }

        public LibroForm(LibroModel libro)
        {
            Libro = libro ?? new LibroModel();
            InitializeComponent();
            // Populate controls with existing values (for edit)
            txtTitulo.Text = Libro.Titulo ?? string.Empty;
            txtAutor.Text = Libro.Autor ?? string.Empty;
            txtEditorial.Text = Libro.Editorial ?? string.Empty;
            txtAno.Text = Libro.AñoPublicacion.ToString();
            txtGenero.Text = Libro.Genero ?? string.Empty;
            chkEstado.Checked = Libro.Estado;
        }

        private void InitializeComponent()
        {
            this.Text = "Libro";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(400, 300);
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var lblTitulo = new Label { Text = "Título:", Location = new Point(12, 15), AutoSize = true };
            txtTitulo = new TextBox { Location = new Point(120, 12), Width = 250 };

            var lblAutor = new Label { Text = "Autor:", Location = new Point(12, 50), AutoSize = true };
            txtAutor = new TextBox { Location = new Point(120, 47), Width = 250 };

            var lblEditorial = new Label { Text = "Editorial:", Location = new Point(12, 85), AutoSize = true };
            txtEditorial = new TextBox { Location = new Point(120, 82), Width = 250 };

            var lblAno = new Label { Text = "Año publicación:", Location = new Point(12, 120), AutoSize = true };
            txtAno = new TextBox { Location = new Point(120, 117), Width = 100 };

            var lblGenero = new Label { Text = "Género:", Location = new Point(12, 155), AutoSize = true };
            txtGenero = new TextBox { Location = new Point(120, 152), Width = 250 };

            chkEstado = new CheckBox { Text = "Activo", Location = new Point(120, 187), AutoSize = true };

            btnOk = new Button { Text = "OK", Location = new Point(200, 230), Size = new Size(80, 30) };
            btnOk.Click += BtnOk_Click;

            btnCancel = new Button { Text = "Cancelar", Location = new Point(290, 230), Size = new Size(80, 30) };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] { lblTitulo, txtTitulo, lblAutor, txtAutor, lblEditorial, txtEditorial, lblAno, txtAno, lblGenero, txtGenero, chkEstado, btnOk, btnCancel });
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El título es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitulo.Focus();
                return;
            }

            if (!int.TryParse(txtAno.Text, out var año))
            {
                MessageBox.Show("El año de publicación debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAno.Focus();
                return;
            }

            // Assign values back to the model
            Libro.Titulo = txtTitulo.Text.Trim();
            Libro.Autor = txtAutor.Text.Trim();
            Libro.Editorial = txtEditorial.Text.Trim();
            Libro.AñoPublicacion = año;
            Libro.Genero = txtGenero.Text.Trim();
            Libro.Estado = chkEstado.Checked;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
