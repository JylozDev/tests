//Type is in global namespace

public class AkObstructionOcclusionValues : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public float obstruction
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float occlusion
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkObstructionOcclusionValues(IntPtr cPtr, bool cMemoryOwn) { }

	public AkObstructionOcclusionValues() { }

	public void Clear() { }

	public void Clone(AkObstructionOcclusionValues other) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public float get_obstruction() { }

	public float get_occlusion() { }

	internal static IntPtr getCPtr(AkObstructionOcclusionValues obj) { }

	public static int GetSizeOf() { }

	public void set_obstruction(float value) { }

	public void set_occlusion(float value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

