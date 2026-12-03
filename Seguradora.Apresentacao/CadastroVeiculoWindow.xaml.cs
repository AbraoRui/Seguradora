using Newtonsoft.Json;
using Seguradora.Dados.Models;
using Seguradora.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace Seguradora.Apresentacao
{
    public partial class CadastroVeiculoWindow : Window
    {
        // --- CONFIGURAÇÃO APIBRASIL (Consulta por Placa) ---
        private const string ApiToken = "SEU_TOKEN_AQUI";
        private const string DeviceToken = "SEU_DEVICE_TOKEN_AQUI";
        private const string ApiUrl = "https://gateway.apibrasil.io/api/v2/vehicles/dados";
        private const bool ModoHomologacao = true;

        // --- CONFIGURAÇÃO FIPE API (Para os Dropdowns) ---
        private const string FipeUrlBase = "https://parallelum.com.br/fipe/api/v2/cars";

        private static readonly HttpClient apibrasilClient = new HttpClient();
        private static readonly HttpClient fipeClient = new HttpClient();

        // Variáveis de controle
        private bool _marcasCarregadas = false;
        private ICollectionView? _viewMarcas;
        private ICollectionView? _viewModelos;

        // Flag para evitar que eventos limpem as listas durante a edição
        private bool _carregandoEdicao = false;

        // Instância única da camada de negócio para a tela
        private readonly VeiculoService _veiculoService = new VeiculoService();

        public CadastroVeiculoWindow()
        {
            InitializeComponent();
            ConfigurarApi();
        }

        private void ConfigurarApi()
        {
            apibrasilClient.DefaultRequestHeaders.Clear();
            apibrasilClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {ApiToken}");
            apibrasilClient.DefaultRequestHeaders.Add("DeviceToken", DeviceToken);
            apibrasilClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        // --- CONSTRUTOR DE EDIÇÃO ---
        public CadastroVeiculoWindow(Veiculo veiculoExistente) : this()
        {
            // Assina o evento Loaded para carregar os dados de forma assíncrona
            // Isso garante que a janela já esteja renderizada antes de buscar na API
            this.Loaded += async (s, e) =>
            {
                await CarregarDadosParaEdicao(veiculoExistente);
            };
        }

        // --- MÉTODO PARA CARREGAR E SELECIONAR OS DADOS NA ORDEM CORRETA ---
        private async Task CarregarDadosParaEdicao(Veiculo veiculoExistente)
        {
            _carregandoEdicao = true;
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;

                // 1. Preenche campos de texto simples
                txtCodigo.Text = veiculoExistente.Id.ToString();
                txtCor.Text = veiculoExistente.Cor;
                txtPlaca.Text = veiculoExistente.Placa;

                if (veiculoExistente.Ativo == true)
                    rbAtivo.IsChecked = true;
                else
                    rbInativo.IsChecked = true;

                // 2. CARREGAR MARCAS
                if (!_marcasCarregadas)
                {
                    var responseMarcas = await fipeClient.GetAsync($"{FipeUrlBase}/brands");
                    responseMarcas.EnsureSuccessStatusCode();
                    var jsonMarcas = await responseMarcas.Content.ReadAsStringAsync();
                    var marcasApi = JsonConvert.DeserializeObject<List<MarcaApi>>(jsonMarcas);

                    if (marcasApi != null)
                    {
                        _viewMarcas = CollectionViewSource.GetDefaultView(marcasApi);
                        _viewMarcas.Filter = FilterMarcas;
                        cbMarca.ItemsSource = _viewMarcas;
                        cbMarca.DisplayMemberPath = "name";
                        cbMarca.SelectedValuePath = "code";
                        _marcasCarregadas = true;
                    }
                }

                // Seleciona a Marca
                var marcaEncontrada = cbMarca.Items.OfType<MarcaApi>()
                    .FirstOrDefault(m => m.name.Trim().Equals(veiculoExistente.Marca?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (marcaEncontrada != null)
                {
                    cbMarca.SelectedItem = marcaEncontrada;
                }

                // 3. CARREGAR MODELOS (dependente da marca)
                if (marcaEncontrada != null)
                {
                    var responseModelos = await fipeClient.GetAsync($"{FipeUrlBase}/brands/{marcaEncontrada.code}/models");
                    responseModelos.EnsureSuccessStatusCode();
                    var jsonModelos = await responseModelos.Content.ReadAsStringAsync();
                    var jToken = Newtonsoft.Json.Linq.JToken.Parse(jsonModelos);

                    List<ModeloApi>? modelosApi = jToken.Type == Newtonsoft.Json.Linq.JTokenType.Array
                        ? jToken.ToObject<List<ModeloApi>>()
                        : jToken["modelos"]?.ToObject<List<ModeloApi>>() ?? new List<ModeloApi>();

                    if (modelosApi != null && modelosApi.Count > 0)
                    {
                        _viewModelos = CollectionViewSource.GetDefaultView(modelosApi);
                        _viewModelos.Filter = FilterModelos;
                        cbModelo.ItemsSource = _viewModelos;
                        cbModelo.DisplayMemberPath = "name";
                        cbModelo.SelectedValuePath = "code";
                        cbModelo.IsEnabled = true;
                    }

                    // Seleciona o Modelo
                    var modeloEncontrado = cbModelo.Items.OfType<ModeloApi>()
                        .FirstOrDefault(m => m.name.Trim().Equals(veiculoExistente.Modelo?.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (modeloEncontrado != null)
                    {
                        cbModelo.SelectedItem = modeloEncontrado;
                    }
                }

                // 4. CARREGAR ANOS (dependente do modelo)
                if (cbModelo.SelectedItem is ModeloApi modeloSelecionado && marcaEncontrada != null)
                {
                    var responseAnos = await fipeClient.GetAsync($"{FipeUrlBase}/brands/{marcaEncontrada.code}/models/{modeloSelecionado.code}/years");
                    responseAnos.EnsureSuccessStatusCode();
                    var jsonAnos = await responseAnos.Content.ReadAsStringAsync();
                    var anosApi = JsonConvert.DeserializeObject<List<AnoApi>>(jsonAnos);

                    if (anosApi != null && anosApi.Count > 0)
                    {
                        cbAno.ItemsSource = anosApi;
                        cbAno.DisplayMemberPath = "name";
                        cbAno.SelectedValuePath = "code";
                        cbAno.IsEnabled = true;
                        txtCor.IsEnabled = true;
                    }

                    // Seleciona o Ano (tenta o nome exato, depois tenta pelo prefixo de 4 dígitos)
                    string anoBanco = veiculoExistente.Ano?.Trim() ?? "";

                    var anoEncontrado = cbAno.Items.OfType<AnoApi>()
                        .FirstOrDefault(a => a.name.Trim().Equals(anoBanco, StringComparison.OrdinalIgnoreCase));

                    if (anoEncontrado == null && !string.IsNullOrEmpty(anoBanco))
                    {
                        anoEncontrado = cbAno.Items.OfType<AnoApi>()
                            .FirstOrDefault(a => a.name.Trim().StartsWith(anoBanco, StringComparison.OrdinalIgnoreCase));
                    }

                    if (anoEncontrado != null)
                    {
                        cbAno.SelectedItem = anoEncontrado;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados para edição: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _carregandoEdicao = false;
                Mouse.OverrideCursor = null;
                ValidarCamposObrigatorios();
            }
        }

        // --- 1. BUSCA MARCAS NA API (Ao abrir o Dropdown) ---
        private async void cbMarca_DropDownOpened(object sender, EventArgs e)
        {
            if (_marcasCarregadas || cbMarca.Items.Count > 0) return;

            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                var response = await fipeClient.GetAsync($"{FipeUrlBase}/brands");
                response.EnsureSuccessStatusCode();
                var jsonString = await response.Content.ReadAsStringAsync();

                var marcasApi = JsonConvert.DeserializeObject<List<MarcaApi>>(jsonString);

                if (marcasApi != null)
                {
                    _viewMarcas = CollectionViewSource.GetDefaultView(marcasApi);
                    _viewMarcas.Filter = FilterMarcas;

                    cbMarca.ItemsSource = _viewMarcas;
                    cbMarca.DisplayMemberPath = "name";
                    cbMarca.SelectedValuePath = "code";

                    _marcasCarregadas = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar marcas: {ex.Message}", "Erro API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        // --- 2. QUANDO UMA MARCA É SELECIONADA, BUSCA OS MODELOS ---
        private async void cbMarca_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Ignora o evento se estiver carregando dados de edição
            if (_carregandoEdicao) return;

            if (cbMarca.SelectedItem == null || !(cbMarca.SelectedItem is MarcaApi marcaSelecionada))
            {
                cbModelo.ItemsSource = null;
                cbModelo.IsEnabled = false;
                cbAno.ItemsSource = null;
                cbAno.IsEnabled = false;
                return;
            }

            cbModelo.ItemsSource = null;
            cbModelo.IsEnabled = false;
            cbAno.ItemsSource = null;
            cbAno.IsEnabled = false;
            txtCor.IsEnabled = false;

            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                var response = await fipeClient.GetAsync($"{FipeUrlBase}/brands/{marcaSelecionada.code}/models");
                response.EnsureSuccessStatusCode();
                var jsonString = await response.Content.ReadAsStringAsync();

                var jToken = Newtonsoft.Json.Linq.JToken.Parse(jsonString);
                List<ModeloApi>? modelosApi = null;

                if (jToken.Type == Newtonsoft.Json.Linq.JTokenType.Array)
                {
                    modelosApi = jToken.ToObject<List<ModeloApi>>();
                }
                else
                {
                    var modelosArray = jToken["modelos"];
                    modelosApi = modelosArray != null ? modelosArray.ToObject<List<ModeloApi>>() : new List<ModeloApi>();
                }

                if (modelosApi != null && modelosApi.Count > 0)
                {
                    _viewModelos = CollectionViewSource.GetDefaultView(modelosApi);
                    _viewModelos.Filter = FilterModelos;

                    cbModelo.ItemsSource = _viewModelos;
                    cbModelo.DisplayMemberPath = "name";
                    cbModelo.SelectedValuePath = "code";
                    cbModelo.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar modelos: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
            ValidarCamposObrigatorios();
        }

        // --- 3. QUANDO O MODELO É SELECIONADO, BUSCA OS ANOS ---
        private async void cbModelo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Ignora o evento se estiver carregando dados de edição
            if (_carregandoEdicao) return;

            if (cbModelo.SelectedItem is ModeloApi modeloSelecionado && cbMarca.SelectedItem is MarcaApi marcaSelecionada)
            {
                cbAno.ItemsSource = null;
                cbAno.IsEnabled = false;
                txtCor.IsEnabled = false;

                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    string url = $"{FipeUrlBase}/brands/{marcaSelecionada.code}/models/{modeloSelecionado.code}/years";
                    var response = await fipeClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    var jsonString = await response.Content.ReadAsStringAsync();

                    var anosApi = JsonConvert.DeserializeObject<List<AnoApi>>(jsonString);

                    if (anosApi != null && anosApi.Count > 0)
                    {
                        cbAno.ItemsSource = anosApi;
                        cbAno.DisplayMemberPath = "name";
                        cbAno.SelectedValuePath = "code";

                        cbAno.IsEnabled = true;
                        txtCor.IsEnabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Nenhum ano encontrado para este modelo.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao carregar anos: {ex.Message}", "Erro API", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
            else
            {
                cbAno.ItemsSource = null;
                cbAno.IsEnabled = false;
                txtCor.IsEnabled = false;
            }
            ValidarCamposObrigatorios();
        }

        // --- MÉTODOS DE FILTRO (DIGITAR E COMPLETAR) ---
        private bool FilterMarcas(object item)
        {
            if (item is MarcaApi marca)
            {
                return marca.name.IndexOf(cbMarca.Text, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return false;
        }

        private bool FilterModelos(object item)
        {
            if (item is ModeloApi modelo)
            {
                if (string.IsNullOrWhiteSpace(cbModelo.Text)) return true;
                return modelo.name.IndexOf(cbModelo.Text, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return false;
        }

        // --- EVENTOS DE TECLADO PARA FILTRAR ---
        private void cbMarca_KeyUp(object sender, KeyEventArgs e)
        {
            if (_viewMarcas != null)
            {
                _viewMarcas.Refresh();

                if (e.Key == Key.Enter && cbMarca.IsDropDownOpen && cbMarca.Items.Count > 0)
                {
                    cbMarca.SelectedIndex = 0;
                    cbMarca.IsDropDownOpen = false;
                }
                else if (!string.IsNullOrWhiteSpace(cbMarca.Text) && !cbMarca.IsDropDownOpen)
                {
                    cbMarca.IsDropDownOpen = true;
                }
            }
        }

        private void cbModelo_KeyUp(object sender, KeyEventArgs e)
        {
            if (_viewModelos != null)
            {
                _viewModelos.Refresh();

                if (e.Key == Key.Enter && cbModelo.IsDropDownOpen && cbModelo.Items.Count > 0)
                {
                    cbModelo.SelectedIndex = 0;
                    cbModelo.IsDropDownOpen = false;
                }
                else if (!string.IsNullOrWhiteSpace(cbModelo.Text) && !cbModelo.IsDropDownOpen)
                {
                    cbModelo.IsDropDownOpen = true;
                }
            }
        }

        // --- MÉTODO DA APIBRASIL (Consulta por Placa) ---
        private async void txtPlaca_LostFocus(object sender, RoutedEventArgs e)
        {
            string placa = txtPlaca.Text.Trim().ToUpper().Replace("-", "").Replace(" ", "");
            if (string.IsNullOrEmpty(placa) || placa.Length < 7) return;

            txtPlaca.IsEnabled = false;
            btnSalvar.IsEnabled = false;
            Mouse.OverrideCursor = Cursors.Wait;

            try
            {
                var requestData = new { placa = placa, homolog = ModoHomologacao };
                var content = new StringContent(JsonConvert.SerializeObject(requestData), System.Text.Encoding.UTF8, "application/json");

                var response = await apibrasilClient.PostAsync(ApiUrl, content);
                var jsonString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic? dados = JsonConvert.DeserializeObject(jsonString);
                    var veiculo = dados?.data ?? dados;

                    if (veiculo != null)
                    {
                        txtCor.Text = Convert.ToString(veiculo?.cor);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha na consulta: {ex.Message}");
            }
            finally
            {
                txtPlaca.IsEnabled = true;
                ValidarCamposObrigatorios();
                Mouse.OverrideCursor = null;
            }
        }

        // --- EVENTOS E VALIDAÇÕES BÁSICAS ---
        private void cbAno_SelectionChanged(object sender, SelectionChangedEventArgs e) => ValidarCamposObrigatorios();
        private void CamposObrigatorios_Changed(object sender, TextChangedEventArgs e) => ValidarCamposObrigatorios();

        private void ValidarCamposObrigatorios()
        {
            bool placaValida = !string.IsNullOrWhiteSpace(txtPlaca.Text) && txtPlaca.Text.Length >= 7;
            btnSalvar.IsEnabled = placaValida && cbMarca.SelectedItem != null && cbModelo.SelectedItem != null && cbAno.SelectedItem != null;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e) => this.Close();

        // --- BOTÃO SALVAR ---
        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            // 1. Validações básicas
            if (cbMarca.SelectedItem == null || cbModelo.SelectedItem == null || cbAno.SelectedItem == null || string.IsNullOrWhiteSpace(txtPlaca.Text))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Feedback visual
            btnSalvar.IsEnabled = false;
            Mouse.OverrideCursor = Cursors.Wait;

            try
            {
                // 3. Pega os dados selecionados na tela
                var marca = (MarcaApi)cbMarca.SelectedItem;
                var modelo = (ModeloApi)cbModelo.SelectedItem;
                var ano = (AnoApi)cbAno.SelectedItem;

                bool isEdicao = !string.IsNullOrWhiteSpace(txtCodigo.Text);

                // 4. TRATAMENTO DO ANO (Extrai apenas os 4 primeiros caracteres)
                // Ex: Se vier "2015-3" ou "2015 Flex", o Substring(0, 4) pega apenas "2015"
                string anoString = ano.name.Length >= 4 ? ano.name.Substring(0, 4) : ano.name;

                // 5. Cria o objeto Veiculo
                var veiculo = new Veiculo
                {
                    Placa = txtPlaca.Text.Trim().ToUpper(),
                    Marca = marca.name,
                    Modelo = modelo.name,
                    Ano = anoString, // Salva apenas os 4 primeiros dígitos
                    Cor = txtCor.Text.Trim(),
                    Ativo = rbAtivo.IsChecked == true
                };

                // 6. Salva no banco
                if (isEdicao)
                {
                    veiculo.Id = Convert.ToInt32(txtCodigo.Text);
                    _veiculoService.AtualizarVeiculo(veiculo);
                }
                else
                {
                    _veiculoService.AdicionarVeiculo(veiculo);
                }

                // 7. RESTAURA O CURSOR ANTES DE QUALQUER MENSAGEM OU LIMPEZA
                Mouse.OverrideCursor = null;

                // 8. Mensagens de Sucesso e Limpeza
                if (isEdicao)
                {
                    MessageBox.Show("Veículo atualizado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true; // Importante para o grid recarregar
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Veículo cadastrado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    LimparTela();
                }
            }
            catch (Exception ex)
            {
                string mensagemReal = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Erro ao salvar: {mensagemReal}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Garante que o botão e o cursor voltem ao normal no final de tudo
                btnSalvar.IsEnabled = true;
                Mouse.OverrideCursor = null;
            }
        }

        // --- MÉTODO PARA LIMPAR A TELA ---
        private void LimparTela()
        {
            txtCodigo.Clear();
            cbMarca.SelectedIndex = -1;
            cbModelo.ItemsSource = null;
            cbModelo.IsEnabled = false;
            cbAno.ItemsSource = null;
            cbAno.IsEnabled = false;
            txtCor.Clear();
            txtCor.IsEnabled = false;
            txtPlaca.Clear();
            rbAtivo.IsChecked = true;
            ValidarCamposObrigatorios();
        }

        private void txtCodigo_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Método mantido vazio conforme seu código original
        }
    }

    // --- CLASSES DE MODELO PARA A API (FICAM AQUI FORA) ---
    public class MarcaApi
    {
        public string code { get; set; }
        public string name { get; set; }
    }
    public class ModeloApi
    {
        public string code { get; set; }
        public string name { get; set; }
    }
    public class AnoApi
    {
        public string code { get; set; }
        public string name { get; set; }
    }
}