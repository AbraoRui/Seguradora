using Seguradora.Dados.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Seguradora.Dados;
using Microsoft.EntityFrameworkCore;

namespace Seguradora.Negocio
{
    public class VeiculoService
    {
        public List<Veiculo> ObterTodos()
        {
            using (var context = new SeguradoraContext())
            {
                // Utilizando a mesma sintaxe de coleção do ClienteService (C# 12)
                return [.. context.Veiculos];
            }
        }

        public void AdicionarVeiculo(Veiculo veiculo)
        {
            using (var context = new SeguradoraContext())
            {
                // Validação de regra de negócio: não permitir placas duplicadas
                if (context.Veiculos.Any(v => v.Placa == veiculo.Placa))
                {
                    throw new Exception($"Já existe um veículo cadastrado com a placa {veiculo.Placa}.");
                }

                context.Veiculos.Add(veiculo);
                context.SaveChanges();
            }
        }

        public List<Veiculo> PesquisarPorPlaca(string placa)
        {
            using (var context = new SeguradoraContext())
            {
                return context.Veiculos
                              .Where(v => v.Placa.StartsWith(placa))
                              .ToList();
            }
        }

        public void AtualizarVeiculo(Veiculo veiculoAtualizado)
        {
            using (var context = new SeguradoraContext())
            {
                // 1. Busca o veículo original no banco de dados
                var veiculoNoBanco = context.Veiculos.Find(veiculoAtualizado.Id);

                if (veiculoNoBanco != null)
                {
                    // 2. Transfere os dados novos para o objeto que o banco conhece
                    // (Adapte os campos abaixo caso seu Modelo Veiculo seja diferente)
                    veiculoNoBanco.Placa = veiculoAtualizado.Placa;
                    veiculoNoBanco.Marca = veiculoAtualizado.Marca;                    
                    veiculoNoBanco.Modelo = veiculoAtualizado.Modelo;
                    veiculoNoBanco.Cor = veiculoAtualizado.Cor;
                    veiculoNoBanco.Ativo = veiculoAtualizado.Ativo;

                    // 3. Salva as alterações
                    context.SaveChanges();
                }
                else
                {
                    throw new Exception("Veículo não encontrado no banco de dados.");
                }
            }
        }
    }
}