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
namespace prySilvaMenendez_SP2_EjPorResolver_14_4_26
{
    public partial class frmPrincipal : Form
    {
        OleDbConnection cnn = new OleDbConnection(
        "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Distribuidora.mdb"
        );
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            try
            {
                cnn.Open();

                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = cnn;

                cmd.CommandText = "CREATE TABLE Categorias (IdCategoria INTEGER, Nombre TEXT)";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "CREATE TABLE Articulos (IdArticulo INTEGER, Nombre TEXT, IdCategoria INTEGER, Precio DOUBLE)";
                cmd.ExecuteNonQuery();

                txtLog.AppendText("Tablas creadas" + Environment.NewLine);
            }
            catch
            {
                txtLog.AppendText("Las tablas ya existen" + Environment.NewLine);
            }
            finally
            {
                cnn.Close();
            }
        }

        private void btnIniciarMigracion_Click(object sender, EventArgs e)
        {
            try
            {
                cnn.Open();

                StreamReader sr = new StreamReader("Categorias.txt");

                while (!sr.EndOfStream)
                {
                    string linea = sr.ReadLine();
                    string[] datos = linea.Split(';');

                    int id = int.Parse(datos[0]);
                    string nombre = datos[1];

                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = cnn;

                    cmd.CommandText = "INSERT INTO Categorias (IdCategoria, Nombre) VALUES (?, ?)";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nombre", nombre);

                    cmd.ExecuteNonQuery();

                    txtLog.AppendText("Categoría cargada: " + nombre + Environment.NewLine);
                }

                sr.Close();
            }
            catch (Exception ex)
            {
                txtLog.AppendText("Error: " + ex.Message + Environment.NewLine);
            }
            finally
            {
                cnn.Close();
            }
        }
    }
}
