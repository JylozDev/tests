namespace UMX3rdParty.UnityMeshSimplifier;

[AddComponentMenu("Rendering/LOD Generator Helper")]
public sealed class LODGeneratorHelper : MonoBehaviour
{
	[SerializeField]
	[Tooltip("The fade mode used by the created LOD group.")]
	private LODFadeMode fadeMode; //Field offset: 0x20
	[SerializeField]
	[Tooltip("If the cross-fading should be animated by time.")]
	private bool animateCrossFading; //Field offset: 0x24
	[SerializeField]
	[Tooltip("If the renderers under this game object and any children should be automatically collected.")]
	private bool autoCollectRenderers; //Field offset: 0x25
	[SerializeField]
	[Tooltip("The simplification options.")]
	private SimplificationOptions simplificationOptions; //Field offset: 0x28
	[SerializeField]
	[Tooltip("The path within the assets directory to save the generated assets. Leave this empty to use the default path.")]
	private string saveAssetsPath; //Field offset: 0x58
	[SerializeField]
	[Tooltip("The LOD levels.")]
	private LODLevel[] levels; //Field offset: 0x60
	[SerializeField]
	private bool isGenerated; //Field offset: 0x68

	public bool AnimateCrossFading
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool AutoCollectRenderers
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public LODFadeMode FadeMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool IsGenerated
	{
		 get { } //Length: 5
	}

	public LODLevel[] Levels
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string SaveAssetsPath
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public SimplificationOptions SimplificationOptions
	{
		 get { } //Length: 27
		 set { } //Length: 24
	}

	public LODGeneratorHelper() { }

	public bool get_AnimateCrossFading() { }

	public bool get_AutoCollectRenderers() { }

	public LODFadeMode get_FadeMode() { }

	public bool get_IsGenerated() { }

	public LODLevel[] get_Levels() { }

	public string get_SaveAssetsPath() { }

	public SimplificationOptions get_SimplificationOptions() { }

	private void Reset() { }

	public void set_AnimateCrossFading(bool value) { }

	public void set_AutoCollectRenderers(bool value) { }

	public void set_FadeMode(LODFadeMode value) { }

	public void set_Levels(LODLevel[] value) { }

	public void set_SaveAssetsPath(string value) { }

	public void set_SimplificationOptions(SimplificationOptions value) { }

}

