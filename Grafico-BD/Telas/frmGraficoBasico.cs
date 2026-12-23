using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Grafico_BD.Telas
{
    public partial class frmGraficoBasico: Form
    {
        public frmGraficoBasico()
        {
            InitializeComponent();
        }

        private void frmGraficoBasico_Load(object sender, EventArgs e)
        {
            DataTable produtos = new DataTable();
            produtos.Columns.Add("Categoria");
            produtos.Columns.Add("Quantidade", typeof(int));

            produtos.Rows.Add("Periféricos", 40);
            produtos.Rows.Add("Vídeo", 12);
            produtos.Rows.Add("Acessórios", 34);

            // Limpar o gráfico antes de desenhar
            chart1.Series.Clear();

            // Cria uma nova série (as barras)
            Series serie = new Series("Quantidade por categoria");

            // Tipo do gráfico pode ser: Column, Pie, Bar, Line e Area
            serie.ChartType = SeriesChartType.Column;

            // Alimentar o gráfico
            foreach(DataRow linha in produtos.Rows)
            {
                string categoria = linha["Categoria"].ToString();
                int quantidade = (int)linha["Quantidade"];
                serie.Points.AddXY(categoria, quantidade);
            }

            chart1.Series.Add(serie);

            chart1.Titles.Add("Estoque por categoria");
            chart1.ChartAreas[0].AxisX.Title = "Categoria";
            chart1.ChartAreas[0].AxisY.Title = "Quantidade";

            // Cor das barras
            serie.Color = Color.Bisque;

            // Mostrar os valores em cima das barras
            serie.IsValueShownAsLabel = true;
        }
    }
}
