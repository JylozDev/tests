namespace Tripolygon.UModelerX.Runtime;

public static class ListCachePool
{
	private static Queue<List`1<Int32>> queueIDTypeList; //Field offset: 0x0

	private static ListCachePool() { }

	public static List<Int32> Get() { }

	public static void Release(List<Int32> idTypeList) { }

}

