using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleSnowSim {
    internal class SnowPile {
        public static readonly int FlakesBeforeMelt = 500000000;
        private List<double> piles = new();
        private readonly int pileLayer;
        private int flakesAdded = 0;

        private int maxIndex = 0;
        public int MaxHeight { get; private set; }

        /// <summary>
        /// Creates a screen-sized pile with 0 snow
        /// </summary>
        public SnowPile(int Layer = 0) {
            pileLayer = Layer;
            for (int i = 0; i < SimManager.ScreenWidth; i++)
                piles.Add(0);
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
            piles[pos] += (double)toAdd.Weight / Snowflake.FlakeModels.Length;

            //Roll-off code. We don't want any one pile to build like a tower, so we distribute it if it gets too tall.
            //This code also wraps around the edges of the screen like everything else.
            int lPos = pos != 0 ? pos - 1 : piles.Count - 1;
            int rPos = pos != SimManager.ScreenWidth - 2 ? pos + 1 : 0;

            double ldif = piles[pos] - piles[lPos];
            double rdif = piles[pos] - piles[rPos];

            if (ldif > 2) {
                piles[pos] -= ldif - 2;
                piles[lPos] += ldif - 2;
            }
            if (rdif > 2) {
                piles[pos] -= rdif - 2;
                piles[pos] += rdif - 2;
            }

            flakesAdded ++;

            if (piles[pos] > MaxHeight) {
                MaxHeight = (int)Math.Ceiling(piles[pos]);
                maxIndex = pos;
            }
        }

        /// <summary>
        /// Melts one layer from one pile randomly. Seems to keep up fairly well with a standard terminal size
        /// </summary>
        public void Melt(int numToMelt = 1) {
            int ind = SimManager.RNG.Next(0, piles.Count);

            if (piles[ind] - numToMelt > 0)
                piles[ind] -= numToMelt;
            else 
                piles[ind] = 0;

            if (ind == maxIndex) {
                int h = 0, mi = 0;
                for (int i = 0 ; i < piles.Count; i++) {
                    if (piles[i] > h) {
                        h = (int)Math.Ceiling(piles[i]);
                        mi = i;
                    }
                }
                maxIndex = mi;
                MaxHeight = h;
            } 
        }

        public double this[int i] {
            get => piles[i];
            set => piles[i] = value;
        }

        public void MeltIfEnough(int numToMelt = 1) {
            if (flakesAdded >= FlakesBeforeMelt)
                Melt(numToMelt);
        }

        public StringBuilder BufferFullPile() {
            int startY = SimManager.ScreenHeight - MaxHeight;// + 1;
            //Starts the cursour on the at the top of the pile, adding one for the smoothing layer.
            StringBuilder buffer = new("\x1b[" + startY + ";0H");

            //TODO: Extra THIQQ: Layer things propery so spaces dont over-ride previous layers with shit in them.
            //TODO: correct for screen width changes somewhere here (or earlier).
            //TODO: Add smoothing logic
            for (int y = startY; y < SimManager.ScreenHeight; y++) {
                for (int x = 0; x < SimManager.ScreenWidth; x++) {
                    double diff = SimManager.ScreenHeight - y - piles[x];
                    if (diff < 1 && diff > 0) {
                        double partialFlake = piles[x] - Double.Truncate(piles[x]);
                        int weight = (int)Double.Truncate(partialFlake * Snowflake.FlakeModels.Length);
                    
                        buffer.Append(SimManager.GetColoredChar(pileLayer, weight));
                    } else if (diff < 0)
                        buffer.Append(SimManager.GetColoredChar(pileLayer, 5));
                    else 
                        buffer.Append(' ');

                }
                if (y > SimManager.ScreenHeight - 1)
                    buffer.Append('\n');
            }

            return buffer;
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
            if (SimManager.ScreenWidth - 1 > piles.Count) {
                for (int i = piles.Count; i < SimManager.ScreenWidth- 1; i++)
                    piles.Add(0);
            } else 
                piles.RemoveRange(SimManager.ScreenWidth - 1, piles.Count);
        }
    }
}