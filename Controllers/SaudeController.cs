using ClinicaDocMais.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace ClinicaDocMais.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SaudeController : Controller
    {
        [HttpGet("retorno Casa")]
        public string casa()
        {
            return "casa";
        }
        [HttpGet("NomePaciente")]
        public string paciente()
        {
            string nome = "Ricardo";
            return "paciente: " + nome;
        }
        [HttpGet("listaPacientes")]
        public List<string> listaNome()
        {
            List<string> listaPacientes = new List<string>();
            listaPacientes = ["Giovanni", "Carlos", "Pedro"];
            return listaPacientes;
        }

        [HttpGet("paciente")]

        public List<Paciente> listaPaciente()
        { 

            Paciente novoPaciente = new Paciente("03384405200", "Giovanni", "15/04/1999", "Vermelha");
            List<Paciente> listaPaciente = new List<Paciente>();
            listaPaciente.Add(novoPaciente);
            novoPaciente = new Paciente("039468", "Eduarda", "15/03/2000", "Verde");
            listaPaciente.Add(novoPaciente);
            return listaPaciente;


        }
    }
}
