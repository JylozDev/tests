namespace Utils.ShinySSRR.Runtime.Extension.AdditionalProperties;

public class ReflectionMaterialProperty
{
	public string OriginalName; //Field offset: 0x10
	public string TargetName; //Field offset: 0x18
	public ReflectionMaterialPropertyType Type; //Field offset: 0x20

	public ReflectionMaterialProperty() { }

	public void ApplyToMaterial(Material originalMaterial, Material reflectionMaterial) { }

}

