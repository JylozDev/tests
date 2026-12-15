namespace UI;

public class StateGraphicInfoColorStyle : StateInfo<Graphic>
{
	[SerializeField]
	private ColorStyleViewDescription _color; //Field offset: 0x18
	[SerializeField]
	private bool _enabled; //Field offset: 0x20

	public StateGraphicInfoColorStyle() { }

	public virtual void Apply(Graphic target) { }

	public virtual void Take(Graphic target) { }

}

