namespace Tripolygon.UModelerX.UModelerClassic;

public class UVParameter
{
	[SerializeField]
	public Vector2 shift; //Field offset: 0x10
	[SerializeField]
	public Vector2 scale; //Field offset: 0x18
	[SerializeField]
	public float rotation; //Field offset: 0x20

	public UVParameter() { }

}

