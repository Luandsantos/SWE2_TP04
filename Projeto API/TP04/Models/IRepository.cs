namespace TP04.Models
{
    public interface IRepository
    {
        IEnumerable<Filme> Filmes { get; }
        Filme this[int id] { get;}
        Filme AddFilme(Filme filme);
        Filme UpdateFilme(Filme filme);
        void DeleteFilme(int id);
    }
}
