using System;
using System.Text;

//TODO: Make snow piles multi-layer
//TODO: Make some static variables to eliminate the "magic numbers" throughout the code. 
//TODO: Cleanup Code

namespace ConsoleSnowSim {
    class Program {
        static void Main() { 
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;

            //SnowPile pile = new();
            
            int maxFlakes = SimManager.ScreenWidth;

            //generate 100 random flakes in layer order so the top-most layer is always "drawn" on top.
            //This is split evenly into the five layers because RNG isn't super reliable.
            for (int i = 0; i < maxFlakes; i++) {
                //tempFlake = new Snowflake(i, 0, i%5, i%(Snowflake.FlakeModels.Length));
                //Snowflake tempFlake = new Snowflake(i, i%5, i%5, i%Snowflake.FlakeModels.Length);
                Snowflake tempFlake = new Snowflake(-1, -1, i%SimManager.MaxLayers, i%Snowflake.FlakeModels.Length);


                //Hook into each flakes "reach bottom" event so we can add them to the snow pile.
                /*tempFlake.ReachedBottom += (o, e) => {
                    //piles[i%5].AddFlake(o as Snowflake);
                    pile.AddFlake(o as Snowflake);
                };*/

                SimManager.AddFlake(tempFlake);
            }

  
            while (true) {     


                // foreach (SnowPile pile in piles) {
                    //Melt a snow block every 10 loops. 
                    //Since it takes 4 flakes to make one block this seems to keep up fairly well on a standard console screen.
                    //Though I haven't ran this long enough to fully test it, nor do I intend to.

                    //if (tick % 2 == 0)
                    //    pile.Melt();

                    //pile.Display(screenBuffer);
                // }

                //foreach (var flake in SimManager..ToArray()) {
                    /*double depth = Console.WindowHeight - 1;
                    foreach (SnowPile pile in piles) {
                        double tempDepth = pile.DepthAtFlake(flake);
                        if (tempDepth < depth)
                            depth = tempDepth;
                    }*/
                    //flake.Tick(wind, 1.0);
                    //flake.Tick(wind, pile.DepthAtFlake(flake));
                //}

                SimManager.Tick();
                SimManager.Display();
                //tick++;
                //System.Threading.Thread.Sleep(50); 
            }
        }
    }
}