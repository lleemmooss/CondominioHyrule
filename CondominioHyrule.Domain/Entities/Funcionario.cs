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
    public class Funcionario : Entity
    {
        public string Nome { get; set; } 
        public string Username { get; set; }
        public string Password { get; set; }

        public UserRole UserRole { get; set; }

        
        public ICollection<Medicao> Medicoes { get; set; } = new List<Medicao>();

        public Funcionario()
        { }

        public Funcionario(string nome, string username, string password, UserRole userRole)
        {
            ValidadeDomain(nome, username, password, userRole);
        }

        [JsonConstructor]
        public Funcionario(Guid id, string nome, string username, string password, UserRole userRole)
        {
            DomainValidation.When(id == Guid.Empty, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(nome, username, password, userRole);
        }


        private void ValidadeDomain(string nome, string username, string password, UserRole userRole)
        {
            DomainValidation.When(string.IsNullOrEmpty(nome), "O campo Nome não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(username), "O campo Nome não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(password), "O campo Password não pode estar vazio");
            /*
             * Habilitar em PROD
            DomainValidation.When(!PasswordHelper.IsValidPassword(password), "Digite uma senha válida");
             
            */
            DomainValidation.When(userRole is < (UserRole)1 or > (UserRole)3, "Digite um Role válido");

            Id = Guid.NewGuid();
            Nome = nome;
            Username = username;
            Password = password;
            UserRole = userRole;    
            

        }

        public void Update(string nome, string username, string password, UserRole userRole)
        {
            ValidadeDomainUpdate(nome, username, password, userRole);
        }

        private void ValidadeDomainUpdate(string nome, string username, string password, UserRole userRole)
        {
            DomainValidation.When(string.IsNullOrEmpty(nome), "O campo Nome não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(username), "O campo Nome não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(password), "O campo Password não pode estar vazio");
            /*
             * Habilitar em PROD
            DomainValidation.When(!PasswordHelper.IsValidPassword(password), "Digite uma senha válida");
             
            */
            DomainValidation.When(userRole is < (UserRole)1 or > (UserRole)3, "Digite um Role válido");
            Nome = nome;
            Username = username;
            Password = password;
            UserRole = userRole;

        }
    }
}
