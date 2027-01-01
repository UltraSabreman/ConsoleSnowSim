using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleSnowSim {
    static class SimManager {
        static private DateTime lastChecked = new();
        static private DateTime lastDraw = new();
        static private DateTime lastTick = new();
        static private int checkIntervalS = 1;

        static private int fps = 30;
        static private int tps = 30;

        static public readonly bool SinglePileOnly = true;

        static private int screenWidth = 0;
        static private int screenHeight = 0;

        static private double wind = 0;
        static private double maxWind = 0;
        static private double windSpoolFactor = 0;
    
        private static readonly int maxLayers = 5;


        static public readonly Random RNG = new();

        static public int ScreenWidth { get => screenWidth; }

        static public int ScreenHeight { get => screenHeight; }

        static public int MaxLayers { get => maxLayers; }

        static private List<Snowflake> flakes = new();
        static private List<SnowPile> piles = new();

        static public void InitSimManager() {
            Console.Clear();
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;

            UpdateScreeSize();

            for (int i = 0; i < MaxLayers; i++)
                piles.Add(new SnowPile(i));        

            for (int i = 0; i < ScreenWidth; i++) {
                Snowflake tempFlake = new Snowflake(-1, -1, i%MaxLayers, i%Snowflake.FlakeModels.Length);

                AddFlake(tempFlake);
            }
        }
        public static string GetLayerColoredString(int l = 0, char  c = ' ') {
            if (l >= 0) {
                double layerColor = (double)((double)(SimManager.MaxLayers - l) / SimManager.MaxLayers) * 255;
                int flakeColor = (int)Math.Round(Math.Clamp(layerColor, 100, 255));
                // Actual ascii escape needed for the RGB.
                string colorSeq =  "\x1b[38;2;" + flakeColor + ";" + flakeColor + ";" + flakeColor + "m";
                return colorSeq + c;
            } else {
                return  "\x1b[38;2;" + 255 + ";" + 0 + ";" + 0 + "m" + c;
            }
        }

        public static string GetLayerColoredFlake(int l = 0, int f = 0) {
            return GetLayerColoredString(l, Snowflake.FlakeModels[f]);
        }

        static private void UpdateScreeSize() {
            DateTime now = DateTime.Now;
            if ((now - lastChecked).TotalSeconds > checkIntervalS) {
                lastChecked = now;

                if (screenHeight != Console.WindowHeight || screenWidth != Console.WindowWidth) {
                    Console.Clear();

                    screenHeight = Console.WindowHeight;
                    screenWidth = Console.WindowWidth;

                    foreach (var p in piles)
                        p.Resize();
                }
            }
        }

        static public void AddFlake(Snowflake flake) {
            flakes.Add(flake);
        }

        static public void AddPile(SnowPile pile) {
            piles.Add(pile);
        }

        static public double GetSnowDepthAtX(int x, int layer = 0) {
            if (!SinglePileOnly)
                return piles[layer].GetHeightAtX(x);
            else
                return piles[0].GetHeightAtX(x);
        }

        static public void AddFlakeToPile(Snowflake flake) {
            if (!SinglePileOnly)
                piles[flake.Layer].AddFlake(flake);
            else
                piles[0].AddFlake(flake);
        }

        static public void Tick() {
             DateTime now = DateTime.Now;

            if ((now - lastTick).TotalMilliseconds > (1000 / tps)) {
                lastTick = now;
                
                ComputeWind(); 
                foreach (var flake in flakes)
                    flake.Tick(wind);

               
                foreach (SnowPile pile in piles)
                    pile.MeltIfEnough();
            }
        }

        static public void Display() {
            DateTime now = DateTime.Now;
            
            if ((now - lastDraw).TotalMilliseconds > (1000 / fps)) {
                lastDraw = now;
                UpdateScreeSize();
                
                Snowflake[ , ] flakeGrid = new Snowflake[screenHeight, screenWidth];
                foreach (var flake in flakes) {
                    int x = flake.RoundXPos, y = flake.RoundYPos;
                    if (flakeGrid[y, x] is null || flake.Layer < flakeGrid[y, x].Layer)
                        flakeGrid[y, x] = flake;
                }

                List<char[,]> pileGrids = new();
                if (!SinglePileOnly) {
                    foreach (SnowPile p in piles)
                        pileGrids.Add(p.PrintToGrid());
                } else
                    pileGrids.Add(piles[0].PrintToGrid());
            

                int oldLayer = -1;
                StringBuilder screenBuffer = new StringBuilder("\x1b[H");   // cursor to top left, used instead of screen clear every frame
                for (int y = 0; y < ScreenHeight; y++) {
                    for (int x = 0; x < ScreenWidth; x++) {
                        bool drawPile = false;
                        char pileChar = '?';
                        int pileLayer = 0;
                        
                        if (!SinglePileOnly) {
                            for (int i = pileGrids.Count - 1; i >= 0; i--) {
                                if (pileGrids[i][y,x] != ' ') {
                                    drawPile = true;
                                    pileLayer = i;
                                    pileChar = pileGrids[i][y,x];
                                }
                            }
                        } else {
                            if (pileGrids[0][y,x] != ' ') {
                                drawPile = true;
                                pileLayer = 0;
                                pileChar = pileGrids[0][y,x];
                            }
                        }
                        
                        if (drawPile) {
                            if (oldLayer != pileLayer) {
                                screenBuffer.Append(GetLayerColoredString(pileLayer, pileChar));
                                oldLayer = pileLayer;
                            } else
                                screenBuffer.Append(pileChar);
                        } else {
                            //checks if it's null, and creates a temp flake variable.
                            //can add condition to {} such as {Layer: 0} so we'd only get a flake on layer 0
                            if (flakeGrid[y, x] is { } flake) {
                                if (oldLayer != flake.Layer) {
                                    screenBuffer.Append(flake.ColoredModelString);
                                    oldLayer = flake.Layer;
                                } else 
                                    screenBuffer.Append(flake.ModelChar);

                            } else
                                screenBuffer.Append(' ');
                        }

                    }
                    if (y < screenHeight - 1) {
                       screenBuffer.Append('\n');
                    }
                }

                Console.Write(screenBuffer.ToString());
            }
        }

        static private void ComputeWind() {
            //if we don't have wind, have a chance to make wind
            if (wind == 0) {
                if (RNG.Next(0, 100) == 99) {
                    maxWind = RNG.Next(-4, 5);
                    windSpoolFactor = Math.Clamp(RNG.NextDouble(), 0.1, 0.3) / 10; //how quickly it should spool up.
                }
            }
            //if we're spooling wind, use the spool factor to increase strength every tick
            if (maxWind != 0) {
                if (maxWind < 0) {
                    if (wind > maxWind)
                        wind -= windSpoolFactor;
                    else
                        maxWind = 0;
                } else if (maxWind > 0) {
                    if(wind < maxWind)
                        wind += windSpoolFactor;
                    else
                        maxWind = 0;
                }
            } else {
                if (wind > 0)
                    if (wind - windSpoolFactor <= 0)
                        wind = 0;
                    else
                        wind -= windSpoolFactor;
                else if (wind < 0)
                    if (wind + windSpoolFactor >= 0)
                        wind = 0;
                    else
                        wind += windSpoolFactor;
            } 
        }
    }

}