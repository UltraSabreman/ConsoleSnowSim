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

        private static readonly int maxLayers = 5;


        static public readonly Random RNG = new();

        static public int ScreenWidth { get => screenWidth; }

        static public int ScreenHeight { get => screenHeight; }

        static public int MaxLayers { get => maxLayers; }

        static private List<Snowflake> flakes = new();
        static private List<SnowPile> piles = new();

        static SimManager() {
            Console.Clear();
            UpdateScreeSize();          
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

        static public void Tick() {
             DateTime now = DateTime.Now;

            if ((now - lastTick).TotalMilliseconds > (1000 / tps)) {
                lastTick = now;
                
                ComputeWind(); 
                foreach (var flake in flakes)
                    flake.Tick(wind);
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

                StringBuilder stringBuffer = new StringBuilder("\x1b[H");   // cursor to top left
                for (int y = 0; y < ScreenHeight; y++) {
                    for (int x = 0; x < ScreenWidth; x++) {
                        //checks if it's null, and creates a temp flake variable.
                        //can add condition to {} such as {Layer: 0} so we'd only get a flake on layer 0
                        if (grid[y, x] is { } flake) 
                            stringBuffer.Append(flake.ColoredModelString);
                        else
                            stringBuffer.Append(' ');
                    }
                    if (y < screenHeight - 1)
                        stringBuffer.Append('\n');
                }

                Console.Clear();
                Console.Write(stringBuffer.ToString());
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