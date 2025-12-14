using System;
using System.Collections.Generic; // Aquí viven las clases predefinidas

namespace DynamicCollections.Core
{
    // CASO 1: PILA (STACK) -> Historial de Navegación
    public class BrowserHistory
    {
        // Usamos la clase predefinida Stack<T>
        private readonly Stack<string> _historyStack;

        public BrowserHistory()
        {
            _historyStack = new Stack<string>();
        }

        public void VisitPage(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be empty.");

            _historyStack.Push(url);
        }

        public string GoBack()
        {
            if (_historyStack.Count == 0)
                throw new InvalidOperationException("No history available to go back.");

            return _historyStack.Pop();
        }

        public string CurrentPage => _historyStack.Count > 0 ? _historyStack.Peek() : "New Tab";
    }

    // CASO 2: COLA (QUEUE) -> Cola de Impresión
    public class PrinterSpooler
    {
        // Usamos la clase predefinida Queue<T>
        private readonly Queue<string> _printQueue;

        public PrinterSpooler()
        {
            _printQueue = new Queue<string>();
        }

        public void AddDocument(string documentName)
        {
            _printQueue.Enqueue(documentName);
        }

        public string PrintNext()
        {
            if (_printQueue.Count == 0)
                throw new InvalidOperationException("Spooler is empty. Nothing to print.");

            return _printQueue.Dequeue();
        }

        public int PendingJobs => _printQueue.Count;
    }

    // CASO 3: LISTA ENLAZADA (LINKED LIST) -> Playlist de Música
    public class MusicPlaylist
    {
        // Usamos la clase predefinida LinkedList<T> (Doblemente enlazada en C#)
        private readonly LinkedList<string> _songs;
        private LinkedListNode<string> _currentSongNode;

        public MusicPlaylist()
        {
            _songs = new LinkedList<string>();
        }

        public void AddSong(string title)
        {
            _songs.AddLast(title);
            // Si es la primera canción, la marcamos como actual
            if (_currentSongNode == null) _currentSongNode = _songs.First;
        }

        public string GetCurrentSong()
        {
            return _currentSongNode?.Value ?? "No song selected";
        }

        public void Next()
        {
            if (_currentSongNode == null || _currentSongNode.Next == null)
                throw new InvalidOperationException("End of playlist reached.");

            _currentSongNode = _currentSongNode.Next;
        }

        public void Previous()
        {
            if (_currentSongNode == null || _currentSongNode.Previous == null)
                throw new InvalidOperationException("This is the first song.");

            _currentSongNode = _currentSongNode.Previous;
        }

        // Método para visualizar sin exponer la lista interna (Clean Code)
        public IEnumerable<string> GetAllSongs()
        {
            return _songs;
        }
    }
}