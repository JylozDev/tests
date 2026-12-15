namespace System.Reflection.Internal;

internal sealed class PinnedObject : CriticalDisposableObject
{
	private GCHandle _handle; //Field offset: 0x10
	private int _isValid; //Field offset: 0x18

	public Byte* Pointer
	{
		 get { } //Length: 29
	}

	[NullableContext(1)]
	public PinnedObject(object obj) { }

	public Byte* get_Pointer() { }

	protected virtual void Release() { }

}

