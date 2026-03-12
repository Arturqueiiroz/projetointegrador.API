using System.ComponentModel.DataAnnotations;

namespace projetointegrador.API.Model
{
    public class Cliente
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Nome é um valor obrigatório")]
        [StringLength(100, ErrorMessage = "O nome deve contem até 100 caracteres")]
        public string Nome { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email é um campo obrigatório")]
        [EmailAddress(ErrorMessage = "O email inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "CPF é um campo obrigatório")]
        [RegularExpression(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", ErrorMessage = "O CPF deve estar no formato XXX.XXX.XXX-XX")]
        [StringLength(14, ErrorMessage = "CPF deve conter 14 caracteres no formato de XXX.XXX.XXX-XX")]
        public string CPF { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; }
        public bool Ativo { get; set; }


        public List<Endereco> Enderecos { get; set; } = [];


        public Cliente()
        {
            DataCadastro = DateTime.UtcNow;
            Ativo = true;
        }
    }
}















// Exemplo de enumeração para tipo de cliente, caso queira categorizar os clientes em diferentes tipos.
//    enum TipoCliente
//    {
//        Regular = 1,
//        Premium = 2,
//        VIP = 3
//}