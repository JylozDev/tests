namespace Utils.UiState;

public class StateGraphicInfoColor : StateInfo<GraphicsPalette>
{
	[SerializeField]
	public PaletteColor _paletteColor; //Field offset: 0x18

	public StateGraphicInfoColor() { }

	public virtual void Apply(GraphicsPalette target) { }

	public virtual void Take(GraphicsPalette target) { }

}

