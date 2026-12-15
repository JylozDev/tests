namespace ColorTheme;

public class ColorData
{
	[SerializeField]
	public string Guid; //Field offset: 0x10
	[SerializeField]
	public string Name; //Field offset: 0x18
	[SerializeField]
	public Color Color; //Field offset: 0x20

	public ColorData() { }

}

