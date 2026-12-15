namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public class ValidationStringAttribute : ValidationAttribute
{
	[CompilerGenerated]
	private bool <AllowNull>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <AllowEmpty>k__BackingField; //Field offset: 0x11

	public bool AllowEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool AllowNull
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ValidationStringAttribute() { }

	public virtual object Check(object value) { }

	[CompilerGenerated]
	public bool get_AllowEmpty() { }

	[CompilerGenerated]
	public bool get_AllowNull() { }

	[CompilerGenerated]
	public void set_AllowEmpty(bool value) { }

	[CompilerGenerated]
	public void set_AllowNull(bool value) { }

}

