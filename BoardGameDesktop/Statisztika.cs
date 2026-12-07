using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesktop
{
    public class Statisztika
    {


        private readonly string connectionString;
        private List<BoardGame> boardgames;
        public Statisztika()
        {
            this.connectionString = "server=localhost;database=boardgamedb;uid=root;pwd=;port=3306;SslMode=none";
            boardgames = AdataBetoltese();
        }

        public List<BoardGame> AdataBetoltese()
        {


            try
            {
                using (var connention = new MySqlConnection(connectionString))
                {
                    connention.Open();
                    string query = "Select * FROM boardgames";

                    using (MySqlCommand parancs = new MySqlCommand(query, connention))
                    {
                        using (MySqlDataReader reader = parancs.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32("id");
                                string name = reader.GetString("name");
                                string category = reader.GetString("category");
                                int players = reader.GetInt32("players");

                                BoardGame boardgame = new BoardGame(id, name, category, players);

                                boardgames.Add(boardgame);
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Adatbázis hiba" + ex.Message);
                Environment.Exit(1);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba történt" + ex.Message);
                Environment.Exit(1);
            }
            return boardgames;

        }

        private void TarsasjatekSzama()
        {
            int jatekokSzama = boardgames.Count;
            Console.WriteLine($"Társasjátékok száma: {jatekokSzama}");
        }



        private void LegtobbJatekos()
        {
            int legtobbJatekos = 0;
            string legtobbJatekosJatek = "";
            foreach (var item in boardgames)
            {
                if (item.Players > legtobbJatekos)
                {
                    legtobbJatekos = item.Players;
                    legtobbJatekosJatek = item.Name;
                }
            }

            Console.WriteLine($"A legtöbb játékossal játszható társasjáték: {legtobbJatekosJatek}");
        }
        private List<string> Min4Jatekos()
        {
            List<string> min4jatekos = new List<string>();
            foreach (var item in boardgames)
            {
                if (item.Players >= 4)
                {
                    min4jatekos.Add(item.Name);
                }
            }
            return min4jatekos;

        }

       
    }
}
