using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CondominioHyrule.Domain.Entities;
using CondominioHyrule.Domain.Enums;

namespace CondominioHyrule.Application.Funcionario.Requests
{
    public class CreateFuncionarioRequest : IRequest <CondominioHyrule.Domain.Entities.Funcionario>
    {
        public string Nome { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public UserRole UserRole { get; set; }
    }
}
