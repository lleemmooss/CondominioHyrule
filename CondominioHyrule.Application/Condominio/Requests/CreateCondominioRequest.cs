using CondominioHyrule.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Condominio.Requests
{
    public class CreateCondominioRequest 
    {
        
        public string Nome { get; set; }
        
        public string Endereco { get; set; }
        
        public string Cep { get; set; }
        
        public string Bairro { get; set; }
        
        public string Cidade { get; set; }
        
        public string Uf { get; set; }
    }
}
