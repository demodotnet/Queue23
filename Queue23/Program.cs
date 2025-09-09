using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queue23
{
    /*
     * A queue is a linear data structure that follows the FIFO(First in First Out) primciple/
     * The first element added is the first one to be removed just like
     * people standing in line at a movie ticket counter.
     * 
     * Queue<T> class is part of the System.Collections.generic namepsace.
     * 
     * Operations:
     * Enqueue():Adds an item to the end of the queue.
     * 
     * Dequeue(): Removes and returns the item at the front.
     * 
     * Peek():Return the item at the front without removing it.
     * 
     * Count(): Return the number of items in the queue.
     * 
     * Clear(): Removes all items from the queue.

     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> myqueue = new Queue<string>();
            myqueue.Enqueue("a");
            myqueue.Enqueue("Teja");
            myqueue.Enqueue("Praveen");
            myqueue.Enqueue("Kondal");
            myqueue.Enqueue("Azhar");
            myqueue.Enqueue("yagnika");
            myqueue.Enqueue("Kavya");
            myqueue.Enqueue("Hemanth");
            foreach (var item in myqueue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Remove an element");
            myqueue.Dequeue();
            foreach(var item in myqueue)
            { Console.WriteLine(item); }
            Console.WriteLine("Peek an element");
            myqueue.Peek();
            foreach(var item in myqueue)
                { Console.WriteLine(item); }
            Console.WriteLine("Number of elements in {0}",myqueue.Count);

            myqueue.Clear();

        }
    }
}
