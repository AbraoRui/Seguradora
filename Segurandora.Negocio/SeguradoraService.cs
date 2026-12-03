using Seguradora.Dados.Models;
using Seguradora.Dados;
using System.Collections.Generic;
using System.Linq;

namespace Seguradora.Negocio
{
    public class SeguradoraService
    {
        // Nenhuma alteração necessária neste arquivo para o IDE0305.
        // Não há inicialização de coleção que possa ser simplificada.
        // Caso o diagnóstico IDE0305 esteja ocorrendo em outro arquivo, por favor, forneça o trecho correspondente para análise.
        public List<Seguradora.Dados.Models.Seguradora> ObterTodos()
        {
            using (var context = new SeguradoraContext())
            {
                return [.. context.Seguradoras];
            }
        }

        // Substitua pelo seu contexto do Entity Framework ou repositório
        // private readonly AppDbContext _context = new AppDbContext();

        public void AdicionarSeguradora(Seguradora.Dados.Models.Seguradora seguradora)
        {
            // _context.Seguradoras.Add(seguradora);
            // _context.SaveChanges();
        }

        public void AtualizarSeguradora(Seguradora.Dados.Models.Seguradora seguradora)
        {
            // _context.Seguradoras.Update(seguradora);
            // _context.SaveChanges();
        }

        public List<Seguradora.Dados.Models.Seguradora> ObterTodas()
        {
            // return _context.Seguradoras.Where(s => s.Ativo).ToList();
            return new List<Seguradora.Dados.Models.Seguradora>();
        }

        public void DesativarSeguradora(int id)
        {
            // var seguradora = _context.Seguradoras.Find(id);
            // if (seguradora != null) { seguradora.Ativo = false; _context.SaveChanges(); }
        }
    }
}