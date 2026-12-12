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
        public FormEquipamiento(){
            InitializeComponent();
            CargarDesplegables();
            CargarEquipamientos();
        }
        private void CargarDesplegables(){
            try{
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
            catch (Exception ex){
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }
        private void CargarEquipamientos(){
            try{
                EquipamientoServicio servicio = new EquipamientoServicio();
                dgvEquipamiento.DataSource = null;
                dgvEquipamiento.DataSource = servicio.Listar();
                dgvEquipamiento.Columns["Individualizable"].Visible = false;
                dgvEquipamiento.Columns["PorCantidad"].Visible = false;
            }
            catch (Exception ex){
                MessageBox.Show("Error al cargar equipamientos: " + ex.Message);
            }
        }
        private void label1_Click(object sender, EventArgs e){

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
                if (rbIndividualizable.Checked)
                {
                    individualizable = new EquipoIndividualizable();
                    individualizable.NumeroSerie = txtNumeroSerie.Text;
                    individualizable.Marca = txtMarca.Text;
                    individualizable.Modelo = txtModelo.Text;
                }
                else if (rbPorCantidad.Checked)
                {
                    porCantidad = new EquipoPorCantidad();
                    porCantidad.CantidadTotal = Convert.ToInt32(nudCantidad.Value);
                }
                else
                {
                    MessageBox.Show("Seleccione el tipo de equipo.");
                    return;
                }
                EquipamientoServicio servicio = new EquipamientoServicio();
                servicio.RegistrarCompleto(equipo, individualizable, porCantidad);
                MessageBox.Show("Equipamiento registrado correctamente.");
            }
            catch (Exception ex){
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e){
            this.Close();
        }
        private void dgvEquipamiento_CellClick(object sender, DataGridViewCellEventArgs e){
            if (e.RowIndex < 0)
                return;
            Equipamiento equipo = dgvEquipamiento.Rows[e.RowIndex].DataBoundItem as Equipamiento;
            if (equipo == null)
                return;
            txtNombre.Text = equipo.Nombre;
            txtDescripcion.Text = equipo.Descripcion;
            cmbEstado.Text = equipo.Estado;
            cmbTipo.SelectedValue = equipo.IdTipoEquipamiento;
            cmbDeposito.SelectedValue = equipo.IdDeposito;
            if (equipo.Individualizable != null){
                rbIndividualizable.Checked = true;
                txtNumeroSerie.Text = equipo.Individualizable.NumeroSerie;
                txtMarca.Text = equipo.Individualizable.Marca;
                txtModelo.Text = equipo.Individualizable.Modelo;
                nudCantidad.Value = 0;
            }
            else if (equipo.PorCantidad != null){
                rbPorCantidad.Checked = true;
                nudCantidad.Value = equipo.PorCantidad.CantidadTotal;
                txtNumeroSerie.Clear();
                txtMarca.Clear();
                txtModelo.Clear();
            }
        }
        private void btnModificar_Click(object sender, EventArgs e){
            try{
                if (dgvEquipamiento.CurrentRow == null){
                    MessageBox.Show("Debe seleccionar un equipamiento.");
                    return;
                }
                Equipamiento equipo = dgvEquipamiento.CurrentRow.DataBoundItem as Equipamiento;
                if (equipo == null)
                    return;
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
                servicio.ModificarCompleto(equipo, individualizable, porCantidad);
                MessageBox.Show("Equipamiento modificado correctamente.");
                CargarEquipamientos();
            }
            catch (Exception ex){
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e){
            txtNombre.Clear();
            txtDescripcion.Clear();
            cmbEstado.SelectedIndex = 0;
            cmbTipo.SelectedIndex = -1;
            cmbDeposito.SelectedIndex = -1;
            rbIndividualizable.Checked = false;
            rbPorCantidad.Checked = false;
            txtNumeroSerie.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            nudCantidad.Value = 0;
        }
    }

}

