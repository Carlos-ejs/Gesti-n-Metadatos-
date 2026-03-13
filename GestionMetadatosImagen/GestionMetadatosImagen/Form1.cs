using System;
using System.Windows.Forms;
using System.IO; // Necesario para manejar archivos

namespace GestionMetadatosImagen
{
    public partial class Form1 : Form
    {
        // Instancia global de nuestra lista enlazada personalizada
        ListaEnlazadaMetadatos miLista = new ListaEnlazadaMetadatos();

        public Form1()
        {
            InitializeComponent();
        }

        // --- MÉTODO PARA REFRESCAR EL LISTBOX ---
        private void ActualizarPantalla()
        {
            lstMetadatos.Items.Clear();
            Nodo actual = miLista.Cabeza;

            while (actual != null)
            {
                lstMetadatos.Items.Add(actual.Informacion);
                actual = actual.Siguiente;
            }
        }

        // --- BOTÓN CARGAR IMAGEN (El "Plus") ---
        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog buscador = new OpenFileDialog();
            buscador.Filter = "Imágenes|*.jpg;*.png;*.bmp;*.jpeg";

            if (buscador.ShowDialog() == DialogResult.OK)
            {
                FileInfo archivo = new FileInfo(buscador.FileName);
                txtNombre.Text = Path.GetFileNameWithoutExtension(archivo.Name);
                txtFormato.Text = archivo.Extension;
                txtTamaño.Text = (archivo.Length / 1024).ToString() + " KB";
            }
        }

        // --- BOTONES DE INSERCIÓN ---
        private void btnInicio_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                miLista.InsertarInicio(CrearObjeto());
                ActualizarPantalla();
                Limpiar();
            }
        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                miLista.InsertarFinal(CrearObjeto());
                ActualizarPantalla();
                Limpiar();
            }
        }

        private void btnMedio_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                miLista.InsertarMedio(CrearObjeto());
                ActualizarPantalla();
                Limpiar();
            }
        }

        // --- BOTONES DE BÚSQUEDA Y ELIMINACIÓN ---
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ImagenInfo encontrado = miLista.Buscar(txtNombre.Text);
            if (encontrado != null)
            {
                MessageBox.Show($"¡Encontrado!\nNombre: {encontrado.Nombre}\nFormato: {encontrado.Formato}\nTamaño: {encontrado.Tamaño}", "Resultado");
            }
            else
            {
                MessageBox.Show("No se encontró ninguna imagen con ese nombre.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (miLista.Eliminar(txtNombre.Text))
            {
                MessageBox.Show("Imagen eliminada de la lista.");
                ActualizarPantalla();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo eliminar. El nombre no existe.");
            }
        }

        // --- FUNCIONES DE APOYO ---
        private ImagenInfo CrearObjeto()
        {
            return new ImagenInfo
            {
                Nombre = txtNombre.Text,
                Formato = txtFormato.Text,
                Tamaño = txtTamaño.Text
            };
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.");
                return false;
            }
            return true;
        }

        private void Limpiar()
        {
            // Usar .Text = "" es más seguro y evita el error de "Label no contiene Clear"
            txtNombre.Text = "";
            txtFormato.Text = "";
            txtTamaño.Text = "";

            txtNombre.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}