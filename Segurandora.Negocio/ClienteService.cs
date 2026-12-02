using Seguradora.Dados.Models;
using System.Collections.Generic;
using System.Linq;
using Seguradora.Dados;
using Microsoft.EntityFrameworkCore; // Adicionado para corrigir CS1061
using Microsoft.Data.SqlClient;


namespace Seguradora.Negocio
{
    public class ClienteService
    {
        // Nenhuma alteração necessária neste arquivo para o IDE0305.
        // Não há inicialização de coleção que possa ser simplificada.
        // Caso o diagnóstico IDE0305 esteja ocorrendo em outro arquivo, por favor, forneça o trecho correspondente para análise.
        public List<Cliente> ObterTodos()
        {
            using (var context = new SeguradoraContext())
            {
                return [.. context.Clientes];
            }
        }

        public void AdicionarCliente(Cliente cliente)
        {
            using (var context = new SeguradoraContext())
            {
                context.Clientes.Add(cliente);
                context.SaveChanges();
            }
        }

        // Pesquisar por nome do cliente
        public List<Cliente> PesquisarPorNome(string nome)
        {
            using (var context = new SeguradoraContext())
            {
                // StartsWith traduz para "LIKE 'nome%'" no SQL Server
                return context.Clientes
                              .Where(c => c.Nome.StartsWith(nome))
                              .ToList();
            }
        }

        public void AtualizarCliente(Cliente clienteAtualizado)
        {
            using (var context = new SeguradoraContext())
            {
                // 1. Busca o cliente original no banco de dados
                var clienteNoBanco = context.Clientes.Find(clienteAtualizado.Id);

                if (clienteNoBanco != null)
                {
                    // 2. Transfere os dados novos para o objeto que o banco conhece
                    clienteNoBanco.Nome = clienteAtualizado.Nome;
                    clienteNoBanco.CPF = clienteAtualizado.CPF;
                    clienteNoBanco.Email = clienteAtualizado.Email;
                    clienteNoBanco.Cep = clienteAtualizado.Cep;
                    clienteNoBanco.Logradouro = clienteAtualizado.Logradouro;
                    clienteNoBanco.Numero = clienteAtualizado.Numero;
                    clienteNoBanco.Complemento = clienteAtualizado.Complemento;
                    clienteNoBanco.Bairro = clienteAtualizado.Bairro;
                    clienteNoBanco.Cidade = clienteAtualizado.Cidade;
                    clienteNoBanco.Uf = clienteAtualizado.Uf;
                    clienteNoBanco.Ativo = clienteAtualizado.Ativo;

                    // 3. Salva as alterações
                    context.SaveChanges();
                }
                else
                {
                    throw new Exception("Cliente não encontrado no banco de dados.");
                }
            }
        }

    }
}
