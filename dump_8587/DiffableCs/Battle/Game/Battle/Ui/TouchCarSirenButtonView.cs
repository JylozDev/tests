namespace Game.Battle.Ui;

public class TouchCarSirenButtonView : MonoBehaviour, ISirenView
{
	private const int _activeState = 1; //Field offset: 0x0
	private const int _inactiveState = 0; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <ButtonView>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private Animation _effentAnimation; //Field offset: 0x28
	[SerializeField]
	private StateGroup _state; //Field offset: 0x30

	public PointerButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TouchCarSirenButtonView() { }

	[CompilerGenerated]
	public PointerButtonView get_ButtonView() { }

	[CompilerGenerated]
	public void set_ButtonView(PointerButtonView value) { }

	public override void SetSiren(bool isOn) { }

}

