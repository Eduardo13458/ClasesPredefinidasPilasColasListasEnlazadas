using System;
using DynamicCollections.Core;

namespace DynamicCollections.App
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== USO DE COLECCIONES PREDEFINIDAS (.NET) ===\n");

            // 1. PRUEBA DE STACK (Historial)
            Console.WriteLine("--- 1. Browser History (Stack<T>) ---");
            var browser = new BrowserHistory();
            browser.VisitPage("google.com");
            browser.VisitPage("github.com");
            browser.VisitPage("stackoverflow.com");

            Console.WriteLine($"Current: {browser.CurrentPage}"); // Stackoverflow
            Console.WriteLine($"Back to: {browser.GoBack()}");      // Saca Stackoverflow
            Console.WriteLine($"Current: {browser.CurrentPage}"); // Github


            // 2. PRUEBA DE QUEUE (Impresora)
            Console.WriteLine("\n--- 2. Printer Spooler (Queue<T>) ---");
            var printer = new PrinterSpooler();
            printer.AddDocument("Thesis_Final.pdf");
            printer.AddDocument("Meme.jpg");

            Console.WriteLine($"Pending Jobs: {printer.PendingJobs}");
            Console.WriteLine($"Printing: {printer.PrintNext()}"); // Thesis
            Console.WriteLine($"Printing: {printer.PrintNext()}"); // Meme

            try { printer.PrintNext(); } // Error intencional
            catch (Exception ex) { Console.WriteLine($"[Error]: {ex.Message}"); }


            // 3. PRUEBA DE LINKED LIST (Playlist)
            Console.WriteLine("\n--- 3. Music Playlist (LinkedList<T>) ---");
            var playlist = new MusicPlaylist();
            playlist.AddSong("Bohemian Rhapsody");
            playlist.AddSong("Hotel California");
            playlist.AddSong("Imagine");

            Console.WriteLine($"Playing: {playlist.GetCurrentSong()}"); // Bohemian

            playlist.Next();
            Console.WriteLine($"Skipped to: {playlist.GetCurrentSong()}"); // Hotel California

            playlist.Next();
            Console.WriteLine($"Skipped to: {playlist.GetCurrentSong()}"); // Imagine

            try
            {
                Console.WriteLine("Trying to skip...");
                playlist.Next();
            }
            catch (Exception ex) { Console.WriteLine($"[Error]: {ex.Message}"); }

            Console.WriteLine("\nPruebas finalizadas.");
            Console.ReadKey();
        }
    }
}