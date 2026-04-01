using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace ClinicaDocMais.Models
{
    public class Paciente
    {
        public string? Cpf { get; set; }
        public string? Nome { get; set; } 
        public string? telefone {  get; set; }
        public string? dataNascimento  { get; set; }
        public string? endereço { get; set; }
        public string? prioridade { get; set; }
        public string? email { get; set; }
        public Paciente (string? cpf, string? nome, string? DataNascimento, string? prioridade)
        {
            this.Cpf = cpf;
            this.Nome = nome;
            this.dataNascimento = DataNascimento;
            this.prioridade = prioridade;
        }

        
    }
}
