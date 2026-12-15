namespace Game.Global.Reputation;

public class ImprisonmentAwardClaimStateModel
{
	private enum ImprisonmentAwardClaimState : int
	{
		None = 0,
		Pending = 1,
		Confirmed = 2,
		Failed = 3,
	}

	[CompilerGenerated]
	private ImprisonmentAwardItemDescription <AwardItemDescription>k__BackingField; //Field offset: 0x10
	private ImprisonmentAwardClaimState _state; //Field offset: 0x18
	private int _sessionId; //Field offset: 0x1C

	public private ImprisonmentAwardItemDescription AwardItemDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsConfirmed
	{
		 get { } //Length: 8
	}

	public bool IsFailed
	{
		 get { } //Length: 8
	}

	public bool IsPending
	{
		 get { } //Length: 8
	}

	public ImprisonmentAwardClaimStateModel() { }

	public int Begin(ImprisonmentAwardItemDescription awardItemDescription) { }

	public bool Complete(int sessionId, bool isSuccess) { }

	[CompilerGenerated]
	public ImprisonmentAwardItemDescription get_AwardItemDescription() { }

	public bool get_IsConfirmed() { }

	public bool get_IsFailed() { }

	public bool get_IsPending() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_AwardItemDescription(ImprisonmentAwardItemDescription value) { }

}

