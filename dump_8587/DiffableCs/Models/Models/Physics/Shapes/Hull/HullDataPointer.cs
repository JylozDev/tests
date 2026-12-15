namespace Models.Physics.Shapes.Hull;

[IsReadOnly]
public struct HullDataPointer
{
	private readonly HullShapeData[] _data; //Field offset: 0x0
	private readonly int _index; //Field offset: 0x8

	public HullDataPointer(HullShapeData[] data, int index) { }

	public HullShapeData GetRef() { }

}

