//Type is in global namespace

public class AkAcousticSurface : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public string strName
	{
		 get { } //Length: 172
		 set { } //Length: 93
	}

	public uint textureID
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public float transmissionLoss
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkAcousticSurface(IntPtr cPtr, bool cMemoryOwn) { }

	public AkAcousticSurface() { }

	public void Clear() { }

	public void Clone(AkAcousticSurface other) { }

	public void DeleteName() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public string get_strName() { }

	public uint get_textureID() { }

	public float get_transmissionLoss() { }

	internal static IntPtr getCPtr(AkAcousticSurface obj) { }

	public static int GetSizeOf() { }

	public void set_strName(string value) { }

	public void set_textureID(uint value) { }

	public void set_transmissionLoss(float value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

