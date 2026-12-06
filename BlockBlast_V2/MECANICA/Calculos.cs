using System;
using System.Collections.Generic;
using System.Text;
using BlockBlast_V2.OBJETOS;

namespace BlockBlast_V2.MECANICA
{
    public class Calculos
    {
        public static void ComprobarFilasColumnasRellenas(int columnasTabla, int filasTabla, 
            TablaBloques tabla, List<Bloque> listaBloquesTabla, Label recordLabel, int recordActual)
        {
            // TODO: Almacenar las filas y columnas detectadas como completas en un array de bloques y después de almacenarlas, vaciarlas

            // RECURSOS
            List<int> indicesBloquesFilasRellenas = [];
            List<int> indicesBloquesColumnasRellenas = [];

            bool filaCompleta;
            bool columnaCompleta;
            bool filasColumnasCompletas = false;
            int contadorPuntos = 0;

            int indiceFilas = 0;
            int indiceColumnas = 0;

            // PROCESO
            if (tabla != null)
            {
                // 1. Buscar columnas rellenas
                for (indiceColumnas = 0; indiceColumnas < columnasTabla; indiceColumnas++)
                {
                    columnaCompleta = true;

                    for (indiceFilas = 0; indiceFilas < filasTabla; indiceFilas++)
                    {
                        int index = (indiceFilas * columnasTabla) + indiceColumnas;

                        if (listaBloquesTabla[index].BackgroundColor == Colors.DarkGray) columnaCompleta = false;
                    }

                    if (columnaCompleta)
                    {
                        for (indiceFilas = 0; indiceFilas < filasTabla; indiceFilas++)
                        {
                            int index = (indiceFilas * columnasTabla) + indiceColumnas;

                            indicesBloquesColumnasRellenas.Add(index);
                        }
                    }

                }

                // 1. Buscar filas rellenas
                for (indiceFilas = 0; indiceFilas < filasTabla; indiceFilas++)
                {
                    filaCompleta = true;

                    for (indiceColumnas = 0; indiceColumnas < columnasTabla; indiceColumnas++)
                    {
                        int index = (indiceFilas * columnasTabla) + indiceColumnas;

                        if (listaBloquesTabla[index].BackgroundColor == Colors.DarkGray) filaCompleta = false;
                    }

                    if (filaCompleta)
                    {
                        for (indiceColumnas = 0; indiceColumnas < columnasTabla; indiceColumnas++)
                        {
                            int index = (indiceFilas * columnasTabla) + indiceColumnas;

                            indicesBloquesFilasRellenas.Add(index);
                        }
                    }

                }

                // Esto es opcional
                if ((indicesBloquesFilasRellenas != null && indicesBloquesFilasRellenas.Count >= 10) 
                    && (indicesBloquesColumnasRellenas != null && indicesBloquesColumnasRellenas.Count >= 10))
                {
                    filasColumnasCompletas = true;

                    /* 1. Recorrer la lista mas grande mientras que se evalua si cada indice suyo
                    tiene el mismo valor que el valor del indice de la otra fila */

                    for (int i = 0; i < indicesBloquesFilasRellenas.Count; i++)
                    {
                        for (int j = 0; j < indicesBloquesColumnasRellenas.Count; j++)
                        {
                            if (indicesBloquesFilasRellenas[i] == indicesBloquesColumnasRellenas[j])
                            {
                                indicesBloquesColumnasRellenas.RemoveAt(j);
                            }

                        }

                        listaBloquesTabla[indicesBloquesFilasRellenas[i]].BackgroundColor = Colors.DarkGray;

                        contadorPuntos++;
                    }

                    for (int i = 0; i < indicesBloquesColumnasRellenas.Count; i++)
                    {
                        listaBloquesTabla[indicesBloquesColumnasRellenas[i]].BackgroundColor = Colors.DarkGray;

                        contadorPuntos++;
                    }


                }

                // 2.
                if (!filasColumnasCompletas)
                {
                    if (indicesBloquesFilasRellenas != null && indicesBloquesFilasRellenas.Count >= 10)
                    {
                        for (int i = 0; i < indicesBloquesFilasRellenas.Count; i++)
                        {
                            contadorPuntos++;
                            listaBloquesTabla[indicesBloquesFilasRellenas[i]].BackgroundColor = Colors.DarkGray;
                        }
                    }

                    if (indicesBloquesColumnasRellenas != null && indicesBloquesColumnasRellenas.Count >= 10)
                    {
                        for (int i = 0; i < indicesBloquesColumnasRellenas.Count; i++)
                        {
                            contadorPuntos++;
                            listaBloquesTabla[indicesBloquesColumnasRellenas[i]].BackgroundColor = Colors.DarkGray;
                        }
                    }
                }

                // 3.
                recordLabel.Text = Partida.ActualizarRecord(contadorPuntos, recordActual);
            }
        }
    }
}
