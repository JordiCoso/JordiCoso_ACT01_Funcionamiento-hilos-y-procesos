using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_9._Proyecto_transacciones_bancarias
{
    class Trabajador
    {// Este otro pibiño las ejecuta con Transferir
        BufferTransacciones buffer;
        Banco banco;
        public Trabajador(BufferTransacciones buffer, Banco banco)
        {
            this.buffer = buffer;
            this.banco = banco;
        }

        public void Run()
        {
            Transaccion transaccion;

            // Extrae la transaccion y si no tiene el aviso (-1) envia a transferir
            do
            {
                transaccion = buffer.Extraer();
                if (transaccion.Cantidad != -1)
                    banco.Transferir(transaccion);
            } while (transaccion.Cantidad != -1);
        }
    }
}
