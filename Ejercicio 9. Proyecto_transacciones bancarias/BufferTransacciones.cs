using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Ejercicio_9._Proyecto_transacciones_bancarias
{
    class BufferTransacciones
    {
        private readonly Transaccion[] datos;
        private int sigEnt, sigSal, ocupados;
        private readonly object cerrojo = new object();
        public BufferTransacciones(int tam)
        {
            datos = new Transaccion[tam];
        }
        public void Almacenar(Transaccion transaccion)
        {
            lock (cerrojo)
            {
                while (ocupados == datos.Length)
                    Monitor.Wait(cerrojo);
                datos[sigEnt] = transaccion;
                sigEnt = (sigEnt + 1) % datos.Length;
                ocupados++;
                Monitor.PulseAll(cerrojo);
            }
        }
        public Transaccion Extraer()
        {
            lock (cerrojo)
            {
                while (ocupados == 0)
                    Monitor.Wait(cerrojo);
                Transaccion transaccion = datos[sigSal];
                sigSal = (sigSal + 1) % datos.Length;
                ocupados--;
                Monitor.PulseAll(cerrojo);
                return transaccion;
            }
        }
    }

}
