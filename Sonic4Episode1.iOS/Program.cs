using System;
using System.IO;
using Foundation;
using UIKit;

namespace Sonic4Episode1.iOS
{
    [Register("AppDelegate")]
    class Program : UIApplicationDelegate
    {
        private static Game1 game;

        internal static void RunGame()
        {
            game = new Game1();
            game.Run();
        }

        static void Main(string[] args)
        {
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            Directory.CreateDirectory(Path.Combine(docs, "Mods"));
            File.WriteAllText(Path.Combine(docs, "status.txt"), "Started at " + DateTime.Now);
            try
            {
                UIApplication.Main(args, null, typeof(Program));
            }
            catch (Exception ex)
            {
                File.WriteAllText(Path.Combine(docs, "crash.txt"), ex.ToString());
                throw;
            }
        }

        public override void FinishedLaunching(UIApplication app)
        {
            RunGame();
        }
    }
}
