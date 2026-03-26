using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Odbc;
using System.Data.OleDb;
using System.IO;


namespace autolinecopy_manager
{
    public partial class f1 : Form
    {
        SqlConnection cnx1;
        private OdbcConnection conn;
        String cns1 = "",cns2,sql,cad1,cad2,IPagen1,IPagen2,instruccion_select,grid,valores;
        string[] lascolumnas, lostipos;
        DataTable aux,dt1, dt2,dt3;
        SqlCommand sqlCmd1;
        OdbcCommand sqlCmd2;
        SqlDataAdapter sqlDa1;
        OdbcDataAdapter sqlDa2;
        MemoryStream ms;

        public f1()
        {
            InitializeComponent();
        }

        
        private void f1_Load(object sender, EventArgs e)
        {
            try
            {
                //MessageBox.Show(AppDomain.CurrentDomain.BaseDirectory);
                //cns1 = "Data Source=localhost;Initial Catalog=autoline_mb_gonza; Integrated Security=True";
                cns1 = "Data Source=VWCORPER2012\\ERSQL2017; Initial Catalog = autoline_mb_gonza; User ID = dukard_db; Password = ansinas8";
                cad1 = "DSN=C1Mbenz;Uid=10PORVAZ;Pwd=Cdkmex123;DRIVER=KISAM ODBC driver;SERVER=";
                cad2 = "; DBNAME = CarOne; ";
                IPagen1 = "192.168.11.61,790";
                IPagen2 = "";

                dt1 = new DataTable();
                select_sql(cns1,"dt1", "Leyendo Structura de tablas (SQL)", "select * from struc_tabla order by agencia,indice");

                dt3 = new DataTable();
                select_sql(cns1,"dt3", "Agregando agencias", "select distinct agencia from struc_tabla");

                if (dt3.Rows.Count>0)
                {
                    foreach(DataRow dat in dt3.Rows)
                    {
                        cb1.Items.Add(dat[0]);
                    }

                    cb1.SelectedIndex = 0;
                }

                dt3.Dispose();
                dt3 = null;

                dt3 = new DataTable();
                select_sql(cns1, "dt3", "Agregando nombres de tablas", "select nombretabla from struc_tabla where agencia='" + cb1.SelectedItem.ToString() + "'");

                if (dt3.Rows.Count > 0)
                {
                    foreach (DataRow dat in dt3.Rows)
                    {
                        cb2.Items.Add(dat[0]);
                    }

                    cb2.SelectedIndex = 0;
                }

                dt3.Dispose();
                dt3 = null;

                hideall();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void b1_Click(object sender, EventArgs e)
        {
            int i;            
            string columnas="*";
            cns2 = "";

            if (cb1.SelectedItem.ToString() == "gonzalitos") cns2 =cad1 + IPagen1 + cad2;
            else if (cb1.SelectedItem.ToString() == "valle") cns2 = cad1 + IPagen2 + cad2;

            for (i = 0; i < dt1.Rows.Count; i++)
            {
                if ((cb1.SelectedItem.ToString() == dt1.Rows[i][1].ToString()) && (cb2.SelectedItem.ToString()== dt1.Rows[i][3].ToString()))
                {
                    columnas = dt1.Rows[i][4].ToString();
                    break;
                }
            }


            if (cb2.SelectedItem.ToString() == "NL_10_VATCodesAndRates") columnas = "*";

            instruccion_select = "select " + columnas + " from " + cb2.SelectedItem.ToString();
            grid = "gv";
            select_kisam();
        }

        private void b2_Click(object sender, EventArgs e)
        {
            try
            {
                hideall();
                pb1.Visible = true;
                pb1.Image = ConvertGifFileToImage("circle3.gif");
                pb1.SizeMode = PictureBoxSizeMode.StretchImage;
                dt3 = new DataTable();
                select_sql(cns1, "dt3", "Leyendo tabla " + cb2.SelectedItem.ToString(), "select * from " + cb2.SelectedItem.ToString());
                gv.Visible = true;
                gv.DataSource = dt3;
                dt3.Dispose();
                dt3 = null;
                pb1.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

        private void b3_Click(object sender, EventArgs e)
        {
            int i;
            string columnas = "*";
            cns2 = "";

            if (cb1.SelectedItem.ToString() == "gonzalitos") cns2 = cad1 + IPagen1 + cad2;
            else if (cb1.SelectedItem.ToString() == "valle") cns2 = cad1 + IPagen2 + cad2;

            for (i = 0; i < dt1.Rows.Count; i++)
            {
                if ((cb1.SelectedItem.ToString() == dt1.Rows[i][1].ToString()) && (cb2.SelectedItem.ToString() == dt1.Rows[i][3].ToString()))
                {
                    columnas = dt1.Rows[i][4].ToString();
                    break;
                }
            }


            if(cb2.SelectedItem.ToString()== "NL_10_VATCodesAndRates") columnas="*";
            
            instruccion_select = "select " + columnas + " from " + cb2.SelectedItem.ToString();
            grid = "gv1";
            select_kisam2();
        }

        private void cb1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void select_sql(string conn_string,string datatabla,string mensaje,string sql_inst)
        {
            try
            {
                cnx1 = new SqlConnection(conn_string);
                cnx1.Open();
                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + mensaje;
                sqlCmd1 = new SqlCommand(sql_inst, cnx1);
                sqlDa1 = new SqlDataAdapter(sqlCmd1);

                if (datatabla == "dt1") sqlDa1.Fill(dt1);
                else if (datatabla == "dt2") sqlDa1.Fill(dt2);
                else if (datatabla == "dt3") sqlDa1.Fill(dt3);

                cnx1.Close();
                cnx1.Dispose();
                cnx1 = null;
                sqlCmd1.Dispose();
                sqlCmd1 = null;
                sqlDa1.Dispose();
                sqlDa1 = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }            
        }

        private bool ejecuta_sql(string instruccion)
        {
            try
            {
                cnx1 = new SqlConnection(cns1);
                cnx1.Open();
                sqlCmd1 = new SqlCommand(instruccion, cnx1);
                sqlCmd1.ExecuteNonQuery();
                cnx1.Close();
                cnx1 = null;
                sqlCmd1.Dispose();
                sqlCmd1 = null;
                return true;
            }
            catch (Exception ex)
            {
                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "sql: " + instruccion + Environment.NewLine + Environment.NewLine;
                MessageBox.Show(ex.ToString());
                return false;
            }
        }

        private async void select_kisam()
        {   
            hideall();
            pb1.Visible = true;
            pb1.Image = ConvertGifFileToImage("circle3.gif");
            pb1.SizeMode = PictureBoxSizeMode.StretchImage;
            Task oTask = new Task(conectar_kisam);
            oTask.Start();
            await oTask;
            aux.Dispose();
            aux = null;
            pb1.Visible = false;
        }

        private async void select_kisam2()
        {
            int i,j,k,l;
            string cad;

            try
            {
                //leer gv1
                hideall();
                pb1.Visible = true;
                pb1.Image = ConvertGifFileToImage("circle3.gif");
                pb1.SizeMode = PictureBoxSizeMode.StretchImage;
                Task oTask2 = new Task(conectar_kisam);
                oTask2.Start();
                await oTask2;
                pb1.BringToFront();

                //copiar gv1 to gv2
                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "Borrando tabla: " + cb2.SelectedItem.ToString() + " en SQL";
                scrolly();
                sql = "IF OBJECT_ID('" + cb2.SelectedItem.ToString() + "', 'U') IS NOT NULL DROP TABLE " + cb2.SelectedItem.ToString();
                if (!ejecuta_sql(sql)) return;

                for (i = 0; i < dt1.Rows.Count; i++)
                {
                    if ((cb1.SelectedItem.ToString() == dt1.Rows[i][1].ToString()) && (cb2.SelectedItem.ToString() == dt1.Rows[i][3].ToString()))
                    {
                        lascolumnas = dt1.Rows[i][4].ToString().Trim().Split(',');
                        lostipos = Regex.Split(dt1.Rows[i][5].ToString().Trim(), ",");
                        break;
                    }
                }

                sql = "";
                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "Creando Tabla: " + cb2.SelectedItem.ToString() + " en SQL";
                scrolly();
                sql = "create table " + dt1.Rows[i][3].ToString().Trim() + " (";

                for (j = 0; j < lascolumnas.Length; j++)
                {
                    sql += lascolumnas[j] + " " + lostipos[j] + ",";
                }

                sql = sql.Substring(0, (sql.Length - 1)) + ")";
                if (!ejecuta_sql(sql)) return;
                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "Copiando Tabla: " + dt1.Rows[i][3].ToString().Trim();
                scrolly();
                k = 0;

                foreach (DataRow fila in aux.Rows)
                {
                    sql = "insert into " + dt1.Rows[i][3].ToString().Trim() + " values(";
                    valores = "";
                    l = 0;

                    foreach (var columna in fila.ItemArray)
                    {
                        cad = columna.ToString().Trim();
                        if (cad.IndexOf("'") >= 0) cad = cad.Replace("'", "''");


                        //if (k == 137)
                        //{
                            //if (l > 71)
                            //{
                                //t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "lostipos[" + l +"]: " + lostipos[l];
                                //t1.Text = t1.Text.Trim() + Environment.NewLine + "cad: " + cad.Trim().Trim('\0');
                            //}
                        //}


                        if(lostipos[l].Trim() == "")
                        {
                            valores += "'',";
                        }
                        else if (lostipos[l].Trim() == "int")
                        {
                            if (cad == "") cad = "0";
                            valores += cad + ",";
                        }
                        else if (lostipos[l].Trim() == "bigint")
                        {
                            if (cad == "") cad = "0";
                            valores += cad + ",";
                        }
                        else if (lostipos[l].Trim().IndexOf("varchar") >= 0)
                        {
                            //t1.Text = t1.Text.Trim() + Environment.NewLine + "len: " + cad.Trim().Trim('\0').Length;
                            valores += "'" + cad.Trim().Trim('\0') + "',";
                        }


                        //if (k == 137)
                        //{
                            //if (l > 71)
                            //{
                                //t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "valores: " + valores;
                            //}
                        //}
                        
                        l++;
                    }

                    valores = valores.Substring(0, (valores.Length - 1));
                    sql += valores + ")";
                    t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "Insertando Fila: " + k + " de " + aux.Rows.Count + " en SQL";
                    scrolly();

                    if (!ejecuta_sql(sql)) return;
                    k++;
                }

                aux.Dispose();
                aux = null;
                dt3 = new DataTable();
                select_sql(cns1, "dt3", "Llenando DataGridView " + cb2.SelectedItem.ToString(), "select * from " + cb2.SelectedItem.ToString());
                scrolly();
                gv2.Visible = true;
                gv2.DataSource = dt3;
                dt3.Dispose();
                dt3 = null;
                pb1.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void hideall()
        {
            gv.Visible = false;
            gv1.Visible = false;
            gv2.Visible = false;
            pb1.Visible = false;
        }

        private Image ConvertGifFileToImage(string GifFilePath)
        {
            //Will the following operation be converted to ms stream after reading from file to fs stream? Because if the fs stream is not closed, the next time you read the gif file of the same name, it will throw an exception
            FileStream fs = new FileStream(GifFilePath, FileMode.Open);
            byte[] byteArray = new byte[fs.Length];
            int result = fs.Read(byteArray, 0, byteArray.Length);
            fs.Seek(0, SeekOrigin.Begin);
            ms = new MemoryStream(byteArray);
            Image img = Image.FromStream(ms);
            fs.Dispose();
            fs.Close();
            return img;
        }


        private void conectar_kisam()
        {
            try
            {
                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "Conectando a KISAM";
                scrolly();
                //System.Threading.Thread.Sleep(2000);
                conn = new OdbcConnection();
                conn.ConnectionString = cns2;
                conn.Open();
                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "Leyendo tabla " + cb2.SelectedItem.ToString();
                scrolly();
                sqlCmd2 = new OdbcCommand(instruccion_select, conn);
                sqlDa2 = new OdbcDataAdapter(sqlCmd2);
                aux = new DataTable();
                sqlDa2.Fill(aux);
                sqlCmd2.Dispose();
                sqlCmd2 = null;
                sqlDa2.Dispose();
                sqlDa2 = null;

                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "Llenando DataGridView";
                scrolly();
                if (grid == "gv")
                {
                    gv.DataSource = aux;
                    gv.Visible = true;
                    //gv.BringToFront();
                }
                else if (grid == "gv1")
                {
                    gv1.DataSource = aux;
                    gv1.Visible = true;
                    //gv1.BringToFront();
                }
                else if (grid == "gv2")
                {
                    gv2.DataSource = aux;
                    gv2.Visible = true;
                    //gv2.BringToFront();
                }

                t1.Text = t1.Text.Trim() + Environment.NewLine + Environment.NewLine + "Desconectando KISAM";
                scrolly();
                conn.Close();
                conn.Dispose();
                conn = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void scrolly()
        {
            t1.SelectionStart = t1.Text.Length;
            t1.ScrollToCaret();
            t1.Refresh();
            System.Threading.Thread.Sleep(100);
        }





    }
}
