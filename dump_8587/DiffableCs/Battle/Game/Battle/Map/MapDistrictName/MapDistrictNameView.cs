namespace Game.Battle.Map.MapDistrictName;

public class MapDistrictNameView : MonoBehaviour
{
	[SerializeField]
	private Transform _transform; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _textMeshPro; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _localizeStringEvent; //Field offset: 0x30

	public MapDistrictNameView() { }

	public void SetAlpha(float alpha) { }

	public void SetPosition(Vector3 position) { }

	public void SetScale(float scale) { }

	public void SetText(LocalizedString localizedString) { }

}

