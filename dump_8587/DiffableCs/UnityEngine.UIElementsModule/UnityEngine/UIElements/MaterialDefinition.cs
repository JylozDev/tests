namespace UnityEngine.UIElements;

public struct MaterialDefinition : IEquatable<MaterialDefinition>
{
	public class PropertyBag : ContainerPropertyBag<MaterialDefinition>
	{
		private class MaterialProperty : Property<MaterialDefinition, Material>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public virtual bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public virtual string Name
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public MaterialProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual Material GetValue(ref MaterialDefinition container) { }

			public virtual void SetValue(ref MaterialDefinition container, Material value) { }

		}


		public PropertyBag() { }

	}

	[SerializeField]
	private Material m_Material; //Field offset: 0x0
	[SerializeField]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<MaterialPropertyValue> propertyValues; //Field offset: 0x8

	public Material material
	{
		 get { } //Length: 6
		 set { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal MaterialDefinition(MaterialDefinition other) { }

	internal MaterialPropertyBlock BuildPropertyBlock() { }

	public override bool Equals(MaterialDefinition other) { }

	public virtual bool Equals(object obj) { }

	public static MaterialDefinition FromMaterial(Material m) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static MaterialDefinition FromObject(object obj) { }

	public Material get_material() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(MaterialDefinition lhs, MaterialDefinition rhs) { }

	public static MaterialDefinition op_Implicit(Material m) { }

	public static bool op_Inequality(MaterialDefinition lhs, MaterialDefinition rhs) { }

	public void set_material(Material value) { }

	public virtual string ToString() { }

}

