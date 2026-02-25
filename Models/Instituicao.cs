using System.ComponentModel.DataAnnotations;

namespace NDD.Models
{
    public class Instituicao
    {
        [Key] public int Id { get; set; }

        [Required] public string RazaoSocial { get; set; }

        [Required] public string CNPJ { get; set; }

    }

    public class Empresa : Instituicao
    {
        [Required] public int ISS { get; set; }

        [Required] public string RamoAtuacao { get; set; }
    }

    public class TerceiroSetor : Instituicao
    {
        [Required] public string NomeEntidadeSocial { get; set; }
    }
}
