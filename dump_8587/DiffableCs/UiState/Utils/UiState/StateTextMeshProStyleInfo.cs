namespace Utils.UiState;

public class StateTextMeshProStyleInfo : StateInfo<TMP_Text>
{
	[SerializeField]
	private TextAlignmentOptions _alignment; //Field offset: 0x18
	[SerializeField]
	private FontStyles _fontStyle; //Field offset: 0x1C
	[SerializeField]
	private float _fontSize; //Field offset: 0x20

	public StateTextMeshProStyleInfo() { }

	public virtual void Apply(TMP_Text target) { }

	public virtual void Take(TMP_Text target) { }

}

