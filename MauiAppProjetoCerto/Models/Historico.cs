using SQLite;

namespace MauiAppProjetoCerto.Models
{
    public class Historico
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Cidade { get; set; }
        public DateTime DataConsulta { get; set; }
        public string DescricaoClima { get; set; }
        public double Temperatura { get; set; }
    }
}