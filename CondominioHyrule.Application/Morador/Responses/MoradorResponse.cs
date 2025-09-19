using CondominioHyrule.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Morador.Responses
{
    public class MoradorResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }

        public string Endereco { get; set; }

        public string Email { get; set; }
        public string Telefone { get; set; }

        public TipoMorador TipoMorador { get; set; }

        public Guid ApartamentoId { get; set; }
        
        public bool Ativo { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime? DataSaida { get; set; }
    }
}
