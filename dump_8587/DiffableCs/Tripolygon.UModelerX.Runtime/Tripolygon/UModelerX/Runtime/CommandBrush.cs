namespace Tripolygon.UModelerX.Runtime;

public class CommandBrush : HistoryCommand
{
	public Vector3[] position; //Field offset: 0x20
	public Single[] brushsize; //Field offset: 0x28
	public Color[] colors; //Field offset: 0x30
	public Vector3 cameraposition; //Field offset: 0x38
	public Vector3 cameradirection; //Field offset: 0x44
	public Vector3 cameraup; //Field offset: 0x50
	public BrushShape brushshape; //Field offset: 0x5C
	public float hardness; //Field offset: 0x60
	public bool frontonly; //Field offset: 0x64
	public bool iso; //Field offset: 0x65
	[SerializeField]
	protected SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x68

	public CommandBrush() { }

	public CommandBrush(string channel, int layerid, Vector3 cameraposition, Vector3 cameradirection, Vector3[] position, Vector3 cameraup, Single[] brushsize, BrushShape brushshape, float hardness, Color[] colors, bool frontonly, bool iso, SelectionSnapshot selectionBefore = null) { }

}

