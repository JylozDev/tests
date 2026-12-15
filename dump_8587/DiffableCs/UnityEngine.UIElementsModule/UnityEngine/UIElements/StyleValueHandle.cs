namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct StyleValueHandle : IEquatable<StyleValueHandle>
{
	[SerializeField]
	private StyleValueType m_ValueType; //Field offset: 0x0
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int valueIndex; //Field offset: 0x4

	public internal StyleValueType valueType
	{
		 get { } //Length: 5
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 3
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal StyleValueHandle(int valueIndex, StyleValueType valueType) { }

	public override bool Equals(StyleValueHandle other) { }

	public virtual bool Equals(object obj) { }

	public StyleValueType get_valueType() { }

	public virtual int GetHashCode() { }

	public bool IsVarFunction() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_valueType(StyleValueType value) { }

}

