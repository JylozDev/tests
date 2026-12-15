namespace LODGroupQuality;

internal class CreateMaterialStrategy : MaterialStrategy
{

	public CreateMaterialStrategy() { }

	public virtual Material CreateInstance(Material material) { }

	public virtual void DestroyInstance(Material material) { }

}

