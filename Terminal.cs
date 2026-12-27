using System;
using System.Collections.Generic;

namespace ConsoleSnowSim {
    class Terminal {
        private DateTime lastChecked = new DateTime();
        private int checkIntervalS = 1;

        private int screenWidth = 0;
        private int screenHeight = 0;

        private List<List<int>> flakeBuffer = new List<List<int>>();

        public void Treminal() {
            GetScreenWidth();
            GetScreenHeight();
            Clear();

            for (int y = 0; y < screenHeight - 1; y++) {
                flakeBuffer.Add(new List<int>());
                for (int x = 0; x < screenWidth - 1; x++)
                    flakeBuffer[y].Add(0);
            }
            
        }

        public int GetScreenWidth() {
            DateTime now = new DateTime();
            if ((lastChecked - now).Seconds > checkIntervalS) {
                lastChecked = now;
                screenWidth = Console.WindowWidth;
                //This will crash if the terminal has zero lines. 
                if (screenWidth < flakeBuffer[0].Capacity) {
                    for (int i = 0; i < flakeBuffer.Capacity; i++)
                        flakeBuffer[i].RemoveAt(screenWidth - 1);
                } else if (screenWidth > flakeBuffer[0].Capacity) {
                    for (int i = 0; i < flakeBuffer.Capacity; i++)
                        for (int x = flakeBuffer[i].Capacity; x < screenWidth; x++)
                            flakeBuffer[i].Add(0);
                }
            }
            return screenWidth;
        }

        public int GetScreenHeight() {
            DateTime now = new DateTime();
            if ((lastChecked - now).Seconds > checkIntervalS) {
                lastChecked = now;
                screenHeight = Console.WindowHeight;
                if (screenHeight < flakeBuffer.Capacity) {
                    flakeBuffer.RemoveAt(screenHeight - 1);
                } else if (screenHeight > flakeBuffer.Capacity) {
                    for (int i = flakeBuffer.Capacity; i < screenHeight; i++)
                        flakeBuffer.Add(new List<int>(screenWidth));
                }
            }
            return screenHeight;
        }

        public void Clear() {
            Console.Clear();
            Console.SetCursorPosition(0, 0);
        }

        public void BufferFlakeAt(int x, int y, int flakeWeight) {
            flakeBuffer[y][x] = flakeWeight;
        }

        public void Display() {
            Clear();
            string stringBuffer = "";

            for (int y = 0; y < screenWidth; y++) {
                for (int x = 0; x < screenHeight; x++) {
                    int flake = flakeBuffer[y][x];

                    if (flake <= 0)
                        stringBuffer += " ";
                    else if (flake <= Snowflake.FlakeModels.Length) {
                        int flakeColor = (flake + 6) * 10;
                        // Actual ascii escape needed for the RGB.
                        string colorSeq =  "\x1b[38;2;" + flakeColor + ";" + flakeColor + ";" + flakeColor + "m";
                        stringBuffer += colorSeq + Snowflake.FlakeModels[flake];
                    } else {
                        stringBuffer += "?";
                    }
                }
                stringBuffer += "\n";
            }

            Console.Write(stringBuffer);
        }
    }

}