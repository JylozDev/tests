//Type is in global namespace

public class AkTriangle : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public ushort point0
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public ushort point1
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public ushort point2
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public ushort surface
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	internal AkTriangle(IntPtr cPtr, bool cMemoryOwn) { }

	public AkTriangle(ushort in_pt0, ushort in_pt1, ushort in_pt2, ushort in_surfaceInfo) { }

	public AkTriangle() { }

	public void Clear() { }

	public void Clone(AkTriangle other) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	public ushort get_point0() { }

	public ushort get_point1() { }

	public ushort get_point2() { }

	public ushort get_surface() { }

	internal static IntPtr getCPtr(AkTriangle obj) { }

	public static int GetSizeOf() { }

	public void set_point0(ushort value) { }

	public void set_point1(ushort value) { }

	public void set_point2(ushort value) { }

	public void set_surface(ushort value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

