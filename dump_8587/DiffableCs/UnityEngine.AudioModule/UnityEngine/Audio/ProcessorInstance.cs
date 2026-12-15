namespace UnityEngine.Audio;

[IsReadOnly]
public struct ProcessorInstance : IEquatable<ProcessorInstance>
{
	internal struct CreationParameters
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private UpdateSetting <controlUpdateSetting>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private UpdateSetting <realtimeUpdateSetting>k__BackingField; //Field offset: 0x4

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct Message
	{
		internal long TypeHash; //Field offset: 0x0
		internal Void* Data; //Field offset: 0x8
		internal IntPtr ManagedHandle; //Field offset: 0x10

	}

	internal enum UpdateSetting : int
	{
		Default = 0,
		NeverUpdate = 1,
		UpdateIfDataIsAvailable = 2,
		UpdateAlways = 3,
	}

	internal readonly Handle Handle; //Field offset: 0x0
	internal readonly ProcessorHeader* Header; //Field offset: 0x10

	public override bool Equals(ProcessorInstance other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

}

