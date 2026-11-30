namespace EJERCICIO_2___Pares_e_impares
{
    class Contador
    {
        private readonly string name;
        private readonly bool par;

        public Contador(string name, bool par)
        {
            this.name = name;
            this.par = par;
        }

        public void Run()
        {
            //for (int i = 0; i <= 10; i++)
            for (int i = 0; i <= 1000; i++)
            {
                if (par)
                {
                    if (i % 2 == 0)
                    {
                        Console.WriteLine($"{name}: {i}");
                        //Thread.Sleep(100);
                    }

                }
                else
                {
                    if (i % 2 != 0)
                    {
                        Console.WriteLine($"{name}: {i}");
                        //Thread.Sleep(100);
                    }
                }
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Contador pares = new Contador("Pares", true);
            Contador impares = new Contador("Impares", false);

            Thread tpares = new Thread(pares.Run);
            Thread timpares = new Thread(impares.Run);

            tpares.Start();
            timpares.Start();

            tpares.Join();
            timpares.Join();

            Console.WriteLine("Fin");
        }
    }
}
