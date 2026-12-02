using Seguradora.Dados.Models;
using Seguradora.Negocio;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Seguradora.Apresentacao
{
    public partial class TelaCadastroVeiculo : UserControl
    {
        // 1. Instancia o serviço que conecta ao banco
        private VeiculoService _veiculoService = new VeiculoService();

        public TelaCadastroVeiculo()
        {
            InitializeComponent();
            // 2. Carrega os veículos assim que a tela abre
            CarregarVeiculos();
        }

        // 3. Método que busca no banco e joga no Grid
        private void CarregarVeiculos(string filtroPlaca = "")
        {
            try
            {
                // Limpa o grid antes de carregar os dados
                dgVeiculos.ItemsSource = null;

                // Busca os veículos (se o filtro estiver vazio, traz todos)
                var listaVeiculos = _veiculoService.PesquisarPorPlaca(filtroPlaca);

                // Joga a lista no DataGrid
                dgVeiculos.ItemsSource = listaVeiculos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a lista de veículos: " + ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnPesquisarVeiculo_Click(object sender, RoutedEventArgs e)
        {
            string termo = txtPesquisa.Text.Trim();

            // Se o campo estiver vazio, recarrega a lista inteira
            if (string.IsNullOrWhiteSpace(termo))
            {
                CarregarVeiculos();
                return;
            }

            try
            {
                // Chama o método de pesquisa do VeiculoService
                var resultado = _veiculoService.PesquisarPorPlaca(termo);
                dgVeiculos.ItemsSource = resultado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao pesquisar: " + ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnInserirVeiculo_Click(object sender, RoutedEventArgs e)
        {
            // Instancia a janela de cadastro
            var janelaCadastro = new CadastroVeiculoWindow();

            // Abre a janela como modal
            bool? resultado = janelaCadastro.ShowDialog();

            // Se salvou com sucesso (DialogResult == true), recarrega a lista no Grid
            if (resultado == true)
            {
                CarregarVeiculos(); // Atualiza o DataGrid com o novo veículo
            }
        }

        private void btnAlterarVeiculo_Click(object sender, RoutedEventArgs e)
        {
            // Verifica se o usuário clicou em uma linha válida
            if (dgVeiculos.SelectedItem is Veiculo veiculoSelecionado)
            {
                // Passa o veículo selecionado pelo construtor
                var janelaCadastro = new CadastroVeiculoWindow(veiculoSelecionado);

                bool? resultado = janelaCadastro.ShowDialog();

                // Se salvou as alterações, recarrega o grid
                if (resultado == true)
                {
                    CarregarVeiculos();
                }
            }
        }

        private void btnDesativarVeiculo_Click(object sender, RoutedEventArgs e)
        {
            if (dgVeiculos.SelectedItem is Veiculo veiculoSelecionado)
            {
                var confirmacao = MessageBox.Show($"Deseja realmente desativar o veículo {veiculoSelecionado.Placa}?",
                    "Confirmação", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (confirmacao == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Inverte o status atual (se estava ativo, fica inativo)
                        veiculoSelecionado.Ativo = !veiculoSelecionado.Ativo;

                        // Atualiza no banco
                        _veiculoService.AtualizarVeiculo(veiculoSelecionado);

                        MessageBox.Show("Status do veículo alterado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                        CarregarVeiculos(); // Atualiza a grade
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao alterar status: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void btnFecharVeiculo_Click(object sender, RoutedEventArgs e)
        {
            Window janelaPai = Window.GetWindow(this);
            if (janelaPai is MainWindow main)
            {
                main.AreaPrincipal.Content = null;
            }
        }

        private void dgVeiculos_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgVeiculos.SelectedItem is Veiculo veiculoSelecionado)
            {
                var janelaCadastro = new CadastroVeiculoWindow(veiculoSelecionado);
               
                bool? resultado = janelaCadastro.ShowDialog();

                if (resultado == true)
                {
                    CarregarVeiculos();
                }
            }

        }

        private void dgVeiculos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Implemente a lógica desejada para quando a seleção do DataGrid mudar.
            // Exemplo: habilitar/desabilitar botões, carregar detalhes, etc.
        }

        private void btnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            // Adicione aqui a lógica de pesquisa dos veículos.
        }
    }
}