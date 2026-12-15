namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets::All (32767), Inherited = False, AllowMultiple = True)]
internal sealed class UnconditionalSuppressMessageAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <Category>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <CheckId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Scope>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Target>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <MessageId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Justification>k__BackingField; //Field offset: 0x38

	public string Category
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string CheckId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Justification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string MessageId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Scope
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Target
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public UnconditionalSuppressMessageAttribute(string category, string checkId) { }

	[CompilerGenerated]
	public string get_Category() { }

	[CompilerGenerated]
	public string get_CheckId() { }

	[CompilerGenerated]
	public string get_Justification() { }

	[CompilerGenerated]
	public string get_MessageId() { }

	[CompilerGenerated]
	public string get_Scope() { }

	[CompilerGenerated]
	public string get_Target() { }

	[CompilerGenerated]
	public void set_Justification(string value) { }

	[CompilerGenerated]
	public void set_MessageId(string value) { }

	[CompilerGenerated]
	public void set_Scope(string value) { }

	[CompilerGenerated]
	public void set_Target(string value) { }

}

