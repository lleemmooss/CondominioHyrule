using CondominioHyrule.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Funcionario.Requests
{
    public class UpdateFuncionarioRequest 
    {
        public Guid Id;
        public string Nome { get; set; }
        public string Username { get; set; }
        
        public UserRole UserRole { get; set; }
    }
}
