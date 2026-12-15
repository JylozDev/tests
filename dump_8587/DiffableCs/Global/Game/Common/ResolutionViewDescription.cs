namespace Game.Common;

[CreateAssetMenu(fileName = "ResolutionViewDescription", menuName = "ScriptableObjects/ResolutionViewDescription", order = 0)]
public class ResolutionViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<Vector2Int> _resolutions; //Field offset: 0x18
	private readonly Dictionary<String, Vector2Int> _resolutionsDict; //Field offset: 0x20

	public ResolutionViewDescription() { }

	public string ConvertToId(Vector2Int resolution) { }

	public String[] ConvertToValues() { }

	public string GetDefaultResolution(int width, int height) { }

	public Vector2Int GetResolution(string id) { }

	public bool HasResolution(string id) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

