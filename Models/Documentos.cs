using System.ComponentModel.DataAnnotations;

namespace NDD.Models
{
    public abstract class Documentos
    {
        public int Id { get; set; }

        public string NomeDoArquivo { get; set; }

        public string Caminho { get; set; }

        [Required, DataType(DataType.Date), Display(Name = "Data de Criação")] public DateTime DataCriacao { get; set; }

        public string TipoDeDocumento { get; set; }

        public string Responsavel { get; set; }
    }

    public class DocumentoTemporario : Documentos
    {
        [Required, DataType(DataType.Duration), Display(Name = "Data de Criação")] public DateTime DataNascimento { get; set; }
    }

    public class DocumentoDefinitivo : Documentos
    {
        public string TipoDeDocumento { get; set; }
    }
}
