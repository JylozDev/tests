namespace System;

[AttributeUsage(AttributeTargets::Class (4), Inherited = True)]
public sealed class AttributeUsageAttribute : Attribute
{
	internal static AttributeUsageAttribute Default; //Field offset: 0x0
	private AttributeTargets _attributeTarget; //Field offset: 0x10
	private bool _allowMultiple; //Field offset: 0x14
	private bool _inherited; //Field offset: 0x15

	public bool AllowMultiple
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool Inherited
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public AttributeTargets ValidOn
	{
		 get { } //Length: 95
	}

	private static AttributeUsageAttribute() { }

	public AttributeUsageAttribute(AttributeTargets validOn) { }

	public bool get_AllowMultiple() { }

	public bool get_Inherited() { }

	public AttributeTargets get_ValidOn() { }

	public void set_AllowMultiple(bool value) { }

	public void set_Inherited(bool value) { }

}

