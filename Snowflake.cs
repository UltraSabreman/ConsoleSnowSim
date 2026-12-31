using System;
using System.Linq;
using System.Linq.Expressions;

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
        /// Fluffiniess of the snowflake, based on the avaliable characters. 
        /// </summary>
        public int HowFluffy { set; get; } = 0;

        public int Layer { get => layer; }

        //These are used by the console so i don't have to keep rounding values in code. This also keeps flakes on screen.
        public int RoundXPos => (int)(Math.Round(xPos) % (SimManager.ScreenWidth - 2));
        public int RoundYPos => (int)(Math.Round(yPos) % (SimManager.ScreenHeight - 1));

        public string ColoredModelString {
            get {
                return SimManager.GetLayerColoredFlake(layer, HowFluffy);
            }
        }
        public char ModelChar {
            get => Snowflake.FlakeModels[HowFluffy];
        }

        public double XPos {
            set {
                double pileHightAtFlake = SimManager.GetSnowDepthAtX(RoundXPos, layer);
                if (value > SimManager.ScreenWidth)
                    xPos = 0;
                else if (value < 0)
                    xPos = SimManager.ScreenWidth - 1;
                else 
                    xPos = value;

                if ((int)Math.Round(yPos) >= (SimManager.ScreenHeight - pileHightAtFlake)) {
                    SimManager.AddFlakeToPile(new Snowflake(this));
                    Reset();
                }
            }
            get => xPos;
        }
        public double YPos {
            set {
                //if We reached the bottom, reset to the top.
                double pileHightAtFlake = SimManager.GetSnowDepthAtX(RoundXPos, layer);
                if ((int)Math.Round(value) >= (SimManager.ScreenHeight - pileHightAtFlake)) {
                    SimManager.AddFlakeToPile(new Snowflake(this));
                    Reset();
                } else
                    yPos = value;
            }
            get => yPos;
        }

        private void Reset() {
            yPos = 0;
            xPos = SimManager.RNG.Next(0, SimManager.ScreenWidth);
            layer = SimManager.RNG.Next(0, SimManager.MaxLayers); 
            HowFluffy = SimManager.RNG.Next(0, FlakeModels.Length);
        }

        public double RawY {
            get => yPos;
            set => yPos = value;
        }

        /// <summary>
        /// Initiate a snowflake with random values unless parameters are passed
        /// </summary>
        /// <param name="x">X Position</param>
        /// <param name="y">Y Position</param>
        /// <param name="l">Layer, 1-3</param>
        /// <param name="w">Weight, 0-4</param>
        public Snowflake(int x = -1, int y = -1, int l = -1, int w = -1) {
            xPos = x == -1 ? SimManager.RNG.Next(0, SimManager.ScreenWidth - 1) : x;
            yPos = y == -1 ? SimManager.RNG.Next(0, SimManager.ScreenHeight) : y;
            layer = l == -1 ? SimManager.RNG.Next(0, SimManager.MaxLayers) : l;
            HowFluffy = w == -1 ? SimManager.RNG.Next(0, FlakeModels.Length) : w;
        }

        public Snowflake(Snowflake f) {
            xPos = f.xPos;
            yPos = f.yPos;
            layer = f.layer;
            HowFluffy = f.HowFluffy;
        }


        /// <summary>
        /// Update snowflake position
        /// </summary>
        /// <param name="WindForce">Amount of wind to apply to x position</param>
        /// <param name="depth">The depth of the snow pile at in the current column</param>
        public void Tick(double WindForce = 0, double depth = 0) {
            //if we have wind, apply it. Less force for background layers, more force for fluffy snowflakes
            if (WindForce != 0) {
                double layerForce = (SimManager.MaxLayers+1 - (double)layer / SimManager.MaxLayers+1) * 0.07;
                double weightForce = (double)(HowFluffy + 1) / (FlakeModels.Count() + 1) / 2 ;
                double magic = (layerForce + weightForce) * WindForce;
                XPos += magic;
            }

            //Randomly shift the flake around one tile left or right to make it look more natural
            if (SimManager.RNG.Next(0, 50) == 0)
               XPos += SimManager.RNG.Next(0, 2) == 0 ? -1 : 1;

            double tickDescent = 1;
            double layerSlowdown = 0.5 - ((double)(SimManager.MaxLayers+1 - layer) / (SimManager.MaxLayers+1) * 0.5);
            tickDescent -= layerSlowdown;

            //small slowdown for "fluffiness" 
            tickDescent -= 0.25 / (FlakeModels.Length - HowFluffy);
            if (tickDescent < 0) tickDescent = 0;

            YPos += tickDescent / 2;
        }
    }
}