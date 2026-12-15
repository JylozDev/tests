namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public class ValidationRangeAttribute : ValidationAttribute
{
	[CompilerGenerated]
	private readonly float <Min>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <Max>k__BackingField; //Field offset: 0x14

	public float Max
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Min
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public ValidationRangeAttribute(float min, float max) { }

	public virtual object Check(object value) { }

	[CompilerGenerated]
	public float get_Max() { }

	[CompilerGenerated]
	public float get_Min() { }

}

