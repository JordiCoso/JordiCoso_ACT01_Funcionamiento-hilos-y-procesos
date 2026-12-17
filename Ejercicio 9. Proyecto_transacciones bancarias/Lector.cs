using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_9._Proyecto_transacciones_bancarias
{
    class Lector
    {// Este pibiño crea los Transaccion y los guarda en un buffer

        BufferTransacciones buffer;
        CuentaBancaria[] cuentas;
        int cantidadTrabajadores;
        int cantidadTransacciones;
        public Lector(BufferTransacciones buffer, CuentaBancaria[] cuentas, int cantidadTrabajadores, int cantidadTransacciones)
        {
            this.buffer = buffer;
            this.cuentas = cuentas;
            this.cantidadTrabajadores = cantidadTrabajadores;
            this.cantidadTransacciones = cantidadTransacciones;
        }

        public void Run()
        {
            Random rand = new Random();

            // Generamos transacciones aleatorias
            for (int i = 0; i < cantidadTransacciones; i++)
            {
                int origenIndex;
                int destinoIndex;

                do
                {
                    origenIndex = rand.Next(cuentas.Length);
                    destinoIndex = rand.Next(cuentas.Length);
                } while (origenIndex == destinoIndex);

                int cantidad = rand.Next(600) + 1; // (0 - 599) + 1 -> 1 - 600

                Transaccion transaccion = new Transaccion(cuentas[origenIndex], cuentas[destinoIndex], cantidad);

                buffer.Almacenar(transaccion);

            }

            // Genera los avisos para parar a los trabajadores.

            int avisoFinalTramo = -1;

            for (int i = 0; i < cantidadTrabajadores; i++)
            {
                buffer.Almacenar(new Transaccion(null, null, avisoFinalTramo));
            }
        }
    }
}
