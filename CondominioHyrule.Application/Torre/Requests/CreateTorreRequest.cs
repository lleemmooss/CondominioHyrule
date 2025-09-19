using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Torre.Requests
{
    public class CreateTorreRequest  
    {
        
        public string Identificacao { get; set; }

        
        public Guid CondominioId { get; set; }

        
    }
}
