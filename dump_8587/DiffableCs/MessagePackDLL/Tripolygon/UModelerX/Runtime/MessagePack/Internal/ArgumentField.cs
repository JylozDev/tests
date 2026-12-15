namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal struct ArgumentField
{
	private readonly int i; //Field offset: 0x0
	private readonly bool ref; //Field offset: 0x4
	private readonly ILGenerator il; //Field offset: 0x8

	public ArgumentField(ILGenerator il, int i, bool ref = false) { }

	public ArgumentField(ILGenerator il, int i, Type type) { }

	public void EmitLdarg() { }

	public void EmitLdarga() { }

	public void EmitLoad() { }

	public void EmitStore() { }

}

