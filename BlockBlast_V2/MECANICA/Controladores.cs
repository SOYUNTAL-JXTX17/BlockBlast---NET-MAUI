using BlockBlast_V2.INTERFAZ;
using BlockBlast_V2.OBJETOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlockBlast_V2.MECANICA
{
    public class Controladores
    {
        // MÉTODO DE LÓGICA AL SOLTAR UN BLOQUE EN LA TABLA
        public static async Task ManejarSoltarBloque(int tablaColDestino, int tablaFilaDestino, Page owner, 
            Label recordLabel, Label recordMaximo, StackLayout spawnerBloquesLayout)
        {
            IntPartida? paginaPadre = owner as IntPartida;

            int contadorPuntos = 0;

            /*
            tablaColDestino = tablaColDestino - 1;
            tablaFilaDestino = tablaFilaDestino - 1;
            */

            if (paginaPadre.grupoActualSpawner != null && paginaPadre.grupoActualSpawner.Count != 0)
            {
                // 1. Validar si todo el grupo cabe en el tablero y si las celdas están libres
                bool cabeEnTablero = true;

                foreach (int[] coord in paginaPadre.grupoActualSpawner)
                {
                    int filaDestino = tablaFilaDestino + coord[0];
                    int colDestino = tablaColDestino + coord[1];

                    // Comprobar límites de la tabla principal (10x10)
                    if (filaDestino >= paginaPadre.filasTabla || colDestino >= paginaPadre.columnasTabla /*|| filaDestino < 0 || colDestino < 0*/)
                    {
                        cabeEnTablero = false;
                        break;
                    }

                    int indexTablero = (filaDestino * paginaPadre.columnasTabla) + colDestino;

                    // Comprobar si la celda de la tabla principal ya está ocupada
                    if (paginaPadre.bloquesTabla[indexTablero].BackgroundColor != Colors.DarkGray)
                    {
                        cabeEnTablero = false;
                        break;
                    }
                    else contadorPuntos++;
                }

                if (!cabeEnTablero)
                {
                    await IntPartida.MostrarMensaje(owner, "No cabe aquí o la celda está ocupada");
                }
                else
                {
                    // 2. Si cabe, colocamos los bloques en la tabla principal utilizando el mismo mapeo lineal
                    foreach (int[] coord in paginaPadre.grupoActualSpawner)
                    {
                        int filaDestino = tablaFilaDestino + coord[0];
                        int colDestino = tablaColDestino + coord[1];

                        // Índice en la tabla principal (10x10)
                        int indexTablero = (filaDestino * paginaPadre.columnasTabla) + colDestino;

                        // Índice correspondiente dentro de la cuadrícula del spawner (3x3)
                        int indexSpawner = (coord[0] * paginaPadre.columnasGrupoBloques) + coord[1];

                        // Cambiar el color del bloque en la tabla por el color que tenía en el spawner
                        paginaPadre.bloquesTabla[indexTablero].BackgroundColor = paginaPadre.grupoBloques[indexSpawner].BackgroundColor;
                    }

                    // 3. Limpiar el spawner actual y generar uno nuevo para el siguiente turno
                    Partida.ActualizarSpawner(spawnerBloquesLayout, owner);

                    // 4. Incrementar el record
                    recordLabel.Text = Partida.ActualizarRecord(contadorPuntos, paginaPadre.record);

                    paginaPadre.record = int.Parse(recordLabel.Text);

                    // 5. Verificar si el record actual es mayor que el record anterior guardado
                    recordMaximo.Text = Partida.ActualizarRecordMaximo(paginaPadre.record);

                    // 6. Comprobar si hay filas/columnas rellenas y si las hay, vaciarlas
                    Calculos.ComprobarFilasColumnasRellenas(paginaPadre.columnasTabla, paginaPadre.filasTabla, paginaPadre.tabla, paginaPadre.bloquesTabla, recordLabel, paginaPadre.record);
                }
            }
        }

        // METODO PARA EVALUAR SI QUEDAN ESPACIOS DISPONIBLES PARA EL GRUPO DE BLOQUES ACTUAL
        public static bool HayEspacioEnTabla(int columnasTabla, int filasTabla, List<Bloque> listaBloquesTabla, List<int[]> gBloquesSpawner)
        {
            // PROCESO
            for (int fila = 0; fila < filasTabla; fila++)
            {
                for (int col = 0; col < columnasTabla; col++)
                {
                    bool cabeEnTablero = true;

                    foreach (int[] coord in gBloquesSpawner)
                    {
                        int filaDestino = fila + coord[0];
                        int colDestino = col + coord[1];

                        // Comprobar límites de la tabla principal (10x10)
                        if (filaDestino >= filasTabla || colDestino >= columnasTabla /*|| filaDestino < 0 || colDestino < 0*/)
                        {
                            cabeEnTablero = false;
                            break;
                        }

                        int indexTablero = (filaDestino * columnasTabla) + colDestino;

                        // Comprobar si la celda de la tabla principal ya está ocupada
                        if (listaBloquesTabla[indexTablero].BackgroundColor != Colors.DarkGray)
                        {
                            cabeEnTablero = false;
                            break;
                        }
                    }

                    if (cabeEnTablero)
                    {
                        return true;
                    }

                }
            }
            
            // SALIDA - Método
            return false;
        }

        // MÉTODO PARA RESTAURAR LAS CELDAS A SU COLOR ORIGINAL (DarkGray)
        public static void LimpiarVistaPrevia(Page owner)
        {
            IntPartida? paginaPadre = owner as IntPartida;

            // Recorremos el array de indices de bloques de previsualización para cambiar cada bloque de previsualización
            foreach (int index in paginaPadre.indicesPreviaActual)
            {
                if (paginaPadre.bloquesTabla[index].BackgroundColor == Colors.Gray)
                {
                    paginaPadre.bloquesTabla[index].BackgroundColor = Colors.DarkGray;
                }
            }

            // Restauramos la lista de indices de bloques de previsualización
            paginaPadre.indicesPreviaActual.Clear();
        }

        // MÉTODO PARA MOSTRAR LA VISTA PREVIA MIENTRAS SE ARRASTRA
        public static void MostrarVistaPrevia(int tablaColDestino, int tablaFilaDestino, Page owner)
        {
            IntPartida? paginaPadre = owner as IntPartida;

            /*
            tablaColDestino = tablaColDestino - 1;
            tablaFilaDestino = tablaFilaDestino - 1;
            */

            // 1. Limpiar la previsualización anterior antes de calcular la nueva
            LimpiarVistaPrevia(paginaPadre);

            if (paginaPadre.grupoActualSpawner != null && paginaPadre.grupoActualSpawner.Count != 0)
            {
                bool cabeEnTablero = true;
                List<int> nuevosIndicesPrevia = new List<int>();

                // 2. Validar si el grupo cabe a partir de la celda sobre la que está pasando el cursor/dedo
                foreach (int[] coord in paginaPadre.grupoActualSpawner)
                {
                    int filaDestino = tablaFilaDestino + coord[0];
                    int colDestino = tablaColDestino + coord[1];

                    // Comprobar límites de la tabla principal (10x10)
                    if (filaDestino >= paginaPadre.filasTabla || colDestino >= paginaPadre.columnasTabla || filaDestino < 0 || colDestino < 0)
                    {
                        cabeEnTablero = false;
                    }

                    // Comprobar si la celda ya está ocupada
                    if (cabeEnTablero)
                    {
                        // Índice en la tabla principal (10x10)
                        int indexTablero = (filaDestino * paginaPadre.columnasTabla) + colDestino;

                        if (paginaPadre.bloquesTabla[indexTablero].BackgroundColor != Colors.DarkGray)
                        {
                            cabeEnTablero = false;
                        }

                        if (cabeEnTablero) nuevosIndicesPrevia.Add(indexTablero);
                    }
                }

                // 3. Si cabe en el tablero, pintamos temporalmente las celdas de color gris claro
                if (cabeEnTablero)
                {
                    foreach (int index in nuevosIndicesPrevia)
                    {
                        paginaPadre.indicesPreviaActual.Add(index); // Añadir indices de los bloques de previsualizacion
                        paginaPadre.bloquesTabla[index].BackgroundColor = Colors.Gray; // Color de previsualización
                    }
                }
            }
        }
    }
}
