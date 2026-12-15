namespace LODGroupQuality;

internal class DoNotCreateInstanceStrategy : MaterialStrategy
{

	public DoNotCreateInstanceStrategy() { }

	public virtual Material CreateInstance(Material material) { }

	public virtual void DestroyInstance(Material material) { }

}

