using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContaBancaria.Servicos
{
    public class Cartao
    {
        public int Id { get; set; }
        public int CodigoContaBancaria { get; set; }
        public string Numero { get; set; }
        public string Titular { get; set; }
        public decimal Limite { get; set; }
        public decimal LimiteDisponivel { get; set; }
        public bool Ativo { get; set; } = true;
    }
}
