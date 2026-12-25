using System;

//TODO: Make snow piles multi-layer
//TODO: Make some static variables to eliminate the "magic numbers" throughout the code. 
//TODO: Cleanup Code
//TODO: More efficent drawing?
// Write all flakes and piles to string, then write string. 

namespace ConsoleSnowSim {
    class Snowflake {
        public static readonly string FlakeModels = ".,*+%#";
        private static readonly Random rng = new();
        private static readonly short maxLayers = 20;

        private double layer = 1;

        private double xPos = 0;
        private double yPos = 0;

        private double oldXPos = 0;
        private double oldYPos = 0;

        private double depthAtFlake = 0;
        private bool updateOldPos = true;

        /// <summary>
        /// Fired when the flake reaches the bottom of the screen.
        /// </summary>
        public event EventHandler ReachedBottom;

        /// <summary>
        /// Fluffiniess of the snowflake, based on the avaliable characters. 
        /// </summary>
        public int Weight { set; get; } = 1;

        //These are used by the console so i don't have to keep rounding values in code. This also keeps flakes on screen.
        public int RoundXPos => (int)Math.Round(xPos) % (Console.WindowWidth - 2);
        public int RoundYPos => (int)Math.Round(yPos) % (Console.WindowHeight - 1);

        public double XPos {
            set => xPos = value < 0 ? Console.WindowWidth - 1 + value : value;
            get => xPos;
        }
        public double YPos {
            set {
                //if We reached the bottom, reset to the top.
                if ((int)Math.Round(value) >= (Console.WindowHeight - depthAtFlake)) {
                    layer = (short)(rng.Next(10, 255) % maxLayers); //Reshuffle layer
                    ReachedBottom?.Invoke(this, EventArgs.Empty); //Trigger Bottom Event.
                    yPos = 0;
                } else
                    yPos = value;
            }
            get => yPos;
        }

        /// <summary>
        /// Initiate a snowflake with random values unless parameters are passed
        /// </summary>
        /// <param name="x">X Position</param>
        /// <param name="y">Y Position</param>
        /// <param name="l">Layer, 1-3</param>
        /// <param name="w">Weight, 0-4</param>
        public Snowflake(int x = -1, int y = -1, short l = -1, int w = -1) {
            XPos = x == -1 ? rng.Next(0, Console.WindowWidth - 1) : x;
            YPos = y == -1 ? rng.Next(0, Console.WindowHeight) : y;
            layer = l == -1 ? (short)(rng.Next(10, 255) % maxLayers) : l;
            Weight = w == -1 ? rng.Next(0, FlakeModels.Length) : w;
        }

        /// <summary>
        /// Clear the last snowflake position
        /// </summary>
        private void Erase() {
            Console.CursorLeft = (int)oldXPos;
            Console.CursorTop = (int)oldYPos;
            Console.Write(" ");

            updateOldPos = true;
        }

        /// <summary>
        /// Draw current snowflake position
        /// </summary>
        public void Display(ref string buffer) {
            //Erase();
            int width = Console.WindowWidth;

            for (int i = 0; i < buffer.Length; i++) {
                if (i == RoundYPos * width + RoundXPos) {
                    buffer = buffer.Remove(i, 1).Insert(i, FlakeModels[Weight]+"");

                    // OLd color shit. Test is a vague  brightness value between 0-255. 
                    // Esentually sets shades of gray based on layer.
                    //var test = (layer + 6) * 10;\
                    // Actual ascii escape needed for the RGB. This uses space in a striing, but no space in the terminal
                    // "\x1b[38;2;" + test + ";" + test + ";" + test + "m" 
                    break;
                }
            }
        }

        /// <summary>
        /// Update snowflake position
        /// </summary>
        /// <param name="WindForce">Amount of wind to apply to x position</param>
        /// <param name="depth">The depth of the snow pile at in the current column</param>
        public void Tick(double WindForce = 0, double depth = 0) {
            depthAtFlake = depth;
            //Update old position before over-writing it so we can cleanly erase old snowflake
            if (updateOldPos || oldXPos >= Console.WindowWidth - 1) {
                oldXPos = RoundXPos;
                oldYPos = RoundYPos;
                updateOldPos = false;
            }

            double tickDescent = 1;

            //Modify descent rate between 1 and 0.5 (0.5 for rear-most layer).
            //Topmost layer will stay at almost 1, backmost at 0.5
            if (layer != maxLayers) {
                double layerSlowdown = 0.5 - ((layer / maxLayers) * 0.5);

                tickDescent -= layerSlowdown;
            }

            //small slowdown for "fluffiness" 
            tickDescent -= 0.25 / (Snowflake.FlakeModels.Length - Weight);

            YPos += tickDescent;

            //if we have wind, apply it. Less force for background layers, more force for fluffy snowflakes
            if (WindForce != 0)
                XPos += Math.Round(10 * (layer / maxLayers / 10)) + (0.5 / (Weight + 1));

            //Randomly shift the flake around one tile left or right to make it look more natural
            if (rng.Next(0, 50) == 0)
               XPos += rng.Next(0, 2) == 0 ? -1 : 1;
        }
    }
}