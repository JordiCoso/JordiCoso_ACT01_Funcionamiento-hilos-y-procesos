namespace Ejercicio_5___Condiciones_de_carrera
{
    class Contador
    {
        public int Valor;
        public void Incrementar()
        {
            Valor++;
        }
    }
    class Ej5
    {
        const int HILOS = 4, VUELTAS = 100000;

        // Version 1
        //static private Object cerrojo = new Object();
        static void Main()
        {
            Contador c = new Contador();
            Thread[] t = new Thread[HILOS];
            for (int i = 0; i < HILOS; i++)
            {
                t[i] = new Thread(() =>
                {

                    for (int j = 0; j < VUELTAS; j++)
                        // Version 1
                        //lock(cerrojo)
                        //    c.Incrementar();

                        // Version 2
                        Interlocked.Increment(ref c.Valor);
                });
                t[i].Start();
            }
            foreach (Thread h in t)
                h.Join();
            Console.WriteLine($"Esperado: {HILOS * VUELTAS} Obtenido: {c.Valor}");
        }
    }
}
