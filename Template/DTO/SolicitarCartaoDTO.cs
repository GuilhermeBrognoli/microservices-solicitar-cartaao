using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContaBancaria.DTO
{
    public class SolicitarCartaoDTO
    {
        public int CodigoContaBancaria { get; set; }
        public string Titular { get; set; }
        public decimal Limite { get; set; }
    }
}
