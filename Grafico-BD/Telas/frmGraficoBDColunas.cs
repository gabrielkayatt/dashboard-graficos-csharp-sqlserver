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

namespace Grafico_BD.Telas
{
    public partial class frmGraficoBDColunas: Form
    {
        public frmGraficoBDColunas()
        {
            InitializeComponent();
        }

        private void frmGraficoBDColunas_Load(object sender, EventArgs e)
        {
            Conexao cn = new Conexao();
            try
            {
                // Abre conexão
                cn.AbreConexao();
                cn.query = "SELECT * FROM tab_gastos ORDER BY categoria";
                cn.comando = new SqlCommand(cn.query, cn.conexao);
                cn.da = new SqlDataAdapter(cn.comando);
                cn.dt = new DataTable();
                cn.da.Fill(cn.dt);

                // Limpa gráfico anterior
                chart1.Series.Clear();
                chart1.Titles.Clear();

                // Cria uma série para cada mês
                Series Jan = new Series("Janeiro") { 
                    ChartType = SeriesChartType.Column, 
                    Color = System.Drawing.Color.IndianRed, 
                    IsValueShownAsLabel = true };

                Series Fev = new Series("Fevereiro") { 
                    ChartType = SeriesChartType.Column, 
                    Color = System.Drawing.Color.LawnGreen, 
                    IsValueShownAsLabel = true };

                Series Mar = new Series("Março") { 
                    ChartType = SeriesChartType.Column, 
                    Color = System.Drawing.Color.LightSkyBlue, 
                    IsValueShownAsLabel = true };

                // Preenche os dados do DataTable
                foreach (DataRow linha in cn.dt.Rows)
                {
                    string categoria = linha["categoria"].ToString();
                    Jan.Points.AddXY(categoria, Convert.ToInt32(linha["janeiro"]));
                    Fev.Points.AddXY(categoria, Convert.ToInt32(linha["fevereiro"]));
                    Mar.Points.AddXY(categoria, Convert.ToInt32(linha["marco"]));
                }

                // Adiciona as séries ao gráfico
                chart1.Series.Add(Jan);
                chart1.Series.Add(Fev);
                chart1.Series.Add(Mar);

                // Configura título e eixos
                chart1.Titles.Add("Comparativo de Gastos Mensais");
                chart1.ChartAreas[0].AxisX.Title = "Categoria";
                chart1.ChartAreas[0].AxisY.Title = "Valor (R$)";
                chart1.ChartAreas[0].BackColor = System.Drawing.Color.WhiteSmoke;
                
                // Garante que todos os nomes apareçam
                chart1.ChartAreas[0].AxisX.Interval = 1;   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar gráfico: " + ex.Message);
            }
            finally
            {
                cn.FechaConexao();
            }
            
        }
    }
}
