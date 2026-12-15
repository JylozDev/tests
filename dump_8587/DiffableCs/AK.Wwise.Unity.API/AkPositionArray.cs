//Type is in global namespace

public class AkPositionArray : IDisposable
{
	public IntPtr m_Buffer; //Field offset: 0x10
	private IntPtr m_Current; //Field offset: 0x18
	private uint m_MaxCount; //Field offset: 0x20
	[CompilerGenerated]
	private uint <Count>k__BackingField; //Field offset: 0x24

	public private uint Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AkPositionArray(uint in_Count) { }

	public void Add(AkVector64 in_Pos, Vector3 in_Forward, Vector3 in_Top) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	[CompilerGenerated]
	public uint get_Count() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_Count(uint value) { }

}

