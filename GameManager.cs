using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6
{
    public class GameManager
    {
        private readonly List<BoardGame> games = new();

        public void Add(BoardGame g)
        {
            games.Add(g);
        }

        public bool Remove(string name)
        {
            return games.RemoveAll(x => x.Name == name) > 0;
        }

        public BoardGame Find(string name)
        {
            return games.FirstOrDefault(x => x.Name == name);
        }

        public IReadOnlyList<BoardGame> GetAll()
        {
            return games;
        }
    }
}
