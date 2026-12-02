namespace Ejercicio_4___Estados_de_un_hilo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread t = new Thread(() => Thread.Sleep(500));
            Console.WriteLine(t.IsAlive);
            Console.WriteLine(t.ThreadState); // (1)
            t.Start();
            Console.WriteLine(t.ThreadState); // (2)
            //Thread.Sleep(100);
            Console.WriteLine(t.ThreadState); // (3)
            t.Join();
            Console.WriteLine(t.ThreadState); // (4)
            Console.WriteLine(t.IsAlive); // (5)
        }
    }
}
