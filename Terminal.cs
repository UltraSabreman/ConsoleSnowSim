using System;
using System.Collections.Generic;

namespace ConsoleSnowSim {
    static class Terminal {
        static private DateTime lastChecked = new();
        static private int checkIntervalS = 1;

        static private int screenWidth = 0;
        static private int screenHeight = 0;

        static public int ScreenWidth {
            get {
                UpdateScreeSize(); 
                return screenWidth; 
            }
        }

        static public int ScreenHeight {
            get {
                UpdateScreeSize(); 
                return screenHeight; 
            }
        }

        static private List<List<int>> flakeBuffer = new List<List<int>>();

        static Terminal() {
            UpdateScreeSize();
            Clear();

            for (int y = 0; y < screenHeight - 1; y++) {
                flakeBuffer.Add(new List<int>());
                for (int x = 0; x < screenWidth - 1; x++)
                    flakeBuffer[y].Add(0);
            }
            
        }

        static private void UpdateScreeSize() {
            DateTime now = DateTime.Now;
            if ((now - lastChecked).TotalSeconds > checkIntervalS) {
                lastChecked = now;
                if (screenHeight != Console.WindowHeight) {
                    screenHeight = Console.WindowHeight;
                    //TODO optimize a bit
                    //This will crash if the terminal has zero lines. 
                    if (screenHeight < flakeBuffer.Count) {
                        flakeBuffer.RemoveAt(screenHeight - 1);
                    } else if (screenHeight > flakeBuffer.Count) {
                        for (int i = flakeBuffer.Count; i < screenHeight; i++)
                            flakeBuffer.Add(new List<int>(screenWidth));
                    }
                }
                if (screenWidth != Console.WindowWidth) {
                    screenWidth = Console.WindowWidth;
                    if (screenWidth < flakeBuffer[0].Count) {
                        for (int i = 0; i < flakeBuffer.Count; i++)
                            flakeBuffer[i].RemoveAt(screenWidth - 1);
                    } else if (screenWidth > flakeBuffer[0].Count) {
                        for (int i = 0; i < flakeBuffer.Count; i++)
                            for (int x = flakeBuffer[i].Count; x < screenWidth; x++)
                                flakeBuffer[i].Add(-1);
                    }
                }
            }
        }

        static public void Clear() {
            Console.Clear();
            Console.SetCursorPosition(0, 0);
        }

        static public void BufferFlakeAt(int x, int y, int flakeWeight) {
            flakeBuffer[y][x] = flakeWeight;
        }

        static public void Display() {
            //Clear();
            string stringBuffer = "";

            for (int y = 0; y < ScreenHeight; y++) {
                for (int x = 0; x < ScreenWidth; x++) {
                    int flake = flakeBuffer[y][x];

                    if (flake < 0)
                        stringBuffer += " ";
                        //TODO This shouldnt be model based, but layer based. Why not just track the flake objects?
                        //MAke this into a manger class?
                    else if (flake <= Snowflake.FlakeModels.Length) {
                        int flakeColor = (flake + 6) * 10;
                        // Actual ascii escape needed for the RGB.
                        string colorSeq =  "\x1b[38;2;" + flakeColor + ";" + flakeColor + ";" + flakeColor + "m";
                        stringBuffer += colorSeq + Snowflake.FlakeModels[flake];
                    } else {
                        stringBuffer += "?";
                    }
                }
                stringBuffer += y < ScreenHeight - 1 ? "\n" : "";
            }

            Console.Write(stringBuffer);
        }
    }

}