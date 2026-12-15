namespace Utils.InstancedRendering.Data;

[IsReadOnly]
public struct LodSpan
{
	public readonly int StartInstanceIndex; //Field offset: 0x0
	public readonly int Count; //Field offset: 0x4

	public LodSpan(int startInstanceIndex, int count) { }

}

