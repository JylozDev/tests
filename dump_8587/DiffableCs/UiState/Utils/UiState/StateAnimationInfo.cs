namespace Utils.UiState;

public class StateAnimationInfo : StateInfo<Animation>
{
	[SerializeField]
	private string _clipName; //Field offset: 0x18

	public string ClipName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public StateAnimationInfo() { }

	public virtual void Apply(Animation target) { }

	public string get_ClipName() { }

	public void set_ClipName(string value) { }

	public virtual void Take(Animation target) { }

}

