namespace Game.Battle.ClanBattle;

public class ClanBattleFlagHudView : MonoBehaviour
{
	[SerializeField]
	private StateGroup _sizeState; //Field offset: 0x20
	[SerializeField]
	private StateGroup _teamState; //Field offset: 0x28
	[SerializeField]
	private GameObject _animationContainer; //Field offset: 0x30
	[SerializeField]
	private Image _progress; //Field offset: 0x38
	[SerializeField]
	private GameObject _captureText; //Field offset: 0x40
	[SerializeField]
	private Animation _glowAnimation; //Field offset: 0x48
	[SerializeField]
	private GameObject _container; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<FlagState> <FlagState>k__BackingField; //Field offset: 0x58
	private Nullable<Boolean> _isAnimationActive; //Field offset: 0x60

	public private EnumStateElement<FlagState> FlagState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanBattleFlagHudView() { }

	[CompilerGenerated]
	public EnumStateElement<FlagState> get_FlagState() { }

	public void PlayGlowAnimation(bool value) { }

	[CompilerGenerated]
	private void set_FlagState(EnumStateElement<FlagState> value) { }

	public void SetActiveContainer(bool isActive) { }

	public void SetProgress(float value) { }

	public void SetSize(FlagSizeState state) { }

	public void SetTeam(ClanBattleFlagState state) { }

	public void ShowCaptureText(bool isActive) { }

}

