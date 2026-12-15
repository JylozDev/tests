//Type is in global namespace

public class TextMeshProResourcesAPI : ResourcesAPI
{
	private const string AssetsFolder = "Assets/TextMesh Pro/Assets"; //Field offset: 0x0
	private const string MaterialsFolder = "Materials"; //Field offset: 0x0
	private const string AssetExtension = ".asset"; //Field offset: 0x0
	private const string MaterialExtension = ".mat"; //Field offset: 0x0
	private static readonly Type settingsType; //Field offset: 0x0
	private static readonly Type fontAssetType; //Field offset: 0x8
	private static readonly Type materialType; //Field offset: 0x10
	private static readonly Type spriteAssetType; //Field offset: 0x18
	private bool isLoading; //Field offset: 0x10
	private Dictionary<Int32, IResourceLocation> locations; //Field offset: 0x18
	private List<AsyncOperationHandle> operations; //Field offset: 0x20

	private static TextMeshProResourcesAPI() { }

	public TextMeshProResourcesAPI() { }

	private void AddLocations(IList<IResourceLocation> locations, string requiredExtension, Dictionary<Int32, IResourceLocation> lookup) { }

	protected virtual object Load(string path, Type systemTypeInstance) { }

	private T LoadAddressableAsset(object key) { }

	private T LoadAssetFromLocation(string path, string subFolder, string extension) { }

	private void LoadResourceLocations() { }

	private TMP_Settings LoadSettings(string path) { }

	public void ReleaseOperations() { }

}

