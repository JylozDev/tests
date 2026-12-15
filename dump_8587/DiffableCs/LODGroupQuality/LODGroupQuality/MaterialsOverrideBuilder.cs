namespace LODGroupQuality;

public class MaterialsOverrideBuilder
{
	private readonly Dictionary<MaterialIndex, Material> _materialOverrides; //Field offset: 0x10
	private bool _isBuilt; //Field offset: 0x18

	public MaterialsOverrideBuilder() { }

	public MaterialsOverrideBuilder Add(Renderer renderer, Material material) { }

	public MaterialsOverrideBuilder Add(Renderer renderer, Material[] materials) { }

	public MaterialsOverride Build() { }

}

