using Seguradora.Dados.Models;
using Seguradora.Negocio;
using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Seguradora.Apresentacao
{
    public partial class CadastroClienteWindow : Window
    {
        private ClienteService _clienteService = new ClienteService();

        // 1. Declaração do HttpClient para a busca do CEP
        private static readonly HttpClient _httpClient = new HttpClient();

        public CadastroClienteWindow()
        {
            InitializeComponent();
            txtCodigo.Text = "Novo";
        }

        // Construtor usado para ALTERAR um cliente existente
        public CadastroClienteWindow(Cliente clienteExistente) : this()
        {
            txtCodigo.Text = clienteExistente.Id.ToString();
            txtNome.Text = clienteExistente.Nome;
            txtCpf.Text = clienteExistente.CPF;
            txtEmail.Text = clienteExistente.Email ?? "";

            txtCep.Text = clienteExistente.Cep;
            txtLogradouro.Text = clienteExistente.Logradouro;
            txtNumero.Text = clienteExistente.Numero;
            txtComplemento.Text = clienteExistente.Complemento;
            txtBairro.Text = clienteExistente.Bairro;
            txtCidade.Text = clienteExistente.Cidade;
            txtUf.Text = clienteExistente.Uf;

            if (clienteExistente.Ativo == true)
                rbAtivo.IsChecked = true;
            else
                rbInativo.IsChecked = true;
        }

        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtCpf.Text))
            {
                MessageBox.Show("Os campos Nome e CPF são obrigatórios!", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var cliente = new Cliente
                {
                    Nome = txtNome.Text.Trim(),
                    CPF = txtCpf.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                    Cep = txtCep.Text.Trim(),
                    Logradouro = txtLogradouro.Text.Trim(),
                    Numero = txtNumero.Text.Trim(),
                    Complemento = txtComplemento.Text.Trim(),
                    Bairro = txtBairro.Text.Trim(),
                    Cidade = txtCidade.Text.Trim(),
                    Uf = txtUf.Text.Trim(),
                    Ativo = rbAtivo.IsChecked == true
                };

                if (!string.IsNullOrEmpty(txtCodigo.Text) && int.TryParse(txtCodigo.Text, out int idExistente))
                {
                    cliente.Id = idExistente;
                    _clienteService.AtualizarCliente(cliente);
                    MessageBox.Show("Cliente alterado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _clienteService.AdicionarCliente(cliente);
                    MessageBox.Show("Cliente cadastrado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                string erroReal = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Erro ao salvar: {erroReal}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void CamposObrigatorios_Changed(object sender, TextChangedEventArgs e)
        {
            btnSalvar.IsEnabled =
                !string.IsNullOrWhiteSpace(txtNome.Text) &&
                !string.IsNullOrWhiteSpace(txtCpf.Text);
        }

        // 2. Método da Máscara do CEP (Único agora)
        private void txtCep_TextChanged(object sender, TextChangedEventArgs e)
        {
            string cepApenasNumeros = new string(txtCep.Text.Where(char.IsDigit).ToArray());

            // Limpa os campos se o usuário apagar o CEP inteiro
            if (cepApenasNumeros.Length == 0)
            {
                LimparEndereco();
            }

            // Aplica a máscara 00000-000
            if (cepApenasNumeros.Length > 5)
            {
                if (txtCep.Text != $"{cepApenasNumeros.Substring(0, 5)}-{cepApenasNumeros.Substring(5)}")
                {
                    txtCep.Text = $"{cepApenasNumeros.Substring(0, 5)}-{cepApenasNumeros.Substring(5)}";
                    txtCep.CaretIndex = txtCep.Text.Length;
                }
            }
            else
            {
                txtCep.Text = cepApenasNumeros;
            }
        }

        // 3. Método da Busca via API (Único agora)
        private async void txtCep_LostFocus(object sender, RoutedEventArgs e)
        {
            string cep = txtCep.Text.Replace("-", "").Trim();

            if (cep.Length != 8) return;

            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                var response = await _httpClient.GetAsync($"https://viacep.com.br/ws/{cep}/json/");
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                var dados = JsonSerializer.Deserialize<ViaCepResponse>(json);

                if (dados != null && dados.logradouro != null)
                {
                    txtLogradouro.Text = dados.logradouro;
                    txtBairro.Text = dados.bairro;
                    txtCidade.Text = dados.localidade;
                    txtUf.Text = dados.uf;
                    txtComplemento.Text = string.Empty;

                    txtNumero.Focus();
                }
                else
                {
                    MessageBox.Show("CEP não encontrado.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    LimparEndereco();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar o CEP: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                LimparEndereco();
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        private void LimparEndereco()
        {
            txtLogradouro.Clear();
            txtBairro.Clear();
            txtCidade.Clear();
            txtUf.Clear();
        }
    }

    // 4. Classe que mapeia a resposta do ViaCEP (Faltava no seu código)
    public class ViaCepResponse
    {
        public string logradouro { get; set; }
        public string bairro { get; set; }
        public string localidade { get; set; }
        public string uf { get; set; }
        public string erro { get; set; }
    }
}