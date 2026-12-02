using Seguradora.Dados.Models;
using Seguradora.Negocio;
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
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace Seguradora.Apresentacao
{
    /// <summary>
    /// Lógica interna para TelaCadastroCliente.xaml
    /// </summary>
    public partial class TelaCadastroCliente : UserControl
    {
        // 1. Instancia o serviço que conecta ao banco
        private ClienteService _clienteService = new ClienteService();

        // 3. Método que busca no banco e joga no Grid
        private void CarregarClientes()
        {
            try
            {
                // Limpa o grid antes de carregar os dados
                dgClientes.ItemsSource = null;

                // Busca todos os clientes do banco
                var listaClientes = _clienteService.ObterTodos();

                // Joga a lista no DataGrid
                dgClientes.ItemsSource = listaClientes;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a lista de clientes: " + ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public TelaCadastroCliente()
        {
            InitializeComponent();
            // 2. Carrega os clientes assim que a tela abre
            CarregarClientes();
        }

        private void btnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implemente a lógica de pesquisa aqui
            string termo = txtNome.Text.Trim();

            if (string.IsNullOrWhiteSpace(termo))
            {
                // Se o campo estiver vazio, recarrega a lista inteira
                CarregarClientes();
                return;
            }

            try
            {
                // Chama o método de pesquisa que você tem no ClienteService
                // (Se o nome do método for diferente, ajuste aqui)
                var resultado = _clienteService.PesquisarPorNome(termo);
                dgClientes.ItemsSource = resultado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao pesquisar: " + ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnInserir_Click(object sender, RoutedEventArgs e)
        {
            // 1. Instancia a janela de cadastro
            var janelaCadastro = new CadastroClienteWindow();

            // 2. Abre a janela como modal (bloqueia a tela de trás até fechar)
            // O ShowDialog retorna true se a janela setar o DialogResult = true
            bool? resultado = janelaCadastro.ShowDialog();

            // 3. Se salvou com sucesso (DialogResult == true), recarrega a lista no Grid
            if (resultado == true)
            {
                //CarregarClientes(); // Atualiza o DataGrid com o novo cliente
            }
        }

        private void btnAlterar_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implemente a lógica para alterar o cliente selecionado
            // Verifica se o usuário clicou em uma linha válida(e não no cabeçalho ou espaço vazio)
            if (dgClientes.SelectedItem is Cliente clienteSelecionado)
            {
                // Instancia a janela passando o cliente no construtor
                var janelaCadastro = new CadastroClienteWindow(clienteSelecionado);

                bool? resultado = janelaCadastro.ShowDialog();

                // Se salvou as alterações, recarrega o grid
                if (resultado == true)
                {
                    CarregarClientes();
                }
            }
        }

        private void btnDesativar_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implemente a lógica para desativar o cliente selecionado
            MessageBox.Show("Funcionalidade de desativação ainda não implementada.");
        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            // Pega a janela principal (MainWindow) onde este UserControl está inserido
            Window janelaPai = Window.GetWindow(this);

            if (janelaPai is MainWindow main)
            {
                // Limpa o ContentControl para "fechar" a tela atual
                main.AreaPrincipal.Content = null;
            }
        }

        private void dgClientes_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Verifica se o usuário clicou em uma linha válida (e não no cabeçalho ou espaço vazio)
            if (dgClientes.SelectedItem is Cliente clienteSelecionado)
            {
                // Instancia a janela passando o cliente no construtor
                var janelaCadastro = new CadastroClienteWindow(clienteSelecionado);

                bool? resultado = janelaCadastro.ShowDialog();

                // Se salvou as alterações, recarrega o grid
                if (resultado == true)
                {
                    CarregarClientes();
                }
            }
        }
    }
}
