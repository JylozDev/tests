namespace UI.Ping;

public class PingViewDescriptions : ScriptableObject
{
	[SerializeField]
	private int _lowPing; //Field offset: 0x18
	[SerializeField]
	private int _mediumPing; //Field offset: 0x1C
	[SerializeField]
	private PaletteColor _lowPingPaletteColor; //Field offset: 0x20
	[SerializeField]
	private PaletteColor _mediumPingPaletteColor; //Field offset: 0x28
	[SerializeField]
	private PaletteColor _highPingPaletteColor; //Field offset: 0x30

	public PingViewDescriptions() { }

	public Color GetProperColor(int ping) { }

}

