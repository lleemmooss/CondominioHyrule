using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Gasometro.Requests
{
    public class GasometroCreateRequest 
    {
        public Guid ApartamentoId { get; set; }

    }
}
