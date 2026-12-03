using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Seguradora.Apresentacao
{
    /// <summary>
    /// Lógica interna para TelaCadastroSeguradora.xaml
    /// </summary>
    public partial class TelaCadastroSeguradora : UserControl
    {
        public TelaCadastroSeguradora()
        {
            InitializeComponent();
        }

        private void btnPesquisar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnInserir_Click(object sender, RoutedEventArgs e)
        {
            // 1. Instancia a janela de cadastro
            var janelaCadastro = new CadastroSeguradoraWindow();

            // 2. Abre a janela como modal (bloqueia a tela de trás até fechar)
            // O ShowDialog retorna true se a janela setar o DialogResult = true
            bool? resultado = janelaCadastro.ShowDialog();

            // 3. Se salvou com sucesso (DialogResult == true), recarrega a lista no Grid
            if (resultado == true)
            {
                //CarregarSeguradora(); // Atualiza o DataGrid com o novo cliente
            }
        }

        private void btnAlterar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnDesativar_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            Window janelaPai = Window.GetWindow(this);
            if (janelaPai is MainWindow main)
            {
                main.AreaPrincipal.Content = null;
            }
        }

        private void dgSeguradoras_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void dgSeguradoras_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
