using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleSnowSim {
    internal class SnowPile {
        public static readonly int FlakeMeltInterval = 50 / SimManager.MaxLayers;
        public static readonly int ErrosionMaxDif = 3;
        public int Layer { get; private set; }
        public List<List<Snowflake>> AllFlakes { get; private set; } = new();

        private int flakesAdded = 0;

        public SnowPile(int layer) {
            Layer = layer;
            Resize();
        }

        public void AddFlake(Snowflake toAdd) {
            flakesAdded++;
            
            AddFlakeRec(toAdd);
        }

        private void AddFlakeRec(Snowflake toAdd) {
            int x = toAdd.RoundXPos;
            toAdd.RawY = SimManager.ScreenHeight - AllFlakes[x].Count-1;
            

            if (AllFlakes[x].Count > 0) {
                Snowflake oldFlake = AllFlakes[x].Last();
                var temp = combineFlakes(oldFlake, toAdd);

                AllFlakes[x][AllFlakes[x].Count-1] = temp[0];

                if (temp.Count == 2)
                    AllFlakes[x].Add(temp[1]);
            } else 
                AllFlakes[x].Add(toAdd);

            while (AllFlakes[x].Count >= SimManager.ScreenWidth)
                AllFlakes[x].RemoveAt(AllFlakes[x].Count - 1);

            Errode(x);
        }
        private List<Snowflake> combineFlakes (Snowflake one, Snowflake two) {
            List<Snowflake> flakes = new();
            if (one.HowFluffy + two.HowFluffy < Snowflake.FlakeModels.Length) {
                one.HowFluffy += two.HowFluffy;
                flakes.Add(one);
            } else {
                int diff = one.HowFluffy + two.HowFluffy - Snowflake.FlakeModels.Length;
                one.HowFluffy = Snowflake.FlakeModels.Length - 1;
                two.HowFluffy = diff;
                flakes.Add(one);
                flakes.Add(two);
            } 
            return flakes;
        }

        public void Errode(int x) {
            int l = x - 1 < 0 ? SimManager.ScreenWidth - 1 : x - 1;
            int r = x + 1 >= SimManager.ScreenWidth ? 0 : x + 1;
            int lDif = AllFlakes[x].Count - AllFlakes[l].Count;
            int rDif = AllFlakes[x].Count - AllFlakes[r].Count;

            if (lDif >= ErrosionMaxDif || rDif >= ErrosionMaxDif) {
                Snowflake f1 = AllFlakes[x].Last();

                if (lDif >= ErrosionMaxDif && rDif < ErrosionMaxDif) {
                    f1.XPos -= 1;
                } else if (rDif >= ErrosionMaxDif && lDif < ErrosionMaxDif) {
                    f1.XPos += 1;
                } else if (rDif >= ErrosionMaxDif && lDif >= ErrosionMaxDif) {
                    int rng = SimManager.RNG.Next(0, 2);
                    f1.XPos += rng == 0 ? -1 : 1;
                }
                                
                AllFlakes[x].RemoveAt(AllFlakes[x].Count - 1);
                AddFlakeRec(f1);
            } else if (lDif <= -ErrosionMaxDif || rDif <= -ErrosionMaxDif) {
                bool left = false;
                
                if (lDif <= -ErrosionMaxDif && rDif > -ErrosionMaxDif)
                    left = true;
                else if (rDif <= -ErrosionMaxDif && lDif > -ErrosionMaxDif)
                    left = false;
                else if (rDif <= -ErrosionMaxDif && lDif <= -ErrosionMaxDif)
                    left = SimManager.RNG.Next(0, 2) == 0;
                

                Snowflake f1 = null;
                if (left) {
                    f1 = AllFlakes[l].Last();
                    f1.XPos += 1;
                    AllFlakes[l].RemoveAt(AllFlakes[l].Count - 1);
                } else {
                    f1 = AllFlakes[r].Last();
                    f1.XPos -= 1;
                    AllFlakes[r].RemoveAt(AllFlakes[r].Count - 1);
                }
                                
                AddFlakeRec(f1);
            }
        }

        public char[ , ] PrintToGrid() {
            char[ , ] grid = new char [SimManager.ScreenHeight, SimManager.ScreenWidth];

            for (int y = 0; y < SimManager.ScreenHeight; y++) {
                for (int x = 0; x < SimManager.ScreenWidth; x++) {
                    int listY = SimManager.ScreenHeight - y - 1;
                    char gridC = '?';

                    if (listY < AllFlakes[x].Count && AllFlakes[x][listY] is {} flake)
                        gridC = flake.ModelChar;
                    else if (listY == AllFlakes[x].Count) {
                        int l = x - 1 < 0 ? SimManager.ScreenWidth - 1 : x - 1;
                        int r = x + 1 >= SimManager.ScreenWidth ? 0 : x + 1;
                        int CountL = AllFlakes[l].Count, CountX = AllFlakes[x].Count, CountR = AllFlakes[r].Count;

                        
                        if(CountL > CountX && CountX < CountR)
                            gridC = 'V'; //If you wanna convert to string/rune you can do 🯘
                        else if (CountL < CountX && CountX > CountR)
                            gridC = '^'; //If you wanna convert to string/rune you can do 🯚
                        else if (CountL <= CountX && CountX < CountR)
                            gridC = '/';
                        else if (CountL > CountX && CountX >= CountR)
                            gridC = '\\';
                        else //if(CountL == CountX && CountX == CountR)
                            gridC = '_';
                    } else
                        gridC = ' ';

                    grid[y,x] = gridC;
                }
            }

            return grid;
        }

        public void MeltIfEnough() {
            if (flakesAdded < FlakeMeltInterval) return;

            List<int> ind = new();
            for (int i = 0; i < AllFlakes.Count; i++)
                if (AllFlakes[i].Count > 0) 
                    ind.Add(i);

            
            if (ind.Count > 0) {
                int pileToMelt = SimManager.RNG.Next(0, ind.Count);
            
                AllFlakes[ind[pileToMelt]].RemoveAt(0);

                Errode(ind[pileToMelt]);
            }

            flakesAdded = 0;
        }


        public bool IsFlakeInPile(Snowflake flake) {
            return IsFlakeAtPos(flake.RoundXPos, flake.RoundYPos);
        }

        public bool IsFlakeAtPos(int x, int y) {
            if (y >= SimManager.ScreenHeight || y < 0 || x >= SimManager.ScreenWidth || x < 0)
                return false;

            return AllFlakes[x][y] is not null;
        }

        public int GetHeightAtX(int x) {
            return AllFlakes[x].Count;
        }

        public void Resize() {
            int newHeight = SimManager.ScreenHeight;
            int newWidth = SimManager.ScreenWidth;
            
            if (newWidth < AllFlakes.Count)
                AllFlakes.RemoveRange(newWidth, AllFlakes.Count - newWidth);
            while (AllFlakes.Count < newWidth)
                AllFlakes.Add(new List<Snowflake>());

            foreach (var col in AllFlakes) {
                if (newHeight < col.Count)
                    col.RemoveRange(newHeight, col.Count - newHeight);
            }
        }
    }
}