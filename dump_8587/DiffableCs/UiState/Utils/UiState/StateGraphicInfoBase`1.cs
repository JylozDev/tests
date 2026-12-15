namespace Utils.UiState;

public abstract class StateGraphicInfoBase : StateBehaviourInfoBase<TGraphic>
{
	[SerializeField]
	private Material _material; //Field offset: 0x0
	[SerializeField]
	private PaletteColor _paletteColor; //Field offset: 0x0
	[SerializeField]
	private bool _raycastTarget; //Field offset: 0x0

	public Material Material
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public PaletteColor PaletteColor
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public bool RaycastTarget
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected StateGraphicInfoBase`1() { }

	public virtual void Apply(TGraphic target) { }

	public Material get_Material() { }

	public PaletteColor get_PaletteColor() { }

	public bool get_RaycastTarget() { }

	public void set_Material(Material value) { }

	public void set_PaletteColor(PaletteColor value) { }

	public void set_RaycastTarget(bool value) { }

	public virtual void Take(TGraphic target) { }

}

