using CondominioHyrule.Domain.Enums;
using CondominioHyrule.Domain.Validation;
using CondominioHyrule.UtilLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace CondominioHyrule.Domain.Entities
{
    public class Morador : Entity
    {
        public string Nome { get; set; }
        public string CPF { get; set; }

        public string Email { get; set; }
        public string Telefone { get; set; }

        public TipoMorador TipoMorador {get; set;}

        public Guid ApartamentoId { get; set; }
        [JsonIgnore]
        public Apartamento? Apartamento { get; set; }

        public bool Ativo { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime? DataSaida { get; set; }

        public Morador()
        { }

        public Morador(string nome, string cpf, string email, string telefone, 
                       TipoMorador tipoMorador, Guid apartamentoId, bool ativo, DateTime dataEntrada, DateTime dataSaida)
        {
            ValidadeDomain(nome, cpf,  email, telefone, tipoMorador, 
                           apartamentoId, ativo, dataEntrada, dataSaida);
        }

        [JsonConstructor]
        public Morador(Guid id, string nome, string cpf, string email, string telefone, 
                       TipoMorador tipoMorador, Guid apartamentoId, bool ativo, DateTime dataEntrada, DateTime dataSaida)
        {
            DomainValidation.When(id == Guid.Empty, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(nome, cpf, email, telefone, tipoMorador, 
                            apartamentoId, ativo, dataEntrada, dataSaida);
        }


        private void ValidadeDomain(string nome, string cpf, string email, string telefone, 
                                    TipoMorador tipoMorador, Guid apartamentoId, bool ativo, DateTime dataEntrada, DateTime dataSaida)
        {
            DomainValidation.When(string.IsNullOrEmpty(nome), "O campo Nome não pode estar vazio");
            DomainValidation.When(UtilValidate.ValidateEmail(email), "Digite um e-mail válido");
            DomainValidation.When(UtilValidate.ValidateEmail(telefone), "Digite um telefone válido");
            DomainValidation.When(UtilValidate.ValidateGuid(apartamentoId.ToString()), "Digite um Id válido para o apartamento");
            DomainValidation.When(UtilValidate.ValidateDate(dataEntrada.ToString()), "Digite uma data de entrada válida");
            /*Habilitar em PROD
             * DomainValidation.When(UtilValidate.ValidateCPF(cpf), "Digite um CPF válido");
             
             
             */
            DomainValidation.When(tipoMorador is < (TipoMorador)1 or > (TipoMorador)3, "Digite um tipo de morador válido");
            Id = Guid.NewGuid();
            Nome = nome;
            CPF = cpf;
            Email = email;
            Telefone = telefone;
            TipoMorador = tipoMorador;
            ApartamentoId = apartamentoId;
            Ativo = ativo;
            DataEntrada = dataEntrada;
            DataSaida = dataSaida;                    

        }

        public void Update(string nome, string cpf, string email, string telefone, 
                           TipoMorador tipoMorador, Guid apartamentoId, bool ativo, DateTime dataEntrada, DateTime? dataSaida)
        {
            ValidadeDomainUpdate(nome, cpf, email, telefone, tipoMorador, 
                                  apartamentoId, ativo, dataEntrada, dataSaida);
        }

        private void ValidadeDomainUpdate(string nome, string cpf, string email, string telefone, 
                                           TipoMorador tipoMorador, Guid apartamentoId, bool ativo, DateTime dataEntrada, DateTime? dataSaida)
        {
            DomainValidation.When(string.IsNullOrEmpty(nome), "O campo Nome não pode estar vazio");
            DomainValidation.When(UtilValidate.ValidateEmail(email), "Digite um e-mail válido");
            DomainValidation.When(UtilValidate.ValidateEmail(telefone), "Digite um telefone válido");
            DomainValidation.When(UtilValidate.ValidateGuid(apartamentoId.ToString()), "Digite um Id válido para o apartamento");
            DomainValidation.When(UtilValidate.ValidateDate(dataEntrada.ToString()), "Digite uma data de entrada válida");
            /*Habilitar em PROD
             * DomainValidation.When(UtilValidate.ValidateCPF(cpf), "Digite um CPF válido");
             
             
             */
            DomainValidation.When(tipoMorador is < (TipoMorador)1 or > (TipoMorador)3, "Digite um tipo de morador válido");

            Nome = nome;
            CPF = cpf;
            Email = email;
            Telefone = telefone;
            TipoMorador = tipoMorador;
            ApartamentoId = apartamentoId;
            Ativo = ativo;
            DataEntrada = dataEntrada;
            DataSaida = dataSaida;
        }
    }
}
