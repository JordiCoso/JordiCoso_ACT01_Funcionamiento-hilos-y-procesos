namespace Ejercicio_6___Cuenta_bancaria
{
    class Cuenta
    {
        private int saldo;
        public Cuenta(int inicial)
        {
            saldo = inicial;
        }
        public int Saldo { get { return saldo; } }
        public void Ingresar(int cantidad)
        {
            saldo += cantidad;
        }
        public void Retirar(int cantidad)
        {
            saldo -= cantidad;
        }
    }
    class Ej6
    {
        static Object cerrojo = new Object();
        static void Main()
        {
            //Cuenta c = new Cuenta(10000);
            Cuenta c = new Cuenta(0);
            Thread ing = new Thread(() =>
            {
                //for (int i = 0; i < 500000; i++) lock (cerrojo)
                for (int i = 0; i < 5; i++) lock (cerrojo)
                {
                    Monitor.PulseAll(cerrojo);
                    Console.WriteLine("Ingreso");
                    c.Ingresar(10);
                    Console.WriteLine($"Saldo actual: {c.Saldo}");
                    Thread.Sleep(100);
                }
            });
            Thread ret = new Thread(() =>
            {
                //for (int i = 0; i < 500000; i++) lock (cerrojo)
                for (int i = 0; i < 1; i++) lock (cerrojo)
                {
                    int restante;

                    do
                    {
                        restante = c.Saldo - 50;
                        Console.WriteLine($"Restante: {restante}");
                        if (restante < 0) Monitor.Wait(cerrojo);
                    } while (restante < 0);
                    //c.Retirar(10);
                    Console.WriteLine("Retirada");
                    c.Retirar(50);
                    Console.WriteLine($"Saldo restante: {c.Saldo}");
                }
            });
            ing.Start();
            ret.Start();
            ing.Join();
            ret.Join();
            //Console.WriteLine($"Saldo final: {c.Saldo} (esperado 10000)");
            Console.WriteLine($"Saldo final: {c.Saldo} (esperado 0)");
        }
    }
}
