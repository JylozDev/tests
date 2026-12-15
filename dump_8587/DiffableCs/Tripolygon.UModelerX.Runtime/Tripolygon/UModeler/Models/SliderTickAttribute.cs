namespace Tripolygon.UModeler.Models;

[AttributeUsage(AttributeTargets::Property (128))]
public class SliderTickAttribute : ValidationAttribute
{
	[CompilerGenerated]
	private Single[] <Values>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private float <First>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <Last>k__BackingField; //Field offset: 0x1C

	public private float First
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float Last
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Single[] Values
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SliderTickAttribute(Single[] values) { }

	public virtual object Check(object value) { }

	[CompilerGenerated]
	public float get_First() { }

	[CompilerGenerated]
	public float get_Last() { }

	[CompilerGenerated]
	public Single[] get_Values() { }

	[CompilerGenerated]
	private void set_First(float value) { }

	[CompilerGenerated]
	private void set_Last(float value) { }

	[CompilerGenerated]
	private void set_Values(Single[] value) { }

	private float ValidateValue(float value) { }

}

