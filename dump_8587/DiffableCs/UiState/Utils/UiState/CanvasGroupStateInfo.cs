namespace Utils.UiState;

public class CanvasGroupStateInfo : StateInfo<CanvasGroup>
{
	[SerializeField]
	private float _alpha; //Field offset: 0x18

	public float Alpha
	{
		 get { } //Length: 6
	}

	public CanvasGroupStateInfo() { }

	public virtual void Apply(CanvasGroup target) { }

	public float get_Alpha() { }

	public virtual void Take(CanvasGroup target) { }

}

