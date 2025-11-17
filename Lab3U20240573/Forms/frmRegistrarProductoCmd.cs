using Lab3U20240573.Clases;
using Lab3U20240573.Repositorios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;


namespace Lab3U20240573.Forms
{
    public partial class frmRegistrarProductoCmd : Form
    {
        private Productos _productoAEditar;
        private readonly ProductosRepository _productosRepository;
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;

        
        public frmRegistrarProductoCmd()
        {
            InitializeComponent();
            _productosRepository = new ProductosRepository(_connectionString);
            this.Text = "Registrar Nuevo Producto";
            
        }

        
        public frmRegistrarProductoCmd(Productos producto) : this()
        {
            _productoAEditar = producto;
            this.Text = "Editar Producto: " + producto.Nombre;
            

            CargarDatosProducto();
        }

        private void CargarDatosProducto()
        {
            if (_productoAEditar != null)
            {
                
                txtNombre.Text = _productoAEditar.Nombre;
                txtCodigo.Text = _productoAEditar.Codigo;
                txtCategoria.Text = _productoAEditar.Categoria;
                txtPrecioUnitario.Text = _productoAEditar.PrecioUnitario.ToString(CultureInfo.CurrentCulture);
                txtCantidad.Text = _productoAEditar.Cantidad.ToString();
                txtStockMinimo.Text = _productoAEditar.StockMinimo.ToString();

                
                txtCodigo.Enabled = false;
            }
        }

        
        private void btnGuardar_Click(object sender, EventArgs e) 
        {
            if (!ValidarCamposObligatorios()) return;

            try
            {
                
                if (_productoAEditar != null)
                {
                    
                    _productoAEditar.Nombre = txtNombre.Text.Trim();
                    _productoAEditar.Categoria = txtCategoria.Text.Trim();
                    _productoAEditar.PrecioUnitario = decimal.Parse(txtPrecioUnitario.Text, CultureInfo.CurrentCulture);
                    _productoAEditar.Cantidad = int.Parse(txtCantidad.Text);
                    _productoAEditar.StockMinimo = int.Parse(txtStockMinimo.Text);

                   
                    _productosRepository.ActualizarProducto(_productoAEditar);

                    MessageBox.Show("Producto actualizado con exiro.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); 
                }
                else
                {
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cambios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCamposObligatorios()
        {
            
            
            return true;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
