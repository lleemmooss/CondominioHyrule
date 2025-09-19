using CondominioHyrule.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Apartamento.Requests
{
    public class CreateApartamentoRequest  
    {

        public Guid TorreId { get; set; }
        public int Numero { get; set; }
                
                    
              
        
        
    }
}
