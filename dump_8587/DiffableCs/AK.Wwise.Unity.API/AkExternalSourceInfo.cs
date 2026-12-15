//Type is in global namespace

public class AkExternalSourceInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint idCodec
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint idFile
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint iExternalSrcCookie
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public IntPtr pInMemory
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public string szFile
	{
		 get { } //Length: 172
		 set { } //Length: 93
	}

	public uint uiMemorySize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkExternalSourceInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkExternalSourceInfo() { }

	public AkExternalSourceInfo(IntPtr in_pInMemory, uint in_uiMemorySize, uint in_iExternalSrcCookie, uint in_idCodec) { }

	public AkExternalSourceInfo(string in_pszFileName, uint in_iExternalSrcCookie, uint in_idCodec) { }

	public AkExternalSourceInfo(uint in_idFile, uint in_iExternalSrcCookie, uint in_idCodec) { }

	public void Clear() { }

	public void Clone(AkExternalSourceInfo other) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_idCodec() { }

	public uint get_idFile() { }

	public uint get_iExternalSrcCookie() { }

	public IntPtr get_pInMemory() { }

	public string get_szFile() { }

	public uint get_uiMemorySize() { }

	internal static IntPtr getCPtr(AkExternalSourceInfo obj) { }

	public static int GetSizeOf() { }

	public void set_idCodec(uint value) { }

	public void set_idFile(uint value) { }

	public void set_iExternalSrcCookie(uint value) { }

	public void set_pInMemory(IntPtr value) { }

	public void set_szFile(string value) { }

	public void set_uiMemorySize(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

