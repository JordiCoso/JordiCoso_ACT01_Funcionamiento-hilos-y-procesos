namespace Ejercicio_3___Suma_por_tramos
{
    class Sumador
    {
        private readonly int[] datos;
        private readonly int ini, fin; // tramo [ini, fin)
        public long Resultado { get; private set; }
        public Sumador(int[] datos, int ini, int fin)
        {
            this.datos = datos;
            this.ini = ini;
            this.fin = fin;
        }
        public void Run()
        {
            for (int i = ini; i < fin; i++)
            {
                Resultado += datos[i];
            }
        }
    }
    internal class Program
    {
        //static int tramo = 1000 / 4;
        static int tramo = 1000 / 8;
        static int[] valores = new int[1000];
        static void Main(string[] args)
        {
            for (int i = 0; i < valores.Length; i++)
            {
                valores[i] = i + 1;
            }

            Sumador s1 = new Sumador(valores, 0, tramo);
            Sumador s2 = new Sumador(valores, tramo, tramo * 2);
            Sumador s3 = new Sumador(valores, tramo * 2, tramo * 3);
            Sumador s4 = new Sumador(valores, tramo * 3, tramo * 4);
            Sumador s5 = new Sumador(valores, tramo * 4, tramo * 5);
            Sumador s6 = new Sumador(valores, tramo * 5, tramo * 6);
            Sumador s7 = new Sumador(valores, tramo * 6, tramo * 7);
            Sumador s8 = new Sumador(valores, tramo * 7, tramo * 8);

            Thread ts1 = new Thread(s1.Run);
            Thread ts2 = new Thread(s2.Run);
            Thread ts3 = new Thread(s3.Run);
            Thread ts4 = new Thread(s4.Run);
            Thread ts5 = new Thread(s5.Run);
            Thread ts6 = new Thread(s6.Run);
            Thread ts7 = new Thread(s7.Run);
            Thread ts8 = new Thread(s8.Run);

            long resultado = 0;

            ts1.Start();
            ts2.Start();
            ts3.Start();
            ts4.Start();
            ts5.Start();
            ts6.Start();
            ts7.Start();
            ts8.Start();

            ts1.Join();
            ts2.Join();
            ts3.Join();
            ts4.Join();
            ts5.Join();
            ts6.Join();
            ts7.Join();
            ts8.Join();

            resultado += s1.Resultado;
            resultado += s2.Resultado;
            resultado += s3.Resultado;
            resultado += s4.Resultado;
            resultado += s5.Resultado;
            resultado += s6.Resultado;
            resultado += s7.Resultado;
            resultado += s8.Resultado;

            Console.WriteLine(resultado);
        }
    }
}
