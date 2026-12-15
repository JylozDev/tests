namespace Game.Battle.EntityModel.CashWithdrawal;

public class CashWithdrawalClientModel
{
	internal enum State : int
	{
		Open = 0,
		Close = 1,
	}

	[CompilerGenerated]
	private readonly bool <IsNpc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private State <CurrentState>k__BackingField; //Field offset: 0x14

	public private State CurrentState
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsNpc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CashWithdrawalClientModel(bool isNpc) { }

	[CompilerGenerated]
	public State get_CurrentState() { }

	[CompilerGenerated]
	public bool get_IsNpc() { }

	[CompilerGenerated]
	private void set_CurrentState(State value) { }

	public void SetState(State state) { }

}

