namespace Utils.LightProbesManager;

public interface ISharedMaterialsProvider
{
	public static readonly List<Material> ReusedMaterialsList; //Field offset: 0x0

	public event Action MaterialsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	private static ISharedMaterialsProvider() { }

	[CompilerGenerated]
	public void add_MaterialsUpdated(Action value) { }

	public List<Material> GetMaterials() { }

	[CompilerGenerated]
	public void remove_MaterialsUpdated(Action value) { }

}

