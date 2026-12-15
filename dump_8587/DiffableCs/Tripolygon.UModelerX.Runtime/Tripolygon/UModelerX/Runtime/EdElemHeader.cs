namespace Tripolygon.UModelerX.Runtime;

public struct EdElemHeader
{
	public int id; //Field offset: 0x0
	public bool alive; //Field offset: 0x4
	public int deadElemStackIndex; //Field offset: 0x8

	public virtual string ToString() { }

}

