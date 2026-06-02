using Microsoft.EntityFrameworkCore;
using Vendinha.Data;
using Vendinha.Models;

namespace Vendinha.Services
{
    public class ClienteService
    {
        private VendinhaDbContext context;

        public ClienteService(VendinhaDbContext context)
        {
            this.context = context;
        }

        public string Criar(Cliente cliente)
        {
           
            if (string.IsNullOrEmpty(cliente.NomeCompleto))
                return "Nome é obrigatório";

            if (string.IsNullOrEmpty(cliente.CPF))
                return "CPF é obrigatório";

            if (!ValidarCPF(cliente.CPF))
                return "CPF inválido";

            if (cliente.DataNascimento == DateTime.MinValue)
                return "Data de nascimento é obrigatória";

            
            if (!string.IsNullOrEmpty(cliente.Email) && !cliente.Email.Contains("@"))
                return "E-mail inválido";

            
            var clienteExistente = context.Clientes.FirstOrDefault(c => c.CPF == cliente.CPF);
            if (clienteExistente != null)
                return "CPF já cadastrado";

            context.Clientes.Add(cliente);
            context.SaveChanges();
            return null;
        }

        public string Atualizar(int id, Cliente dados)
        {
            var cliente = context.Clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
                return "Cliente não encontrado";

            if (string.IsNullOrEmpty(dados.NomeCompleto))
                return "Nome é obrigatório";

            if (string.IsNullOrEmpty(dados.CPF))
                return "CPF é obrigatório";

            if (!ValidarCPF(dados.CPF))
                return "CPF inválido";

            if (dados.DataNascimento == DateTime.MinValue)
                return "Data de nascimento é obrigatória";

            if (!string.IsNullOrEmpty(dados.Email) && !dados.Email.Contains("@"))
                return "E-mail inválido";

            
            var cpfDuplicado = context.Clientes.FirstOrDefault(c => c.CPF == dados.CPF && c.Id != id);
            if (cpfDuplicado != null)
                return "CPF já cadastrado";

            cliente.NomeCompleto = dados.NomeCompleto;
            cliente.CPF = dados.CPF;
            cliente.DataNascimento = dados.DataNascimento;
            cliente.Email = dados.Email;

            context.SaveChanges();
            return null;
        }

        public List<Cliente> Listar(string busca, int pagina)
        {
            var clientes = context.Clientes.Include(c => c.Dividas).ToList();

            
            if (!string.IsNullOrEmpty(busca))
            {
                var filtrados = new List<Cliente>();
                foreach (var c in clientes)
                {
                    if (c.NomeCompleto.ToLower().Contains(busca.ToLower()))
                        filtrados.Add(c);
                }
                clientes = filtrados;
            }

            
            clientes = clientes.OrderByDescending(c => c.TotalDividas).ToList();

            
            int inicio = (pagina - 1) * 10;
            clientes = clientes.Skip(inicio).Take(10).ToList();

            return clientes;
        }

        public Cliente BuscarPorId(int id)
        {
            var cliente = context.Clientes
                .Include(c => c.Dividas)
                .FirstOrDefault(c => c.Id == id);

            return cliente;
        }

        public bool Remover(int id)
        {
            var cliente = context.Clientes
                .Include(c => c.Dividas)
                .FirstOrDefault(c => c.Id == id);

            if (cliente == null)
                return false;

            
            foreach (var divida in cliente.Dividas)
            {
                context.Dividas.Remove(divida);
            }

            context.Clientes.Remove(cliente);
            context.SaveChanges();
            return true;
        }

        private bool ValidarCPF(string cpf)
        {
            
            cpf = cpf.Replace(".", "").Replace("-", "").Trim();

            if (cpf.Length != 11)
                return false;

            
            bool todosIguais = true;
            for (int i = 1; i < 11; i++)
            {
                if (cpf[i] != cpf[0])
                {
                    todosIguais = false;
                    break;
                }
            }
            if (todosIguais)
                return false;

           
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += int.Parse(cpf[i].ToString()) * (10 - i);

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            if (int.Parse(cpf[9].ToString()) != digito1)
                return false;

            
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += int.Parse(cpf[i].ToString()) * (11 - i);

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            if (int.Parse(cpf[10].ToString()) != digito2)
                return false;

            return true;
        }
    }
}
