using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Seguradora.Dados;
using Seguradora.Dados.Models;
using Seguradora.Negocio;

namespace Seguradora.Apresentacao
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Método genérico para trocar a tela no painel
        public void AbrirTela(UserControl tela)
        {
            AreaPrincipal.Content = tela;
        }

        // Evento do clique no menu "Cliente"
        private void MenuCadastrarCliente_Click(object sender, RoutedEventArgs e)
        {
            // Cria a tela de cadastro (que agora é um UserControl)
            var telaCadastro = new TelaCadastroCliente();

            // Abre dentro do painel branco
            AbrirTela(telaCadastro);
        }

        // Evento do clique no menu "Veiculo"
        private void MenuCadastrarVeiculo_Click(object sender, RoutedEventArgs e)
        {
            // Instancia a tela de veículo
            var telaVeiculo = new TelaCadastroVeiculo();

            // Abre dentro do painel branco
            AbrirTela(telaVeiculo);
        }

        // Evento do clique no menu "Seguradora"
        private void MenuCadastrarSeguradora_Click(object sender, RoutedEventArgs e)
        {
            // Instancia a tela de veículo
            var telaSeguradora = new TelaCadastroSeguradora();

            // Abre dentro do painel branco
            AbrirTela(telaSeguradora);

        }
    }
}