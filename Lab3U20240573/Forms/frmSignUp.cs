using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Lab3U20240573.Repositorios;
using Lab3U20240573.Clases; 
using System.Configuration;

namespace Lab3U20240573.Forms
{
    public partial class frmSignUp : Form
    {
        
        private readonly UsuariosRepository _usuariosRepository;

        
        public frmSignUp(UsuariosRepository usuariosRepository)
        {
            InitializeComponent();
            _usuariosRepository = usuariosRepository;

            
            txtContraseña.PasswordChar = '*';
            txtConfirmarContraseña.PasswordChar = '*';
        }

        // Agregar Usuario

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtContraseña.Text;
            string claveConfirmacion = txtConfirmarContraseña.Text;

            //Validaciones de campos
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave) || string.IsNullOrWhiteSpace(claveConfirmacion))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Coincidenci|a de contraseñas
            if (clave != claveConfirmacion)
            {
                MessageBox.Show("Las contraseñas no coinciden. Por favor, verifique.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContraseña.Clear();
                txtConfirmarContraseña.Clear();
                txtContraseña.Focus();
                return;
            }

            // validar espacios
            if (usuario.Contains(" ") || clave.Contains(" "))
            {
                MessageBox.Show("El usuario y la contraseña no pueden contener espacios.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                _usuariosRepository.AgregarUsuario(usuario, clave);

                MessageBox.Show("Usuario **" + usuario + "** registrado con éxito.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                this.Close();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Error al registrar el usuario. Detalle: " + ex.Message, "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cancelar 

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}