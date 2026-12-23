using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grafico_BD
{
    class Conexao
    {
        #region "Variáveis"

        private static string _servidor = @"SEU_SERVIDOR\SQLEXPRESS";
        private static string _banco = "grafico";
        private static string _usuario = "seu_usuario";
        private static string _senha = "sua_senha";

        private static string _strConexao = "Data Source=" + _servidor + "; Initial Catalog=" + _banco + "; User ID=" + _usuario + "; Password=" + _senha;

        public string query;
        public SqlConnection conexao = new SqlConnection(_strConexao);
        public SqlCommand comando;
        public SqlDataAdapter da;
        public DataTable dt;

        #endregion

        #region "Métodos"

        public void AbreConexao()
        {
            if (conexao.State == ConnectionState.Open)
            {
                conexao.Close();
            }
            conexao.Open();
        }

        public void FechaConexao()
        {
            if (conexao.State == ConnectionState.Open)
            {
                conexao.Close();
            }
        }

        #endregion
    }
}
