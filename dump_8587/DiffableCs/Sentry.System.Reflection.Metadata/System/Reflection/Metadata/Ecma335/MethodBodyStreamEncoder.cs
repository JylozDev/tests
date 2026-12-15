namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct MethodBodyStreamEncoder
{
	[IsReadOnly]
	[NullableContext(0)]
	internal struct MethodBody
	{
		[CompilerGenerated]
		private readonly int <Offset>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly Blob <Instructions>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private readonly ExceptionRegionEncoder <ExceptionRegions>k__BackingField; //Field offset: 0x18

		public ExceptionRegionEncoder ExceptionRegions
		{
			[CompilerGenerated]
			 get { } //Length: 11
		}

		public Blob Instructions
		{
			[CompilerGenerated]
			 get { } //Length: 11
		}

		public int Offset
		{
			[CompilerGenerated]
			 get { } //Length: 3
		}

		internal MethodBody(int bodyOffset, Blob instructions, ExceptionRegionEncoder exceptionRegions) { }

		[CompilerGenerated]
		public ExceptionRegionEncoder get_ExceptionRegions() { }

		[CompilerGenerated]
		public Blob get_Instructions() { }

		[CompilerGenerated]
		public int get_Offset() { }

	}

	[CompilerGenerated]
	private readonly BlobBuilder <Builder>k__BackingField; //Field offset: 0x0

	public BlobBuilder Builder
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public MethodBodyStreamEncoder(BlobBuilder builder) { }

	public MethodBody AddMethodBody(int codeSize, int maxStack, int exceptionRegionCount, bool hasSmallExceptionRegions, StandaloneSignatureHandle localVariablesSignature, MethodBodyAttributes attributes) { }

	public MethodBody AddMethodBody(int codeSize, int maxStack = 8, int exceptionRegionCount = 0, bool hasSmallExceptionRegions = true, StandaloneSignatureHandle localVariablesSignature = null, MethodBodyAttributes attributes = 1, bool hasDynamicStackAllocation = false) { }

	public int AddMethodBody(InstructionEncoder instructionEncoder, int maxStack, StandaloneSignatureHandle localVariablesSignature, MethodBodyAttributes attributes) { }

	public int AddMethodBody(InstructionEncoder instructionEncoder, int maxStack = 8, StandaloneSignatureHandle localVariablesSignature = null, MethodBodyAttributes attributes = 1, bool hasDynamicStackAllocation = false) { }

	[CompilerGenerated]
	public BlobBuilder get_Builder() { }

	private int SerializeHeader(int codeSize, ushort maxStack, int exceptionRegionCount, MethodBodyAttributes attributes, StandaloneSignatureHandle localVariablesSignature, bool hasDynamicStackAllocation) { }

}

