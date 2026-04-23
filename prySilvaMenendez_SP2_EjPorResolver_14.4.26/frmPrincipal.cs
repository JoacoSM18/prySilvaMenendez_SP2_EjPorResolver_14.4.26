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
            try
            {
                txtLog.AppendText("Iniciando Migración..." + Environment.NewLine);
                cnn.Open();
                OleDbCommand cmd = new OleDbCommand();
                cmd.Connection = cnn;
                try { cmd.CommandText = "DROP TABLE Articulos"; cmd.ExecuteNonQuery(); } catch { }
                try { cmd.CommandText = "DROP TABLE Categorias"; cmd.ExecuteNonQuery(); } catch { }
                cmd.CommandText = "CREATE TABLE Categorias (idCategoria INTEGER, Nombre TEXT)";
                cmd.ExecuteNonQuery();
                cmd.CommandText = "CREATE TABLE Articulos (IdArticulo INTEGER, Nombre TEXT, idCategoria INTEGER, Precio DOUBLE)";
                cmd.ExecuteNonQuery();
                txtLog.AppendText("Tablas Creadas" + Environment.NewLine);
            }
            catch
            {
                txtLog.AppendText("Las Tablas Ya Existen" + Environment.NewLine);
            }
            finally
            {
                cnn.Close();
            }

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
                    cmd.CommandText = "INSERT INTO Categorias (idCategoria, Nombre) VALUES (?, ?)";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.ExecuteNonQuery();
                    txtLog.AppendText("Categoría Cargada: " + nombre + Environment.NewLine);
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
            try
            {
                cnn.Open();
                StreamReader sr = new StreamReader("Articulos.txt");
                while (!sr.EndOfStream)
                {
                    string linea = sr.ReadLine();
                    string[] datos = linea.Split(';');
                    int idArticulo = int.Parse(datos[0]);
                    string nombre = datos[1];
                    int idCategoria = int.Parse(datos[2]);
                    double precio = double.Parse(datos[3]);
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = cnn;
                    cmd.CommandText = "INSERT INTO Articulos (idArticulo, Nombre,idCategoria,Precio) VALUES (?, ?, ?, ?)";
                    cmd.Parameters.AddWithValue("@idArticulo", idArticulo);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@idCategoria", idCategoria);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.ExecuteNonQuery();
                    txtLog.AppendText("Articulo Cargado: " + nombre + Environment.NewLine);
                }
                    sr.Close();
            }
            catch (Exception ex)
            {
                 txtLog.AppendText("Error: " + ex.Message + Environment.NewLine);
            }
            finally
            {
                txtLog.AppendText("Migración Finalizada");
                cnn.Close();
            }
        }
    }
}
