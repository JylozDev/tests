namespace Game.Battle;

public class CameraEntityView : MonoBehaviour
{
	[SerializeField]
	private StateGroup _state; //Field offset: 0x20
	[SerializeField]
	private TweenGroup _tweenGroup; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private BoxCollider <TargetCollider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private BattleAssistanceTargetView <BattleAssistanceView>k__BackingField; //Field offset: 0x38

	public private BattleAssistanceTargetView BattleAssistanceView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BoxCollider TargetCollider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CameraEntityView() { }

	[CompilerGenerated]
	public BattleAssistanceTargetView get_BattleAssistanceView() { }

	[CompilerGenerated]
	public BoxCollider get_TargetCollider() { }

	public void PlayNotWorkingAnimation() { }

	[CompilerGenerated]
	private void set_BattleAssistanceView(BattleAssistanceTargetView value) { }

	[CompilerGenerated]
	private void set_TargetCollider(BoxCollider value) { }

	public void SetNotWorkingInstantly() { }

	public void SetState(CameraState state) { }

	public void SetWorking() { }

}

