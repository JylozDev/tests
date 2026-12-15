namespace Game.Battle.Ui.LocationName;

public class LocationNameView : MonoBehaviour
{
	[SerializeField]
	private Animation _animation; //Field offset: 0x20
	[SerializeField]
	private AnimationClip _animationClip; //Field offset: 0x28
	[SerializeField]
	private TextLabel<String> _name; //Field offset: 0x30
	[SerializeField]
	private TextLabel<String> _owner; //Field offset: 0x38
	[SerializeField]
	private StateElementBase _ownerState; //Field offset: 0x40
	[CompilerGenerated]
	private bool <EnabledRewindOnDisable>k__BackingField; //Field offset: 0x48
	private AnimationState _animationState; //Field offset: 0x50
	private bool _wasPlayingOnDisable; //Field offset: 0x58
	private float _cachedTime; //Field offset: 0x5C
	private float _cachedNormalizedTime; //Field offset: 0x60

	public bool EnabledRewindOnDisable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LocationNameView() { }

	private void Awake() { }

	[CompilerGenerated]
	public bool get_EnabledRewindOnDisable() { }

	public void HideOwner() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void RewindAndStartAnimation() { }

	[CompilerGenerated]
	public void set_EnabledRewindOnDisable(bool value) { }

	public void SetName(string name) { }

	public void ShowOwner(string ownerName) { }

	public void StartAnimation() { }

}

