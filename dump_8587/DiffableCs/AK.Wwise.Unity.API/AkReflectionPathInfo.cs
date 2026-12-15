//Type is in global namespace

public class AkReflectionPathInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkVector64 imageSource
	{
		 get { } //Length: 283
		 set { } //Length: 204
	}

	public bool isOccluded
	{
		 get { } //Length: 178
		 set { } //Length: 187
	}

	public float level
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public uint numPathPoints
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public uint numReflections
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal AkReflectionPathInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkReflectionPathInfo() { }

	public void Clone(AkReflectionPathInfo other) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkVector64 get_imageSource() { }

	public bool get_isOccluded() { }

	public float get_level() { }

	public uint get_numPathPoints() { }

	public uint get_numReflections() { }

	internal static IntPtr getCPtr(AkReflectionPathInfo obj) { }

	public float GetDiffraction(uint idx) { }

	public Vector3 GetPathPoint(uint idx) { }

	public static int GetSizeOf() { }

	public uint GetTextureIDs(uint idx) { }

	public void set_imageSource(AkVector64 value) { }

	public void set_isOccluded(bool value) { }

	public void set_level(float value) { }

	public void set_numPathPoints(uint value) { }

	public void set_numReflections(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

