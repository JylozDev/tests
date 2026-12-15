namespace LODGroupQuality;

public abstract class MaterialStrategy
{

	protected MaterialStrategy() { }

	public abstract Material CreateInstance(Material material) { }

	public abstract void DestroyInstance(Material material) { }

}

