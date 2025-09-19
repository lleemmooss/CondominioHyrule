using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Gasometro.Responses
{
    public class GasometroResponse
    {
        public Guid Id { get; set; }
        public string Identificador { get; set; }

        public Guid ApartamentoId { get; set; }

    }
}
