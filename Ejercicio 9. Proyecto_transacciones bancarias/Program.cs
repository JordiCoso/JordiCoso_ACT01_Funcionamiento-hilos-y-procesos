namespace Ejercicio_9._Proyecto_transacciones_bancarias
{

    internal class Program
    {
        private const int cantidadTransacciones = 200;

        // Tenemos que hacer 3 ..\ ya que la carpeta de ejecucion esta en bin\debug\net10.0
        private const string archivoPath = @"..\..\..\ArchivoTransacciones\transacciones.txt";
        static void Main(string[] args)
        {
            Banco banco = new Banco();
            BufferTransacciones buffer = new BufferTransacciones(10);
            Thread[] hilosTrabajadores = new Thread[3];

            /*
            // Creamos la instancia de clase lector
            Lector lector = new Lector(buffer, banco.Cuentas, hilosTrabajadores.Length, cantidadTransacciones);
            */

            // Version leyendo desde archivo
            LectorArchivo lector = new LectorArchivo(buffer, banco.Cuentas, hilosTrabajadores.Length, archivoPath);

            // Creamos un hilo con la funcion Run de la instancia Lector
            Thread hiloLector = new Thread(lector.Run);

            // Generamos tantos hilos de trabajador con la instancia de Trabajador como caben en la lista.
            for (int i = 0; i < hilosTrabajadores.Length; i++)
            {
                hilosTrabajadores[i] = new Thread(new Trabajador(buffer, banco).Run);
            }

            // Iniciamos el hilo Lector
            hiloLector.Start();

            // Iniciamos todos los hilos trabajadores
            foreach (Thread c in hilosTrabajadores)
                c.Start();

            // Esperamos a que termine de generar las transacciones
            hiloLector.Join();

            // Esperamos a todos los hilos trabajadores
            foreach (Thread c in hilosTrabajadores)
                c.Join();


            // Autocomprobación
            int sumaSueldosTotal = 0;
            foreach (CuentaBancaria cuenta in banco.Cuentas) sumaSueldosTotal += cuenta.Saldo;
            Console.WriteLine($"Saldo total: {sumaSueldosTotal} Total transferencias: {banco.Aceptadas + banco.Rechazadas} Aceptadas: {banco.Aceptadas} Rechazadas: {banco.Rechazadas}");
        }
    }
}
