using Negocio;
using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
 
namespace Presentacion{
    public partial class FormEquipamiento : Form{
        public FormEquipamiento()
        {
            InitializeComponent();
            CargarDesplegables();
        }
        private void CargarDesplegables()
        {
            try
            {
                TipoEquipamientoServicio servicioTipos = new TipoEquipamientoServicio();
                cmbTipo.DataSource = servicioTipos.Listar();
                cmbTipo.DisplayMember = "Nombre";
                cmbTipo.ValueMember = "IdTipoEquipamiento";
                DepositoServicio servicioDepositos = new DepositoServicio();
                cmbDeposito.DataSource = servicioDepositos.Listar();
                cmbDeposito.DisplayMember = "Nombre";
                cmbDeposito.ValueMember = "IdDeposito";
                cmbEstado.Items.Clear();
                cmbEstado.Items.Add("Disponible");
                cmbEstado.Items.Add("Reservado");
                cmbEstado.Items.Add("En preparación");
                cmbEstado.Items.Add("Alquilado");
                cmbEstado.Items.Add("En mantenimiento");
                cmbEstado.Items.Add("Fuera de servicio");
                cmbEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e){
            try{
                Equipamiento equipo = new Equipamiento();
                equipo.Nombre = txtNombre.Text;
                equipo.Descripcion = txtDescripcion.Text;
                equipo.Estado = cmbEstado.Text;
                equipo.IdTipoEquipamiento = Convert.ToInt32(cmbTipo.SelectedValue);
                equipo.IdDeposito = Convert.ToInt32(cmbDeposito.SelectedValue);
                EquipoIndividualizable individualizable = null;
                EquipoPorCantidad porCantidad = null;
                if (rbIndividualizable.Checked){
                    individualizable = new EquipoIndividualizable();
                    individualizable.NumeroSerie = txtNumeroSerie.Text;
                    individualizable.Marca = txtMarca.Text;
                    individualizable.Modelo = txtModelo.Text;
                }
                else if (rbPorCantidad.Checked){
                    porCantidad = new EquipoPorCantidad();
                    porCantidad.CantidadTotal = Convert.ToInt32(nudCantidad.Value);
                }
                else
                {
                    MessageBox.Show("Seleccione el tipo de equipo.");
                    return;
                }
                EquipamientoServicio servicio = new EquipamientoServicio();
                servicio.RegistrarCompleto(equipo,individualizable,porCantidad);
                MessageBox.Show("Equipamiento registrado correctamente.");
            }
            catch (Exception ex){
                MessageBox.Show("Error al registrar: " + ex.Message);
           }
        }
    }
    }

