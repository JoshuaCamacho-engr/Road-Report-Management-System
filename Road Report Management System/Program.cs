using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Transactions;
using System.Xml.Linq;
using Spectre.Console;


namespace Road_Report_Management_System
{
    internal class Program
    {
        public static void Main()
        {
            
            bool main = true;
            string CitizenCred = "credentials/CitizenCred.txt";
            string AdminCred = "credentials/AdminCred.txt";
            string BarangayCred = "credentials/BarangayCred.txt";

            try
            {
                Directory.CreateDirectory("credentials");
                Directory.CreateDirectory("UserReport");
                Directory.CreateDirectory("AllReports");
                Directory.CreateDirectory("Notifications");

              
                if (!File.Exists(AdminCred))
                {
                    File.WriteAllText(AdminCred, "admin|" + SimpleHash("admin") + Environment.NewLine);
                }

                if (!File.Exists("Barangays.txt"))
                {
                    string[] barangayList =
                    {
                        "Alawijao","Balhaan","Banhigan","Basak","Basiao","Bato","Bugas","Calangcang",
                        "Candiis","Dagatan","Dobdob","Ginablan","Lambug","Malabago","Malhiao","Manduyong",
                        "Matutinao","Patong","Poblacion","Sanlagan","Santicon","Sohoton","Sulsugan",
                        "Talayong","Taytay","Tigbao","Tiguib","Tubod","Zaragosa"
                    };
                    File.WriteAllLines("Barangays.txt", barangayList);
                }

                if (!File.Exists(BarangayCred) && File.Exists("Barangays.txt"))
                {
                    List<string> lines = new List<string>();
                    string defaultpass = SimpleHash("admin");

                    foreach (string b in File.ReadAllLines("Barangays.txt"))
                    {
                        string name = b.Trim();
                        if (name != "")
                        {
                            lines.Add(name.ToLower() + "|" + defaultpass + "|" + name);
                        }
                    }

                    File.WriteAllLines(BarangayCred, lines);
                }

            }
            catch (Exception ex) 
            {
                Console.WriteLine("Cannot prepare system files");
                Console.ReadLine();
                return;
            }

            AnsiConsole.Status()
           .Start("Initializing...", ctx =>
            {
            ctx.Status("Starting services...");
            ctx.Spinner(Spinner.Known.BoxBounce2);
            Thread.Sleep(500);

            ctx.Status("Loading...");
            ctx.Spinner(Spinner.Known.DotsCircle);
            Thread.Sleep(300);

            ctx.Status("Finalizing...");
            ctx.Spinner(Spinner.Known.Star);
            Thread.Sleep(400);
 
           
            });

            static void DrawBanner()
            {
                string banner = """
===========================================================================================/\                 /\
        ____   ___   _     ____      ____   _____ ____   ___   ____  _____   ════════     /  \      _        /  \
       |  _ \ / _ \ / \   |  _ \    |  _ \ | ____|  _ \ / _ \ |  _ \|_   _|  ════════    /    \   _/ \      /    \
       | |_) | | | / _ \  | | | |   | |_) ||  _| | |_) | | | || |_) | | |    ════════   /      \ /    \    /      \
       |  _ <| |_|/ ___ \ | |_| |   |  _ < | |___|  __/| |_| ||  _ <  | |    ════════ -------------------Y------------
 ══════|_|═\_\\___/_/══\_\|____/════|_|═\_\|_____|_|════\___/═|_|═\_\═|_|════════════           /      \ |
                                                                             ════════       Y  /   |    \
           ------------ M A N A G E M E N T   S Y S T E M ------------       ════════       | /          \
                              B A D I A N,  C E B U                          ════════        /     |      \   Y
                                                                             ════════       /      |       \  |
===========================================================================================/                \
""";
                int splitColumn = 77;
                int laneStart = 77;     //first column pedestrian lane
                int laneEnd = 84;       //last column pedestrian lane

                foreach (string line in banner.Split('\n'))
                {
                    string text = line.TrimEnd('\r');

                    for (int i = 0; i < text.Length; i++)
                    {
                        char c = text[i];

                        if (c == '═' && i >= laneStart && i <= laneEnd)
                        {
                            Console.ForegroundColor = ConsoleColor.White;       
                        }
                        else if (c == '═' || c == '=')
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;    
                        }
                        else if (i < splitColumn)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;     
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Green;       
                        }

                        Console.Write(c);
                    }
                    Console.WriteLine();
                }
            }

            while (main) //MAIN DASHBOARD
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                DrawBanner();
                Console.ResetColor();

                Console.Write(" [ ");
                Console.ForegroundColor = ConsoleColor.Green;
                AnsiConsole.Markup("[slowblink]ONLINE[/]");
                Console.ResetColor();
                Console.WriteLine(" ] System operational - Ready for Reports\n");


                Console.ResetColor();
                var menuContent = new Markup(
                 "[cyan]> [[1]] Log in as citizen[/]\n\n" +
                 "[bold white]Admin Access[/]\n" +
                 "[grey]─────────────────────[/]\n" +
                 "[DarkOliveGreen2]> [[2]] Municipal Access[/]\n" +
                 "[Gold1]> [[3]] Barangay Access[/]\n\n" +
                 "[bold red]Don't have an account yet?[/]\n" +
                 "[grey]─────────────────────[/]\n" +
                 "[white]> [[4]] Create Citizen account[/]\n" +
                 "[white]> [[5]] EXIT[/]"
                );

                var loginBox = new Panel(menuContent)
                    .Border(BoxBorder.Ascii)
                    .BorderColor(Spectre.Console.Color.Grey)
                    .Padding(1,1);
                    

                AnsiConsole.Write(loginBox);
                
                Console.Write("\nEnter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Login("Citizen");
                        break;
                    case "2":
                        Login("Admin");
                        break;
                    case "3":
                        Login("Barangay");
                        break;
                    case "4":
                        CreateAccount();
                        break;
                    case "5":
                        return;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid choice\n[ENTER] try again");
                        Console.ReadLine();
                        Console.ResetColor();
                        Console.Clear();
                        Console.Write("\x1b[3J");
                        break;

                }

            }

            void Login(string role) //CHECKS LOGINS BY PASSING ROLES (CITIZEN OR ADMIN)
            {
                bool login = true;
                int attempts = 3;
                int citizenAttempts = 3;

                while (login)
                {
                    Console.Write("\x1b[3J");
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("╔═══════════════════════════╗");
                    Console.WriteLine("║                           ║");
                    Console.WriteLine($"║  Log in as {role.PadRight(15)}║");
                    Console.WriteLine("║                           ║");
                    Console.WriteLine("╚═══════════════════════════╝");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("\nEnter 0 to go back\n");
                    Console.ResetColor();

                    Console.Write("\nEnter username: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string username = Console.ReadLine();
                    Console.ResetColor();

                    if (username == "0")
                    {
                        return;
                    }

                    Console.Write("Enter Password: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string password = Console.ReadLine(); 
                    Console.ResetColor();

                    if (password == "0")
                    {
                        return;
                    }

                    //Check for user data
                    string loginattempt = $"{username},{password}";


                    if (role == "Citizen")
                    {
                        bool citizenlogin = false;
                        bool existingaccount = false;
                        string citizenName = "";


                        try
                        {
                            if (File.Exists(CitizenCred))
                            {
                                foreach (string line in File.ReadAllLines(CitizenCred))
                                {
                                    string[] Citizenstored = line.Split(',');

                                    if (Citizenstored.Length < 3)
                                    {
                                        continue;       // skip blank or bad lines
                                    }

                                    if (Citizenstored[0] == username)
                                    {
                                        existingaccount = true;

                                        if (Citizenstored[1] == password)
                                        {
                                            citizenlogin = true;
                                            citizenName = Citizenstored[2];
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                        {
                            Console.WriteLine("Cannot read accounts: " + ex.Message);
                            Console.ReadLine();
                            return;
                        }
                        if (citizenlogin) //SUCCESSFUL LOGIN
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nAccess Granted! Welcome to the system.");


                            User user = new Citizen(username, password, citizenName);
                            Console.ResetColor();

                            //SHOW CITIZEN MENU 
                            //CITIZEN OPTIONS INPUT
                            user.ShowMenu();
                            login = false;
                            Console.ResetColor();


                            return;



                        }
                        else if (!existingaccount) // USERNAME NOT FOUND
                        {

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nAccount does not exist!\nPlease check your username or create an account.");
                            Console.ResetColor();


                            Console.Write("Create account? [yes/no]: ");
                            string createnew = Console.ReadLine();
                            if (createnew == "yes")
                            {
                                CreateAccount();
                                return;

                            }
                            else
                            {
                                Console.Clear();
                                return;

                            }

                        }
                        else // USERNAME FOUND, BUT WRONG PASSWORD
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid password.");
                            Console.ResetColor();
                            Console.ReadLine();
                            citizenAttempts--;
                        }

                        if (citizenAttempts == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Max Password Attempts Reached.\nEnter to Home");
                            Console.ReadLine();
                            Console.Clear();
                            Console.ResetColor();
                            //login = false;
                            return;
                        }

                    }



                    else if (role == "Admin") //CHECKS LOG IN CREDENTIALS OF ADMIN
                    {

                        bool adminlogin = false;

                        foreach (string line in File.ReadAllLines(AdminCred))
                        {
                            string[] stored = line.Split('|');
                            if (stored.Length < 2)
                            {
                                continue;       // skip blank or bad lines
                            }

                            if (stored[0] == username && stored[1] == SimpleHash(password))
                            {
                                adminlogin = true;
                                break;
                            }
                        }

                        if (adminlogin)
                        {
                            User admin = new Admin(username, password);
                            login = false;
                            admin.ShowMenu();
                            return;
                        }
                        else
                        {
                            attempts--;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nINVALID ADMIN CREDENTIALS.");
                            Console.WriteLine($"{attempts} attempts left!");
                            Console.ResetColor();
                            Console.ReadLine();
                        }

                        if (attempts == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Max Attempts: Enter to Home");
                            Console.ReadLine();
                            Console.Clear();
                            Console.ResetColor();
                            return;
                        }

                    }



                    else if (role == "Barangay")
                    {
                        bool barangaylogin = false;
                        string barangayName = "";

                        try
                        {
                            foreach (string line in File.ReadAllLines(BarangayCred))
                            {
                                string[] stored = line.Split('|');
                                if (stored.Length < 3)
                                {
                                    continue;
                                }

                                if (stored[0].Equals(username, StringComparison.OrdinalIgnoreCase) &&
                                    stored[1] == SimpleHash(password))
                                {
                                    barangaylogin = true;
                                    barangayName = stored[2];
                                    break;
                                }
                            }
                        }
                        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nCannot read barangay accounts: " + ex.Message);
                            Console.ReadLine();
                            Console.ResetColor();
                            return;
                        }

                        if (barangaylogin)
                        {
                            User brgyUser = new Barangay(username, password, barangayName);
                            login = false;
                            brgyUser.ShowMenu();
                            return;
                        }
                        else
                        {
                            attempts--;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\nInvalid credentials. {attempts} attempts left!");
                            Console.ResetColor();
                            Console.ReadLine();
                        }

                        if (attempts == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Max Attempts: Enter to Home");
                            Console.ReadLine();
                            Console.Clear();
                            Console.ResetColor();
                            return;
                        }




                    }
                }

            }

            bool IsValidPassword(string password)
            {
                if (password.Length < 8)
                {
                    return false;
                }

                foreach (char c in password)
                {
                    if (char.IsDigit(c))
                    {
                        return true;            // found at least one number
                    }
                }
                return false;                   // 8+ characters but no number
            }

            void CreateAccount() //CITIZEN CREATE ACCOUNT
            {
                bool createnew = true;

                while (createnew)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("╔════════════════════════════╗");
                    Console.WriteLine("║                            ║");
                    Console.WriteLine("║   Create Citizen Account   ║");
                    Console.WriteLine("║                            ║");
                    Console.WriteLine("╚════════════════════════════╝");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("\nEnter 0 to go back\n");
                    Console.ResetColor();

                    Console.Write("\nEnter your name: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string name = Console.ReadLine();
                    Console.ResetColor();

                    if (name == "0")
                    {
                        return;
                    }

                    Console.Write("Create username: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string username = Console.ReadLine().ToLower();
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n(Password: at least 8 characters, with a number)");
                    Console.ResetColor();

                    if (username == "0")
                    {
                        return;
                    }

                    Console.Write("Create Password: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string pass = Console.ReadLine();
                    Console.ResetColor();

                    if (pass == "0")
                    {
                        return;
                    }

                    string storeuserdata = $"{username},{pass},{name}";

                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(pass))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nUsername and Password cannot be empty or just spaces!");
                        Console.ResetColor();
                        Console.WriteLine("> Press Enter to try again..\n> [0] Exit");

                        Console.Write("Enter: ");

                        string tryagain = Console.ReadLine();


                        if (tryagain == "")
                        {
                            continue;
                        }
                        else
                        {
                            Console.Clear();
                            return;
                        }

                    }
                    if (!IsValidPassword(pass))
                    {

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nPassword must be at least 8 characters and include a number!");
                        Console.ResetColor();
                        Console.WriteLine("> Press Enter to try again..\n> [0] Exit");

                        Console.Write("Enter: ");

                        string tryagain = Console.ReadLine();


                        if (tryagain == "")
                        {
                            continue;
                        }
                        else
                        {
                            Console.Clear();
                            return;
                        }

                    }
                    if (!username.All(c => char.IsLetterOrDigit(c) || c == '_'))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nUsername can only have letters, numbers and _");
                        Console.ResetColor();
                        Console.ReadLine();
                        continue;
                    }

                    if (name.Contains(',') || pass.Contains(','))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nName and password cannot contain a comma.");
                        Console.ResetColor();
                        Console.ReadLine();
                        continue;
                    }

                    bool userdup = false;
                    try
                    {
                        if (File.Exists(CitizenCred))
                        {
                            foreach (string line in File.ReadAllLines(CitizenCred))
                            {
                                if (line.Split(',')[0] == username)
                                {
                                    userdup = true;
                                    break;
                                }
                            }
                        }

                        if (!userdup)
                        {
                            File.AppendAllText(CitizenCred, storeuserdata + Environment.NewLine);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Account was not created: " + ex.Message);
                        Console.ReadLine();
                        Console.ResetColor();
                        return;
                    }

                    if (userdup)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nUsername already taken! Please try another one.");
                        Console.ResetColor();
                        Console.WriteLine("Enter to create again");
                        Console.ReadLine();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nSuccess! Account created.");
                        Console.ResetColor();
                        Console.WriteLine("Press Enter to go back to Dashboard...");
                        Console.ReadLine();
                        Console.Clear();
                        return;
                    }
                }
            }
        }
        public static string SimpleHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Converts the password to bytes, hashes it, and turns it into a readable string
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashBytes);
            }
        }

    }
    abstract class User
    {
        private string username;
        private string name;
        private string password;
        private string role;
        public abstract void ShowMenu();

        public string Name { get { return name; } set { name = value; } }
        public string Username { get { return username; } set { username = value; } }
        public string Password { get { return password; } set { password = value; } }
        public string Role { get { return role; } set { role = value; } }

        public User(string username, string password, string role, string name = "")
        {
            Username = username;
            Password = password;
            Role = role;
            Name = name;
        }
        protected static string GetGreeting()
        {
            int hour = DateTime.Now.Hour;
            if (hour < 12)
            {
                return "Good Morning!";
            }
            if (hour < 18)
            {
                return "Good Afternoon!";
            }
            return "Good Evening!";
        }

        protected void ChangePassword(string role)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("                                      ╔════════════════════════════════════╗");
            Console.WriteLine("                                      ║          CHANGE PASSWORD           ║");
            Console.WriteLine("                                      ╚════════════════════════════════════╝");
            Console.ResetColor();

            if (role == "Admin")
            {
                string file = "credentials/AdminCred.txt";
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("\nEnter 0 to go back\n");
                Console.ResetColor();
                Console.Write("\nEnter current password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string current = Console.ReadLine();
                Console.ResetColor();
                if (current == "0")
                {
                    return;
                }

                Console.Write("Enter new password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string newPass = Console.ReadLine();
                Console.ResetColor();
                if (newPass == "0")
                {
                    return;
                }

                Console.Write("Confirm new password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string confirm = Console.ReadLine();
                Console.ResetColor();
                if (confirm == "0")
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(newPass))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nPassword cannot be empty or just spaces!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }
                if (newPass != confirm)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nPasswords do not match!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }

                List<string> lines = new List<string>(File.ReadAllLines(file));
                bool changed = false;

                for (int i = 0; i < lines.Count; i++)
                {
                    string[] stored = lines[i].Split('|');
                    if (stored.Length < 2)
                    {
                        continue;
                    }

                    if (stored[0] == Username)
                    {
                        if (stored[1] != Program.SimpleHash(current))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nCurrent password is incorrect!");
                            Console.ResetColor();
                            Console.ReadLine();
                            return;
                        }

                        lines[i] = Username + "|" + Program.SimpleHash(newPass);
                        changed = true;
                        break;
                    }
                }


                if (changed)
                {
                    File.WriteAllLines(file, lines);
                    Password = newPass;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nPassword changed successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nAdmin account not found in file.");
                }
                Console.ResetColor();
                Console.ReadLine();
            }
            else if (role == "Citizen")
            {
                string cfile = "credentials/CitizenCred.txt";

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("\nEnter 0 to go back\n");
                Console.ResetColor();
                Console.Write("\nEnter current password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string current = Console.ReadLine();
                Console.ResetColor();
                if (current == "0")
                {
                    return;
                }
                Console.Write("Enter new password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string newPass = Console.ReadLine();
                Console.ResetColor();
                if (newPass == "0")
                {
                    return;
                }
             
                Console.Write("Confirm new password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string confirm = Console.ReadLine();
                Console.ResetColor();
                if (confirm == "0")
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(newPass))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nPassword cannot be empty or just spaces!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }
                if (newPass != confirm)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nPasswords do not match!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }
                if (newPass.Contains(','))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nPassword cannot contain a comma!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }
                List<string> lines = new List<string>(File.ReadAllLines(cfile));
                bool changed = false;

                for (int i = 0; i < lines.Count; i++)
                {
                    string[] stored = lines[i].Split(',');
                    if (stored.Length < 3)
                    {
                        continue;
                    }

                    if (stored[0] == Username)
                    {
                        if (stored[1] != current)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nCurrent password is incorrect!");
                            Console.ResetColor();
                            Console.ReadLine();
                            return;
                        }

                        lines[i] = Username + "," + newPass + "," + Name;
                        changed = true;
                        break;
                    }
                }


                if (changed)
                {
                    File.WriteAllLines(cfile, lines);
                    Password = newPass;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nPassword changed successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nAdmin account not found in file.");
                }
                Console.ResetColor();
                Console.ReadLine();
            }
            else if (role == "Barangay")
            {
                string file = "credentials/BarangayCred.txt";

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("\nEnter 0 to go back\n");
                Console.ResetColor();

                Console.Write("\nEnter current password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string current = Console.ReadLine();
                Console.ResetColor();
                if (current == "0")
                {
                    return;
                }
               
                Console.Write("Enter new password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string newPass = Console.ReadLine();
                Console.ResetColor(); 
                if (newPass == "0")
                {
                    return;
                }

                Console.Write("Confirm new password: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string confirm = Console.ReadLine();
                Console.ResetColor();
                if (confirm == "0")
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(newPass))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nPassword cannot be empty or just spaces!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }
                if (newPass != confirm)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nPasswords do not match!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }

                List<string> lines = new List<string>(File.ReadAllLines(file));
                bool changed = false;

                for (int i = 0; i < lines.Count; i++)
                {
                    string[] stored = lines[i].Split('|');
                    if (stored.Length < 2)
                    {
                        continue;
                    }

                    if (stored[0] == Username)
                    {
                        if (stored[1] != Program.SimpleHash(current))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nCurrent password is incorrect!");
                            Console.ResetColor();
                            Console.ReadLine();
                            return;
                        }

                        lines[i] = Username + "|" + Program.SimpleHash(newPass) + "|" + Name;
                        changed = true;
                        break;
                    }
                }


                if (changed)
                {
                    File.WriteAllLines(file, lines);
                    Password = newPass;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nPassword changed successfully!");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nAdmin account not found in file.");
                }
                Console.ResetColor();
                Console.ReadLine();
            }

        }


    }
    class Citizen : User
    {
        public Citizen(string username, string password, string name) : base(username, password, "Citizen", name)
        {

        }

        ReportManager citizen = new ReportManager();

        //CITIZEN CHOICE INPUT
        public override void ShowMenu()
        {
            string currentuser = Name;

            int pending = citizen.CountByStatus("Pending", Username);
            int progress = citizen.CountByStatus("In Progress", Username);
            int resolved = citizen.CountByStatus("Resolved", Username);
            int notif = citizen.CountUnread(Username);

            bool option = true;
            while (option)
            {
                Console.Clear();
                string welcomeBanner = """
┌───────────────────────────────────────────────────────────┐
     __      __ ___  _      ___  ___   __  __  ___  ════════ 
     \ \    / /| __|| |    / __|/ _ \ |  \/  || __| ════════
═════ \ \/\/ / | _| | |__ | (__| (_) || |\/| || _| ═════════
       \_/\_/  |___||____| \___|\___/ |_|  |_||___| ════════
                     C I T I Z E N                  ════════  
└───────────────────────────────────────────────────────────┘
""";

                AnsiConsole.MarkupLine($"[cyan]{Markup.Escape(welcomeBanner)}[/]");

                var statsGrid = new Grid()
                    .Expand()
                    .AddColumn(new GridColumn().LeftAligned())
                    .AddColumn(new GridColumn().Centered())
                    .AddColumn(new GridColumn().RightAligned())
                    .AddRow(
                        $"[yellow]Pending: {pending}[/]",
                        $"[cyan]In Progress: {progress}[/]",
                        $"[green]Resolved: {resolved}[/]"
                    );

                var dashboardTable = new Table()
                    .Border(TableBorder.Double)
                    .BorderColor(Spectre.Console.Color.DarkGreen)
                    .HideHeaders()
                    .ShowRowSeparators()
                    .Width(50)
                    .AddColumn(new TableColumn(string.Empty))

                    .AddRow(new Markup(
                        $"[yellow]{Markup.Escape(GetGreeting())}, [/][cyan]{Markup.Escape(currentuser)}![/]\n" +
                        $"[grey]{DateTime.Now:dddd, MMMM dd yyyy - hh:mm tt}[/]"

                    ))
                    .AddRow(statsGrid);
                   
                AnsiConsole.Write(dashboardTable);


                string[] tips = {
                  "TIP: Include the purok or landmark so crews can find the spot faster.",
                  "TIP: Reports with higher priority are handled first.",
                  "TIP: Use 'View my Reports' to check your report status.",
                  "TIP: Your Report ID can be used in searching for your report.",
                  "TIP: You will be notified if the status of your report is updated."

                };
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"  {tips[new Random().Next(tips.Length)]}\n");
                Console.ResetColor();


                if (notif == 1)
                {
                    AnsiConsole.MarkupLine($"[green]* {notif} New Notification! *[/]");
                }
                else if (notif > 0)
                {
                    AnsiConsole.MarkupLine($"[green]* {notif} New Notifications! *[/]");
                }
              
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("What would you like to do today?");
                Console.WriteLine("───────────────────────────────────────");
                Console.ResetColor();
                Console.WriteLine("Please Select an option:");
                Console.WriteLine("> [1] Report Road Concern\n> [2] View my Reports\n> [3] Search Report\n> [4] View Notifications\n> [5] Delete My Report\n> [6] Change Password");
                Console.Write("> [0] ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("LogOut");
                Console.ResetColor();

                Console.Write("\nEnter Option: ");
                string CitizenChoice = Console.ReadLine();

                switch (CitizenChoice)
                {
                    case "1":
                        SubmitReports();
                        break;
                    case "2":
                        ViewMyReports();
                        break;
                    case "3":
                        SearchReports();
                        break;
                    case "4":
                        ViewNotifications();
                        break;
                    case "5":
                         DeleteMyReport();
                        break;
                    case "6":
                        ChangePassword("Citizen");
                        break;
                    case "0":
                        option = false;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nLogging out...");
                        Console.ReadKey();
                        Console.ResetColor();
                        Console.Clear();
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice! [ENTER] try again");
                        Console.ResetColor();
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void SubmitReports()
        {
            string Barangays = "Barangays.txt";
            bool validbarangay = false;
            string barangay = "";

            while (!validbarangay)
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Step 1/3  ████░░░░░░░░  Location");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔═════════════════════════════════════╗");
                Console.WriteLine("║           SUBMIT A REPORT           ║");
                Console.WriteLine("╚═════════════════════════════════════╝");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nTo better assist you,\nPlease provide the following details.\n");

                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("╔═══════════════════════════════════╗");
                Console.WriteLine("║          Address Details          ║");
                Console.WriteLine("╚═══════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine("> [1] Show List of barangays\n> [2] Enter Barangay\n> [0] Back");
                Console.Write("Enter: ");
                string blist = Console.ReadLine();


                if (blist == "1")
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("┌───────────────────────────────────────────────────────────┐");
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("""
                         ╦  ╦╔═╗╔╦╗  ╔═╗╔═╗
                         ║  ║╚═╗ ║   ║ ║╠╣ 
                         ╩═╝╩╚═╝ ╩   ╚═╝╚  
                    ╔╗ ╔═╗╦═╗╔═╗╔╗╔╔═╗╔═╗╦ ╦╔═╗
                    ╠╩╗╠═╣╠╦╝╠═╣║║║║ ╦╠═╣╚╦╝╚═╗
                    ╚═╝╩ ╩╩╚═╩ ╩╝╚╝╚═╝╩ ╩ ╩ ╚═╝
     """);
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("      --- M U N I C I P A L I T Y  OF  B A D I A N ---       ");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("└───────────────────────────────────────────────────────────┘");
                    Console.ResetColor();

                    try
                    {
                        List<string> barangays = new List<string>();
                        using (StreamReader reader = new StreamReader(Barangays))
                        {
                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                barangays.Add(line);
                            }
                        }

                        Console.ForegroundColor = ConsoleColor.Cyan;

                        int half = (barangays.Count + 1) / 2;

                        for (int i = 0; i < half; i++)
                        {
                            string left = $"|| > Barangay {barangays[i]}";
                            string right = (i + half < barangays.Count)
                                ? $"|| > Barangay {barangays[i + half]}"
                                : "";

                            Console.WriteLine(left.PadRight(30) + right);
                        }

                        Console.ResetColor();
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("An error occurred while reading");
                    }

                    Console.WriteLine("\n              Press Enter to go back");
                    Console.ReadLine();
                    Console.ResetColor();
                    continue;

                }
                else if (blist == "2")
                {

                    Console.Write("\nEnter barangay name: ");
                    barangay = Console.ReadLine();

                    AnsiConsole.Status()
                        .Spinner(Spinner.Known.Arc)
                   .Start("Validating Barangay...", ctx =>
                    {
                    // Simulate work
                    Thread.Sleep(1000);
                    });

                    try
                    {
                        using (StreamReader reader = new StreamReader(Barangays))
                        {
                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                if (line.Equals(barangay, StringComparison.OrdinalIgnoreCase))
                                {
                                    validbarangay = true;
                                    break;
                                }
                            }
                        }
                        if (!validbarangay)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Barangay not found! Please try again.");
                            Console.ResetColor();
                            Console.ReadLine();
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("An error occurred while reading");
                    }

                
               
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"You selected Barangay {barangay.ToUpper()}\n");
                Console.ResetColor();

                Console.Write("Enter Street/Purok/Sitio: ");
                string street = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(street))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nStreet/purok/Sitio cannot be empty or just spaces!");
                    Console.ResetColor();
                    Console.WriteLine("Press Enter to try again...");
                    Console.ReadLine();
                    SubmitReports();

                }

                //GET REPORT DETAILS:
                bool cat = true;
                Reports addreport;
                    while (cat)
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine("Step 2/3  ████████░░░░  Report type");
                        Console.ResetColor();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Please Provide the following Details ");
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"You are Reporting a Road Concern for barangay '{barangay.ToUpper()}'      ");
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine("┌──────────────────────────────────────────────────────────────┐");
                        Console.WriteLine("|                                                              |");
                        Console.WriteLine("|                       Report Details                         |");
                        Console.WriteLine("|                                                              |");
                        Console.WriteLine("└──────────────────────────────────────────────────────────────┘");
                        Console.ResetColor();
                        Console.WriteLine("\nWhat do you want to report?");
                        Console.WriteLine("───────────────────────────────");
                        Console.WriteLine("-> [1] Flooding / (baha)\n-> [2] Obstruction / (babag) \n-> [3] Potholes / (libaong)\n-> [4] Hanging Wires / (linya sa kuryente)\n-> [5] No Streetlights / (suga sa dalan)\n");
                        Console.Write("-> [0] ");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Back to Menu");
                        Console.ResetColor();
                        Console.Write("Enter: ");
                        string category = Console.ReadLine();



                        switch (category)
                        {
                            case "1":
                                addreport = new Flooding(barangay, street);
                                if (!addreport.Goback)
                                {
                                    addreport.CalculatePriorityLevel();
                                    
                                    if (addreport.Prioritylevel > 0 && citizen.SaveReport(addreport, "Flooding", Username))
                                    {
                                        
                                        addreport.ShowReceipt("Flooding");
                                    }

                                    cat = false;
                                }
                                break;

                            case "2":
                                addreport = new Obstruction(barangay, street);
                                if (!addreport.Goback)
                                {
                                    addreport.CalculatePriorityLevel();
                                    if (addreport.Prioritylevel > 0 && citizen.SaveReport(addreport, "Obstruction", Username))
                                    {
                                        
                                        addreport.ShowReceipt("Obstruction");
                                    }
                                    cat = false;
                                }
                                break;
                            case "3":
                                addreport = new Potholes(barangay, street);
                                if (!addreport.Goback)
                                {
                                    addreport.CalculatePriorityLevel();
                                    if (addreport.Prioritylevel > 0 && citizen.SaveReport(addreport, "Potholes", Username))
                                    {
                                        
                                        addreport.ShowReceipt("Potholes");
                                    }
                                    cat = false;
                                }
                                break;
                            case "4":
                                addreport = new HangingWires(barangay, street);
                                if (!addreport.Goback)
                                {
                                    addreport.CalculatePriorityLevel();
                                    if (addreport.Prioritylevel > 0 && citizen.SaveReport(addreport, "HangingWires", Username))
                                    {
                                        
                                        addreport.ShowReceipt("HangingWires");
                                    }
                                    cat = false;
                                }
                                break;
                            case "5":
                                addreport = new StreetLights(barangay, street);
                                if (!addreport.Goback)
                                {
                                    addreport.CalculatePriorityLevel();
                                    if (addreport.Prioritylevel > 0 && citizen.SaveReport(addreport, "StreetLights", Username))
                                    {
                                        
                                        addreport.ShowReceipt("StreetLights");
                                    }
                                    cat = false;

                                }
                                break;
                            case "0":
                                return;

                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid choice\n[ENTER] try again");
                                Console.ResetColor();
                                Console.ReadLine();

                                break;
                        }
                    }
                }
                else if (blist == "0")
                {
                    return;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid Choice!");
                    Console.ReadKey();
                    Console.ResetColor();
                }

            }

        }
        private void ViewMyReports()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("                                      ╔═══════════════════════════════════╗");
            Console.WriteLine("                                      ║            MY REPORTS             ║");
            Console.WriteLine("                                      ╚═══════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.ResetColor();

            citizen.GetUserReports(Username);

            Console.WriteLine("\n                                      Press Enter to go back");
            Console.ReadLine();
        }        
        private void SearchReports()
        { 
            while (true)
            {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("                             ╔═════════════════════════════════════════════════════╗");
            Console.WriteLine("                             ║                                                     ║");
            Console.WriteLine("                             ║                 SEARCH FOR REPORTS                  ║");
            Console.WriteLine("                             ║                                                     ║");
            Console.WriteLine("                             ╚═════════════════════════════════════════════════════╝");
            Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("\nEnter [0] to go back\n");
                Console.ResetColor();
                Console.Write("\nEnter Repor ID: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string reportid = Console.ReadLine();
                Console.ResetColor();

                if (reportid == "0" || reportid == "[0]")
                {
                    return;
                }

                if (reportid == "" || reportid.Length != 9)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid report Id!");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nPress Enter to retry.");
                    Console.ReadLine();
                    Console.ResetColor();

                }
                else
                {
                    AnsiConsole.Status()
                   .Start("Searching Report data...", ctx =>
                    {
                        // Simulate work
                        Thread.Sleep(3000);

                        AnsiConsole.MarkupLine("[green]Search complete![/]");
                    });

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.ResetColor();

                    citizen.FindReport(reportid);

                    Console.WriteLine("\n                                      Press Enter to go back");
                    Console.ReadLine();
                    return;
                }
            }
        }
        private void DeleteMyReport()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("                                      ╔═══════════════════════════════════╗");
            Console.WriteLine("                                      ║          DELETE MY REPORT         ║");
            Console.WriteLine("                                      ╚═══════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.ResetColor();

            citizen.GetUserReports(Username);    

            Console.WriteLine("\nEnter [0] to Go back");
            Console.Write("\nEnter Report ID to delete: ");
            Console.ForegroundColor = ConsoleColor.Green;
            string id = Console.ReadLine();
            Console.ResetColor();

            if (id == "0")
            {
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"Delete report {id}? This cannot be undone. [yes/no]: ");
            Console.ResetColor();

            if (Console.ReadLine() != "yes")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Report was not Delete.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            if (citizen.Delete(id, Username))  //username = citizen
            {
                AnsiConsole.Progress()
                 .Start(ctx =>
                 {
                     var task = ctx.AddTask("Deleting....", maxValue: 100);

                     while (!ctx.IsFinished)
                     {
                         task.Increment(5);
                         Thread.Sleep(50);
                     }
                 });

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nReport deleted.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nReport not found in your reports.");
            }
            Console.ResetColor();
            Console.ReadLine();
        }
        private void ViewNotifications()
        {
            Console.Write("\x1b[3J");
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("╔═══════════════════════════════════╗");
            Console.WriteLine("║           NOTIFICATIONS           ║");
            Console.WriteLine("╚═══════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            citizen.ShowNotifications(Username);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress Enter to go back");
            Console.ReadLine();
            Console.ResetColor();
        }


    }
    class Barangay : User
    {
        public Barangay(string username, string password, string NameofBarangay) : base(username, password, "barangay", NameofBarangay)
        {

        }
        ReportManager barangay = new ReportManager();
        public override void ShowMenu()
        {
            bool menu = true;
           
            while (menu)
            {
                Console.Write("\x1b[3J");
                Console.Clear();

                static string Center(string text, int width)
                {
                    return text.PadLeft((width + text.Length) / 2).PadRight(width);
                }

                bool AdminMenu = true;

                int active = barangay.CountActive(Name);
                int critical = barangay.CountCrit(Name);
                int resolved = barangay.CountResolved(Name);

                while (AdminMenu)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("         ╔═════════════════════════════════════════════════╗");

                    Console.Write("         ║");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(Center("ROAD REPORT MANAGEMENT SYSTEM", 49));
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("║");

                    Console.Write("         ║");
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.Write(Center("MUNICIPALITY OF BADIAN CEBU", 49));
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("║");

                    Console.WriteLine("         ╟─────────────────────────────────────────────────╢");

                    Console.Write("         ║");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write(Center("▌▌ A D M I N   P A N E L ▐▐", 49));
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("║");

                    Console.WriteLine("         ╚═════════════════════════════════════════════════╝");
                    Console.ResetColor();



                    Console.Write(" [ ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    AnsiConsole.Markup("[slowblink]ONLINE[/]");
                    Console.ResetColor();
                    Console.Write(" ] System operational");
                    Console.Write("                     Barangay: ");
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine($"{Name.ToUpper()}");
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.Write($" {DateTime.Now:dddd, MMMM dd yyyy - hh:mm tt}\n");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine(" ┌─────────────────────────┬───────────────────────────┬──────────────────┐");

                    Console.Write(" │ ");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(("ACTIVE REPORTS: " + active).PadRight(24));
                    Console.ForegroundColor = ConsoleColor.DarkGray;

                    Console.Write("│ ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(("CRITICAL REPORTS: " + critical).PadRight(26));
                    Console.ForegroundColor = ConsoleColor.DarkGray;

                    Console.Write("│ ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(("RESOLVED: " + resolved).PadRight(17));
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("│");

                    Console.WriteLine(" └─────────────────────────┴───────────────────────────┴──────────────────┘");
                    Console.ResetColor();
                    Console.WriteLine("---------------------------------------------------------------------------");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nPlease select an option");
                    Console.WriteLine("────────────────────────────");
                    Console.ResetColor();
                    Console.WriteLine("> [1] View All Reports\n> [2] View Unresolved Reports\n> [3] Sort Reports\n> [4] Update Report Status\n> [5] Change Password");
                    Console.Write("> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("LogOut");
                    Console.ResetColor();
                    Console.Write("\nEnter: ");
                    string option = Console.ReadLine();

                    switch (option)
                    {
                        case "1":
                            ViewBarangayReports();
                            break;
                        case "2":
                            ViewActiveReports();
                            break;
                        case "3":
                            SortBarangayReports();
                            break;
                        case "4":
                            UpdateBarangayReports();
                            break;
                        case "5":
                            ChangePassword("Barangay");
                            break;
                        case "0":
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nLogging out...");
                            Console.ReadKey();
                            Console.ResetColor();
                            Console.Clear();
                            return;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid choice! [ENTER] try again");
                            Console.ResetColor();
                            Console.ReadLine();
                            break;
                    }
                }
            }
        }
        
        private void ViewBarangayReports()
        {
            Console.Write("\x1b[3J");
            Console.Clear();

            var barangayview = new Markup(
            $"[LightCyan1]All REPORTS IN {Markup.Escape(Name.ToUpper())}[/]"
            ).Centered();

            var Box = new Panel(barangayview)
                .Border(BoxBorder.Double)
                .BorderColor(Spectre.Console.Color.Cyan1)
                .Padding(2, 1);
                
            AnsiConsole.Write(Box);

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.ResetColor();


            barangay.FindByBarangay(Name);
            

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n                                      Press Enter to go back");
            Console.ReadLine();
            Console.ResetColor();
        }
        private void ViewActiveReports()
        {
            Console.Write("\x1b[3J");
            Console.Clear();
            var barangayview = new Markup(
           $"[LightCyan1]ACTIVE REPORTS IN {Markup.Escape(Name.ToUpper())}[/]"
           ).Centered();

            var Box = new Panel(barangayview)
                .Border(BoxBorder.Double)
                .BorderColor(Spectre.Console.Color.Cyan1)
                .Padding(2, 1);

            AnsiConsole.Write(Box);

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.ResetColor();

            barangay.LoadAll(true, "barangay", Name);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n                                      Press Enter to go back");
            Console.ReadLine();
            Console.ResetColor();

        }
        private void SortBarangayReports()
        {
            while (true)
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("                                      ╔═══════════════════════════════════╗");
                Console.WriteLine("                                      ║                                   ║");
                Console.WriteLine("                                      ║           SORT REPORTS            ║");
                Console.WriteLine("                                      ║                                   ║");
                Console.WriteLine("                                      ╚═══════════════════════════════════╝");

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Sort by:");
                Console.WriteLine("───────────────────────────────────");
                Console.ResetColor();

                Console.Write("> [1] ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Priority Level");
                Console.ResetColor();

                Console.Write("> [2] ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Status");
                Console.ResetColor();

                Console.Write("> [3] ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Search Report");
                Console.ResetColor();

                Console.Write("> [0] ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Go Back");
                Console.ResetColor();

                Console.Write("\nEnter choice: ");
                string choice = Console.ReadLine();


                if (choice == "1")
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.WriteLine("                                   ╔═══════════════════════════════════════╗");
                    Console.WriteLine("                                   ║                                       ║");
                    Console.WriteLine("                                   ║    REPORTS SORTED BY PRIORITY LEVEL   ║");
                    Console.WriteLine("                                   ║                                       ║");
                    Console.WriteLine("                                   ╚═══════════════════════════════════════╝");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.ResetColor();

                    barangay.GetReportsPriority(true, "barangay", Name);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n                                      Press Enter to go back");
                    Console.ReadLine();
                    Console.ResetColor();
                }
                else if (choice == "2")
                {
                    Console.Write("\n> [1] ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("Pending");
                    Console.ResetColor();

                    Console.Write("\n> [2] ");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("In Progress");
                    Console.ResetColor();

                    Console.Write("\n> [3] ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Resolved");
                    Console.ResetColor();

                    Console.Write("\nEnter status: ");
                    string status = Console.ReadLine();

                    string Status = "";

                    if (status == "1")
                    {
                        Status = "Pending";
                    }
                    else if (status == "2")
                    {
                        Status = "In Progress";
                    }
                    else if (status == "3")
                    {
                        Status = "Resolved";
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ResetColor();
                        Console.ReadLine();
                        return;
                    }

                    Console.Clear();
                    int width = 37;
                    string text = $"REPORTS WITH {Status.ToUpper()} STATUS";
                    string title = text.PadLeft((width + text.Length) / 2).PadRight(width);

                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.WriteLine("                                      ╔═════════════════════════════════════╗");
                    Console.WriteLine("                                      ║                                     ║");
                    Console.WriteLine("                                      ║" + title + "║");
                    Console.WriteLine("                                      ║                                     ║");
                    Console.WriteLine("                                      ╚═════════════════════════════════════╝");

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.ResetColor();

                    barangay.SortbyStatus(Status, "barangay", Name);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n                                      Press Enter to go back");
                    Console.ReadLine();
                    Console.ResetColor();
                }
                else if (choice == "3")
                {
                    while (true)
                    {
                        Console.Write("\x1b[3J");
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        Console.WriteLine("                             ╔═════════════════════════════════════════════════════╗");
                        Console.WriteLine("                             ║                                                     ║");
                        Console.WriteLine("                             ║                 SEARCH FOR REPORTS                  ║");
                        Console.WriteLine("                             ║                                                     ║");
                        Console.WriteLine("                             ╚═════════════════════════════════════════════════════╝");
                        Console.ResetColor();


                        Console.Write("\nEnter Repor ID: ");
                        Console.ForegroundColor = ConsoleColor.Green;
                        string reportid = Console.ReadLine();
                        Console.ResetColor();


                        if (reportid == "" || reportid.Length != 9)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid report Id!");
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine("\nPress Enter to retry.");
                            Console.ReadLine();
                            Console.ResetColor();
                           

                        }
                        else
                        {

                            AnsiConsole.Status()
                           .Start("Searching Report data...", ctx =>
                            {
                                // Simulate work
                                Thread.Sleep(3000);

                                AnsiConsole.MarkupLine("[green]Search complete![/]");
                            });

                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                            Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                            Console.ResetColor();

                            barangay.FindReport(reportid, "barangay", Name);

                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine("\n                                           Press Enter to go back");
                            Console.ReadLine();
                            Console.ResetColor();
                            return;
                        }
                    }
                }
                else if (choice == "0")
                {
                    return;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                
                 }

            }
        }
        private void UpdateBarangayReports()
        {
            string id;

            while (true)
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("                                      ╔═══════════════════════════════════╗");
                Console.WriteLine("                                      ║          UPDATE REPORTS           ║");
                Console.WriteLine("                                      ╚═══════════════════════════════════╝");
             

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\nEnter [0] to Go back");
                Console.ResetColor();

                Console.Write("\nEnter Report ID: ");
                Console.ForegroundColor = ConsoleColor.Green;
                id = Console.ReadLine();
                Console.ResetColor();

                if (id == "0")
                {
                    return;
                }


                if (barangay.ReportExists(id, "barangay", Name))
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Report ID not found. Enter to try again.");
                Console.ResetColor();
                Console.ReadKey();
                Console.Clear();
            }

            Console.Write("\n> [1] ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Pending");
            Console.ResetColor();

            Console.Write("\n> [2] ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("In Progress");
            Console.ResetColor();

            Console.Write("\n> [3] ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Resolved");
            Console.ResetColor();

            while (true)
            {
                Console.Write("\nEnter Status: ");
                string choice = Console.ReadLine();

                string newStatus = "";

                if (choice == "1")
                {
                    newStatus = "Pending";
                }
                else if (choice == "2")
                {
                    newStatus = "In Progress";
                }
                else if (choice == "3")
                {
                    newStatus = "Resolved";
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice!");
                    Console.ResetColor();
                    Console.ReadLine();
                    continue;
                }


                if (barangay.UpdateStatus(id, newStatus))
                {
                    AnsiConsole.Progress()
                   .Start(ctx =>
                   {
                       var task = ctx.AddTask("Updating....", maxValue: 100);

                       while (!ctx.IsFinished)
                       {
                           task.Increment(5);
                           Thread.Sleep(50);
                       }
                   });

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Status updated!");

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"NEW STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.ResetColor();
                    barangay.FindReport(id);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n                                      Press Enter to go back");
                    Console.ReadLine();
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Report ID not found.");
                }
                Console.ResetColor();
                Console.ReadLine();
                break;
            }
        }


    }
    class Admin : User
    {

        public Admin(string username, string password) : base(username, password, "Admin")
        {

        }

        ReportManager admin = new ReportManager();
       
        public override void ShowMenu()
        {
            static string Center(string text, int width)
            {
                return text.PadLeft((width + text.Length) / 2).PadRight(width);
            }

            bool AdminMenu = true;

            int active = admin.CountActive();
            int critical = admin.CountCrit();
            int resolved = admin.CountResolved();

            while (AdminMenu)
            {
                Console.Write("\x1b[3J");
                Console.Clear(); 
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("         ╔═════════════════════════════════════════════════╗");

                Console.Write("         ║");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write(Center("ROAD REPORT MANAGEMENT SYSTEM", 49));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("║");

                Console.Write("         ║");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write(Center("MUNICIPALITY OF BADIAN CEBU", 49));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("║");

                Console.WriteLine("         ╟─────────────────────────────────────────────────╢");

                Console.Write("         ║");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(Center("▌▌ A D M I N   P A N E L ▐▐", 49));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("║");

                Console.WriteLine("         ╚═════════════════════════════════════════════════╝");
                Console.ResetColor();

              
                Console.Write(" [ ");
                Console.ForegroundColor = ConsoleColor.Green;
                AnsiConsole.Markup("[slowblink]ONLINE[/]");
                Console.ResetColor();
                Console.WriteLine(" ] System operational");


                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write($" {DateTime.Now:dddd, MMMM dd yyyy - hh:mm tt}\n");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(" ┌─────────────────────────┬───────────────────────────┬──────────────────┐");

                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write(("ACTIVE REPORTS: " + active).PadRight(24));
                Console.ForegroundColor = ConsoleColor.DarkGray;

                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(("CRITICAL REPORTS: " + critical).PadRight(26));
                Console.ForegroundColor = ConsoleColor.DarkGray;

                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(("RESOLVED: " + resolved).PadRight(17));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("│");

                Console.WriteLine(" └─────────────────────────┴───────────────────────────┴──────────────────┘");
                Console.ResetColor();
                Console.WriteLine("---------------------------------------------------------------------------");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nPlease select an option");
                Console.WriteLine("────────────────────────────");
                Console.ResetColor();
                Console.WriteLine("-> [1] View Active Reports\n-> [2] Update Reports\n-> [3] Sort Reports\n-> [4] Search Reports\n-> [5] Delete Reports\n-> [6] Report Monitoring\n-> [7] Change Password");
                Console.Write("-> [0] ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("LogOut");
                Console.ResetColor();
                Console.Write("\nEnter: ");
                string adminOption = Console.ReadLine();

                switch (adminOption)
                {
                    case "1":
                        ViewActiveReports();
                        break;
                    case "2":
                        UpdateStatus();
                        break;
                    case "3":
                        SortReports();
                        break;
                    case "4":
                        SearchReport();
                        break;
                    case "5":
                        DeleteReports();
                        break;
                    case "6":
                        ReportsMonitoring();
                        break;
                    case "7":
                        ChangePassword("Admin");
                        break;
                    case "0":
                        AdminMenu = false;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nLogging out...");
                        Console.ReadLine();
                        Console.ResetColor();
                        Console.Clear();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice! [ENTER] try again");
                        Console.ResetColor();
                        Console.ReadLine();
                        break;
                }
            }

        }
        private void ViewActiveReports()
        {
            Console.Write("\x1b[3J");
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("                                      ╔═══════════════════════════════════╗");
            Console.WriteLine("                                      ║          ACTIVE REPORTS           ║");
            Console.WriteLine("                                      ╚═══════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
            Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
            Console.ResetColor();

            admin.LoadAll(true);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n                                      Press Enter to go back");
            Console.ReadLine();
            Console.ResetColor();
        }
        private void SortReports()
        {
            while (true)
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("                                      ╔═══════════════════════════════════╗");
                Console.WriteLine("                                      ║                                   ║");
                Console.WriteLine("                                      ║           SORT REPORTS            ║");
                Console.WriteLine("                                      ║                                   ║");
                Console.WriteLine("                                      ╚═══════════════════════════════════╝");

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Sort by:");
                Console.WriteLine("───────────────────────────────────");
                Console.ResetColor();

                Console.Write("> [1] ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Priority Level");
                Console.ResetColor();

                Console.Write("> [2] ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Status");
                Console.ResetColor();

                Console.Write("> [3] ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Barangay");
                Console.ResetColor();

                Console.Write("> [0] ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Go Back");
                Console.ResetColor();

                Console.Write("\nEnter choice: ");
                string choice = Console.ReadLine();


                if (choice == "1")
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.WriteLine("                                   ╔═══════════════════════════════════════╗");
                    Console.WriteLine("                                   ║                                       ║");
                    Console.WriteLine("                                   ║    REPORTS SORTED BY PRIORITY LEVEL   ║");
                    Console.WriteLine("                                   ║                                       ║");
                    Console.WriteLine("                                   ╚═══════════════════════════════════════╝");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.ResetColor();

                    admin.GetReportsPriority(true);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n                                      Press Enter to go back");
                    Console.ReadLine();
                    Console.ResetColor();
                }
                else if (choice == "2")
                {
                    Console.Write("\n> [1] ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("Pending");
                    Console.ResetColor();

                    Console.Write("\n> [2] ");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("In Progress");
                    Console.ResetColor();

                    Console.Write("\n> [3] ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Resolved");
                    Console.ResetColor();

                    Console.Write("\nEnter status: ");
                    string status = Console.ReadLine();

                    string Status = "";

                    if (status == "1")
                    {
                        Status = "Pending";
                    }
                    else if (status == "2")
                    {
                        Status = "In Progress";
                    }
                    else if (status == "3")
                    {
                        Status = "Resolved";
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ResetColor();
                        Console.ReadLine();
                        return;
                    }

                    Console.Clear();
                    int width = 37;
                    string text = $"REPORTS WITH {Status.ToUpper()} STATUS";
                    string title = text.PadLeft((width + text.Length) / 2).PadRight(width);

                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.WriteLine("                                      ╔═════════════════════════════════════╗");
                    Console.WriteLine("                                      ║                                     ║");
                    Console.WriteLine("                                      ║" + title + "║");
                    Console.WriteLine("                                      ║                                     ║");
                    Console.WriteLine("                                      ╚═════════════════════════════════════╝");

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.ResetColor();

                    admin.SortbyStatus(Status, "admin");

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n                                      Press Enter to go back");
                    Console.ReadLine();
                    Console.ResetColor();
                }
                else if (choice == "3")
                {
                    Console.Write("\nEnter Barangay Name: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string barangay = Console.ReadLine();
                    Console.ResetColor();

                    barangay = barangay.ToUpper();

                    bool validbarangay = false;
                    try
                    {
                        using (StreamReader reader = new StreamReader("Barangays.txt"))
                        {
                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                if (line.Equals(barangay, StringComparison.OrdinalIgnoreCase))
                                {

                                    Console.Clear();
                                    string title = ("REPORTS IN BARAMGAY " + barangay.ToUpper()).PadRight(33);
                                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                                    Console.WriteLine("                                      ╔═══════════════════════════════════╗");
                                    Console.WriteLine("                                      ║                                   ║");
                                    Console.WriteLine("                                      ║ " + title + " ║");
                                    Console.WriteLine("                                      ║                                   ║");
                                    Console.WriteLine("                                      ╚═══════════════════════════════════╝");
                                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                                    Console.ResetColor();

                                    admin.FindByBarangay(barangay);

                                    Console.ForegroundColor = ConsoleColor.DarkGray;
                                    Console.WriteLine("\n                                      Press Enter to go back");
                                    Console.ReadLine();
                                    Console.ResetColor();

                                    validbarangay = true;
                                    break;
                                }
                            }
                        }
                        if (!validbarangay)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Barangay not found! Please try again.");
                            Console.ResetColor();
                            Console.ReadLine();
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("An error occurred while reading");
                    }

                }
                else if (choice == "0")
                {
                    return;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice!");
                    Console.ResetColor();
                    Console.ReadLine();
                    return;
                }
            }

        }
        private void UpdateStatus()
        {
            string id;

            while (true)
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("                                      ╔═══════════════════════════════════╗");
                Console.WriteLine("                                      ║          UPDATE REPORTS           ║");
                Console.WriteLine("                                      ╚═══════════════════════════════════╝");
               

               // admin.LoadAll(true, "admin");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\nEnter [0] to Go back");
                Console.ResetColor();

                Console.Write("\nEnter Report ID: ");
                Console.ForegroundColor = ConsoleColor.Green;
                id = Console.ReadLine();
                Console.ResetColor();

                if (id == "0")
                {
                    return;
                }


                if (admin.ReportExists(id, "admin"))
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Report ID not found. Enter to try again.");
                Console.ResetColor();
                Console.ReadKey();
                Console.Clear();
            }

            Console.Write("\n> [1] ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Pending");
            Console.ResetColor();

            Console.Write("\n> [2] ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("In Progress");
            Console.ResetColor();

            Console.Write("\n> [3] ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Resolved");
            Console.ResetColor();

            while (true)
            {
                Console.Write("\nEnter Status: ");
                string choice = Console.ReadLine();

                string newStatus = "";

                if (choice == "1")
                {
                    newStatus = "Pending";
                }
                else if (choice == "2")
                {
                    newStatus = "In Progress";
                }
                else if (choice == "3")
                {
                    newStatus = "Resolved";
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice!");
                    Console.ResetColor();
                    Console.ReadLine();
                    continue;
                }


                if (admin.UpdateStatus(id, newStatus))
                {
                    AnsiConsole.Progress()
                   .Start(ctx =>
                    {
                   var task = ctx.AddTask("Updating....", maxValue: 100);

                   while (!ctx.IsFinished)
                   {
                    task.Increment(5);
                    Thread.Sleep(50);
                      }
                    });

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Status updated!");

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"NEW STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.ResetColor();
                    admin.FindReport(id);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n                                      Press Enter to go back");
                    Console.ReadLine();
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Report ID not found.");
                }
                break;
            }
        }
        private void SearchReport()
        {
            while (true)
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("                             ╔═════════════════════════════════════════════════════╗");
                Console.WriteLine("                             ║                                                     ║");
                Console.WriteLine("                             ║                 SEARCH FOR REPORTS                  ║");
                Console.WriteLine("                             ║                                                     ║");
                Console.WriteLine("                             ╚═════════════════════════════════════════════════════╝");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("\nEnter [0] to go back\n");
                Console.ResetColor();
                Console.Write("\nEnter Repor ID: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string reportid = Console.ReadLine();
                Console.ResetColor();

                if (reportid == "0" || reportid == "[0]")
                {
                    return;
                }

                if (reportid == "" || reportid.Length != 9)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid report Id!");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\nPress Enter to retry.");
                    Console.ReadLine();
                    Console.ResetColor();

                }
                else
                {
                    AnsiConsole.Status()
                      .Start("Searching Report data...", ctx =>
                      {
                          // Simulate work
                          Thread.Sleep(1000);

                          AnsiConsole.MarkupLine("[green]Search complete![/]");
                      });

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.WriteLine($"  | {"REPORT ID",-10}| {"REPORT TYPE",-15} | {"LOCATION",-28} | {"STATUS",-12} | {"Priority Level",-14}  | {"Date Filed",-10}");
                    Console.WriteLine("────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────");
                    Console.ResetColor();

                    admin.FindReport(reportid, "admin");


                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n                                           Press Enter to go back");
                    Console.ReadLine();
                    Console.ResetColor();
                    return;

                }
                
            }
        
        }
        private void DeleteReports()
        {
            string id;

            while (true)
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("                                      ╔═══════════════════════════════════╗");
                Console.WriteLine("                                      ║          DELETE REPORTS           ║");
                Console.WriteLine("                                      ╚═══════════════════════════════════╝");
             
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\nEnter [0] to Go back");
                Console.ResetColor();

                Console.Write("\nEnter Report ID to delete: ");
                Console.ForegroundColor = ConsoleColor.Green;
                id = Console.ReadLine();
                Console.ResetColor();

                if (id == "0")
                {
                    return;
                }

                if (admin.ReportExists(id))
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Report ID not found. Enter to try again.");
                Console.ResetColor();
                Console.ReadLine();
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"\nDelete report {id}? This cannot be undone. [yes/no]: ");
            Console.ResetColor();

            if (Console.ReadLine() != "yes")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Report was not Delete.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            if (admin.Delete(id))
            {
                AnsiConsole.Progress()
                  .Start(ctx =>
                  {
                      var task = ctx.AddTask("Deleting...", maxValue: 100);

                      while (!ctx.IsFinished)
                      {
                          task.Increment(5);
                          Thread.Sleep(50);
                      }
                  });

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nReport deleted.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nReport not found.");
            }
            Console.ResetColor();
            Console.ReadLine();
        }
        private void ReportsMonitoring()
        {
            while (true)
            {
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("╔═══════════════════════════════════╗");
                Console.WriteLine("║         REPORTS MONITORING        ║");
                Console.WriteLine("╚═══════════════════════════════════╝");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nPlease select an option");
                Console.WriteLine("────────────────────────────");
                Console.ResetColor();
                Console.WriteLine("\n> [1] Monthly report\n> [2] Yearly report\n> [3] Single barangay (monthly)\n> [0] Back\n");
                Console.Write("Enter: ");
                string option = Console.ReadLine();

                if (option == "0")
                {
                    return; //Back
                }

                if (option != "1" && option != "2" && option != "3")
                {
                    continue; //invalid
                }

                //Barangay (option 3 only)
                string barangay = "";

                if (option == "3")
                {
                    Console.Write("Barangay name: ");
                    barangay = (Console.ReadLine() ?? "").Trim();

                    bool valid = false;
                    try
                    {
                        if (barangay != "" && File.Exists("Barangays.txt"))
                        {
                            foreach (string b in File.ReadAllLines("Barangays.txt"))
                            {
                                if (b.Trim().Equals(barangay, StringComparison.OrdinalIgnoreCase))
                                {
                                    valid = true;
                                    break;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("\nCannot read barangays: " + ex.Message);
                        Console.ReadLine();
                        continue;
                    }

                    if (!valid)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Barangay not found! Press Enter to try again.");
                        Console.ResetColor();
                        Console.ReadLine();
                        continue; //Back
                    }
                }

                //Year
                Console.Write("\nYear (e.g. 2026): ");
                int year;
                Console.ForegroundColor = ConsoleColor.Green;
                if (!int.TryParse(Console.ReadLine(), out year) || year < 2000 || year > DateTime.Now.Year)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid year! Press Enter to try again.");
                    Console.ResetColor();
                    Console.ReadLine();
                    continue; //back 
                }

                string period = year.ToString();   // yearly = just the year
                Console.ResetColor();

                //Month (monthly and single barangay)
                if (option != "2")
                {
                    Console.Write("\nMonth (1-12): ");
                    int month;
                    Console.ForegroundColor = ConsoleColor.Green;
                    if (!int.TryParse(Console.ReadLine(), out month) || month < 1 || month > 12)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid month! Press Enter to try again.");
                        Console.ResetColor();
                        Console.ReadLine();
                        continue; // back to the same page
                    }
                    Console.ResetColor();
                    period = year + "-" + month.ToString("00");   // [2026-11]
                }

                //Show the report
                Console.Write("\x1b[3J");
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n  REPORT FOR: " + period + "   " + barangay.ToUpper() + "\n");
                Console.ResetColor();

                admin.ShowMonitoring(period, barangay);

                Console.WriteLine();

                if (option != "3")
                {
                    admin.ShowBarangayChart(period);

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n               Barangay Rankings\n");

                    admin.RankBarangays(period);
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\nPress Enter to go back");
                Console.ReadLine();
                Console.ResetColor();
                return; // done viewing, leave this page
            }
        }

  
    }
    
    abstract class Reports
    {
        private string reportID;
        private protected DateTime datefiled;
        private string barangay;
        private string street_purok;
        private string status;
        private int prioritylevel;
        public bool Goback = false;

        public string ReportID { get { return reportID; } set { reportID = value; } }
        public string Barangay { get { return barangay; } set { barangay = value; } }
        public int Prioritylevel { get { return prioritylevel; } set { prioritylevel = value; } }
        public string Street_purok { get { return street_purok; } set { street_purok = value; } }
        public string Status { get { return status; } set { status = value; } }

        public abstract void CalculatePriorityLevel();


        public Reports(string barangay, string street_purok)
        {
            ReportID = "BRPT-" + Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
            datefiled = DateTime.Now;

            Barangay = barangay;
            Street_purok = street_purok;
            Status = "Pending";

        }
        public void ShowReceipt(string type)
        {
            string border = new string('─', 44);
            int p = Math.Clamp(Prioritylevel, 0, 10);
            string level = p >= 8 ? "High" : p >= 5 ? "Medium" : "Low";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nAssessment complete.");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("┌" + border + "┐");
            Console.WriteLine("│" + "    REPORT SUBMITTED".PadRight(44) + "│");
            Console.WriteLine("├" + border + "┤");
            Console.WriteLine("│" + $"  Report ID :  {ReportID}".PadRight(44) + "│");
            Console.WriteLine("│" + $"  Type      :  {type}".PadRight(44) + "│");
            Console.WriteLine("│" + $"  Location  :  {Street_purok}, {Barangay}".PadRight(44) + "│");
            Console.WriteLine("│" + $"  Priority  :  {p}  ({level})".PadRight(44) + "│");
            Console.WriteLine("│" + $"  Status    :  {Status}".PadRight(44) + "│");
            Console.WriteLine("└" + border + "┘");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"Rest assured your concern regarding '{type}' in Purok {Street_purok}, barangay {Barangay}\nwill be thoroughly investegated and fully addressed!");
            Console.WriteLine("----------- Thank you! -----------");
            Console.ResetColor();
            Console.WriteLine("\n        Press Enter to return to menu");
            Console.ReadLine();

        }


    }
    class ReportManager
    {
        //SAVE,SEARCH,SORT
        public bool SaveReport(Reports report, string category, string username)
        {
            string filePath = "AllReports/Reports.txt";
            string citizenfile = "UserReport/" + username.ToLower() + "_reports.txt";
            string reportData = $"{report.ReportID}|{category}|{username}|{report.Barangay}|{report.Street_purok}|{report.Status}|{report.Prioritylevel}|{DateTime.Now:yyyy-MM-dd hh:mm tt}";

            try
            {
                File.AppendAllText(filePath, reportData + Environment.NewLine);
                File.AppendAllText(citizenfile, reportData + Environment.NewLine);
                return true;
            }
            catch (Exception ex) 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nReport was not saved completely");
                Console.ReadLine();
                Console.ResetColor();
                return false;
            }
        }
        public void LoadAll(bool active = false, string role = "", string barangay = "")
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                Console.WriteLine("No reports yet.");
                return;
            }

            bool all = false;

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }

                if (active && p[5] == "Resolved") //status (p[5]) is “Resolved” are skipped,
                {
                    continue;
                }

                if (role == "barangay" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue; // not this barangay's report
                }

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write($"* | {p[0],-9} | {p[1],-15} | {p[4] + ", " + p[3],-28} | ");

                switch (p[5])
                {
                    case "Pending":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case "In Progress":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    case "Resolved":
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                }
                Console.Write($"{p[5],-12}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write(" | Priority: ");

                int priority = 0;
                int.TryParse(p[6], out priority);

                if (priority <= 3)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (priority <= 6)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                Console.Write($"{p[6],-5}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($" | {p[7],-10}");

                Console.ResetColor();
                all = true;
            }

            if (!all)
            {
                Console.WriteLine("No reports yet.");
            }
        }
        public void FindReport(string ReportID, string role = "", string barangay = "")
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                Console.WriteLine("No reports yet.");
                return;
            }


            bool Reportfound = false;

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }

                if (p[0] != ReportID)
                {
                    continue;
                }

                if (role == "barangay" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue;          // right ID, but not this barangay's report
                }

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write($"* | {p[0],-9} | {p[1],-15} | {p[4] + ", " + p[3],-28} | ");

                switch (p[5])
                {
                    case "Pending":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case "In Progress":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    case "Resolved":
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                }
                Console.Write($"{p[5],-12}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write(" | Priority: ");

                int priority = 0;
                int.TryParse(p[6], out priority);

                if (priority <= 3)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (priority <= 6)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                Console.Write($"{p[6],-5}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($" | {p[7],-10}");

                Console.ResetColor();

                Reportfound = true;
                break;
            }

            if (!Reportfound)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Report not found.");
                Console.ResetColor();
            }
        }
        public void FindByBarangay(string barangay)
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                Console.WriteLine("No reports yet.");
                return;
            }

            bool barangayfound = false;

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }

                if (p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write($"* | {p[0],-9} | {p[1],-15} | {p[4] + ", " + p[3],-28} | ");

                    switch (p[5])
                    {
                        case "Pending":
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                        case "In Progress":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        case "Resolved":
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                    }
                    Console.Write($"{p[5],-12}");

                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write(" | Priority: ");

                    int priority = 0;

                    int.TryParse(p[6], out priority);

                    if (priority <= 3)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else if (priority <= 6)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    Console.Write($"{p[6],-5}");

                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine($" | {p[7],-10}");

                    Console.ResetColor();

                    barangayfound = true;
                }
            }

            if (!barangayfound)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"                           ------------ No reports found in barangay {barangay.ToUpper()} ------------");
                Console.ResetColor();
            }
        }
        public void GetUserReports(string username)
        {
            string file = "UserReport/" + username.ToLower() + "_reports.txt";

            if (!File.Exists(file))
            {
                Console.WriteLine("No reports yet.");
                return;
            }

            string[] lines = File.ReadAllLines(file);
            bool userreports = false;

            foreach (string line in lines)
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write($"* | {p[0],-9} | {p[1],-15} | {p[4] + ", " + p[3],-28} | ");

                switch (p[5])
                {
                    case "Pending":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case "In Progress":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    case "Resolved":
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                }
                Console.Write($"{p[5],-12}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write(" | Priority: ");

                int priority = 0;
                int.TryParse(p[6], out priority);

                if (priority <= 3)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (priority <= 6)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                Console.Write($"{p[6],-5}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($" | {p[7],-10}");

                Console.ResetColor();
                userreports = true;
            }
            if (!userreports)
            {
                Console.WriteLine("No reports yet.");
            }
        }
        public void GetReportsPriority(bool active = false, string role = "", string barangay = "")
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                Console.WriteLine("No reports yet.");
                return;
            }

            List<string[]> reports = new List<string[]>();

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }
                if (active && p[5] == "Resolved") //skips resolved status
                {
                    continue;
                }
                if (role == "barangay" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                reports.Add(p);
            }

            //sort priority
            for (int i = 0; i < reports.Count - 1; i++)
            {
                for (int j = 0; j < reports.Count - 1 - i; j++)
                {
                    int.TryParse(reports[j][6], out int left);
                    int.TryParse(reports[j + 1][6], out int right);

                    if (left < right)                 // wrong order, swap them
                    {
                        string[] temp = reports[j];
                        reports[j] = reports[j + 1];
                        reports[j + 1] = temp;
                    }
                }
            }


            if (reports.Count == 0)
            {
                Console.WriteLine("No reports yet.");
                return;
            }

            foreach (string[] p in reports)
            {

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write($"* | {p[0],-9} | {p[1],-15} | {p[4] + ", " + p[3],-28} | ");

                switch (p[5])
                {
                    case "Pending":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case "In Progress":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    case "Resolved":
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                }
                Console.Write($"{p[5],-12}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write(" | Priority: ");

                int priority = 0;
                int.TryParse(p[6], out priority);

                if (priority <= 3)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (priority <= 6)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                Console.Write($"{p[6],-5}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($" | {p[7],-10}");

                Console.ResetColor();
            }
        }
        public void SortbyStatus(string status, string role = "", string barangay = "")
        {
            string file = "AllReports/Reports.txt";

            if (!File.Exists(file))
            {
                Console.WriteLine("No Reports Found!");
                return;
            }

            List<string[]> reports = new List<string[]>();

            foreach (string line in File.ReadAllLines(file))
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }

                if (!p[5].Equals(status, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (role == "barangay" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                reports.Add(p);
            }

            //Nothing found
            if (reports.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(role == "barangay"
                    ? $"No {status} reports found in {barangay}."
                    : $"No {status} reports found.");
                Console.ResetColor();
                return;
            }

            //Sort by priority
            for (int i = 0; i < reports.Count - 1; i++)
            {
                for (int j = 0; j < reports.Count - 1 - i; j++)
                {
                    int left = 0;
                    int right = 0;
                    int.TryParse(reports[j][6], out left);
                    int.TryParse(reports[j + 1][6], out right);

                    if (left < right)
                    {
                        string[] temp = reports[j];
                        reports[j] = reports[j + 1];
                        reports[j + 1] = temp;
                    }
                }
            }
            //Print
            foreach (string[] p in reports)
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write($"* | {p[0],-9} | {p[1],-15} | {p[4] + ", " + p[3],-28} | ");

                switch (p[5])
                {
                    case "Pending":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case "In Progress":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    case "Resolved":
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                }
                Console.Write($"{p[5],-12}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write(" | Priority: ");

                int priority = 0;
                int.TryParse(p[6], out priority);

                if (priority <= 3)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (priority <= 6)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                Console.Write($"{p[6],-5}");

                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($" | {p[7],-10}");

                Console.ResetColor();
            }
        }

        //FOR UPDATING REPORTS
        public bool UpdateStatus(string reportId, string UpdatedStatus)
        {
            //Change it in the master file, also tells identify who owns the report
            string oldStatus;
            string owner = ChangeStatus("AllReports/Reports.txt", reportId, UpdatedStatus, out oldStatus);

            if (owner == "")
            {
                return false;      //ID not found
            }

            //Change it in the owner's own file
            string ignore;

            ChangeStatus("UserReport/" + owner.ToLower() + "_reports.txt", reportId, UpdatedStatus, out ignore);
            if (oldStatus != UpdatedStatus)    // only notify if the status really changed
            {
                AddNotification(owner, reportId, oldStatus, UpdatedStatus);
            }
            
            return true;

        }
        private string ChangeStatus(string file, string reportId, string UpdatedStatus, out string oldStatus)
        { 
            //Changes the status of one report in one file.
            //Returns the owner's username, or "" if the report was not found.
            oldStatus = "";
            try
            {
                if (!File.Exists(file))
                {
                    return "";
                }

                string[] lines = File.ReadAllLines(file);
                string owner = "";

                for (int i = 0; i < lines.Length; i++)
                {
                    string[] p = lines[i].Split('|');

                    if (p.Length >= 8 && p[0].Equals(reportId, StringComparison.OrdinalIgnoreCase))
                    {
                        owner = p[2];
                        oldStatus = p[5]; 
                        p[5] = UpdatedStatus;  //[5] status
                        lines[i] = string.Join("|", p); //rejoin together
                    }
                }

                if (owner != "")
                {
                    File.WriteAllLines(file, lines);
                }
                return owner;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nCannot update status: " + ex.Message);
                Console.ReadLine();
                Console.ResetColor();
                return "";
            }
        }
        public bool ReportExists(string id, string role = "", string barangay = "")
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                return false;
            }

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length < 8 || p[0] != id)
                {
                    continue;
                }

                if (role == "barangay" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue;          
                }

                return true;
            }

            return false;
        }
        //FOR DELETING REPORTS
        public bool Delete(string reportId, string role = null)
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                return false;
            }

            //Find the owner by username
            string owner = "";
            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length >= 8 && p[0].Equals(reportId, StringComparison.OrdinalIgnoreCase))
                {
                    owner = p[2];
                    break;
                }
            }

            if (owner == "")
            {
                return false; //ID not found
            }

            if (role != null && !owner.Equals(role, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            //Remove it from both files
            RemoveLine("AllReports/Reports.txt", reportId);
            RemoveLine("UserReport/" + owner.ToLower() + "_reports.txt", reportId);
            return true;
        }
        private void RemoveLine(string file, string reportId)
        {
            if (!File.Exists(file))
            {
                return;
            }

            List<string> lines = new List<string>(File.ReadAllLines(file));

            lines.RemoveAll(l => l.StartsWith(reportId + "|", StringComparison.OrdinalIgnoreCase));

            File.WriteAllLines(file, lines);
        }

        //FOR COUNTING DISPLAY
        public int CountActive(string barangay = "")
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                return 0;
            }

            int count = 0;

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');

                if (p.Length < 8)
                {
                    continue;
                }

                if (p[5] == "Resolved")
                {
                    continue;
                }

                if (barangay != "" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                count++;
            }

            return count;
        }
        public int CountByStatus(string status, string username)
        {
            string file = "UserReport/" + username.ToLower() + "_reports.txt";

            if (!File.Exists(file))
            {
                return 0;
            }

            int count = 0;
            foreach (string line in File.ReadAllLines(file))
            {
                string[] p = line.Split('|');
                if (p.Length >= 8 && p[5] == status)
                {
                    count++;
                }
            }

            return count;
        }
        public int CountResolved(string barangay = "")
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                return 0;
            }

            int count = 0;

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }

                if (p[5] != "Resolved")
                {
                    continue; 
                }
                if (barangay != "" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                count++;

            }

            return count;
        }
        public int CountCrit(string barangay = "")
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                return 0;
            }
            int count = 0;
            int priority = 0;

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }

                if (p[5] == "Resolved")
                {
                    continue;
                }

                if (barangay != "" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
               
                if (int.TryParse(p[6], out priority) && priority >= 6)
                {
                    count++;
                }
              
            }
            return count;
        }

        //FOR ADMIN MONITORING
        private bool PrintRow(string label, string period, string barangay, bool hideEmpty = false)
        {
            int total = 0, pending = 0, inProgress = 0, resolved = 0;

            foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
            {
                string[] p = line.Split('|');
                if (p.Length < 8)
                {
                    continue;
                }

                if (!p[7].StartsWith(period))
                {
                    continue;
                }

                if (barangay != "" && !p[3].Equals(barangay, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                total++;

                if (p[5] == "Pending")
                {
                    pending++;
                }
                else if (p[5] == "In Progress")
                {
                    inProgress++;
                }
                else if (p[5] == "Resolved")
                {
                    resolved++;
                }
            }

            if (total == 0 && hideEmpty)
            {
                return false;
            }

            int progressRate;
            if (total == 0)
            {
                progressRate = 0;
            }
            else
            {
                progressRate = (resolved * 100) / total;
            }

            Console.WriteLine($"  {label,-18}{total,7}{pending,10}{inProgress,10}{resolved,10}{progressRate,15}%");
            //Console.WriteLine("  " + new string('_', 55));
            return true;
        }
        public void ShowMonitoring(string period, string barangayFilter = "")
        {
            if (!File.Exists("AllReports/Reports.txt"))
            {
                Console.WriteLine("  No reports yet.");
                return;
            }

            Console.Write($"  {"",-18}{"TOTAL",7}");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"  {"PENDING",10}");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"  {"IN PROG.",10}");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.Write($"  {"RESOLVED",10}"); 
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write($"  {"PROGRESS RATE",10}\n");
            //Console.WriteLine("  " + new string('─', 55));
            Console.ResetColor();

            //One barangay only
            if (barangayFilter != "")
            {
                if (!PrintRow(barangayFilter.ToUpper(), period, barangayFilter, true))
                {
                    Console.WriteLine($"  No reports in {barangayFilter} for this period.");
                }
                return;
            }

            //Overall row
            PrintRow("ALL BARANGAYS", period, "");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  " + new string('─', 75));
            
            Console.ResetColor();

            //One row per barangay, only those that have reports
            bool any = false;

            if (File.Exists("Barangays.txt"))
            {
                foreach (string b in File.ReadAllLines("Barangays.txt"))
                {
                    if (b.Trim() != "" && PrintRow(b.Trim(), period, b.Trim(), true))
                    {
                        any = true;
                    }
                }
            }

            if (!any)
            {
                Console.WriteLine("  No barangay has reports for this period.");
            }
        }
        public void ShowBarangayChart(string period = "")
        {
            if (!File.Exists("Barangays.txt") || !File.Exists("AllReports/Reports.txt"))
            {
                Console.WriteLine("No data found.");
                return;
            }

            var chart = new BarChart()
                .Width(60)
                .Label("[bold yellow]\nReports per Barangay\n[/]")
                .CenterLabel();

            foreach (string b in File.ReadAllLines("Barangays.txt"))
            {
                string name = b.Trim();

                if (name == "")
                {
                    continue;
                }

                int count = 0;
                foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
                {
                    string[] p = line.Split('|');
                    if (p.Length < 8)
                    {
                        continue;
                    }
                    if (!p[7].StartsWith(period))
                    {
                        continue;
                    }
                    if (!p[3].Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    count++;
                }

                if (count > 0)
                {
                    chart.AddItem(name, count, Spectre.Console.Color.Gray70);
                }
            }

            if (chart.Data.Count == 0)
            {
                return;
            }
            AnsiConsole.Write(chart);
        }
        public void RankBarangays(string period)
        {
            if (!File.Exists("Barangays.txt") || !File.Exists("AllReports/Reports.txt"))
            {
                Console.WriteLine("No data found.");
                return;
            }

            List<(string name, int total, int resolved)> results = new List<(string, int, int)>();

            foreach (string b in File.ReadAllLines("Barangays.txt"))
            {
                string name = b.Trim();
                if (name == "")
                {
                    continue;
                }

                int total = 0;
                int resolved = 0;

                foreach (string line in File.ReadAllLines("AllReports/Reports.txt"))
                {
                    string[] p = line.Split('|');
                    if (p.Length < 8)
                    {
                        continue;
                    }
                    if (!p[7].StartsWith(period))
                    {
                        continue;
                    }
                    if (!p[3].Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    total++;
                    if (p[5] == "Resolved")
                    {
                        resolved++;
                    }
                }

                if (total > 0)
                {
                    results.Add((name, total, resolved));
                }
            }

            if (results.Count == 0)
            {
                Console.WriteLine("No reports found for this period.");
                return;
            }

            Console.Write($"  {"BARANGAY",-18}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"  {"TOTAL",7}");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write($"  {"RESOLUTION RATE",18}\n");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  " + new string('─', 45));
            Console.ResetColor();

            foreach (var r in results.OrderByDescending(x => x.total))
            {
                double rate = r.resolved * 100 / r.total;

                Console.WriteLine($"  {r.name,-18}{r.total,7}{rate,15}%");
            }
        }

        //FOR NOTIFICATIONS
        private void AddNotification(string username, string reportId, string oldStatus, string newStatus)
        {
            // ReportID|OldStatus|NewStatus|Date|Read (0 = unread, 1 = read)
            string line = $"{reportId}|{oldStatus}|{newStatus}|{DateTime.Now:yyyy-MM-dd hh:mm tt}|0";
            File.AppendAllText("Notifications/" + username.ToLower() + "_notifications.txt", line + Environment.NewLine);
        }
        public int CountUnread(string username)
        {
            string file = "Notifications/" + username.ToLower() + "_notifications.txt";
            if (!File.Exists(file))
            {
                return 0;
            }

            int count = 0;
            foreach (string line in File.ReadAllLines(file))
            {
                string[] p = line.Split('|');
                if (p.Length >= 5 && p[4] == "0")
                {
                    count++;
                }
            }
            return count;
        }
        private ConsoleColor StatusColor(string status)
        {
            if (status == "Resolved") return ConsoleColor.Green;
            if (status == "In Progress") return ConsoleColor.Cyan;
            return ConsoleColor.Yellow;
        }
        public void ShowNotifications(string username)
        {
            string file = "Notifications/" + username.ToLower() + "_notifications.txt";

            if (!File.Exists(file))
            {
                Console.WriteLine("  No notifications yet.");
                return;
            }

            List<string> lines = new List<string>(File.ReadAllLines(file));

            bool anyDisplayed = false;
            bool anyUpdated = false;

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Spectre.Console.Color.Grey)
                .AddColumn(new TableColumn("[bold]State[/]").Centered())
                .AddColumn(new TableColumn("[bold]Report ID[/]"))
                .AddColumn(new TableColumn("[bold]Status Change[/]"))
                .AddColumn(new TableColumn("[bold]Date & Time[/]"));

            // Display newest notifications first 
            //start at the last item
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                string[] p = lines[i].Split('|');
                if (p.Length < 5)
                {
                    continue;
                }

                bool isNew = p[4] == "0";

                string state = "[grey]Read[/]";            

                if (p[4] == "0")        // unread
                {
                    state = "[bold yellow]* NEW[/]";
                }

                string id = Markup.Escape(p[0]);
                string reportid = $"[silver]{id}[/]";     // default: already read

                if (isNew)
                {
                    reportid = $"[bold white]Report {id}[/]";    // unread
                }

                string status = $"[{StatusColor(p[1])}]{Markup.Escape(p[1])}[/] [grey]->[/] [{StatusColor(p[2])}]{Markup.Escape(p[2])}[/]";

                string date = $"[grey]{Markup.Escape(p[3])}[/]";

                table.AddRow(state, reportid, status, date);
                
                if (isNew)
                {
                    p[4] = "1"; // Mark as read
                    lines[i] = string.Join("|", p);
                    anyUpdated = true;
                }

                anyDisplayed = true;
            }

            if (!anyDisplayed)
            {
                AnsiConsole.MarkupLine("[grey]No notifications yet.[/]");
                return;
            }

            AnsiConsole.Write(table);

            if (anyUpdated)
            {
                File.WriteAllLines(file, lines);
            }
        }

    }
    class Flooding : Reports
    {
        private string waterdepth;
        public string WaterDepth { get { return waterdepth; } set { waterdepth = value; } }



        public Flooding(string barangay, string street_purok) : base(barangay, street_purok)
        {
            bool flood = true;
            while (flood)
            {
                //additional questions
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Step 3/3  ████████████  Report Details");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║                REPORT TYPE: 'Flooding'               ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("┌──────────────────────────────────────────────────────┐");
                Console.WriteLine("                    Report Details                      ");
                Console.WriteLine("└──────────────────────────────────────────────────────┘");
                Console.WriteLine("----------------- Flooding Assessment ------------------");
                Console.ResetColor();
                Console.WriteLine("1. How deep is the flood water?");
                Console.WriteLine("-> [1] Ankle-deep");
                Console.WriteLine("-> [2] Knee-deep");
                Console.WriteLine("-> [3] Waist-deep or higher\n");
                Console.Write("-> [0] ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Back");
                Console.ResetColor();
                Console.Write("Enter: ");
                string depthChoice = Console.ReadLine();


                //priority level based on the assessment
                switch (depthChoice)
                {
                    case "1":
                        WaterDepth = "Ankle-deep";
                        flood = false;
                        break;
                    case "2":
                        WaterDepth = "Knee-deep";
                        flood = false;
                        break;
                    case "3":
                        WaterDepth = "Waist-deep or higher";
                        flood = false;
                        break;
                    case "0":
                        Goback = true;
                        flood = false;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        break;
                }

            }
        }
        public override void CalculatePriorityLevel()
        {
            if (waterdepth == "Ankle-deep")
            {
                this.Prioritylevel = 4;
            }
            else if (waterdepth == "Knee-deep")
            {
                this.Prioritylevel = 6;
            }
            else if (waterdepth == "Waist-deep or higher")
            {
                this.Prioritylevel = 8;
            }

            
        }


    }
    class Obstruction : Reports
    {
        string obs;
        string obs1;
        string obs2;

        public Obstruction(string barangay, string street_purok) : base(barangay, street_purok)
        {
            int AssessmentSteps = 1;

            while (AssessmentSteps <= 3)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Step 3/3  ████████████  Report Details");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║              REPORT TYPE: 'Obstruction'              ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("┌──────────────────────────────────────────────────────┐");
                Console.WriteLine("                    Report Details                      ");
                Console.WriteLine("└──────────────────────────────────────────────────────┘");
                Console.WriteLine($"-------------- Obstruction Assessment #{AssessmentSteps} --------------");
                Console.ResetColor();

                if (AssessmentSteps == 1)
                {
                    Console.WriteLine("1. What is blocking the road?");
                    Console.WriteLine("-> [1] Vehicles\n-> [2] Tree\n-> [3] Construction Materials\n-> [4] Power Lines/Debris\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();
                    Console.Write("Enter: ");
                    obs = Console.ReadLine();

                    if (obs == "1" || obs == "2" || obs == "3" || obs == "4")
                    {
                        AssessmentSteps++;
                    }
                    else if (obs == "0")
                    {
                        Goback = true;
                        return;
                    }

                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;
                    }
                }

                else if (AssessmentSteps == 2)
                {
                    Console.WriteLine("2. How Large/Big is the Obstruction?");
                    Console.WriteLine("-> [1) Small\n-> [2] Blocks half the road\n-> [3] Blocks the entire road\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();
                    Console.Write("Enter: ");
                    obs1 = Console.ReadLine();

                    if (obs1 == "1" || obs1 == "2" || obs1 == "3")
                    {
                        AssessmentSteps++;

                    }
                    else if (obs1 == "0")
                    {
                        AssessmentSteps--;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;

                    }
                }
                else if (AssessmentSteps == 3)
                {
                    Console.WriteLine("3. Is it Causing Traffic?");
                    Console.WriteLine("-> [1) Yes\n-> [2] No\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();

                    Console.Write("Enter: ");
                    obs2 = Console.ReadLine();
                    if (obs2 == "1" || obs2 == "2")
                    {
                        break;
                    }
                    else if (obs2 == "0")
                    {
                        AssessmentSteps--;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;

                    }
                }
            }
        }
        int priority = 0;
        public override void CalculatePriorityLevel()
        {
            switch (obs)
            {
                case "1":
                    priority += 2;
                    break;
                case "2":
                    priority += 2;
                    break;
                case "3":
                    priority += 3;
                    break;
                case "4":
                    priority += 3;
                    break;
            }

            switch (obs1)
            {
                case "1":
                    priority += 2;
                    break;
                case "2":
                    priority += 3;
                    break;
                case "3":
                    priority += 4;
                    break;

            }

            switch (obs2)
            {
                case "1":
                    priority += 2;
                    break;
                case "2":
                    priority += 1;
                    break;

            }

            this.Prioritylevel = priority;

           
        }



    }
    class Potholes : Reports
    {
        string depth;
        string size;
        string traffic;


        public Potholes(string barangay, string street_purok) : base(barangay, street_purok)
        {
            int AssessmentSteps = 1;

            while (AssessmentSteps <= 3)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Step 3/3  ████████████  Report Details");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║                REPORT TYPE: 'Potholes'               ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("┌──────────────────────────────────────────────────────┐");
                Console.WriteLine("                    Report Details                      ");
                Console.WriteLine("└──────────────────────────────────────────────────────┘");
                Console.WriteLine($"--------------- Potholes Assessment #{AssessmentSteps} -----------------");
                Console.ResetColor();

                if (AssessmentSteps == 1)
                {
                    Console.WriteLine("1. How deep is the pothole (estimate)?");
                    Console.WriteLine("-> [1] Shallow\n-> [2] Moderate\n-> [3] Severe\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();
                    Console.Write("Enter: ");
                    depth = Console.ReadLine();

                    if (depth == "1" || depth == "2" || depth == "3")
                    {
                        AssessmentSteps++;
                    }
                    else if (depth == "0")
                    {
                        Goback = true;
                        return;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;
                    }
                }
                else if (AssessmentSteps == 2)
                {
                    Console.WriteLine("2. How big is the Pothole?");
                    Console.WriteLine("-> [1] Small\n-> [2] Moderate (covers half the road)\n-> [3] Large (covers the entire road)\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();
                    Console.Write("Enter: ");
                    size = Console.ReadLine();

                    if (size == "1" || size == "2" || size == "3")
                    {
                        AssessmentSteps++;
                    }
                    else if (size == "0")
                    {
                        AssessmentSteps--;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;
                    }

                }
                else if (AssessmentSteps == 3)
                {
                    Console.WriteLine("3. Is is causing traffic/accident?");
                    Console.WriteLine("-> [1] Yes\n-> [2] No\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();
                    Console.Write("Enter: ");
                    traffic = Console.ReadLine();

                    if (traffic == "1" || traffic == "2")
                    {
                        break;
                    }
                    else if (traffic == "0")
                    {
                        AssessmentSteps--;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;
                    }

                }
            }

        }
        int priority = 0;
        public override void CalculatePriorityLevel()
        {
            switch (depth)
            {
                case "1":
                    priority += 1;
                    break;
                case "2":
                    priority += 2;
                    break;
                case "3":
                    priority += 3;
                    break;

            }

            switch (size)
            {
                case "1":
                    priority += 1;
                    break;
                case "2":
                    priority += 2;
                    break;
                case "3":
                    priority += 3;
                    break;

            }

            switch (traffic)
            {
                case "1":
                    priority += 2;
                    break;
                case "2":
                    priority += 1;
                    break;


            }

            this.Prioritylevel = priority;


        }

    }
    class HangingWires : Reports
    {
        string wireHeight;
        string wirePosition;
        string wireCondition;

        int priority = 0;
        public override void CalculatePriorityLevel()
        {
            switch (wireHeight)
            {
                case "1":
                    priority += 3;
                    break;
                case "2":
                    priority += 2;
                    break;
                case "3":
                    priority += 1;
                    break;

            }

            switch (wirePosition)
            {
                case "1":
                    priority += 2;
                    break;
                case "2":
                    priority += 1;
                    break;

            }

            switch (wireCondition)
            {
                case "1":
                    priority += 3;
                    break;
                case "2":
                    priority += 1;
                    break;

            }

            this.Prioritylevel = priority;

        }
        public HangingWires(string barangay, string street_purok) : base(barangay, street_purok)
        {
            int AssessmentSteps = 1;

            while (AssessmentSteps <= 3)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Step 3/3  ████████████  Report Details");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║              REPORT TYPE: 'Hanging Wires'            ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("┌──────────────────────────────────────────────────────┐");
                Console.WriteLine("                    Report Details                      ");
                Console.WriteLine("└──────────────────────────────────────────────────────┘");
                Console.WriteLine($"------------- Hanging wires Assessment #{AssessmentSteps} --------------");
                Console.ResetColor();


                if (AssessmentSteps == 1)
                {
                    Console.WriteLine("1. How High is the wire from the ground?");
                    Console.WriteLine("-> [1] Suspended on the ground\n-> [2] slightly above the head\n-> [3] High\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();
                    Console.Write("Enter: ");
                    wireHeight = Console.ReadLine();

                    if (wireHeight == "1" || wireHeight == "2" || wireHeight == "3")
                    {
                        AssessmentSteps++;

                    }
                    else if (wireHeight == "0")
                    {
                        Goback = true;
                        return;
                    }

                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;
                    }
                }
                else if (AssessmentSteps == 2)
                {
                    Console.WriteLine("2. Is the wire entangled in trees or poles?");
                    Console.WriteLine("-> [1] Yes\n-> [2] No\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();
                    Console.Write("Enter: ");
                    wirePosition = Console.ReadLine();

                    if (wirePosition == "1" || wirePosition == "2")
                    {
                        AssessmentSteps++;
                    }
                    else if (wirePosition == "0")
                    {
                        AssessmentSteps--;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;
                    }
                }
                else if (AssessmentSteps == 3)
                {
                    Console.WriteLine("3. Are there any Sparks or Smoke visible?");
                    Console.WriteLine("-> [1] Yes\n-> [2] No\n");
                    Console.Write("-> [0] ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Back");
                    Console.ResetColor();
                    Console.Write("Enter: ");
                    wireCondition = Console.ReadLine();

                    if (wireCondition == "1" || wireCondition == "2")
                    {
                        break;
                    }
                    else if (wireCondition == "0")
                    {
                        AssessmentSteps--;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ReadLine();
                        Console.ResetColor();
                        continue;
                    }


                }

            }
        }

    }
    class StreetLights : Reports
    {
        string lightStatus;
        string LightsCount;
        string LightInstalled;


        int priority = 0;
        public override void CalculatePriorityLevel()
        {
            switch (LightInstalled)
            {
                case "1":
                    priority += 2;
                    break;
                case "2":
                    priority += 8;
                    break;


            }

            switch (lightStatus)
            {
                case "1":
                    priority -= 2;
                    break;
                case "2":
                    priority += 2;
                    break;

            }

            switch (LightsCount)
            {
                case "1":
                    priority += 2;
                    break;
                case "2":
                    priority += 3;
                    break;
                case "3":
                    priority += 4;
                    break;

            }

            this.Prioritylevel = priority;

         
        }


        public StreetLights(string barangay, string street_purok) : base(barangay, street_purok)
        {
            bool lights = true;
            bool lightinstalled = false;
            bool lightsworking = true;

            while (lights)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Step 3/3  ████████████  Report Details");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                Console.WriteLine("║               REPORT TYPE: 'StreetLights'            ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("┌──────────────────────────────────────────────────────┐");
                Console.WriteLine("                    Report Details                      ");
                Console.WriteLine("└──────────────────────────────────────────────────────┘");
                Console.WriteLine("-------------- StreetLights Assessment #1 --------------");
                Console.ResetColor();
                Console.WriteLine("1. Are there streetlIghts in your area?");
                Console.WriteLine("-> [1] Yes\n-> [2] No");
                Console.Write("Enter: ");
                LightInstalled = Console.ReadLine();

                if (LightInstalled == "1")
                {
                    lightsworking = true;
                    while (lightsworking)
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine("Step 3/3  ████████████  Report Details");
                        Console.ResetColor();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                        Console.WriteLine("║               REPORT TYPE: 'StreetLights'            ║");
                        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                        Console.ResetColor();
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("┌──────────────────────────────────────────────────────┐");
                        Console.WriteLine("                    Report Details                      ");
                        Console.WriteLine("└──────────────────────────────────────────────────────┘");
                        Console.WriteLine("-------------- StreetLights Assessment #2 --------------");
                        Console.ResetColor();
                        Console.WriteLine("2. Are the streetlights on this road working at night?");
                        Console.WriteLine("-> [1] Yes\n-> [2] No");
                        Console.Write("Enter: ");
                        lightStatus = Console.ReadLine();

                        if (lightStatus == "1")
                        {
                            lights = false;
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine("\nYour concern seems fine.");
                            Console.ResetColor();

                            break;

                        }
                        else if (lightStatus == "2")
                        {

                            while (true)
                            {
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                                Console.WriteLine("Step 3/3  ████████████  Report Details");
                                Console.ResetColor();
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("╔══════════════════════════════════════════════════════╗");
                                Console.WriteLine("║               REPORT TYPE: 'StreetLights'            ║");
                                Console.WriteLine("╚══════════════════════════════════════════════════════╝");
                                Console.ResetColor();
                                Console.ForegroundColor = ConsoleColor.DarkCyan;
                                Console.WriteLine("┌──────────────────────────────────────────────────────┐");
                                Console.WriteLine("                    Report Details                      ");
                                Console.WriteLine("└──────────────────────────────────────────────────────┘");
                                Console.WriteLine("-------------- StreetLights Assessment #3 --------------");
                                Console.ResetColor();
                                Console.WriteLine("3. On Estimate How many streetlights went off?");
                                Console.WriteLine("-> [1] 5-10 streetlights\n-> [2] 10-20 streetlights\n-> [3] more than 20 streetlights");
                                Console.Write("Enter: ");
                                LightsCount = Console.ReadLine();

                                if (LightsCount == "1" || LightsCount == "2" || LightsCount == "3")
                                {
                                    lights = false;
                                    lightsworking = false;
                                    break;

                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Invalid choice!");
                                    Console.ReadLine();
                                    Console.ResetColor();
                                    continue;
                                }

                            }


                        }

                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid choice!");
                            Console.ReadLine();
                            Console.ResetColor();
                            continue;
                        }

                    }



                }
                else if (LightInstalled == "2")
                {

                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine("\nA team will go to your area and investigate for proper streetlights installation");

                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid choice!");
                    Console.ReadLine();
                    Console.ResetColor();
                    continue;
                }

            }


        }






    }



}
















