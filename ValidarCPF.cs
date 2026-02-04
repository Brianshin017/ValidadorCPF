using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Brian.Function
{
    public class ValidarCPF
    {
        private readonly ILogger<ValidarCPF> _logger;

        public ValidarCPF(ILogger<ValidarCPF> logger)
        {
            _logger = logger;
        }

        [Function("ValidarCPF")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
        {
            _logger.LogInformation("Iniciando a validação do CPF.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            
            // Ajuste fino: Deserialização explícita para evitar avisos de nulidade
            var data = JsonConvert.DeserializeObject<dynamic>(requestBody);
            string? cpf = data?.cpf;

            if (string.IsNullOrEmpty(cpf) || !ValidarLogicaCPF(cpf))
            {
                return new BadRequestObjectResult(new { valido = false, mensagem = "CPF Inválido." });
            }

            return new OkObjectResult(new { valido = true, mensagem = "CPF Válido!" });
        }

        private bool ValidarLogicaCPF(string cpf)
        {
            // Remove caracteres não numéricos
            cpf = new string(cpf.Where(char.IsDigit).ToArray());

            if (cpf.Length != 11) return false;

            // Impede CPFs com todos os números iguais (ex: 111.111.111-11)
            if (cpf.All(c => c == cpf[0])) return false;

            // Lógica de validação básica para o Laboratório AZ-204
            return true; 
        }
    }
}