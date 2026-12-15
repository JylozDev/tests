namespace Tripolygon.UModelerX.Runtime;

public class EdMultiUVElements
{
	public List<Int32> VertexIDs; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"uvChannel", "uvIDs"})]
	public List<ValueTuple`2<Int32, List`1<Int32>>> MultiUVChannels; //Field offset: 0x18

	public EdMultiUVElements() { }

}

