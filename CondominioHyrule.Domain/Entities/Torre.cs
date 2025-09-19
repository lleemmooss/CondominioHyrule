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
    public class Torre : Entity
    {
        [Required]
        public string Identificacao { get; set; }

        [Required]
        public Guid CondominioId { get; set; }

        public Condominio Condominio { get; set; }

        public Torre()
        { }

        public Torre(string identificacao, Guid condominioId)
        {
            ValidadeDomain(identificacao, condominioId);
        }

        [JsonConstructor]
        public Torre(Guid id, string identificacao, Guid condominioId)
        {
            DomainValidation.When(id == Guid.Empty, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(identificacao, condominioId);
        }


        private void ValidadeDomain(string identificacao, Guid condominioId)
        {
            DomainValidation.When(string.IsNullOrEmpty(identificacao), "O campo Nome não pode estar vazio");
            DomainValidation.When(!UtilValidate.ValidateGuid(condominioId.ToString()), "Digite uma UF válida");
            Id = Guid.NewGuid();
            Identificacao = identificacao;
            CondominioId = condominioId;
            
        }

        public void Update(string identificacao, Guid condominioId)
        {
            ValidadeDomainUpdate(identificacao, condominioId);
        }

        private void ValidadeDomainUpdate(string identificacao, Guid condominioId)
        {
            DomainValidation.When(string.IsNullOrEmpty(identificacao), "O campo Nome não pode estar vazio");
            DomainValidation.When(!UtilValidate.ValidateGuid(condominioId.ToString()), "Digite uma UF válida");
            Identificacao = identificacao;
            CondominioId = condominioId;
        }
    }

    
}
