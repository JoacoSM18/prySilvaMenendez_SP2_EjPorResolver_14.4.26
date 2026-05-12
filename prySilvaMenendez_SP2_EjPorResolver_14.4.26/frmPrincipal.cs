using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using prySilvaMenendez_SP2_EjPorResolver_14._4._26;

namespace prySilvaMenendez_SP2_EjPorResolver_14_4_26
{
    public partial class frmPrincipal : Form
    {
        OleDbConnection cnn = new OleDbConnection(
       @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\Distribuidoraa.mdb"
        );
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            
        }

        private void btnIniciarMigracion_Click(object sender, EventArgs e)
        {
            btnIniciarMigracion.Enabled = false;
            claseConexion migracion = new claseConexion(cnn, txtLog);
            migracion.IniciarMigracion();
            MessageBox.Show(
                "Debe Cerrar el Programa para Cargar Nuevamente los Datos",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
