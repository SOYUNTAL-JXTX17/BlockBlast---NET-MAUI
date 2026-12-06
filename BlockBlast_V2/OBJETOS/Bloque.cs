namespace BlockBlast_V2.OBJETOS;

public class Bloque : BoxView
{
    // MIEMBROS / CAMPOS
    private Random _random = new Random();

    // CONSTRUCTORES
    // 1. Bloque destinado a incluirse en el grupo de bloques arrastrable
    public Bloque()
    {
        BackgroundColor = Color.FromRgb(_random.Next(50, 256), _random.Next(50, 256), _random.Next(50, 256));
        CornerRadius = 4;
        Margin = 0;
    }

    // 2. Bloque destinado a incluirse en la tabla
	public Bloque(Color colorBloque)
	{
        BackgroundColor = colorBloque;
        CornerRadius = 4;
        Margin = 0;
    }
}
