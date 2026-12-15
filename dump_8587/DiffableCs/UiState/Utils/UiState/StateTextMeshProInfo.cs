namespace Utils.UiState;

public class StateTextMeshProInfo : StateInfo<TMP_Text>
{
	[SerializeField]
	private TextAlignmentOptions _alignment; //Field offset: 0x18
	[SerializeField]
	private FontStyles _fontStyle; //Field offset: 0x1C
	[SerializeField]
	private float _fontSize; //Field offset: 0x20
	[SerializeField]
	private Material _fontMaterial; //Field offset: 0x28

	public StateTextMeshProInfo() { }

	public virtual void Apply(TMP_Text target) { }

	public virtual void Take(TMP_Text target) { }

}

