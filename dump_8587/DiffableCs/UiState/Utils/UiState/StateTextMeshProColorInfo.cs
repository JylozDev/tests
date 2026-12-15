namespace Utils.UiState;

public class StateTextMeshProColorInfo : StateInfo<TMP_Text>
{
	[SerializeField]
	private PaletteColor _paletteColor; //Field offset: 0x18

	public StateTextMeshProColorInfo() { }

	public virtual void Apply(TMP_Text target) { }

	public virtual void Take(TMP_Text target) { }

}

