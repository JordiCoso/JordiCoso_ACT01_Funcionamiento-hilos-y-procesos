using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_9._Proyecto_transacciones_bancarias
{
    class CuentaBancaria
    {
        private int saldo;
        public CuentaBancaria(int inicial)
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
}
