using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_9._Proyecto_transacciones_bancarias
{
    class Transaccion
    {
        private CuentaBancaria? origen;
        private CuentaBancaria? destino;
        private int cantidad;

        public CuentaBancaria? CuentaOrigen { get { return origen; } }
        public CuentaBancaria? CuentaDestino { get { return destino; } }
        public int Cantidad { get { return cantidad; } }

        public Transaccion(CuentaBancaria? origen, CuentaBancaria? destino, int cantidad)
        {
            this.origen = origen;
            this.destino = destino;
            this.cantidad = cantidad;
        }
    }
}
