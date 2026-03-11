using Microsoft.AspNetCore.Mvc;

namespace projetointegrador.API.Controllers
{
    //Anotação que indica que esta classe é um controlador de API 
    [ApiController]  // -> DataAnnotation

    //Define a rota para este controlador.
    //O [controller] será substituído pelo nome do controlador,ou seja "clientes".
    [Route("api/[controller]")] //->DataAnnotation
    public class ClientesController : ControllerBase
    {
        //Anotation que referencia o metodo
        [HttpGet("GetAll")]
        public IActionResult GetAllClientes()
        {

            var clientes = new[]
            {
                //Utilizando, por enquanto, dados mockados
                new { ID = 1, Nome = "Nicolay Neves", Email = "nickizito@email.com.br"},
                new { ID = 2, Nome = "Matheus Cantanhante", Email = "matheuscunt@email.com.br"},
                new { ID = 3, Nome = "Luiz Felipe", Email = "luizf@jesuscrito.com.br"},
                new { ID = 4, Nome = "Maria Eduarda", Email = "zemaria@dudinhadograu.com.br"},

             };
            //Retorna HTTP 200 - Sucesso - Retorna dados no body (corpo da resposta) como JSON

            return Ok("Clientes retornados com sucesso!");
        }
        [HttpGet("GetById{id}")]
        public IActionResult GetById([FromRoute] int id)
        {

            var clientes = new[]
            {
                new { ID = 1, Nome = "Nicolay Neves", Email = "nickizito@email.com.br" },
                new { ID = 2, Nome = "Matheus Cantanhante", Email = "matheuscunt@email.com.br" },
                new { ID = 3, Nome = "Luiz Felipe", Email = "luizf@jesuscrito.com.br" },
                new { ID = 4, Nome = "Maria Eduarda", Email = "zemaria@dudinhadograu.com.br" },
                new { ID = 5, Nome = "Italo Gigante", Email = "italog@grandao.com.br" },
                new { ID = 6, Nome = "Lukao Tourino", Email = "lucastourino@12gatos.com.br" },
            };

            var cliente = clientes.FirstOrDefault(cliente => cliente.ID == id);

            if (cliente == null)
            {
                return BadRequest(
                    //Retorno em formato JSON
                    new
                    {
                        Erro = true,
                        Mensagem = $"O cliente com o id{id} não foi encontrado"
                    }
                    );
            }
            //Retorna o cliente encontrado no formato JSON
            return Ok(cliente);



        }
    }
}