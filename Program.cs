using CricketTournamentCLI.Database;
using CricketTournamentCLI.Services;

namespace CricketTournamentCLI
{
    class Program
    {
        private static DbHelper? db;
        private static bool isLoggedIn = false;
        private static string currentUserRole = "";
        private static string currentUserName = "";

        static void Main(string[] args)
        {
            Console.Title = "Cricket Tournament Manager";
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("🏏  CRICKET TOURNAMENT MANAGEMENT SYSTEM  🏏");
            Console.WriteLine("============================================");
            Console.ResetColor();

            // Database connection setup
            Console.WriteLine("\n📡 Database Connection:");
            Console.WriteLine("1. Use LocalDB (default - Visual Studio built-in)");
            Console.WriteLine("2. Use Docker SQL Server");
            Console.Write("Choose (1 or 2): ");

            string? choice = Console.ReadLine();

            if (choice == "2")
            {
                Console.Write("Server (e.g., localhost,1433): ");
                string? server = Console.ReadLine();
                Console.Write("SA Password: ");
                string? password = Console.ReadLine();
                db = new DbHelper(server ?? "localhost,1433", password ?? "YourPassword123");
            }
            else
            {
                db = new DbHelper();
            }

            // Test connection
            Console.Write("\nTesting database connection... ");
            if (db == null || !db.TestConnection())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("FAILED!");
                Console.ResetColor();
                Console.WriteLine("\n❌ Database connection failed!");
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("SUCCESS!");
            Console.ResetColor();

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();

            // Login loop
            while (!isLoggedIn)
            {
                ShowLoginScreen();
            }

            // Role-based dashboard
            if (currentUserRole == "admin")
                RunAdminDashboard();
            else
                RunUserDashboard();
        }

        static void ShowLoginScreen()
        {
            Console.Clear();
            Console.WriteLine("\n🔐 LOGIN");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━");
            Console.Write("Username: ");
            string? username = Console.ReadLine();
            Console.Write("Password: ");
            string? password = ReadPassword();

            if (db == null)
            {
                Console.WriteLine("\n❌ Database not initialized!");
                Console.ReadKey();
                return;
            }

            var (success, role, fullName, userId) = db.CheckLogin(username ?? "", password ?? "");

            if (success)
            {
                SessionManager.UserId = userId;
                SessionManager.Username = username ?? "";
                SessionManager.FullName = fullName;
                SessionManager.Role = role;

                currentUserRole = role;
                currentUserName = fullName;
                isLoggedIn = true;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✅ Welcome, {fullName}!");
                Console.ResetColor();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n❌ Invalid username or password!");
                Console.ResetColor();
                Console.WriteLine("Press any key to try again...");
                Console.ReadKey();
            }
        }

        static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }

        static void RunAdminDashboard()
        {
            bool running = true;

            while (running && db != null)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n👑 ADMIN DASHBOARD - Welcome {currentUserName}");
                Console.ResetColor();
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine(@"
    ┌─────────────────────────────────────────────────────────────┐
    │                      MAIN MENU                              │
    ├─────────────────────────────────────────────────────────────┤
    │  1. 🏏  Manage Teams                                        │
    │  2. 👤  Manage Players                                      │
    │  3. 📋  Manage Matches                                      │
    │  4. 📅  View Schedule                                       │
    │  5. 📊  View Standings (Points Table)                       │
    │  6. 🎯  Update Match Result                                 │
    │  7. 📈  View Player Stats                                   │
    │  8. 👥  Manage Users                                        │
    │  9. 🚪  Logout                                              │
    │  0. ❌  Exit Application                                     │
    └─────────────────────────────────────────────────────────────┘");

                Console.Write("\n👉 Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TeamService.ManageTeams(db);
                        break;
                    case "2":
                        PlayerService.ManagePlayers(db);
                        break;
                    case "3":
                        MatchService.ManageMatches(db);
                        break;
                    case "4":
                        MatchService.ViewSchedule(db);
                        break;
                    case "5":
                        StandingsService.ViewStandings(db);
                        break;
                    case "6":
                        MatchService.UpdateMatchResult(db);
                        break;
                    case "7":
                        PlayerService.ViewPlayerStats(db);
                        break;
                    case "8":
                        UserService.ManageUsers(db);
                        break;
                    case "9":
                        Logout();
                        running = false;
                        return;
                    case "0":
                        Console.WriteLine("\n👋 Thank you for using Cricket Tournament Manager!");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("❌ Invalid option! Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void RunUserDashboard()
        {
            bool running = true;

            while (running && db != null)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n👤 USER DASHBOARD - Welcome {currentUserName} (View Only)");
                Console.ResetColor();
                Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                Console.WriteLine(@"
    ┌─────────────────────────────────────────────────────────────┐
    │                      VIEWER MENU                            │
    ├─────────────────────────────────────────────────────────────┤
    │  1. 🏏  View All Teams                                      │
    │  2. 👤  View All Players                                    │
    │  3. 📅  View Match Schedule                                 │
    │  4. 📊  View Standings (Points Table)                       │
    │  5. 📈  View Player Statistics                              │
    │  6. 🚪  Logout                                              │
    │  0. ❌  Exit Application                                     │
    └─────────────────────────────────────────────────────────────┘");

                Console.Write("\n👉 Enter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TeamService.ViewAllTeams(db);
                        break;
                    case "2":
                        PlayerService.ViewAllPlayers(db);
                        break;
                    case "3":
                        MatchService.ViewSchedule(db);
                        break;
                    case "4":
                        StandingsService.ViewStandings(db);
                        break;
                    case "5":
                        PlayerService.ViewPlayerStats(db);
                        break;
                    case "6":
                        Logout();
                        running = false;
                        return;
                    case "0":
                        Console.WriteLine("\n👋 Thank you for using Cricket Tournament Manager!");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("❌ Invalid option! Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void Logout()
        {
            SessionManager.Clear();
            isLoggedIn = false;
            currentUserRole = "";
            currentUserName = "";

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n🔓 You have been logged out successfully!");
            Console.ResetColor();
            Console.WriteLine("Press any key to return to login screen...");
            Console.ReadKey();
        }
    }
}