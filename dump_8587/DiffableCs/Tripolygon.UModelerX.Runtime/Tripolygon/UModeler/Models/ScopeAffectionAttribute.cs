namespace Tripolygon.UModeler.Models;

[AttributeUsage(192, AllowMultiple = True)]
public class ScopeAffectionAttribute : DependencyAttributeBase
{
	[CompilerGenerated]
	private readonly string <Scope>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsLazy>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <AdditionalCount>k__BackingField; //Field offset: 0x24

	public int AdditionalCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Scope
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ScopeAffectionAttribute(string scopes) { }

	[CompilerGenerated]
	public int get_AdditionalCount() { }

	[CompilerGenerated]
	public bool get_IsLazy() { }

	[CompilerGenerated]
	public string get_Scope() { }

	[CompilerGenerated]
	public void set_AdditionalCount(int value) { }

	[CompilerGenerated]
	public void set_IsLazy(bool value) { }

}

