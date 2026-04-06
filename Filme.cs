using System;
namespace OscarFilmeApi.Models
{
    public class Filme
    {
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public required string Diretor { get; set; }
        public required string Categoria { get; set; }
        public int Ano { get; set; }
        public bool Vencedor { get; set; }
    }
}