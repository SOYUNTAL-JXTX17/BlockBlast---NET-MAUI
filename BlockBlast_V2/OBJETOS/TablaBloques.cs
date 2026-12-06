namespace BlockBlast_V2.OBJETOS;

public class TablaBloques : Grid
{
    // CONSTANTES
    const int ANCHO_BLOQUE = 32;

    // CONSTRUCTORES
    public TablaBloques(int filas, int columnas)
	{
        HorizontalOptions = LayoutOptions.CenterAndExpand;
        VerticalOptions = LayoutOptions.CenterAndExpand;
        RowSpacing = 2;
        ColumnSpacing = 2;

        AnadirFilasColumnas(this, filas, columnas);
    }

	// EVENTOS
	private void AnadirFilasColumnas(Grid tabla, int FILAS, int COLUMNAS)
	{
        // Adición de las filas al grid
        for (int i = 0; i < FILAS; i++) tabla.RowDefinitions.Add(new RowDefinition { Height = ANCHO_BLOQUE });
        for (int i = 0; i < COLUMNAS; i++) tabla.ColumnDefinitions.Add(new ColumnDefinition { Width = ANCHO_BLOQUE });
    }
}