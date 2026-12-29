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

        static private int screenWidth = 0;
        static private int screenHeight = 0;

        static private double wind = 0;
        static private double maxWind = 0;
        static private double windSpoolFactor = 0;

        static private int maxPileHight = 0;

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
                //Snowflake tempFlake = new Snowflake(i, i%5, i%5, i%Snowflake.FlakeModels.Length);
                Snowflake tempFlake = new Snowflake(-1, -1, i%MaxLayers, i%Snowflake.FlakeModels.Length);


                //Hook into each flakes "reach bottom" event so we can add them to the snow pile.
                tempFlake.ReachedBottom += (o, e) => {
                    piles[(o as Snowflake).Layer].AddFlake(o as Snowflake);
                };

                AddFlake(tempFlake);
            }
        }

        static private void UpdateScreeSize() {
            DateTime now = DateTime.Now;
            if ((now - lastChecked).TotalSeconds > checkIntervalS) {
                lastChecked = now;
                screenHeight = Console.WindowHeight;
                screenWidth = Console.WindowWidth;
            }
        }

        static public void AddFlake(Snowflake flake) {
            flakes.Add(flake);
        }

        static public void AddPile(SnowPile pile) {
            piles.Add(pile);
        }

        static public double GetSnowDepthAtX(int x, int layer = 0) {
            return piles[layer][x];
        }

        static public void Tick() {
             DateTime now = DateTime.Now;

            if ((now - lastTick).TotalMilliseconds > (1000 / tps)) {
                lastTick = now;
                
                ComputeWind(); 
                foreach (var flake in flakes)
                    flake.Tick(wind);

                int maxHight = 0;
                foreach (SnowPile pile in piles) {
                    pile.MeltIfEnough();
                    if (pile.MaxHeight > maxHight)
                        maxHight = pile.MaxHeight;
                }

                maxPileHight = maxHight;
            }
        }

        static public void Display() {
            DateTime now = DateTime.Now;

            if ((now - lastDraw).TotalMilliseconds > (1000 / fps)) {
                lastDraw = now;
                UpdateScreeSize();
                
                Snowflake[ , ] grid = new Snowflake[screenHeight, screenWidth];
                foreach (var flake in flakes) {
                    int x = flake.RoundXPos, y = flake.RoundYPos;
                    if (grid[y, x] is null || flake.Layer < grid[y, x].Layer)
                        grid[y, x] = flake;
                }

                StringBuilder screenBuffer = new StringBuilder();//("\x1b[H");   // cursor to top left
                for (int y = 0; y < ScreenHeight; y++) {
                    for (int x = 0; x < ScreenWidth; x++) {

                        //TODO: Add smoothing line code over all piles.

                        //Pile code.
                        bool drawFlake = true;
                        double spaceToBottom = ScreenHeight - y;
                        if (spaceToBottom <= maxPileHight) {
                            double heightAtx = 0;
                            int layerAtx = 0;
                            for (int l = 0; l < maxLayers; l++) {
                                if (heightAtx < piles[l][x]) {
                                    heightAtx = piles[l][x];
                                    layerAtx = l;
                                }
                            }    

                            if (heightAtx - spaceToBottom > 0) {
                                if (heightAtx - spaceToBottom <= 1) {
                                    double partialFlake = piles[layerAtx][x] - Double.Truncate(piles[layerAtx][x]);
                                    int weight = (int)Double.Truncate(partialFlake * Snowflake.FlakeModels.Length);
                                    
                                    screenBuffer.Append(Snowflake.GetColoredChar(layerAtx, weight));
                                    drawFlake = false;
                                } else {
                                    screenBuffer.Append(Snowflake.GetColoredChar(layerAtx, 5));
                                    drawFlake = false;
                                }
                            }
                        }

                        //Only draw a snowflake if it's not being coverd by a pile.
                        if (drawFlake) {
                            //checks if it's null, and creates a temp flake variable.
                            //can add condition to {} such as {Layer: 0} so we'd only get a flake on layer 0
                            if (grid[y, x] is { } flake) 
                                screenBuffer.Append(flake.ColoredModelString);
                            else
                                screenBuffer.Append(' ');
                        }

                    }
                    if (y < screenHeight - 1)
                        screenBuffer.Append('\n');
                        
                }

                Console.Clear();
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