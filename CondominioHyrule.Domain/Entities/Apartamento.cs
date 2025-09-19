using CondominioHyrule.Domain.Validation;
using CondominioHyrule.UtilLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Entities
{
    public class Apartamento : Entity
    {
        [Required]
        public Guid CondominioId { get; set; }
        [JsonIgnore]
        public Condominio Condominio { get; set; }
        [Required]
        public Guid TorreId { get; set; }
        [JsonIgnore]
        public Torre Torre { get; set; }
        [Required]      
        public int Numero { get; set; }        
        
        [JsonIgnore]
        public Gasometro Gasometro { get; set; }

        public ICollection<Morador> Moradores { get; set; } = new List<Morador>();

        public Apartamento()
        { }

        public Apartamento(Guid condominioId, Guid torreId, int numero)
        {
            ValidadeDomain(condominioId, torreId, numero);
        }

        [JsonConstructor]
        public Apartamento(Guid id, Guid condominioId, Guid torreId, int numero)
        {
            DomainValidation.When(id == Guid.Empty, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(condominioId, torreId, numero);
        }


        private void ValidadeDomain(Guid condominioId, Guid torreId, int numero)
        {
            DomainValidation.When(!UtilValidate.ValidateGuid(condominioId.ToString()), "O Id do Condominio é invalido");
            DomainValidation.When(!UtilValidate.ValidateGuid(torreId.ToString()), "O Id da Torre é invalido");
            DomainValidation.When(numero>0, "O número do apartemento deve ser positivo e não nulo");


            Id = Guid.NewGuid();
            CondominioId = condominioId;
            TorreId = torreId;
            Numero = numero;
                     

        }

        public void Update(Guid condominioId, Guid torreId, int numero)
        {
            ValidadeDomainUpdate(condominioId, torreId, numero);
        }

        private void ValidadeDomainUpdate(Guid condominioId, Guid torreId, int numero)
        {
            DomainValidation.When(!UtilValidate.ValidateGuid(condominioId.ToString()), "O Id do Condominio é invalido");
            DomainValidation.When(!UtilValidate.ValidateGuid(torreId.ToString()), "O Id da Torre é invalido");
            DomainValidation.When(numero > 0, "O número do apartemento deve ser positivo e não nulo");
            
            CondominioId = condominioId;
            TorreId = torreId;
            Numero = numero;
            
        }

    }
}
