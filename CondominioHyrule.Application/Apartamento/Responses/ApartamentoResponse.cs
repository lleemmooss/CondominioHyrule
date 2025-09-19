using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Apartamento.Responses
{
    public class ApartamentoResponse
    {
        public Guid Id { get; set; }
        public Guid CondominioId { get; set; }
        public CondominioHyrule.Domain.Entities.Condominio Condominio { get; set; }

        public Guid TorreId { get; set; }

        public CondominioHyrule.Domain.Entities.Torre Torre { get; set; }

        public int Numero { get; set; }

    }
}
