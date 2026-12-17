using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_9._Proyecto_transacciones_bancarias
{
    class LectorArchivo
    {
        BufferTransacciones buffer;
        CuentaBancaria[] cuentas;
        int cantidadTrabajadores;
        string archivoPath;
        public LectorArchivo(BufferTransacciones buffer, CuentaBancaria[] cuentas, int cantidadTrabajadores, string archivoPath)
        {
            this.buffer = buffer;
            this.cuentas = cuentas;
            this.cantidadTrabajadores = cantidadTrabajadores;
            this.archivoPath = archivoPath;
        }

        public void Run()
        {
            if (File.Exists(archivoPath))
            {
                string[] lineasArchivo = File.ReadAllLines(archivoPath);

                foreach (string linea in lineasArchivo)
                {
                    string[] palabras = linea.Split(",");

                    // Si coincide con 3 valores (cuenta origen, cuenta destino, cantidad)
                    if (palabras.Length == 3)
                    {
                        // Si son numeros validos los ponemos en sus variables
                        if (int.TryParse(palabras[0].Trim(), out int origenIndex)
                            && int.TryParse(palabras[1].Trim(), out int destinoIndex)
                            && int.TryParse(palabras[2].Trim(), out int cantidad))
                        {
                            // Comprobamos que sean valores validos para cada campo
                            // y que no sean el mismo el destino que el origen
                            if (origenIndex >= 0
                                && origenIndex < cuentas.Length
                                && destinoIndex >= 0
                                && destinoIndex < cuentas.Length
                                && cantidad > 0
                                && origenIndex != destinoIndex)
                            {
                                Transaccion transaccion = new Transaccion(cuentas[origenIndex], cuentas[destinoIndex], cantidad);
                                buffer.Almacenar(transaccion);
                            }
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Archivo no encontrado");
            }

            // Igualmente ponemos los avisos para que no se queden esperando
            // tanto si hay valores como si no.

            // Genera los avisos para parar a los trabajadores.

            int avisoFinalTramo = -1;

            for (int i = 0; i < cantidadTrabajadores; i++)
            {
                buffer.Almacenar(new Transaccion(null, null, avisoFinalTramo));
            }
        }
    }
}
