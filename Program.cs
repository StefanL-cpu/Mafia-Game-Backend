using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mafia_game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of players (10-16): ");
            int nop = 0;
            try //POCETAK PRVOG BLOKA
            {
                nop = int.Parse(Console.ReadLine()); //nop - number of players
            }
            catch (FormatException)
            {
                bool exception1 = false; //exception sluzi za ulazak u while petlju, za ponovni unos ako je korisnik uneo str.

                if (exception1 == false)
                {
                    while (exception1 == false)
                    {
                        Console.WriteLine("You must enter number!");
                        Console.Write("Enter the number of players (10-16): ");
                        string Enop = Console.ReadLine(); //Enop - Exception nop
                        bool TF = int.TryParse(Enop, out nop); //TF - True/False.

                        if (TF == true)
                        {
                            exception1 = true;
                        }
                    }
                }
            } //KRAJ PRVOG BLOKA

            if (nop < 10 || nop > 16) //POCETAK DRUGOG BLOKA
            {
                bool nop_valid = false;

                while (nop_valid == false) //on nece uci u petlju ako je broj na pocetku validan koji je korisnik uneo.
                {
                    try
                    {
                        Console.WriteLine("Number of players is not valid! Needs to be in range 10-16.");
                        Console.Write("Enter the number of players (10-16): ");
                        nop = int.Parse(Console.ReadLine());
                    }
                    catch (FormatException)
                    {
                        bool exception2 = false;

                        if (exception2 == false)
                        {
                            while (exception2 == false)
                            {
                                Console.WriteLine("You must enter number!");
                                Console.Write("Enter the number of players (10-16): ");

                                string Enop2 = Console.ReadLine(); //Enop - Exception nop
                                bool TF2 = int.TryParse(Enop2, out nop); //TF - True/False.

                                if (TF2 == true)
                                {
                                    exception2 = true;
                                }

                            }
                        }
                    }
                    if (nop >= 10 && nop <= 16)
                    {
                        nop_valid = true;
                    }
                }
            }//KRAJ DRUGOG BLOKA

            string[] players = new string[nop]; //niz u kom se cuvaju imena igraca sto korisnik unese.

            for (int i = 0; i < nop; i++)
            {
                while (true)
                {
                    Console.WriteLine($"Enter the name for {i + 1}. player.");
                    string player_names = Console.ReadLine(); //promenljiva za cuvanje privremenog korisnickog unosa.
                    if (player_names != "")
                    {
                        players[i] = player_names;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("You need to enter the name!");
                    }
                }

            }
            for (int i = 0; i < players.Length; i++)
            {
                Console.WriteLine($"Players: {players[i]}");
            }
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
            Console.Clear();
            string[] special_roles = { "Mafia", "Mafia", "Doctor", "Princess" };
            int no_civ = nop - special_roles.Length; //no_civ je variabla za odredjivanje broja gradjana
            string[] civilians = new string[no_civ];
            string[] all_roles = new string[nop];

            for (int i = 0; i < no_civ; i++)
            {
                all_roles[i] = "Civilian";
            }
            int specialindex = 0;
            for (int i = no_civ; i < nop; i++)
            {
                all_roles[i] = special_roles[specialindex];
                specialindex++;
            }

            //Randomizacija igraca i njihovih rolova.

            Random rnd = new Random();

            for (int i = 0; i < all_roles.Length; i++)
            {
                int Random_index = rnd.Next(0, all_roles.Length);//random broj od 0 pa do length-1.
                //swapowanje
                string temp = all_roles[i];
                all_roles[i] = all_roles[Random_index];
                all_roles[Random_index] = temp;
            }

            for (int i = 0; i < nop; i++)
            {
                Console.Write($"Player: {players[i]}, press Enter to see your role.");
                Console.ReadLine();
                Console.WriteLine($"Your role is {all_roles[i]}");
                Console.Write("Press Enter to countinue.");
                Console.ReadLine();
                Console.Clear();
            }

            //provera zivota igraca

            bool[] alive = new bool[nop];

            for (int i = 0; i < alive.Length; i++)
            {
                alive[i] = true;
            }

            bool GameOver = false;
            while (!GameOver)
            { 

            Console.WriteLine("City is sleeping.");
            System.Threading.Thread.Sleep(3000); //Sluzi za pravljenje pauze nakon sto ovo istekne izvrsava se dalje linija koda.
            Console.Clear();

            //prikazivanje onima koji su mafia ko su im kolege mafie.
            Console.WriteLine("Mafia open your eyes.");
            Console.Write("Press Enter to open your eyes.");
            Console.ReadLine();

            for (int i = 0; i < players.Length; i++)
            {
                if (all_roles[i] == "Mafia" && alive[i])
                {
                    Console.WriteLine($"Player: {players[i]} is Mafia!");
                }
            }
            Console.WriteLine("To see other alive roles, press Enter.");
            Console.ReadLine();
            Console.Clear();

            for (int i = 0; i < players.Length; i++)
            {
                if (all_roles[i] == "Civilian" && alive[i])
                {
                    Console.WriteLine($"Alive is: {i}. {players[i]}");
                }
                if (all_roles[i] == "Princess" && alive[i])
                {
                    Console.WriteLine($"Alive is: {i}. {players[i]}");
                }
                if (all_roles[i] == "Doctor" && alive[i])
                {
                    Console.WriteLine($"Alive is: {i}. {players[i]}");
                }
            }
            //MAFIJA BIRA KOGA UBIJA
            int izbor_mafije = -1; // inicijalna vrednost koja nije validan index
            bool valid_input = false;

            while (!valid_input)
            {
                Console.Write("Choose the number of player to kill, shown next to the name: ");
                string unos = Console.ReadLine();

                // Pokušaj da konvertuješ u broj
                if (int.TryParse(unos, out izbor_mafije))
                {
                    // Provera da li je broj unutar opsega i da li je igrač živ
                    if (izbor_mafije >= 0 && izbor_mafije < nop && alive[izbor_mafije])
                    {
                        valid_input = true; // sve je ok, izlazimo iz petlje
                    }
                    else
                    {
                        Console.WriteLine("Invalid number or player is already dead. Try again.");
                    }
                }
                else
                {
                    Console.WriteLine("You need to enter a valid number!");
                }
            }

            // Kada petlja završi, izbor_mafije je validan index
            //Console.WriteLine($"Mafia chose to kill {players[izbor_mafije]}");
            //alive[izbor_mafije] = false; // ubijamo tog igrača
            Console.WriteLine("Mafia close your eyes.");
            Console.WriteLine("Press Enter to close your eyes.");
            Console.ReadLine();
            Console.Clear();

            //Lekar se budi i bira koga leci
            Console.WriteLine("Doctor, open your eyes.");
            Console.WriteLine("Press Enter to open your eyes.");
            Console.ReadLine();
            Console.Clear();
            Console.WriteLine("The doctor chooses whom he treats.");

            for (int i = 0; i < players.Length; i++)
            {
                if (alive[i])
                {
                    Console.WriteLine($"Alive is: {i}.{players[i]}");
                }
            }

            int izbor_lekara = -1; // inicijalna vrednost koja nije validan index
            bool valid1_input = false;

            while (!valid1_input)
            {
                Console.Write("Choose the number of player to treat, shown next to the name: ");
                string unos = Console.ReadLine();

                // Pokušaj da konvertuješ u broj
                if (int.TryParse(unos, out izbor_lekara))
                {
                    // Provera da li je broj unutar opsega i da li je igrač živ
                    if (izbor_lekara >= 0 && izbor_lekara < nop && alive[izbor_lekara])
                    {
                        valid1_input = true; // sve je ok, izlazimo iz petlje
                    }
                    else
                    {
                        Console.WriteLine("Invalid number or player is already dead. Try again.");
                    }
                }
                else
                {
                    Console.WriteLine("You need to enter a valid number!");
                }
            }

            if (izbor_mafije != izbor_lekara) //u slucaju da su doktor i mafija izabrali istog lika onda se izvrsava else a u suprotnom if.
            {
                alive[izbor_mafije] = false;
            }
            else
            {
                alive[izbor_mafije] = true;
            }
            Console.WriteLine("Doctor, close your eyes.");
            Console.WriteLine("Press Enter to close your eyes.");
            Console.ReadLine();
            Console.Clear();

            //Princeza bira koga ce da ucutka
            Console.WriteLine("Princess open your eyes.");
            Console.WriteLine("Press Enter to open your eyes.");
            Console.ReadLine();
            Console.Clear();
            Console.WriteLine("The princess chooses who to silence.");

            for (int i = 0; i < players.Length; i++)
            {
                if (alive[i])
                {
                    Console.WriteLine($"Alive is: {i}.{players[i]}");
                }
            }

            int izbor_princeze = -1; // inicijalna vrednost koja nije validan index
            bool valid2_input = false;

            while (!valid2_input)
            {
                Console.Write("Choose the number of player to silence, shown next to the name: ");
                string unos = Console.ReadLine();

                // Pokušaj da konvertuješ u broj
                if (int.TryParse(unos, out izbor_princeze))
                {
                    // Provera da li je broj unutar opsega i da li je igrač živ
                    if (izbor_princeze >= 0 && izbor_princeze < nop && alive[izbor_princeze])
                    {
                        valid2_input = true; // sve je ok, izlazimo iz petlje
                    }
                    else
                    {
                        Console.WriteLine("Invalid number or player is already dead. Try again.");
                    }
                }
                else
                {
                    Console.WriteLine("You need to enter a valid number!");
                }
            }

            Console.Clear();

            Console.WriteLine("The city is waking up.");
            System.Threading.Thread.Sleep(4000);
            Console.Clear();

            if (izbor_mafije == izbor_lekara)
            {
                Console.WriteLine($"It was an attempted murder on: {players[izbor_mafije]}");
                Console.WriteLine("");
            }
            else
            {
                Console.Write("Mafia killed: ");
                Console.WriteLine(players[izbor_mafije]);
                Console.WriteLine("");
            }

            System.Threading.Thread.Sleep(3000);

            Console.Write("The doctor was treating: ");
            Console.WriteLine(players[izbor_lekara]);
            Console.WriteLine("");

            System.Threading.Thread.Sleep(3000);

            Console.Write("The princess silented: ");
            Console.WriteLine(players[izbor_princeze]);


                // ------------------- DNEVNA FAZA -------------------
                Console.WriteLine("Day phase - Voting begins.");

                while (!GameOver)
                {
                    // Prikazi zive igrace
                    Console.WriteLine("Alive players:");
                    for (int i = 0; i < nop; i++)
                    {
                        if (alive[i])
                            Console.WriteLine($"{i}. {players[i]}");
                    }

                    // Glasanje
                    int voted_out = -1;
                    bool valid_vote = false;

                    while (!valid_vote)
                    {
                        Console.Write("Choose a player to eliminate: ");
                        string input = Console.ReadLine();
                        if (int.TryParse(input, out voted_out))
                        {
                            if (voted_out >= 0 && voted_out < nop && alive[voted_out])
                            {
                                valid_vote = true;
                            }
                            else
                            {
                                Console.WriteLine("Enter a valid number of a living player!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Enter a valid number!");
                        }
                    }

                    alive[voted_out] = false;
                    Console.WriteLine($"{players[voted_out]} was removed by vote.");
                    if (all_roles[voted_out] == "Mafia")
                        Console.WriteLine("It was a Mafia!");

                    Console.WriteLine("Press Enter to continue.");
                    Console.ReadLine();
                    Console.Clear();

                    // Provera pobednika
                    int alive_mafia = 0;
                    int alive_others = 0;
                    for (int i = 0; i < nop; i++)
                    {
                        if (alive[i])
                        {
                            if (all_roles[i] == "Mafia") alive_mafia++;
                            else alive_others++;
                        }
                    }

                    if (alive_mafia == 0)
                    {
                        Console.WriteLine("The city is defended!");
                        Console.WriteLine("Civilians won!");
                        GameOver = true;
                        break;
                    }
                    else if (alive_others == 0 || alive_mafia >= alive_others)
                    {
                        Console.WriteLine("Mafia has taken control of the city!");
                        Console.WriteLine("Mafia won!");
                        GameOver = true;
                        break;
                    }

                    // Nova noc (pozovi svoj nocni kod ovde)
                    Console.WriteLine("Night falls again...");
                    System.Threading.Thread.Sleep(2000);
                    Console.Clear();

                    // --- noćni deo (mafija, doktor, princeza) ide ovde ---
                    break;
                }

            }
        }
    }
}