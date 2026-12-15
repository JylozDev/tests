namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodDebugInformation
{
	private readonly MetadataReader _reader; //Field offset: 0x0
	private readonly int _rowId; //Field offset: 0x8

	public DocumentHandle Document
	{
		 get { } //Length: 42
	}

	private MethodDebugInformationHandle Handle
	{
		private get { } //Length: 4
	}

	public StandaloneSignatureHandle LocalSignature
	{
		 get { } //Length: 249
	}

	public BlobHandle SequencePointsBlob
	{
		 get { } //Length: 42
	}

	[NullableContext(1)]
	internal MethodDebugInformation(MetadataReader reader, MethodDebugInformationHandle handle) { }

	public DocumentHandle get_Document() { }

	private MethodDebugInformationHandle get_Handle() { }

	public StandaloneSignatureHandle get_LocalSignature() { }

	public BlobHandle get_SequencePointsBlob() { }

	public SequencePointCollection GetSequencePoints() { }

	public MethodDefinitionHandle GetStateMachineKickoffMethod() { }

}

