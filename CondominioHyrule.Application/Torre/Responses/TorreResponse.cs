using CondominioHyrule.Application.Condominio.Responses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Torre.Responses
{
    public class TorreResponse
    {
        
        public Guid Id { get; set; }
        public string Identificacao { get; set; }

        
        public Guid CondominioId { get; set; }
                
        public CondominioHyrule.Domain.Entities.Condominio Condominio { get; set; }
    }
}
