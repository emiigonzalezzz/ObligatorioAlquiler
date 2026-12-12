using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormDetalleSolicitud : Form
    {
        public FormDetalleSolicitud()
        {
            InitializeComponent();
            CargarDesplegables();
            CargarSolicitudes();
            cmbSolicitud.SelectedIndexChanged += cmbSolicitud_SelectedIndexChanged;
        }
        private void CargarDesplegables()
        {
            try
            {
                TipoEquipamientoServicio servicioTipos = new TipoEquipamientoServicio();
                cmbTipoEquipamiento.DataSource = servicioTipos.Listar();
                cmbTipoEquipamiento.DisplayMember = "Nombre";
                cmbTipoEquipamiento.ValueMember = "IdTipoEquipamiento";
                cmbTipoEquipamiento.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los tipos de equipamiento: " + ex.Message);
            }
        }
        private void CargarSolicitudes()
        {
            SolicitudServicio servicioSolicitudes = new SolicitudServicio();
            cmbSolicitud.DataSource = servicioSolicitudes.Listar();
            cmbSolicitud.DisplayMember = "IdSolicitud";
            cmbSolicitud.ValueMember = "IdSolicitud";
            cmbSolicitud.SelectedIndex = -1;
        }
        private void CargarDetalles()
        {
            if (cmbSolicitud.SelectedIndex == -1)
                return;
            int idSolicitud = Convert.ToInt32(cmbSolicitud.SelectedValue);
            DetalleSolicitudServicio servicio = new DetalleSolicitudServicio();
            dgvDetalles.DataSource = servicio.ListarPorSolicitud(idSolicitud);
        }
        private void cmbSolicitud_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSolicitud.SelectedIndex == -1)
                return;
            CargarDetalles();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSolicitud.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar una solicitud.");
                    return;
                }
                if (cmbTipoEquipamiento.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un tipo de equipamiento.");
                    return;
                }
                DetalleSolicitud detalle = new DetalleSolicitud();
                detalle.IdSolicitud = Convert.ToInt32(cmbSolicitud.SelectedValue);
                detalle.IdTipoEquipamiento = Convert.ToInt32(cmbTipoEquipamiento.SelectedValue);
                detalle.CantidadSolicitada = Convert.ToInt32(nudCantidad.Value);
                detalle.Observaciones = txtObservaciones.Text;
                DetalleSolicitudServicio servicio = new DetalleSolicitudServicio();
                servicio.Agregar(detalle);
                CargarDetalles();
                MessageBox.Show("Detalle de solicitud agregado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar el detalle: " + ex.Message);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
