using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using projetointegrador.API.Data;
using projetointegrador.API.Model;
using projetointegrador.API.Model.NovaPasta;
using System.Threading.Tasks;

namespace projetointegrador.API.Controllers
{
    //Anotação que indica que esta classe é um controlador de API 
    [ApiController]  // -> DataAnnotation

    //Define a rota para este controlador.
    //O [controller] será substituído pelo nome do controlador,ou seja "clientes".
    [Route("api/[controller]")] //->DataAnnotation
    public class ClientesController : ControllerBase
    {

        private readonly AppDbContext _clienteDbContext;
        public ClientesController(AppDbContext context)
        {
            _clienteDbContext = context;
        }

        //Anotation que referencia o metodo
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllClientes()
        {
            List<Cliente> listaCliente = await _clienteDbContext.Cliente.Include(cliente => cliente.Enderecos).ToListAsync();

            return Ok(listaCliente);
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
        [HttpPost("CriarCliente")]
        public async Task<IActionResult> CriarCliente([FromBody] criarClienteDTO dadosCliente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Cliente? clienteEncontrado = await _clienteDbContext.Cliente.FirstOrDefaultAsync(cliente => cliente.CPF == dadosCliente.CPF);
            if (clienteEncontrado != null)
            {
                return BadRequest($"Já existe um cliente cadastrado com o CPF {dadosCliente.CPF}");
            }

            Cliente cliente = new Cliente
            {
                Nome = dadosCliente.Nome,
                Email = dadosCliente.Email,
                CPF = dadosCliente.CPF
            };

            _clienteDbContext.Cliente.Add(cliente);
            int resultadoGravacao = await _clienteDbContext.SaveChangesAsync();

            if (resultadoGravacao > 0)
                return Created();
            return BadRequest("Erro ao criar cliente");

        }

    }
}