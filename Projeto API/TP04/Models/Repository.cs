using System.Collections.Generic;

namespace TP04.Models
{
    public class Repository : IRepository
    {
        private Dictionary<int, Filme> items;

        public Repository()
        {
            items = new Dictionary<int, Filme>();

            new List<Filme>
            {
                new Filme {FilmeId=1, Nome = "Vingadores", Diretor = "Joss Whedon", Lancamento = 2012, Sinopse = "Os maiores heróis da Terra se juntam."},
                new Filme {FilmeId=2, Nome = "Toy Story", Diretor = "Keanu Reeves", Lancamento = 2005, Sinopse = "Brinquedos ganham vida!"},
                new Filme {FilmeId=3, Nome = "Superman", Diretor = "James Gunn", Lancamento = 2025, Sinopse = "Um novo Homem de Aço nas telonas."}
            }.ForEach(f => AddFilme(f));
        }

        public Filme this[int id] => items.ContainsKey(id) ? items[id] : null;

        public IEnumerable<Filme> Filmes => items.Values;

        public Filme AddFilme(Filme filme)
        {
            if (filme.FilmeId == 0)
            {
                int key = items.Count;
                while (items.ContainsKey(key)) { key++; };
                filme.FilmeId = key;
            }
            items[filme.FilmeId] = filme;
            return filme;
        }

        public void DeleteFilme(int id)
        {
            items.Remove(id);
        }

        public Filme UpdateFilme(Filme filme)
        {
            AddFilme(filme);
            return filme;
        }


    }
}
