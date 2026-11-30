namespace EJERCICIO_1___Start___y_Run__
{
    class Saludo
    {
        private readonly string nombre;
        public Saludo(string nombre)
        {
            this.nombre = nombre;
        }
        public void Run()
        {
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"{nombre}: {i}");
                Thread.Sleep(100);
            }
        }
    }
    class Ej1
    {
        static void Main()
        {
            Saludo a = new Saludo("Ana");
            Saludo b = new Saludo("Beto");

            Thread ta = new Thread(a.Run);
            Thread tb = new Thread(b.Run);

            ta.Start();
            tb.Start();

            ta.Join();
            tb.Join();

            Console.WriteLine("Fin de Main");
        }
    }
}
