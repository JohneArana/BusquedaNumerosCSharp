using System;

namespace BusquedaNumerosCSharp.Structures
{
    public class BinarySearchTree
    {
        private Nodo? raiz;

        // ===============================
        // INSERTAR VALOR
        // ===============================
        public void Insertar(int valor)
        {
            raiz = InsertarRec(raiz, valor);
        }

        private Nodo InsertarRec(Nodo actual, int valor)
        {
            // Si está vacío, crear nodo
            if (actual == null)
                return new Nodo(valor);

            if (valor < actual.Valor)
                actual.Izquierda = InsertarRec(actual.Izquierda, valor);

            else if (valor > actual.Valor)
                actual.Derecha = InsertarRec(actual.Derecha, valor);

            return actual;
        }

        // ===============================
        // BUSCAR VALOR
        // ===============================
        public bool Buscar(int valor)
        {
            return BuscarRec(raiz, valor);
        }

        private bool BuscarRec(Nodo actual, int valor)
        {
            if (actual == null)
                return false;

            if (actual.Valor == valor)
                return true;

            if (valor < actual.Valor)
                return BuscarRec(actual.Izquierda, valor);

            return BuscarRec(actual.Derecha, valor);
        }
    }
}