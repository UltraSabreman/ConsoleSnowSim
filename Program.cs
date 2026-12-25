using System;
using System.Collections.Generic;
using System.Text;

//TODO: Make snow piles multi-layer
//TODO: Make some static variables to eliminate the "magic numbers" throughout the code. 
//TODO: Cleanup Code
//TODO: More efficent drawing?
    // Write all flakes and piles to string, then write string. 

namespace ConsoleSnowSim {
    class Program {
        static void Main() { 
            Console.Clear();
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;

            SnowPile pile = new();
            //List<SnowPile> piles = new();
            List<Snowflake> flakes = new();
            Random rng = new();
            Snowflake tempFlake = null;
            int maxFlakes = Console.BufferWidth;

            /*for (int i = 1; i < 6; i++){
                piles.Add(new SnowPile(i));
            }*/

            //generate 100 random flakes in layer order so the top-most layer is always "drawn" on top.
            //This is split evenly into the five layers because RNG isn't super reliable.
            for (int i = 0; i < maxFlakes; i++) {
                //tempFlake = new Snowflake(i, 0, (short)(i % 20), i%(Snowflake.FlakeModels.Length));
                var t = i % 20;
               
                tempFlake = new Snowflake(-1, -1, (short)(t), -1);
                //tempFlake.Display();

                //Hook into each flakes "reach bottom" event so we can add them to the snow pile.
                tempFlake.ReachedBottom += (o, e) => {
                    //piles[i%5].AddFlake(o as Snowflake);
                    pile.AddFlake(o as Snowflake);
                };

                flakes.Add(tempFlake);
            }

            //wind variables.
            double wind = 0;
            double maxWind = 0;
            bool spoolWind = false;
            double windSpoolFactor = 0;

            //Ticks used solely to determine when to melt snowflakes.
            int tick = 0;
            //While try loop. It's impossible to detect if the console window was resized, so it will always cause race conditions/io exceptions. 
            //Here we use the io exceptions to our advantage to resize our snow pile lists and refresh the screen.
            while (true) {     
                try {
                    //Set the buffer contents to a full blank screen.
                    string screenBuffer = "";
                    string screenLine = "";
                    for (int i = 0; i < Console.WindowWidth - 1; i++)
                        screenLine += " ";
                    screenLine += "\n";

                    for (int i = 0; i < Console.WindowHeight - 1; i++)
                        screenBuffer += screenLine;
                    
                    //if we don't have wind, have a chance to make wind
                    if (wind == 0) {
                        if (rng.Next(0, 100) == 99) {
                            maxWind = rng.Next(0, 4);
                            maxWind = rng.Next(0, 2) == 0 ? maxWind : -maxWind; //determine if it's blowing left or right
                            windSpoolFactor = 0.05;// (double)rng.Next(1, 2)/10.0; //how quickly it should spool up.
                            spoolWind = true;
                        }
                    }
                    //if we're spooling wind, use the spool factor to increase strength every tick
                    if (spoolWind) {
                        if (maxWind > 0 && wind < maxWind) {
                            wind += windSpoolFactor;
                        } else if (maxWind < 0 && wind > maxWind) {
                            wind -= windSpoolFactor;
                        } else {
                            spoolWind = false;
                        }
                        //otherwise do the opposite
                    } else if (!spoolWind) {
                        if (maxWind > 0) {
                            if (wind > 0)
                                wind -= windSpoolFactor;
                            else
                                wind = 0;
                        } else if (maxWind < 0) {
                            if (wind < 0)
                                wind += windSpoolFactor;
                            else
                                wind = 0;
                        }
                    }

                   // foreach (SnowPile pile in piles) {
                        //Melt a snow block every 10 loops. 
                        //Since it takes 4 flakes to make one block this seems to keep up fairly well on a standard console screen.
                        //Though I haven't ran this long enough to fully test it, nor do I intend to.

                        if (tick % 2 == 0)
                            pile.Melt();

                        //pile.Display(screenBuffer);
                   // }

                    foreach (var flake in flakes.ToArray()) {
                        /*double depth = Console.WindowHeight - 1;
                        foreach (SnowPile pile in piles) {
                            double tempDepth = pile.DepthAtFlake(flake);
                            if (tempDepth < depth)
                                depth = tempDepth;
                        }
                        flake.Tick(wind, depth);*/
                        flake.Tick(wind, pile.DepthAtFlake(flake));
                        flake.Display(ref screenBuffer);
                    }

                    Console.SetCursorPosition(0, 0);
                    Console.Write(screenBuffer);
                    tick++;
                    System.Threading.Thread.Sleep(50); 
                } catch (ArgumentOutOfRangeException) {
                    Console.Clear();
                    Console.CursorVisible = false;
                    //foreach (SnowPile pile in piles)
                        pile.UpdateScreenSize();
                }
            }
        }
    }
}