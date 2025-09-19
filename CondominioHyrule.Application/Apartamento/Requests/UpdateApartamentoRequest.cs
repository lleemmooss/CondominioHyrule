using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Apartamento.Requests
{
    public class UpdateApartamentoRequest
    {
        public Guid Id { get; set; }
        
        
        public Guid TorreId { get; set; }

        public int Numero { get; set; }

    }
}
