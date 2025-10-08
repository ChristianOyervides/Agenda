using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Agenda.Utilidades;
using Newtonsoft.Json;

namespace Agenda
{
    public partial class FrmAgenda : Form
    {
        public FrmAgenda()
        {
            InitializeComponent();
            this.Load += FrmAgenda_Load;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var BaseDatos = CargarDatos();
                if(sfvBDJson.ShowDialog() == DialogResult.OK)
                {
                    GuardarJson(BaseDatos);
                    GuardarArchivoDeBaseDatosInicial(BaseDatos);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private BaseDatosJson CargarDatos()
        {
            var registros = new BaseDatosJson();
            foreach (DataGridViewRow fila in dgvAgenda.Rows)
            {
                if(fila.IsNewRow) continue;
                var persona = new Persona();
                {
                    persona.nombre = fila.Cells[0].Value?.ToString() ?? "";
                    persona.apPat = fila.Cells[1].Value?.ToString() ?? "";
                    persona.apMat = fila.Cells[2].Value?.ToString() ?? "";
                    persona.direccion = fila.Cells[3].Value?.ToString() ?? "";
                    persona.telefono = fila.Cells[4].Value?.ToString() ?? "";
                    persona.correo = fila.Cells[5].Value?.ToString() ?? "";
                }
                registros.Personas.Add(persona);
            }
                registros.TotalRegistros = registros.Personas.Count;
                return registros;
        }

        private void GuardarJson(BaseDatosJson lista)
        {
            var caracteristicas = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                DateFormatHandling = DateFormatHandling.IsoDateFormat,
                NullValueHandling = NullValueHandling.Ignore,
            };
            string json = JsonConvert.SerializeObject(lista, caracteristicas);
            File.WriteAllText(sfvBDJson.FileName, json);
        }



        private void btnCargar_Click(object sender, EventArgs e)
        {
            if(ofdBDJson.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(ofdBDJson.FileName);
                    var registros = JsonConvert.DeserializeObject<BaseDatosJson>(json);
                    MessageBox.Show("Numero de registros: " + registros.TotalRegistros
                        + "\nUltima Actualizacion: "
                        + registros.UltimaActualizacion.ToString("dd/MM/yyyy"),
                        "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cargarRegistros(registros);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cargarRegistros(BaseDatosJson registros)
        {
            dgvAgenda.Rows.Clear();
            foreach (var persona in registros.Personas)
            {
                dgvAgenda.Rows.Add(persona.nombre, persona.apPat, persona.apMat, persona.direccion, persona.telefono, persona.correo);
            }
        }

        private void FrmAgenda_Load(object sender, EventArgs e)
        {
            CargarBaseDatosInicial();
        }

        private void CargarBaseDatosInicial()
        {
            try
            {
                string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "basedatos.json");
                if (File.Exists(rutaArchivo))
                {
                    string json = File.ReadAllText(rutaArchivo);
                    var registros = JsonConvert.DeserializeObject<BaseDatosJson>(json);
                    cargarRegistros(registros);
                }
                else
                {
                    var registros = new BaseDatosJson();
                    GuardarArchivoDeBaseDatosInicial(registros);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la base de datos inicial: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuardarArchivoDeBaseDatosInicial(BaseDatosJson registros)
        {
            var caracteristicas = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                DateFormatHandling = DateFormatHandling.IsoDateFormat,
                NullValueHandling = NullValueHandling.Ignore,
            };
            string json = JsonConvert.SerializeObject(registros, caracteristicas);

            string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "basedatos.json");

            File.WriteAllText(rutaArchivo, json);
        }
    }
}
