namespace Unity.Audio;

[NativeType(Header = "Modules/Audio/Public/AudioHandle.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.DSPGraphModule"})]
internal struct Handle : IEquatable<Handle>
{
	public struct Node
	{
		private Void* Next; //Field offset: 0x0
		public int Id; //Field offset: 0x8
		public int Version; //Field offset: 0xC
		public int AllocationFlags; //Field offset: 0x10

	}

	[NativeDisableUnsafePtrRestriction]
	private IntPtr m_Node; //Field offset: 0x0
	public int Version; //Field offset: 0x8

	internal Node* AtomicNode
	{
		[IsReadOnly]
		internal get { } //Length: 12
	}

	public bool ValidAndNotDisposed
	{
		[IsReadOnly]
		 get { } //Length: 83
	}

	[IsReadOnly]
	public void CheckValidOrThrow() { }

	[IsReadOnly]
	public override bool Equals(Handle other) { }

	[IsReadOnly]
	public virtual bool Equals(object obj) { }

	[IsReadOnly]
	internal Node* get_AtomicNode() { }

	[IsReadOnly]
	public bool get_ValidAndNotDisposed() { }

	[IsReadOnly]
	public virtual int GetHashCode() { }

}

