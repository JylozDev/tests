namespace Epic.OnlineServices;

public abstract class Handle : IEquatable<Handle>, IFormattable
{
	[CompilerGenerated]
	private IntPtr <InnerHandle>k__BackingField; //Field offset: 0x10

	public internal IntPtr InnerHandle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public Handle() { }

	public Handle(IntPtr innerHandle) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(Handle other) { }

	[CompilerGenerated]
	public IntPtr get_InnerHandle() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Handle left, Handle right) { }

	public static bool op_Inequality(Handle left, Handle right) { }

	[CompilerGenerated]
	internal void set_InnerHandle(IntPtr value) { }

	public virtual string ToString() { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

}

