namespace LODGroupQuality;

public class MaterialsOverride
{
	private readonly Dictionary<MaterialIndex, Material> _materialOverrides; //Field offset: 0x10

	internal MaterialsOverride(Dictionary<MaterialIndex, Material> materialOverrides) { }

	public bool TryGetOverride(MaterialIndex materialIndex, out Material material) { }

}

