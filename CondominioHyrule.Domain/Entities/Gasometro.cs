using CondominioHyrule.Domain.Validation;
using CondominioHyrule.UtilLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Entities
{
    public class Gasometro : Entity
    {
        public string Identificador { get; set; }

        public Guid ApartamentoId { get; set; }

        [JsonIgnore]
        public Apartamento Apartamento { get; set; }

        public Gasometro()
        { }

        public Gasometro(string identificador, Guid apartamentoId)
        {
            ValidadeDomain(identificador, apartamentoId);
        }

        [JsonConstructor]
        public Gasometro(Guid id, string identificador, Guid apartamentoId)
        {
            DomainValidation.When(id == Guid.Empty, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(identificador, apartamentoId);
        }


        private void ValidadeDomain(string identificador, Guid apartamentoId)
        {
            DomainValidation.When(string.IsNullOrEmpty(identificador), "O campo Identificador não pode estar vazio");
            DomainValidation.When(!UtilValidate.ValidateGuid(apartamentoId.ToString()), "Digite uma Id válida para apartamento");
            Id = Guid.NewGuid();
            Identificador = identificador;
            ApartamentoId = apartamentoId;

        }

        public void Update(string identificador, Guid apartamentoId)
        {
            ValidadeDomainUpdate(identificador, apartamentoId);
        }

        private void ValidadeDomainUpdate(string identificador, Guid apartamentoId)
        {
            DomainValidation.When(string.IsNullOrEmpty(identificador), "O campo Identificador não pode estar vazio");
            DomainValidation.When(!UtilValidate.ValidateGuid(apartamentoId.ToString()), "Digite uma Id válida para apartamento");
            Identificador = identificador;
            ApartamentoId = apartamentoId;
        }

    }
}
