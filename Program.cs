using System;
using System.Text;
using System.Threading;

namespace ConsoleSnowSim {
    class Program {
        static void Main() { 
            SimManager.InitSimManager();

            Console.CancelKeyPress += (e,k) => {
                Console.CursorVisible = true;
                Console.Write("\x1b[0m"); //Reset ALL attributes.
            };

            while (true) {     
                SimManager.Tick();
                SimManager.Display();
                Thread.Sleep(1);
            }
        }
    }
}