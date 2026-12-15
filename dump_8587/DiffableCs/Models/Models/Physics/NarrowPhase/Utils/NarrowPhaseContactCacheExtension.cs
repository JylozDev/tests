namespace Models.Physics.NarrowPhase.Utils;

public static class NarrowPhaseContactCacheExtension
{
	private const int NullFeatureCode = -1; //Field offset: 0x0
	public static readonly NarrowPhaseContactCache Null; //Field offset: 0x0
	private static NarrowPhaseContactCache _mock; //Field offset: 0x40

	public static NarrowPhaseContactCache Mock
	{
		 get { } //Length: 100
	}

	private static NarrowPhaseContactCacheExtension() { }

	public static int AddNull(in PhysicsListData<NarrowPhaseContactCache>& contactCaches) { }

	public static void CastFromNative(in NarrowPhaseContactCacheNative cacheNative, out NarrowPhaseContactCache cache) { }

	public static void CastToNative(in NarrowPhaseContactCache cache, out NarrowPhaseContactCacheNative cacheNative) { }

	public static void Clear(ref NarrowPhaseContactCache cache) { }

	public static NarrowPhaseContactCache get_Mock() { }

	public static bool IsNull(in NarrowPhaseContactCache cache) { }

	public static bool IsNull(in NarrowPhaseContactCacheNative cache) { }

}

