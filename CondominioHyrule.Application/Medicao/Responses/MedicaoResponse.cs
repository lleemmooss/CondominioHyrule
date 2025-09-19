using CondominioHyrule.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Medicao.Responses
{
    public class MedicaoResponse
    {
        public Guid Id { get; set; }
        public Guid GasometroId { get; set; }

        public Guid FuncionarioId { get; set; }
        
        public DateTime DataMedicao { get; set; }
        public decimal ValorConsumo { get; set; }
        public Periodicidade Periodicidade { get; set; }
    }
}
