using System;
using System.Linq;

//TODO: Make snow piles multi-layer
//TODO: Make some static variables to eliminate the "magic numbers" throughout the code. 
//TODO: Cleanup Code
//TODO: More efficent drawing?
// Write all flakes and piles to string, then write string. 

namespace ConsoleSnowSim {
    class Snowflake {
        public static readonly string FlakeModels = ".,*+%#";      
        private int layer = 1;

        private double xPos = 0;
        private double yPos = 0;

        /// <summary>
        /// Fired when the flake reaches the bottom of the screen.
        /// </summary>
        public event EventHandler ReachedBottom;

        /// <summary>
        /// Fluffiniess of the snowflake, based on the avaliable characters. 
        /// </summary>
        public int Weight { set; get; } = 0;

        public int Layer { get => layer; }

        //These are used by the console so i don't have to keep rounding values in code. This also keeps flakes on screen.
        public int RoundXPos => (int)Math.Round(xPos) % (SimManager.ScreenWidth - 2);
        public int RoundYPos => (int)Math.Round(yPos) % (SimManager.ScreenHeight - 1);

        public char Model {
            get => FlakeModels[Weight];
        }

        public string ColoredModelString {
            get {
                return GetColoredChar(layer, Weight);
            }
        }

        public static string GetColoredChar(int l = 0, int w = 0) {
            double layerColor = (double)((double)(SimManager.MaxLayers - l) / SimManager.MaxLayers) * 255;
            int flakeColor = (int)Math.Round(Math.Clamp(layerColor, 100, 255));
            // Actual ascii escape needed for the RGB.
            string colorSeq =  "\x1b[38;2;" + flakeColor + ";" + flakeColor + ";" + flakeColor + "m";
            return colorSeq + Snowflake.FlakeModels[w];
        }

        public double XPos {
            set => xPos = value < 0 ? SimManager.ScreenWidth - 1 + value : value;
            get => xPos;
        }
        public double YPos {
            set {
                //if We reached the bottom, reset to the top.
                if ((int)Math.Round(value) >= (SimManager.ScreenHeight - SimManager.GetSnowDepthAtX(RoundXPos, layer))) {
                    //Reshuffle layer and weight
                    //TODO: TO change layer here we need to hook the correct snow pile again....
                    //layer = SimManager.RNG.Next(0, SimManager.MaxLayers); 
                    Weight = SimManager.RNG.Next(0, FlakeModels.Length);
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
        public Snowflake(int x = -1, int y = -1, int l = -1, int w = -1) {
            XPos = x == -1 ? SimManager.RNG.Next(0, SimManager.ScreenWidth - 1) : x;
            YPos = y == -1 ? SimManager.RNG.Next(0, SimManager.ScreenHeight) : y;
            layer = l == -1 ? SimManager.RNG.Next(0, SimManager.MaxLayers) : l;
            Weight = w == -1 ? SimManager.RNG.Next(0, FlakeModels.Length) : w;
        }


        /// <summary>
        /// Update snowflake position
        /// </summary>
        /// <param name="WindForce">Amount of wind to apply to x position</param>
        /// <param name="depth">The depth of the snow pile at in the current column</param>
        public void Tick(double WindForce = 0, double depth = 0) {
            double tickDescent = 1;

            double layerSlowdown = 0.5 - ((double)(SimManager.MaxLayers+1 - layer) / (SimManager.MaxLayers+1) * 0.5);
            tickDescent -= layerSlowdown;

            //small slowdown for "fluffiness" 
            tickDescent -= 0.25 / (FlakeModels.Length - Weight);
            if (tickDescent < 0) tickDescent = 0;

            YPos += tickDescent / 2;

            //if we have wind, apply it. Less force for background layers, more force for fluffy snowflakes
            if (WindForce != 0) {
                double layerForce = (SimManager.MaxLayers+1 - (double)layer / SimManager.MaxLayers+1) * 0.07;
                double weightForce = (double)(Weight + 1) / (FlakeModels.Count() + 1) / 2 ;
                double magic = (layerForce + weightForce) * WindForce;
                XPos += magic;
            }

            //Randomly shift the flake around one tile left or right to make it look more natural
            if (SimManager.RNG.Next(0, 50) == 0)
               XPos += SimManager.RNG.Next(0, 2) == 0 ? -1 : 1;
        }
    }
}