using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VentaDeProductos.Datos;

namespace VentaDeProductos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            configurarGrid();
        }

        //Lista de la informacion de productos
        List<DatosVentas> productos = new List<DatosVentas>();
        
        //En esta clase configuramos nuestro DataGridViewd
        private void configurarGrid ()
        {
            dgvVentas.ReadOnly = true;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.MultiSelect = false;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        //PARA AGREGAR
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //Validaremos los campos
            if (!ValidarCampos()) return;

            //Conectamos nuestros datos, con una lista

            DatosVentas nuevo = new DatosVentas
            {
                NombreProducto = txtProducto.Text.Trim(),
                Cantidad = int.Parse(txtCantidad.Text.Trim()),
                PrecioUni = decimal.Parse(txtPrecioUni.Text.Trim()),


            };
            productos.Add(nuevo);

            RefrescarGrid(productos);
            LimpiarCampos();

            MessageBox.Show("Producto agregado", "Exito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //Con esta clase vamos a conectar nuestra data griw a nuestra lista
        private void RefrescarGrid(List<DatosVentas> lista)
        {
            dgvVentas.DataSource = null;
            dgvVentas.DataSource = lista;
        }

        //Con la clase LimpiarCampos limpiaremos cada valor de entrada
        private void LimpiarCampos()
        {
            // El comando clear nos va permitir limpiar
            //Datos de entrada
            //Los calculos
            txtProducto.Clear();
            txtCantidad.Clear();
            txtPrecioUni.Clear();
            txtVenta.Clear();
            txtIGV.Clear();
            txtTotal.Clear();

            //El focus es para que nos direccione directamente a la linea del principio
            txtProducto.Focus();
        }
        private bool ValidarCampos()
        {
            // Que los ningun campo este vacio
            if(string.IsNullOrEmpty(txtProducto.Text) || string.IsNullOrEmpty(txtCantidad.Text)||
            string.IsNullOrEmpty(txtPrecioUni.Text))
            {
                MessageBox.Show("Los campos no deben estar vacios.", "Campo vacio",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProducto.Focus();
                return false;
            }

            // Que la cantidad sea mayor a 0

            if (!int.TryParse(txtCantidad.Text.Trim(),out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("El cantidad debe ser mayor a 0.", "Validacion",
                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return false;
            }

            //Que el precio sea mayor a 0

            if (!decimal.TryParse(txtPrecioUni.Text.Trim(), out decimal preciouni) || preciouni <= 0)
            {
                MessageBox.Show("El precio debe ser mayor a 0.", "Validacion",
                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioUni.Focus();
                return false;
            }
                return true;
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Nos vamos a asegurar que haya productos
            if (productos.Count == 0)
            {
                MessageBox.Show("No hay productos registrados.", "Advertencia",
                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Para calcular crearemos variables primero
            // Tenemos en cuenta que cada producto tiene su igv sumado

            decimal ValorTotal = productos.Sum(v => v.SubTotal);

            // Entonce para encontrar el valor del producto lo dividimos entre el valor
            //estandar del IGV que es 1.18

            decimal venta = ValorTotal / 1.18m;

            //Para encontrar el valor de mi IGV le restamos el valor total - la venta

            decimal igv = ValorTotal - venta;

            //Haremos que muestre 2 decimales

            txtVenta.Text = venta.ToString("N2");
            txtIGV.Text = igv.ToString("N2");
            txtTotal.Text = ValorTotal.ToString("N2");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiamos los datos que ingresamos

            LimpiarCampos();

            //limpio la lista y la tabla

            productos.Clear();
            RefrescarGrid(productos);

        }
    }
}
