using System;
using System.IO;
using Foundation;
using UIKit;
using Sonic4ep1;

namespace Sonic4Episode1.iOS
{
    [Register("AppDelegate")]
    class Program : UIApplicationDelegate
    {
        private static Sonic4Ep1 game;

        internal static void RunGame()
        {
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            try
            {
                game = new Sonic4Ep1();
                game.Run();
            }
            catch (Exception ex)
            {
                File.WriteAllText(Path.Combine(docs, "crash.txt"), "RunGame crash:\n" + ex.ToString());
                throw;
            }
        }

        static void Main(string[] args)
        {
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            Directory.CreateDirectory(Path.Combine(docs, "Mods"));
            File.WriteAllText(Path.Combine(docs, "status.txt"), "Started at " + DateTime.Now);

            AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
            {
                File.AppendAllText(Path.Combine(docs, "errors.txt"), DateTime.Now + ": " + e.Exception.GetType().Name + " - " + e.Exception.Message + "\n" + e.Exception.StackTrace + "\n---\n");
            };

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
