using System;
using System.Collections.Generic;

//TODO: Make snow piles multi-layer
//TODO: Make some static variables to eliminate the "magic numbers" throughout the code. 
//TODO: Cleanup Code
//TODO: More efficent drawing?
// Write all flakes and piles to string, then write string. 

namespace ConsoleSnowSim {
    internal class SnowPile {
        private List<double> piles = new();
        private List<double> oldPiles;
        private readonly int pileLayer;

        /// <summary>
        /// Creates a screen-sized pile with 0 snow
        /// </summary>
        public SnowPile(int Layer=5) {
            pileLayer = Layer;
            for (int i = 0; i < Terminal.ScreenWidth - 1; i++)
                piles.Add(0);

            oldPiles = new List<double>(piles);
        }

        /// <summary>
        /// Gets the snow depth at a flakes position. Used to figure out when to stop drawing flakes.
        /// </summary>
        /// <param name="flake">The flake to check</param>
        /// <returns>Snow depth</returns>
        public double DepthAtFlake(Snowflake flake) => piles[flake.RoundXPos] + 1;

        /// <summary>
        /// "Adds" a snowflake to the pile.
        /// </summary>
        /// <param name="toAdd">Snowflake to add</param>
        public void AddFlake(Snowflake toAdd) {
            int pos = toAdd.RoundXPos;

            //The amount each flake fills up a slot is based on it's characters and the total amount of possible characters  

            //Devision by 4 is temporary untill multi-layered piles are in.
            piles[pos] += ((double)toAdd.Weight / (double)Snowflake.FlakeModels.Length) /4;

            //Roll-off code. We don't want any one pile to build like a tower, so we distribute it if it gets too tall.
            //This code also wraps around the edges of the screen like everything else.
            int lPos = pos != 0 ? pos - 1 : piles.Count - 1;
            int rPos = pos != Terminal.ScreenWidth - 2 ? pos + 1 : 0;

            while (piles[pos] - piles[lPos] > 2) {
                piles[lPos]++;
                piles[pos]--;
            }

            while (piles[pos] - piles[rPos] > 2) {
                piles[rPos]++;
                piles[pos]--;
            }
        }

        /// <summary>
        /// Melts one layer from one pile randomly. Seems to keep up fairly well with a standard terminal size
        /// </summary>
        public void Melt() {
            int ind = new Random().Next(0, piles.Count);

            if (piles[ind] > 1)
                piles[ind]--;
        }

        /// <summary>
        /// Displays the snow layer.
        /// </summary>
        public void Display(string buffer) {
            int xPos = 0;
            Console.ForegroundColor = ConsoleColor.White;

            foreach (double pile in piles) {
                //Fully erase the pile if it changed, ie was rolled-over
                if (pile < oldPiles[xPos])
                    DrawPile(xPos, true);

                //(Re)draw the pile of fully filled snow blocks (^1 == last array element)
                int y = DrawPile(xPos);


                DrawSmoothingLayer(y, xPos);

                xPos++;
            }
            //Update the old pile list for comparisons. 
            oldPiles = new List<double>(piles);
        }

        /// <summary>
        /// Draws a snow pile at the specified pos. If Erase is set, will go one more up to over-ride the "smooth" layer.
        /// </summary>
        /// <param name="xPos">X Position of the pile</param>
        /// <param name="Erase">Should the pile be erased?</param>
        private int DrawPile(int xPos, bool Erase = false) {
            Console.CursorLeft = xPos;
            int yPos = Console.WindowHeight-1;
            int yLimit;

            if (Erase)
                yLimit = Console.WindowHeight - ((int)Math.Ceiling(oldPiles[xPos]) + 1);
            else
                yLimit = Console.WindowHeight - (int)Math.Ceiling(piles[xPos]);

            while (yPos >= yLimit) {
                Console.CursorTop = yPos;
                if (yPos == yLimit) {
                    double partialFlake = piles[xPos] - Double.Truncate(piles[xPos]);
                    char flake = Snowflake.FlakeModels[(int)Double.Truncate(partialFlake * Snowflake.FlakeModels.Length)];
                    PrintLayerdChar(flake);
                } else
                    PrintLayerdChar(Snowflake.FlakeModels[^1]);
                Console.CursorLeft -= 1;
                yPos--;
            }
                    
            return yPos;
        }

        /// <summary>
        /// Draws the last smoothing layer above the snow pile. Doesn't work to well but It's acceptable.
        /// </summary>
        /// <param name="TopOfPile">The Y layer of the top-most piece of snow pile</param>
        /// <param name="Pos">The X position of the snow pile</param>
        private void DrawSmoothingLayer(int TopOfPile, int Pos) {
            Console.CursorTop = TopOfPile;

            //Here we get the heights of left, current, and right snow pile. This wraps around the screen.
            int lHight = (int)Math.Ceiling(Pos != 0 ? piles[Pos - 1] : piles[^1]);
            int cHight = (int)Math.Ceiling(piles[Pos]);
            int rHight = (int)Math.Ceiling(Pos != Console.WindowWidth - 2 ? piles[Pos + 1] : piles[Console.WindowWidth - 2]);

            //And the logic to determine which symbol to draw. The only time we don't draw an _ symbol, is if it's a 
            //Through, or there's a higher level to the left/right.
            if (cHight < rHight && cHight < lHight)
                PrintLayerdChar('V');
            else if (cHight < rHight)
                PrintLayerdChar('/');
            else if (cHight < lHight)
                PrintLayerdChar('\\');
            else
                PrintLayerdChar('_');
        }

        /// <summary>
        /// Draws a char at the correct layer. Will be used in the future for multi-layerd piles.
        /// </summary>
        /// <param name="ToPrint"></param>
        private void PrintLayerdChar(char ToPrint) {
            var layer = (short)((5 / pileLayer) * 255);
            Console.Write("\x1b[38;2;" + layer + ";" + layer + ";" + layer + "m" + ToPrint);
        }

        /// <summary>
        /// Used to update the snow pile lists if the screen gets resized.
        /// </summary>
        public void UpdateScreenSize() {
            if (Console.WindowWidth - 1 > piles.Count)
                for (int i = piles.Count; i < Console.WindowWidth - 1; i++)
                    piles.Add(0);
            else
                piles = new List<double>(piles.GetRange(0, Console.WindowWidth - 1));

            oldPiles = new List<double>(piles);
        }
    }
}