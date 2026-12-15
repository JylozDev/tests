namespace UnityEngine.Rendering.UnifiedRayTracing;

internal struct GeometryPoolHandle : IEquatable<GeometryPoolHandle>
{
	public static readonly GeometryPoolHandle Invalid; //Field offset: 0x0
	public int index; //Field offset: 0x0

	public bool valid
	{
		[IsReadOnly]
		 get { } //Length: 7
	}

	private static GeometryPoolHandle() { }

	public override bool Equals(GeometryPoolHandle other) { }

	[IsReadOnly]
	public bool get_valid() { }

}

