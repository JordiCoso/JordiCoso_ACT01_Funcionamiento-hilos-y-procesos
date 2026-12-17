using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_9._Proyecto_transacciones_bancarias
{
    class Banco
    {
        private readonly Object cerrojo = new Object();
        private CuentaBancaria[] cuentas = new CuentaBancaria[5];
        private int aceptadas = 0;
        private int rechazadas = 0;

        public CuentaBancaria[] Cuentas { get { return cuentas; } }
        public int Aceptadas { get { return aceptadas; } }
        public int Rechazadas { get { return rechazadas; } }

        public Banco()
        {
            for (int i = 0; i < cuentas.Length; i++)
            {
                cuentas[i] = new CuentaBancaria(1000);
            }
        }
        public void Transferir(Transaccion transaccion)
        {
            lock (cerrojo)
            {
                CuentaBancaria? origen = transaccion.CuentaOrigen;
                CuentaBancaria? destino = transaccion.CuentaDestino;

                // En caso de que por algun motivo se cuele un null lo ignora (Seria un aviso que se ha colado)
                if (origen == null || destino == null)
                {
                    Monitor.PulseAll(cerrojo);
                    return;
                }

                int cantidad = transaccion.Cantidad;

                int retiradoSaldo = origen.Saldo - cantidad;

                if (retiradoSaldo < 0)
                {
                    rechazadas++;
                }
                else
                {
                    origen.Retirar(cantidad);
                    destino.Ingresar(cantidad);

                    aceptadas++;
                }

                Monitor.PulseAll(cerrojo);
            }
        }
    }
}
