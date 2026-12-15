//Type is in global namespace

[PreferBinarySerialization]
public abstract class WwiseAsset : ScriptableObject
{
	[HideInInspector]
	[SerializeField]
	public Byte[] RawData; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	public Byte[] hash; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	public string language; //Field offset: 0x28

	public int AssetSize
	{
		 get { } //Length: 26
	}

	protected WwiseAsset() { }

	public int get_AssetSize() { }

	public abstract string GetRelativeFilePath() { }

}

