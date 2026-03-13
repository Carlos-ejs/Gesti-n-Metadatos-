using System;
using System.Windows.Forms;

namespace GestionListasEnlazadas
{
    public partial class Form1 : Form
    {
        // 1. Instancia 
        MiLista listaDeProductos = new MiLista();

        public Form1()
        {
            InitializeComponent();
        }

        // 2. refrescar el ListBox
        private void ActualizarPantalla()
        {
            Productos.Items.Clear();
            Nodo actual = listaDeProductos.Cabeza;

            while (actual != null)
            {
                Productos.Items.Add(actual.Dato);
                actual = actual.Siguiente;
            }
        }

        // 3. Inicio
        private void btnInicio_Click(object sender, EventArgs e)
        {
            try
            {
                Producto p = new Producto
                {
                    Id = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    Cantidad = int.Parse(txtCantidad.Text)
                };
                listaDeProductos.InsertarInicio(p);
                ActualizarPantalla();
                LimpiarCampos();
            }
            catch { MessageBox.Show("Por favor, llena los datos correctamente."); }
        }

        // 5. Medio
        private void btnMedio_Click(object sender, EventArgs e)
        {
            try
            {
                Producto p = new Producto
                {
                    Id = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    Cantidad = int.Parse(txtCantidad.Text)
                };
                listaDeProductos.InsertarMedio(p);
                ActualizarPantalla();
                LimpiarCampos();
            }
            catch { MessageBox.Show("Error al insertar en medio."); }
        }

        // 6. Botón Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtId.Text))
            {
                int id = int.Parse(txtId.Text);
                if (listaDeProductos.Eliminar(id))
                {
                    MessageBox.Show("Eliminado.");
                    ActualizarPantalla();
                }
                else
                {
                    MessageBox.Show("No se encontró el ID.");
                }
            }
        }

        // 7. Botón Buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtId.Text))
            {
                int id = int.Parse(txtId.Text);
                Producto encontrado = listaDeProductos.Buscar(id);
                if (encontrado != null)
                {
                    MessageBox.Show($"Encontrado: {encontrado.Nombre} | Cantidad: {encontrado.Cantidad}");
                }
                else
                {
                    MessageBox.Show("No existe.");
                }
            }
        }

        // limpiar las cajas de texto
        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtCantidad.Clear();
            txtId.Focus();
        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            try
            {
                Producto p = new Producto
                {
                    Id = int.Parse(txtId.Text),
                    Nombre = txtNombre.Text,
                    Cantidad = int.Parse(txtCantidad.Text)
                };

                listaDeProductos.InsertarFinal(p);

                ActualizarPantalla();
                LimpiarCampos();
            }
            catch
            {
                MessageBox.Show("Asegúrate de que ID y Cantidad sean números.");
            }
        } 
    } 
} 