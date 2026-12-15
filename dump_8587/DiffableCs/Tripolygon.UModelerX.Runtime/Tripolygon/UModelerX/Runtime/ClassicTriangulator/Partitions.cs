namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

public class Partitions
{
	public List<Edge> positives; //Field offset: 0x10
	public List<Edge> negatives; //Field offset: 0x18
	public List<Edge> coPositive; //Field offset: 0x20
	public List<Edge> coNegative; //Field offset: 0x28

	public Partitions() { }

	public void Join(Partitions partitions) { }

}

