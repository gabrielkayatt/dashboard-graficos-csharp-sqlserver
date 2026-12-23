using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Grafico_BD
{
    public partial class frmGraficoBD: Form
    {
        public frmGraficoBD()
        {
            InitializeComponent();
        }

        private void frmGrafico_Load(object sender, EventArgs e)
        {
            Conexao cn = new Conexao();
            try
            {
                // Abre conexão
                cn.AbreConexao(); 
                cn.query = "SELECT * FROM tab_produtos ORDER BY nome";
                cn.comando = new SqlCommand(cn.query, cn.conexao);
                cn.da = new SqlDataAdapter(cn.comando);
                cn.dt = new DataTable();
                cn.da.Fill(cn.dt);

                // Limpa gráfico anterior
                chart1.Series.Clear();
                chart1.Titles.Clear();

                Series serie = new Series("Estoque de Produtos");

                // Tipo do gráfico pode ser: Column, Pie, Bar, Line e Area
                serie.ChartType = SeriesChartType.Column;
                serie.BorderColor = System.Drawing.Color.DimGray;
                serie.BorderWidth = 1;
                serie.ShadowOffset = 2;
                
                // Mostrar os valores sobre as barras
                serie.IsValueShownAsLabel = true;
                chart1.ChartAreas[0].BackColor = System.Drawing.Color.WhiteSmoke;

                // Gera um randômico para as cores das barras
                Random rnd = new Random();

                foreach (DataRow linha in cn.dt.Rows)
                {
                    string nome = linha["nome"].ToString();
                    int quantidade = Convert.ToInt32(linha["quantidade"]);

                    int idx = serie.Points.AddXY(nome, quantidade);
                    serie.Points[idx].Color =
                        System.Drawing.Color.FromArgb(rnd.Next(100, 256), 
                                                      rnd.Next(100, 256), 
                                                      rnd.Next(100, 256));
                }

                chart1.Series.Add(serie);
                chart1.Titles.Add("Quantidade em Estoque por Produto");
                chart1.ChartAreas[0].AxisX.Title = "Produto";
                chart1.ChartAreas[0].AxisY.Title = "Quantidade";

                // Garante que todos os nomes apareçam
                chart1.ChartAreas[0].AxisX.Interval = 1;
                
                // Inclina o texto para melhor visualização (se necessário)
                chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -30;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar gráfico: " + ex.Message);
            }
            finally
            {
                // Fecha a conexão
                cn.FechaConexao(); 
            }
        }
    }
}
