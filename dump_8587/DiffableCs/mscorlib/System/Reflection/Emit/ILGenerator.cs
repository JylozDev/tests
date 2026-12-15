namespace System.Reflection.Emit;

public class ILGenerator
{

	public override Label BeginExceptionBlock() { }

	public override void BeginFinallyBlock() { }

	public override LocalBuilder DeclareLocal(Type localType) { }

	public override LocalBuilder DeclareLocal(Type localType, bool pinned) { }

	public override Label DefineLabel() { }

	public override void Emit(OpCode opcode, Type cls) { }

	public override void Emit(OpCode opcode, string str) { }

	[CLSCompliant(False)]
	public void Emit(OpCode opcode, sbyte arg) { }

	public override void Emit(OpCode opcode, MethodInfo meth) { }

	public override void Emit(OpCode opcode, FieldInfo field) { }

	public override void Emit(OpCode opcode, LocalBuilder local) { }

	public override void Emit(OpCode opcode, Label[] labels) { }

	public override void Emit(OpCode opcode, ConstructorInfo con) { }

	public override void Emit(OpCode opcode, long arg) { }

	public override void Emit(OpCode opcode, int arg) { }

	public override void Emit(OpCode opcode, short arg) { }

	public override void Emit(OpCode opcode, byte arg) { }

	public override void Emit(OpCode opcode) { }

	public override void Emit(OpCode opcode, Label label) { }

	public override void EndExceptionBlock() { }

	public override void MarkLabel(Label loc) { }

}

