using BlockBlast_V2.MECANICA;
using BlockBlast_V2.OBJETOS;
using System.Runtime.CompilerServices;

namespace BlockBlast_V2.INTERFAZ;

public partial class IntPartida : ContentPage
{
    // VARIABLES
    public bool partidaTerminada = false;
    public int record = 0;
    public int filasTabla = 10;
    public int columnasTabla = 10;
    public int filasGrupoBloques = 3;
    public int columnasGrupoBloques = 3;
    public List<int[]> grupoActualSpawner = [];
    public List<Bloque> bloquesTabla = [];
    public List<Bloque> grupoBloques = [];

    public List<int> indicesPreviaActual = new List<int>();

    // RECURSOS
    public TablaBloques? tabla = null;
    public TablaBloques? spawnerGrupoBloques = null;

    // CONSTRUCTORES
    public IntPartida()
	{
		InitializeComponent();

        EstablecerContenidoInterfaz();
    }

    // MÉTODOS
    public void ReiniciarPartida()
    {
        // 1. Vaciar pantalla
        layoutTabla.Children.Clear();
        layoutSpawnerBloques.Children.Clear();

        // 2. Resetear el contenido de la interfaz
        EstablecerContenidoInterfaz();

        // 3. Resetear variables
        bloquesTabla.Clear();
        grupoBloques.Clear();
        grupoActualSpawner.Clear();
        record = 0;
        labelRecord.Text = "0";
    }

    public void EstablecerContenidoInterfaz()
	{
        // 1. Crear tabla de bloques
        tabla = CrearTabla(filasTabla, columnasTabla, "tabla", this);

        // 2. Agregar tabla al contenedor
        layoutTabla.Children.Add(tabla);

        // 3. Crear spawner de grupo de bloques
        spawnerGrupoBloques = CrearTabla(filasGrupoBloques, columnasGrupoBloques, "grupo", this);

        // 4. Agregar spawner al contenedor
        layoutSpawnerBloques.Children.Add(spawnerGrupoBloques);

        // 5. Introducir record maximo en labelRecordMaximo
        labelRecord.Text = $"{Preferences.Get("RecordBlockBlast", 0)}";
    }

    public static TablaBloques CrearTabla(int F, int C, string tipo, Page owner)
    {
        // 1. Inicializar tabla
        TablaBloques nuevaTabla = new TablaBloques(F, C);

        // 2. Establecer bloques de escucha vacíos/rellenos a cada celda de la tabla
        PonerBloquesTabla(nuevaTabla, tipo, owner);

        // SALIDA - Método
        return nuevaTabla;
    }

    private static void PonerBloquesTabla(TablaBloques tabla, string tipo, Page owner)
    {
        // RECURSOS
        Bloque? nuevoBloque = null; // Crear un bloque vacío por defecto
        List<Bloque> nuevaListaBloques = [];

        // PROCESO
        // 1.
        IntPartida? paginaPadre = owner as IntPartida;

        // 2. 
        List<int[]> listaFilasColumnasBloques = Partida.GenerarGrupoBloques();

        // 3.
        if (tipo == "grupo" && paginaPadre != null)
        {
            paginaPadre.grupoActualSpawner = Partida.GenerarGrupoBloques();
            listaFilasColumnasBloques = paginaPadre.grupoActualSpawner;
        }

        // 2. Recorrer filas y columnas de la tabla
        for (int fila = 0; fila < tabla.RowDefinitions.Count; fila++)
        {
            for (int col = 0; col < tabla.ColumnDefinitions.Count; col++)
            {
                switch (tipo)
                {
                    case "tabla":
                        nuevoBloque = new Bloque(Colors.DarkGray);

                        int f = fila;
                        int c = col;

                        // Gesto de soltar (Drop) en la tabla principal
                        nuevoBloque.GestureRecognizers.Add(new DropGestureRecognizer
                        {
                            // Se dispara mientras se arrastra un elemento por encima de este bloque
                            DragOverCommand = new Command(() =>
                            {
                                // Llamar a método para mostrar vista previa del grupo de bloques a colocar
                                Controladores.MostrarVistaPrevia(c, f, owner);
                            }),

                            // 
                            DropCommand = new Command(async () =>
                            {
                                if (paginaPadre != null)
                                {
                                    Controladores.LimpiarVistaPrevia(paginaPadre);
                                    await Controladores.ManejarSoltarBloque(c, f, paginaPadre, paginaPadre.labelRecord, paginaPadre.labelRecordMaximo, paginaPadre.layoutSpawnerBloques);
                                }
                            })
                        });

                        if (nuevoBloque != null)
                        {
                            tabla.Add(nuevoBloque, col, fila);
                            nuevaListaBloques.Add(nuevoBloque);

                            paginaPadre.bloquesTabla = nuevaListaBloques;
                        }

                        break;
                    case "grupo":
                        // Comprobamos si la celda actual (fila, col) coincide con alguna de las coordenadas del grupo
                        bool perteneceAlGrupo = false;
                        foreach (int[] coord in listaFilasColumnasBloques)
                        {
                            if (coord[0] == fila && coord[1] == col)
                            {
                                perteneceAlGrupo = true;
                                break;
                            }
                        }

                        if (perteneceAlGrupo)
                        {
                            // Bloque del grupo
                            nuevoBloque = new Bloque();
                        }
                        else
                        {
                            // Bloque vacío de fondo
                            nuevoBloque = new Bloque(Colors.Transparent);
                        }

                        if (nuevoBloque != null)
                        {
                            tabla.Add(nuevoBloque, col, fila);
                            nuevaListaBloques.Add(nuevoBloque);

                            paginaPadre.grupoBloques = nuevaListaBloques;
                        }

                        break;
                    default:
                        throw new ArgumentException("Tipo de bloque no válido");
                }
            }
        }

        // 3. 
        if (tipo == "grupo" && paginaPadre != null)
        {
            tabla.GestureRecognizers.Add(new DragGestureRecognizer
            {
                DragStartingCommand = new Command(async () =>
                {
                    // Accion al arrastrar grupo de bloques
                    //MostrarMensaje(owner, $"{DateTime.UtcNow}");
                }),

                DropCompletedCommand = new Command(async () =>
                {
                    // 7. Comprobar si hay espacios disponibles en la tabla
                    if (Controladores.HayEspacioEnTabla(paginaPadre.columnasTabla, paginaPadre.filasTabla, paginaPadre.bloquesTabla, paginaPadre.grupoActualSpawner) == false)
                    {
                        paginaPadre.ReiniciarPartida();
                    }
                    else await MostrarMensaje(owner, "XDDDDDD");
                })
            });
        }
    }

    public static Task MostrarMensaje(Page owner, string mensaje)
    {
        return owner.DisplayAlert("Mensaje", mensaje, "OK");
    }

}
