namespace Utils.UiState;

public class StateSharedMaterialInfo : StateInfo<Renderer>
{
	[SerializeField]
	private Material _material; //Field offset: 0x18

	public StateSharedMaterialInfo() { }

	public virtual void Apply(Renderer target) { }

	public virtual void Take(Renderer target) { }

}

