namespace Game.Realm;

public class ConfiscationPopupView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<Int32> _time; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GameObject <BlurGameObject>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private HoldPointerButtonView <ButtonView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<TimeState> <TimeState>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <ToggleView>k__BackingField; //Field offset: 0x40

	public GameObject BlurGameObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private HoldPointerButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<TimeState> TimeState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ToggleStateView ToggleView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ConfiscationPopupView() { }

	[CompilerGenerated]
	public GameObject get_BlurGameObject() { }

	[CompilerGenerated]
	public HoldPointerButtonView get_ButtonView() { }

	[CompilerGenerated]
	public EnumStateElement<TimeState> get_TimeState() { }

	[CompilerGenerated]
	public ToggleStateView get_ToggleView() { }

	[CompilerGenerated]
	public void set_BlurGameObject(GameObject value) { }

	[CompilerGenerated]
	private void set_ButtonView(HoldPointerButtonView value) { }

	[CompilerGenerated]
	private void set_TimeState(EnumStateElement<TimeState> value) { }

	[CompilerGenerated]
	private void set_ToggleView(ToggleStateView value) { }

	public void SetResettingTime(long time) { }

}

