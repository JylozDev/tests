namespace UnityEngine.Localization.Metadata;

[Metadata(AllowedTypes = 10, MenuItem = "Preload Assets")]
public class PreloadAssetTableMetadata : IMetadata
{
	internal enum PreloadBehaviour : int
	{
		NoPreload = 0,
		PreloadAll = 1,
	}

	[SerializeField]
	private PreloadBehaviour m_PreloadBehaviour; //Field offset: 0x10

	public PreloadBehaviour Behaviour
	{
		 get { } //Length: 95
		 set { } //Length: 4
	}

	public PreloadAssetTableMetadata() { }

	public PreloadBehaviour get_Behaviour() { }

	public void set_Behaviour(PreloadBehaviour value) { }

}

