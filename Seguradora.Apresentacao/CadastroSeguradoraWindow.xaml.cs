using Seguradora.Dados.Models;
using Seguradora.Negocio;
using System.Windows;

namespace Seguradora.Apresentacao
{
    public partial class CadastroSeguradoraWindow : Window
    {
        private readonly SeguradoraService _service = new SeguradoraService();
        private Seguradora.Dados.Models.Seguradora _seguradoraExistente;

        public CadastroSeguradoraWindow()
        {
            InitializeComponent();
        }

        public CadastroSeguradoraWindow(Seguradora.Dados.Models.Seguradora seguradora) : this()
        {
            _seguradoraExistente = seguradora;
            txtNome.Text = seguradora.Nome;
            txtCnpj.Text = seguradora.CNPJ;
        }

        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome da seguradora é obrigatório.", "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var seguradora = new Seguradora.Dados.Models.Seguradora
            {
                Nome = txtNome.Text.Trim(),
                CNPJ = txtCnpj.Text.Trim(),
                Ativo = true
            };

            if (_seguradoraExistente != null)
            {
                seguradora.Id = _seguradoraExistente.Id;
                _service.AtualizarSeguradora(seguradora);
            }
            else
            {
                _service.AdicionarSeguradora(seguradora);
            }

            this.DialogResult = true;
            this.Close();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}