using System;
using System.Text;

namespace ConsoleSnowSim {
    class Program {
        static void Main() { 
            SimManager.InitSimManager();
  
            while (true) {     
                SimManager.Tick();
                SimManager.Display();
            }
        }
    }
}