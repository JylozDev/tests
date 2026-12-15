namespace Game.Battle.ClanBattle;

public class ClanBattleResultNotificationView : MonoBehaviour
{
	internal enum State : int
	{
		None = 0,
		Win = 1,
		Loose = 2,
		Battle = 3,
	}

	[SerializeField]
	private Animation _winAnimation; //Field offset: 0x20
	[SerializeField]
	private Animation _lossAnimation; //Field offset: 0x28
	[SerializeField]
	private TweenGroup _battleAnimation; //Field offset: 0x30
	[SerializeField]
	private StateGroup _stateGroup; //Field offset: 0x38
	private Nullable<State> _lastState; //Field offset: 0x40

	public ClanBattleResultNotificationView() { }

	private void PlayAnimation(State state) { }

	public void SetState(State state) { }

}

