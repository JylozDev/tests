namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(2)]
internal class RealStackFrame : IStackFrame
{
	[Nullable(1)]
	private readonly StackFrame _frame; //Field offset: 0x10

	public override StackFrame Frame
	{
		 get { } //Length: 5
	}

	[NullableContext(1)]
	public RealStackFrame(StackFrame frame) { }

	public override StackFrame get_Frame() { }

	public override int GetFileColumnNumber() { }

	public override int GetFileLineNumber() { }

	public override string GetFileName() { }

	public override int GetILOffset() { }

	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	public override MethodBase GetMethod() { }

	public override IntPtr GetNativeImageBase() { }

	public override IntPtr GetNativeIP() { }

	public override bool HasNativeImage() { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

