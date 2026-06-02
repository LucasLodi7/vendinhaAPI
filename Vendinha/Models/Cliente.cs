namespace Vendinha.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; }
        public string CPF { get; set; }
        public DateTime DataNascimento { get; set; }
        public string? Email { get; set; }

        public List<Divida> Dividas { get; set; } = new List<Divida>();

        
        public int Idade
        {
            get
            {
                var hoje = DateTime.Today;
                int idade = hoje.Year - DataNascimento.Year;
                if (DataNascimento.Date > hoje.AddYears(-idade))
                    idade--;
                return idade;
            }
        }

        
        public decimal TotalDividas
        {
            get
            {
                decimal total = 0;
                foreach (var divida in Dividas)
                {
                    if (divida.Paga == false)
                        total += divida.Valor;
                }
                return total;
            }
        }
    }
}
