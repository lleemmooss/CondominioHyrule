using CondominioHyrule.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Funcionario.Responses
{
    public class FuncionarioResponse 
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Username { get; set; }
        public UserRole UserRole { get; set; }
    }
}
