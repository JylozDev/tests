namespace Utils.Geometry;

public class CameraPlanes
{
	private readonly Plane[] _planesCache; //Field offset: 0x10
	[CompilerGenerated]
	private readonly NativeArray<Plane> <Planes>k__BackingField; //Field offset: 0x18

	public NativeArray<Plane> Planes
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public CameraPlanes() { }

	public void Dispose(JobHandle jobHandle) { }

	public void Dispose() { }

	[CompilerGenerated]
	public NativeArray<Plane> get_Planes() { }

	public void Update(Camera camera) { }

}

