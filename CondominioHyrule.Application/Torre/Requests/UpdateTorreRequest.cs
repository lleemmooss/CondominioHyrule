using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Application.Torre.Requests
{
    public class UpdateTorreRequest
    {
        public Guid Id { get; set; }
        public string Identificacao { get; set; }
        public Guid CondominioId { get; set; }
    }
}
