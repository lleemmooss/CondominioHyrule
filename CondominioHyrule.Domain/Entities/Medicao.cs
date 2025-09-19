using CondominioHyrule.Domain.Enums;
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
    public class Medicao : Entity
    {

        public Guid GasometroId { get; set; }

        [JsonIgnore]
        public Gasometro? Gasometro { get; set; }

        public Guid FuncionarioId { get; set; }
        [JsonIgnore]
        public Funcionario? Funcionario { get; set; }

        public DateTime DataMedicao { get; set; }
        public decimal ValorConsumo { get; set; }
        public Periodicidade Periodicidade { get; set; }

        public Medicao()
        { }

        public Medicao(Guid gasometroId, Guid funcionarioId, DateTime dataMedicao, decimal valorConsumo, Periodicidade periodicidade)
        {
            ValidadeDomain(gasometroId, funcionarioId, dataMedicao, valorConsumo, periodicidade);
        }

        [JsonConstructor]
        public Medicao(Guid id, Guid gasometroId, Guid funcionarioId, DateTime dataMedicao, decimal valorConsumo, Periodicidade periodicidade)
        {
            DomainValidation.When(id == Guid.Empty, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(gasometroId, funcionarioId, dataMedicao, valorConsumo, periodicidade);
        }


        private void ValidadeDomain(Guid gasometroId, Guid funcionarioId, DateTime dataMedicao, decimal valorConsumo, Periodicidade periodicidade)
        {
            DomainValidation.When(!UtilValidate.ValidateGuid(gasometroId.ToString()), "Digite uma Id válida para gasometro");
            DomainValidation.When(!UtilValidate.ValidateGuid(funcionarioId.ToString()), "Digite uma Id válida para funcionario");
            DomainValidation.When(!UtilValidate.ValidateDate(dataMedicao.ToString()), "Digite uma data válida");
            DomainValidation.When(!(valorConsumo>0), "O consumo deve ser positivo e não nulo");
            DomainValidation.When(periodicidade is < (Periodicidade)1 or > (Periodicidade)3, "Digite um tipo de morador válido");
            Id = Guid.NewGuid();
            GasometroId = gasometroId;
            FuncionarioId = funcionarioId;
            DataMedicao = dataMedicao;
            ValorConsumo = valorConsumo;
            Periodicidade = periodicidade;

        }

        public void Update(Guid gasometroId, Guid funcionarioId, DateTime dataMedicao, decimal valorConsumo, Periodicidade periodicidade)
        {
            ValidadeDomainUpdate(gasometroId, funcionarioId, dataMedicao, valorConsumo, periodicidade);
        }

        private void ValidadeDomainUpdate(Guid gasometroId, Guid funcionarioId, DateTime dataMedicao, decimal valorConsumo, Periodicidade periodicidade)
        {
            DomainValidation.When(!UtilValidate.ValidateGuid(gasometroId.ToString()), "Digite uma Id válida para gasometro");
            DomainValidation.When(!UtilValidate.ValidateGuid(funcionarioId.ToString()), "Digite uma Id válida para funcionario");
            DomainValidation.When(!UtilValidate.ValidateDate(dataMedicao.ToString()), "Digite uma data válida");
            DomainValidation.When(!(valorConsumo > 0), "O consumo deve ser positivo e não nulo");
            DomainValidation.When(periodicidade is < (Periodicidade)1 or > (Periodicidade)3, "Digite um tipo de morador válido");
            GasometroId = gasometroId;
            FuncionarioId = funcionarioId;
            DataMedicao = dataMedicao;
            ValorConsumo = valorConsumo;
            Periodicidade = periodicidade;
        }

    }
}
