# Dashboard de Gráficos (C# Windows Forms + SQL Server)

Aplicação desktop desenvolvida em **C# Windows Forms (.NET Framework 4.7.2)** utilizando o componente **Chart (`System.Windows.Forms.DataVisualization`)** para renderização de gráficos dinâmicos alimentados diretamente por consultas ao **SQL Server**.

## Principais Recursos

- Menu principal para navegação entre diferentes tipos de visualização (`frmPrincipal`)
- Gráfico básico com dados estáticos para demonstração (`frmGraficoBasico`)
- Gráficos dinâmicos de estoque de produtos carregados do SQL Server (`frmGraficoBD1`, `frmGraficoBD2`)
- Formulário adicional de gráfico de colunas comparativo de gastos por mês (`frmGraficoBDColunas`)
- Script SQL completo de criação e carga inicial do banco (`banco-grafico.sql`)

## Tecnologias Utilizadas

- C# / .NET Framework 4.7.2
- Windows Forms & DataVisualization Charting
- Microsoft SQL Server (`System.Data.SqlClient`)
- Visual Studio

## Pré-requisitos

- Windows com Visual Studio (suporte a .NET Framework 4.7.2)
- SQL Server (ex.: SQL Server Express) e SSMS

## Como Configurar o Banco de Dados e Executar

1. **Crie o banco de dados:**
   - Abra o **SQL Server Management Studio (SSMS)**.
   - Execute o script [`banco-grafico.sql`](./banco-grafico.sql), que cria o banco `grafico` e popula as tabelas `tab_gastos` e `tab_produtos`.

2. **Configure a conexão:**
   - Copie `Grafico-BD/Classes/Conexao.example.cs` para `Grafico-BD/Classes/Conexao.cs`.
   - *(Opcional)* Se desejar utilizar o modelo legado da raiz, copie `Grafico-BD/Conexao.example.cs` para `Grafico-BD/Conexao.cs`.
   - Atualize `_servidor`, `_banco`, `_usuario` e `_senha` com os dados da sua instância SQL Server.
   - *Observação:* os arquivos `Conexao.cs` e formulários legados com connection string fixa estão no `.gitignore` para evitar exposição de credenciais.

3. **Execute o projeto:**
   - Abra `Grafico-BD/Grafico-BD.csproj` no Visual Studio.
   - Pressione **F5** para compilar e iniciar a aplicação.

## Estrutura do Projeto

```text
Grafico-BD/
├── banco-grafico.sql                # Script de criação e dados iniciais (SQL Server)
└── Grafico-BD/
    ├── Classes/
    │   └── Conexao.example.cs       # Modelo principal de conexão (copie para Conexao.cs)
    ├── Conexao.example.cs           # Modelo alternativo de conexão
    ├── Telas/
    │   ├── frmGraficoBasico.cs      # Gráfico estático
    │   ├── frmGraficoBD.cs          # Gráfico de estoque (exemplo)
    │   ├── frmGraficoBD1.cs         # Gráfico dinâmico de produtos
    │   ├── frmGraficoBD2.cs         # Visualização complementar
    │   ├── frmGraficoBDColunas.cs   # Gráfico de colunas (tab_gastos)
    │   └── frmPrincipal.cs          # Tela principal / menu
    ├── Grafico-BD.csproj            # Arquivo do projeto .NET
    └── Program.cs                   # Ponto de entrada da aplicação
```

## Licença

Projeto desenvolvido para fins de estudo e portfólio.
