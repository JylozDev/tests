namespace Models.Utils.Collections.PriorityCollections.Data;

public class PrioritySetData
{
	public IComparer<T> Comparer; //Field offset: 0x0
	public int Capacity; //Field offset: 0x0
	public int Size; //Field offset: 0x0
	public T[] Items; //Field offset: 0x0
	public readonly Dictionary<T, Int32> ItemToIndex; //Field offset: 0x0

	public PrioritySetData`1() { }

}

