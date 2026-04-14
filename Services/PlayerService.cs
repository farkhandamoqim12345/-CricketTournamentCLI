using System.Data;
using CricketTournamentCLI.Database;

namespace CricketTournamentCLI.Services
{
    public static class PlayerService
    {
        public static void ManagePlayers(DbHelper db)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("\n👤 PLAYER MANAGEMENT");
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine("1. View All Players");
                Console.WriteLine("2. Add New Player");
                Console.WriteLine("3. Delete Player");
                Console.WriteLine("4. Update Player Stats");
                Console.WriteLine("5. View Player Stats");
                Console.WriteLine("6. Back to Main Menu");
                Console.Write("\nChoice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ViewAllPlayers(db); break;
                    case "2": AddPlayer(db); break;
                    case "3": DeletePlayer(db); break;
                    case "4": UpdatePlayerStats(db); break;
                    case "5": ViewPlayerStats(db); break;
                    case "6": back = true; break;
                    default: Console.WriteLine("Invalid option!"); Console.ReadKey(); break;
                }
            }
        }

        public static void ViewAllPlayers(DbHelper db)
        {
            Console.Clear();
            Console.WriteLine("\n📋 ALL PLAYERS");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━");

            DataTable dt = db.GetData(@"
                SELECT p.PlayerId, p.PlayerName, p.Role, t.TeamName,
                       CASE WHEN p.IsCaptain=1 THEN 'Yes' ELSE '' END as Captain
                FROM Players p
                LEFT JOIN Teams t ON p.TeamId = t.TeamId
                ORDER BY t.TeamName, p.PlayerName");

            if (dt.Rows.Count == 0)
            {
                Console.WriteLine("No players found!");
            }
            else
            {
                Console.WriteLine($"{"ID",-5} {"Player Name",-22} {"Role",-14} {"Team",-18} {"Captain",-8}");
                Console.WriteLine(new string('-', 70));
                foreach (DataRow row in dt.Rows)
                {
                    Console.WriteLine($"{row["PlayerId"],-5} {row["PlayerName"],-22} {row["Role"],-14} {row["TeamName"],-18} {row["Captain"],-8}");
                }
            }

            Console.WriteLine($"\nTotal Players: {dt.Rows.Count}");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void AddPlayer(DbHelper db)
        {
            Console.Clear();
            Console.WriteLine("\n➕ ADD NEW PLAYER");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━");

            // Show teams
            DataTable teams = db.GetData("SELECT TeamId, TeamName FROM Teams");
            Console.WriteLine("\nAvailable Teams:");
            foreach (DataRow row in teams.Rows)
                Console.WriteLine($"  {row["TeamId"]}. {row["TeamName"]}");

            Console.Write("\nSelect Team ID: ");
            int teamId = int.Parse(Console.ReadLine());
            Console.Write("Player Name: ");
            string name = Console.ReadLine();
            Console.Write("Role (Batsman/Bowler/All-Rounder): ");
            string role = Console.ReadLine();
            Console.Write("Is Captain? (y/n): ");
            int isCaptain = Console.ReadLine()?.ToLower() == "y" ? 1 : 0;

            db.ExecuteQuery($@"
                INSERT INTO Players (PlayerName, Role, TeamId, IsCaptain)
                VALUES ('{name}', '{role}', {teamId}, {isCaptain})");

            Console.WriteLine($"✅ Player '{name}' added!");
            Console.ReadKey();
        }

        static void DeletePlayer(DbHelper db)
        {
            ViewAllPlayers(db);
            Console.Write("\nEnter Player ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Console.Write($"Delete player {id}? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    db.ExecuteQuery($"DELETE FROM PlayerStats WHERE PlayerId = {id}");
                    db.ExecuteQuery($"DELETE FROM Players WHERE PlayerId = {id}");
                    Console.WriteLine("✅ Player deleted!");
                }
            }
            Console.ReadKey();
        }

        static void UpdatePlayerStats(DbHelper db)
        {
            ViewAllPlayers(db);
            Console.Write("\nEnter Player ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Console.Write("Matches: "); int matches = int.Parse(Console.ReadLine());
                Console.Write("Runs: "); int runs = int.Parse(Console.ReadLine());
                Console.Write("Wickets: "); int wickets = int.Parse(Console.ReadLine());
                Console.Write("Catches: "); int catches = int.Parse(Console.ReadLine());
                Console.Write("Highest Score: "); int highScore = int.Parse(Console.ReadLine());
                Console.Write("Best Bowling (e.g., 5/20): "); string bestBowling = Console.ReadLine();

                DataTable check = db.GetData($"SELECT COUNT(*) FROM PlayerStats WHERE PlayerId = {id}");
                if (Convert.ToInt32(check.Rows[0][0]) > 0)
                {
                    db.ExecuteQuery($@"
                        UPDATE PlayerStats SET 
                            Matches={matches}, Runs={runs}, Wickets={wickets}, 
                            Catches={catches}, HighScore={highScore}, BestBowling='{bestBowling}'
                        WHERE PlayerId={id}");
                }
                else
                {
                    db.ExecuteQuery($@"
                        INSERT INTO PlayerStats (PlayerId, Matches, Runs, Wickets, Catches, HighScore, BestBowling)
                        VALUES ({id}, {matches}, {runs}, {wickets}, {catches}, {highScore}, '{bestBowling}')");
                }
                Console.WriteLine("✅ Stats updated!");
            }
            Console.ReadKey();
        }

        public static void ViewPlayerStats(DbHelper db)
        {
            ViewAllPlayers(db);
            Console.Write("\nEnter Player ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                DataTable player = db.GetData($"SELECT PlayerName FROM Players WHERE PlayerId={id}");
                if (player.Rows.Count > 0)
                {
                    string name = player.Rows[0]["PlayerName"].ToString();

                    Console.Clear();
                    Console.WriteLine($"\n📊 STATISTICS - {name}");
                    Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━");

                    DataTable stats = db.GetData($"SELECT * FROM PlayerStats WHERE PlayerId={id}");
                    if (stats.Rows.Count > 0)
                    {
                        DataRow row = stats.Rows[0];
                        Console.WriteLine($"Matches Played: {row["Matches"]}");
                        Console.WriteLine($"Total Runs: {row["Runs"]}");
                        Console.WriteLine($"Wickets: {row["Wickets"]}");
                        Console.WriteLine($"Catches: {row["Catches"]}");
                        Console.WriteLine($"Highest Score: {row["HighScore"]}");
                        Console.WriteLine($"Best Bowling: {row["BestBowling"]}");

                        // Calculate averages
                        int matches = Convert.ToInt32(row["Matches"]);
                        int runs = Convert.ToInt32(row["Runs"]);
                        int wickets = Convert.ToInt32(row["Wickets"]);

                        if (matches > 0)
                        {
                            double battingAvg = (double)runs / matches;
                            Console.WriteLine($"Batting Average: {battingAvg:F2}");
                        }
                        if (wickets > 0)
                        {
                            double bowlingAvg = (double)runs / wickets;
                            Console.WriteLine($"Bowling Average: {bowlingAvg:F2}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No stats available for this player!");
                    }
                }
                else
                {
                    Console.WriteLine("Player not found!");
                }
            }
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }
    }
}