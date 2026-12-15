namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct InstructionEncoder
{
	[CompilerGenerated]
	private readonly BlobBuilder <CodeBuilder>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ControlFlowBuilder <ControlFlowBuilder>k__BackingField; //Field offset: 0x8

	public BlobBuilder CodeBuilder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[Nullable(2)]
	public ControlFlowBuilder ControlFlowBuilder
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public int Offset
	{
		 get { } //Length: 28
	}

	public InstructionEncoder(BlobBuilder codeBuilder, ControlFlowBuilder controlFlowBuilder = null) { }

	public void Branch(ILOpCode code, LabelHandle label) { }

	public void Call(MemberReferenceHandle methodHandle) { }

	public void Call(EntityHandle methodHandle) { }

	public void Call(MethodDefinitionHandle methodHandle) { }

	public void Call(MethodSpecificationHandle methodHandle) { }

	public void CallIndirect(StandaloneSignatureHandle signature) { }

	public LabelHandle DefineLabel() { }

	[CompilerGenerated]
	public BlobBuilder get_CodeBuilder() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public ControlFlowBuilder get_ControlFlowBuilder() { }

	public int get_Offset() { }

	private ControlFlowBuilder GetBranchBuilder() { }

	public void LoadArgument(int argumentIndex) { }

	public void LoadArgumentAddress(int argumentIndex) { }

	public void LoadConstantI4(int value) { }

	public void LoadConstantI8(long value) { }

	public void LoadConstantR4(float value) { }

	public void LoadConstantR8(double value) { }

	public void LoadLocal(int slotIndex) { }

	public void LoadLocalAddress(int slotIndex) { }

	public void LoadString(UserStringHandle handle) { }

	public void MarkLabel(LabelHandle label) { }

	public void OpCode(ILOpCode code) { }

	public void StoreArgument(int argumentIndex) { }

	public void StoreLocal(int slotIndex) { }

	public void Token(int token) { }

	public void Token(EntityHandle handle) { }

}

