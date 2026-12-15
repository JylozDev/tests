namespace UnityEngine.UIElements;

public struct StyleMaterialDefinition : IStyleValue<MaterialDefinition>, IEquatable<StyleMaterialDefinition>
{
	[SerializeField]
	private MaterialDefinition m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x10

	public override StyleKeyword keyword
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public override MaterialDefinition value
	{
		 get { } //Length: 10
		 set { } //Length: 35
	}

	public StyleMaterialDefinition(MaterialDefinition m) { }

	internal StyleMaterialDefinition(object obj, StyleKeyword keyword) { }

	public StyleMaterialDefinition(StyleKeyword keyword) { }

	internal StyleMaterialDefinition(MaterialDefinition m, StyleKeyword keyword) { }

	public override bool Equals(StyleMaterialDefinition other) { }

	public virtual bool Equals(object obj) { }

	public override StyleKeyword get_keyword() { }

	public override MaterialDefinition get_value() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(StyleMaterialDefinition lhs, StyleMaterialDefinition rhs) { }

	public static StyleMaterialDefinition op_Implicit(StyleKeyword keyword) { }

	public static StyleMaterialDefinition op_Implicit(MaterialDefinition m) { }

	public override void set_keyword(StyleKeyword value) { }

	public override void set_value(MaterialDefinition value) { }

	public virtual string ToString() { }

}

