using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesktop
{
    public class BoardGame
    {
        private int id;
        private string name;
        private string category;
        private int players;

        public BoardGame(int id, string name, string category, int players)
        {
            this.id = id;
            this.name = name;
            this.category = category;
            this.players = players;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Category { get => category; set => category = value; }
        public int Players { get => players; set => players = value; }

        public override string ToString()
        {
            return $"{name} - {category} - {players}";
        }
    }
}
