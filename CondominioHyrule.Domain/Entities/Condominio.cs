using CondominioHyrule.Domain.Enums;
using CondominioHyrule.Domain.Validation;
using CondominioHyrule.UtilLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Entities
{
    public class Condominio : Entity
    {
        [Required]
        public string Nome { get; set; }
        [Required]
        public string Endereco { get; set; }
        [Required]
        public string Cep { get; set; }
        [Required]
        public string Bairro { get; set; }
        [Required]
        public string Cidade { get; set; }
        [Required]
        public string Uf { get; set; }

        public ICollection<Torre> Torres { get; set; } = new List<Torre>();

        public Condominio()
        { }

        public Condominio(string nome, string endereco, string cep, string bairro, string cidade, string uf)
        {
            ValidadeDomain(nome, endereco, cep, bairro, cidade, uf);
        }

        [JsonConstructor]
        public Condominio(Guid id, string nome, string endereco, string cep, string bairro, string cidade, string uf)
        {
            DomainValidation.When(id == Guid.Empty, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(nome, endereco, cep, bairro, cidade, uf);
        }


        private void ValidadeDomain(string nome, string endereco, string cep, string bairro, string cidade, string uf)
        {
            DomainValidation.When(string.IsNullOrEmpty(nome), "O campo Nome não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(endereco), "O campo Endereco não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(bairro), "O campo Bairro não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(cidade), "O campo Cidade não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(cep), "O campo CEP não pode estar vazio");
            DomainValidation.When(!UtilValidate.ValidateCEP(cep), "O campo CEP deve conter apenas números");
            DomainValidation.When(!UtilValidate.ValidateUF(uf), "Digite uma UF válida");
            Id = Guid.NewGuid();
            Nome = nome;
            Endereco = endereco;
            Cep = cep;
            Bairro = bairro;
            Cidade = cidade;
            Uf = uf;
            
        }

        public void Update(string nome, string endereco, string cep, string bairro, string cidade, string uf)
        {
            ValidadeDomainUpdate(nome, endereco, cep, bairro, cidade, uf);
        }

        private void ValidadeDomainUpdate(string nome, string endereco, string cep, string bairro, string cidade, string uf)
        {
            DomainValidation.When(string.IsNullOrEmpty(nome), "O campo Nome não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(endereco), "O campo Endereco não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(bairro), "O campo Bairro não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(cidade), "O campo Cidade não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(cep), "O campo CEP não pode estar vazio");
            DomainValidation.When(!UtilValidate.ValidateCEP(cep), "O campo CEP deve conter apenas números");
            DomainValidation.When(!UtilValidate.ValidateUF(uf), "Digite uma UF válida");
            Nome = nome;
            Endereco = endereco;
            Cep = cep;
            Bairro = bairro;
            Cidade = cidade;
            Uf = uf;
        }

    }
}
