namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal struct ReadStack
{
	public ReadStackFrame Current; //Field offset: 0x0
	private ReadStackFrame[] _stack; //Field offset: 0x80
	private int _count; //Field offset: 0x88
	private int _continuationCount; //Field offset: 0x8C
	public ReferenceResolver ReferenceResolver; //Field offset: 0x90
	public bool SupportContinuation; //Field offset: 0x98
	public string ReferenceId; //Field offset: 0xA0
	public object PolymorphicTypeDiscriminator; //Field offset: 0xA8
	public bool PreserveReferences; //Field offset: 0xB0

	public bool IsContinuation
	{
		[IsReadOnly]
		 get { } //Length: 11
	}

	public ReadStackFrame Parent
	{
		[IsReadOnly]
		 get { } //Length: 59
	}

	public JsonPropertyInfo ParentProperty
	{
		[IsReadOnly]
		 get { } //Length: 70
	}

	[CompilerGenerated]
	internal static void <JsonPath>g__AppendPropertyName|22_2(StringBuilder sb, string propertyName) { }

	[CompilerGenerated]
	internal static void <JsonPath>g__AppendStackFrame|22_0(StringBuilder sb, ref ReadStackFrame frame) { }

	[CompilerGenerated]
	internal static int <JsonPath>g__GetCount|22_1(IEnumerable enumerable) { }

	[CompilerGenerated]
	internal static string <JsonPath>g__GetPropertyName|22_3(ref ReadStackFrame frame) { }

	private void EnsurePushCapacity() { }

	public void ExitPolymorphicConverter(bool success) { }

	[IsReadOnly]
	public bool get_IsContinuation() { }

	[IsReadOnly]
	public ReadStackFrame get_Parent() { }

	[IsReadOnly]
	public JsonPropertyInfo get_ParentProperty() { }

	public JsonTypeInfo GetTopJsonTypeInfoWithParameterizedConstructor() { }

	internal void Initialize(JsonTypeInfo jsonTypeInfo, bool supportContinuation = false) { }

	public JsonConverter InitializePolymorphicReEntry(JsonTypeInfo derivedJsonTypeInfo) { }

	public string JsonPath() { }

	public void Pop(bool success) { }

	public void Push() { }

	public JsonConverter ResumePolymorphicReEntry() { }

	private void SetConstructorArgumentState() { }

}

