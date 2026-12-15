namespace Utils.LightProbesManager;

public class CompositeSharedMaterialsProvider : ISharedMaterialsProvider
{
	private static readonly List<Material> _materials; //Field offset: 0x0
	private Action _materialsUpdated; //Field offset: 0x10
	private readonly HashSet<ISharedMaterialsProvider> _registeredProviders; //Field offset: 0x18

	private override event Action Utils.LightProbesManager.ISharedMaterialsProvider.MaterialsUpdated
	{
		private add { } //Length: 159
		private remove { } //Length: 159
	}

	private static CompositeSharedMaterialsProvider() { }

	public CompositeSharedMaterialsProvider() { }

	public void Notify() { }

	public void Subscribe(ISharedMaterialsProvider sharedMaterialsProvider) { }

	public void Unsubscribe(ISharedMaterialsProvider sharedMaterialsProvider) { }

	private override void Utils.LightProbesManager.ISharedMaterialsProvider.add_MaterialsUpdated(Action value) { }

	private override List<Material> Utils.LightProbesManager.ISharedMaterialsProvider.GetMaterials() { }

	private override void Utils.LightProbesManager.ISharedMaterialsProvider.remove_MaterialsUpdated(Action value) { }

}

