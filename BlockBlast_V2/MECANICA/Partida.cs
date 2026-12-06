using BlockBlast_V2.INTERFAZ;
using BlockBlast_V2.OBJETOS;
using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlockBlast_V2.MECANICA
{
    public class Partida
    {
        public static void ActualizarSpawner(StackLayout lSpawnerBloques, Page owner)
        {
            lSpawnerBloques.Children.Clear();

            TablaBloques sGrupoBloques = IntPartida.CrearTabla(3, 3, "grupo", owner);

            lSpawnerBloques.Children.Add(sGrupoBloques);
        }

        public static string ActualizarRecord(int numBloquesAnadidos, int recordActual)
        {
            string nuevoLabelRecord = "";
            int nuevoRecord = 0;

            nuevoRecord = recordActual + (numBloquesAnadidos * 10);

            nuevoLabelRecord = $"{nuevoRecord}";

            return nuevoLabelRecord;
        }

        public static string ActualizarRecordMaximo(int recordActual)
        {
            // RECURSO
            string cadena = "";
            int recordAnterior = Preferences.Get("RecordBlockBlast", 0);
            int nuevoRecord = recordAnterior;

            // PROCESO
            if (recordAnterior == 0)
            {
                // GUARDAR EL NUEVO RÉCORD LOCALMENTE
                Preferences.Set("RecordBlockBlast", recordActual);
                nuevoRecord = recordActual;
            }
            else
            {
                if (recordActual > recordAnterior)
                {
                    // GUARDAR EL NUEVO RÉCORD LOCALMENTE
                    Preferences.Set("RecordBlockBlast", recordActual);
                    nuevoRecord = recordActual;
                }
            }

            // 
            cadena = $"{nuevoRecord}";

            // SALIDA - Método
            return cadena;
        }

        public static List<int[]> GenerarGrupoBloques()
        {
            // RECURSOS
            List<int[]> listaFilasColumnasBloques = new List<int[]>();
            int tipoGrupo = 0;
            Random random = new Random();

            // PROCESO
            // 1. Generar un número aleatorio
            tipoGrupo = random.Next(1, 6);

            // 2. Dependiendo del número aleatorio que salga, se asignará a cada array de la lista un par de índices distintos.
            switch (tipoGrupo)
            {
                case 1: // Línea horizontal de 3 bloques (3 bloques)
                    for (int i = 0; i < 3; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 1;

                    listaFilasColumnasBloques[2][0] = 0;
                    listaFilasColumnasBloques[2][1] = 2;

                    break;

                case 2: // Bloque individual (1 bloque)
                    for (int i = 0; i < 1; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    break;

                case 3: // Línea vertical de 3 bloques (3 bloques)
                    for (int i = 0; i < 3; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 0;

                    listaFilasColumnasBloques[2][0] = 2;
                    listaFilasColumnasBloques[2][1] = 0;

                    break;

                case 4: // Línea horizontal de 2 bloques (2 bloques)
                    for (int i = 0; i < 2; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 1;

                    break;

                case 5: // Línea vertical de 2 bloques (2 bloques)
                    for (int i = 0; i < 2; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 0;

                    break;
            }
            /*
            switch (tipoGrupo)
            {
                case 1: // L derecha (5 bloques)
                    for (int i = 0; i < 5; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 0;

                    listaFilasColumnasBloques[2][0] = 2;
                    listaFilasColumnasBloques[2][1] = 0;

                    listaFilasColumnasBloques[3][0] = 2;
                    listaFilasColumnasBloques[3][1] = 1;

                    listaFilasColumnasBloques[4][0] = 2;
                    listaFilasColumnasBloques[4][1] = 2;

                    break;

                case 2: // Bloque 2x2 (4 bloques)
                    for (int i = 0; i < 4; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 1;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 2;
                    listaFilasColumnasBloques[1][1] = 0;

                    listaFilasColumnasBloques[2][0] = 1;
                    listaFilasColumnasBloques[2][1] = 1;

                    listaFilasColumnasBloques[3][0] = 2;
                    listaFilasColumnasBloques[3][1] = 1;

                    break;

                case 3: // Escalera 3x3 rellena (6 bloques)
                    for (int i = 0; i < 6; i++) listaFilasColumnasBloques.Add(new int[2]);

                    // Fila 0
                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    // Fila 1
                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 0;
                    listaFilasColumnasBloques[2][0] = 1;
                    listaFilasColumnasBloques[2][1] = 1;

                    // Fila 2
                    listaFilasColumnasBloques[3][0] = 2;
                    listaFilasColumnasBloques[3][1] = 0;
                    listaFilasColumnasBloques[4][0] = 2;
                    listaFilasColumnasBloques[4][1] = 1;
                    listaFilasColumnasBloques[5][0] = 2;
                    listaFilasColumnasBloques[5][1] = 2;

                    break;

                case 4: // Línea horizontal de 3 bloques (3 bloques)
                    for (int i = 0; i < 3; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 1;

                    listaFilasColumnasBloques[2][0] = 0;
                    listaFilasColumnasBloques[2][1] = 2;

                    break;

                case 5: // Bloque individual (1 bloque)
                    for (int i = 0; i < 1; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    break;

                case 6: // Línea vertical de 3 bloques (3 bloques)
                    for (int i = 0; i < 3; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 0;

                    listaFilasColumnasBloques[2][0] = 2;
                    listaFilasColumnasBloques[2][1] = 0;

                    break;

                case 7: // Pieza en T (4 bloques)
                    for (int i = 0; i < 4; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 1;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 0;

                    listaFilasColumnasBloques[2][0] = 1;
                    listaFilasColumnasBloques[2][1] = 1;

                    listaFilasColumnasBloques[3][0] = 1;
                    listaFilasColumnasBloques[3][1] = 2;

                    break;

                case 8: // Pieza en Z (4 bloques)
                    for (int i = 0; i < 4; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 1;

                    listaFilasColumnasBloques[2][0] = 1;
                    listaFilasColumnasBloques[2][1] = 1;

                    listaFilasColumnasBloques[3][0] = 1;
                    listaFilasColumnasBloques[3][1] = 2;

                    break;

                case 9: // L pequeña de 3 bloques
                    for (int i = 0; i < 3; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 0;

                    listaFilasColumnasBloques[2][0] = 1;
                    listaFilasColumnasBloques[2][1] = 1;

                    break;

                case 10: // Diagonal de 3 bloques (3 bloques)
                    for (int i = 0; i < 3; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 1;

                    listaFilasColumnasBloques[2][0] = 2;
                    listaFilasColumnasBloques[2][1] = 2;

                    break;

                case 11: // Pieza en S (4 bloques)
                    for (int i = 0; i < 4; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 1;

                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 2;

                    listaFilasColumnasBloques[2][0] = 1;
                    listaFilasColumnasBloques[2][1] = 0;

                    listaFilasColumnasBloques[3][0] = 1;
                    listaFilasColumnasBloques[3][1] = 1;

                    break;

                case 12: // Línea horizontal de 2 bloques (2 bloques)
                    for (int i = 0; i < 2; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 1;

                    break;

                case 13: // Línea vertical de 2 bloques (2 bloques)
                    for (int i = 0; i < 2; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 0;

                    break;

                case 14: // Bloque cuadrado de 3x3 completo (9 bloques)
                    for (int i = 0; i < 9; i++) listaFilasColumnasBloques.Add(new int[2]);
                    int indexBloque = 0;
                    for (int r = 0; r < 3; r++)
                    {
                        for (int c = 0; c < 3; c++)
                        {
                            listaFilasColumnasBloques[indexBloque][0] = r;
                            listaFilasColumnasBloques[indexBloque][1] = c;
                            indexBloque++;
                        }
                    }
                    break;

                case 15: // Pieza en J / L invertida (5 bloques)
                    for (int i = 0; i < 5; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 2;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 2;

                    listaFilasColumnasBloques[2][0] = 2;
                    listaFilasColumnasBloques[2][1] = 2;

                    listaFilasColumnasBloques[3][0] = 2;
                    listaFilasColumnasBloques[3][1] = 1;

                    listaFilasColumnasBloques[4][0] = 2;
                    listaFilasColumnasBloques[4][1] = 0;

                    break;

                case 16: // Pieza en cruz '+' (5 bloques)
                    for (int i = 0; i < 5; i++) listaFilasColumnasBloques.Add(new int[2]);

                    // Centro
                    listaFilasColumnasBloques[0][0] = 1;
                    listaFilasColumnasBloques[0][1] = 1;

                    // Arriba
                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 1;

                    // Abajo
                    listaFilasColumnasBloques[2][0] = 2;
                    listaFilasColumnasBloques[2][1] = 1;

                    // Izquierda
                    listaFilasColumnasBloques[3][0] = 1;
                    listaFilasColumnasBloques[3][1] = 0;

                    // Derecha
                    listaFilasColumnasBloques[4][0] = 1;
                    listaFilasColumnasBloques[4][1] = 2;

                    break;

                case 17: // Pieza en L invertida verticalmente derecha (5 bloques)
                    for (int i = 0; i < 5; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 1;

                    listaFilasColumnasBloques[2][0] = 0;
                    listaFilasColumnasBloques[2][1] = 2;

                    listaFilasColumnasBloques[3][0] = 1;
                    listaFilasColumnasBloques[3][1] = 2;

                    listaFilasColumnasBloques[4][0] = 2;
                    listaFilasColumnasBloques[4][1] = 2;

                    break;

                case 18: // Pieza en L invertida verticalmente izquierda (5 bloques)
                    for (int i = 0; i < 5; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 0;

                    listaFilasColumnasBloques[1][0] = 0;
                    listaFilasColumnasBloques[1][1] = 1;

                    listaFilasColumnasBloques[2][0] = 0;
                    listaFilasColumnasBloques[2][1] = 2;

                    listaFilasColumnasBloques[3][0] = 1;
                    listaFilasColumnasBloques[3][1] = 0;

                    listaFilasColumnasBloques[4][0] = 2;
                    listaFilasColumnasBloques[4][1] = 0;

                    break;

                case 19: // J pequeña de 3 bloques
                    for (int i = 0; i < 3; i++) listaFilasColumnasBloques.Add(new int[2]);

                    listaFilasColumnasBloques[0][0] = 0;
                    listaFilasColumnasBloques[0][1] = 1;

                    listaFilasColumnasBloques[1][0] = 1;
                    listaFilasColumnasBloques[1][1] = 1;

                    listaFilasColumnasBloques[2][0] = 1;
                    listaFilasColumnasBloques[2][1] = 0;

                    break;
            }
            */

            // SALIDA - Método
            return listaFilasColumnasBloques;
        }
    }
}
