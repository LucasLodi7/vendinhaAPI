using Vendinha.Data;
using Vendinha.Models;

namespace Vendinha.Services
{
    public class DividaService
    {
        private VendinhaDbContext context;

        public DividaService(VendinhaDbContext context)
        {
            this.context = context;
        }

        public string Criar(int clienteId, decimal valor)
        {
            if (valor <= 0)
                return "O valor da dívida deve ser maior que zero";

            var cliente = context.Clientes.FirstOrDefault(c => c.Id == clienteId);
            if (cliente == null)
                return "Cliente não encontrado";

            
            var dividaAberta = context.Dividas.FirstOrDefault(d => d.ClienteId == clienteId && d.Paga == false);
            if (dividaAberta != null)
                return "Cliente já possui uma dívida em aberto";

            var divida = new Divida();
            divida.ClienteId = clienteId;
            divida.Valor = valor;
            divida.Paga = false;
            divida.DataCriacao = DateTime.Now;

            context.Dividas.Add(divida);
            context.SaveChanges();
            return null;
        }

        public List<Divida> ListarPorCliente(int clienteId)
        {
            var dividas = context.Dividas
                .Where(d => d.ClienteId == clienteId)
                .ToList();

            return dividas;
        }

        public string Pagar(int dividaId)
        {
            var divida = context.Dividas.FirstOrDefault(d => d.Id == dividaId);

            if (divida == null)
                return "Dívida não encontrada";

            if (divida.Paga == true)
                return "Dívida já foi paga";

            divida.Paga = true;
            divida.DataPagamento = DateTime.Now;
            context.SaveChanges();
            return null;
        }

        public string Remover(int dividaId)
        {
            var divida = context.Dividas.FirstOrDefault(d => d.Id == dividaId);

            if (divida == null)
                return "Dívida não encontrada";

            context.Dividas.Remove(divida);
            context.SaveChanges();
            return null;
        }
    }
}
