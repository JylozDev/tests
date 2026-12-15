namespace Game.Battle.Entities.Player.ProlongedActions;

public interface IProlongedAction
{

	public long Duration
	{
		 get { } //Length: 0
	}

	public long EndTs
	{
		 get { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public bool IsShowAim
	{
		 get { } //Length: 3
	}

	public LocalizedString Label
	{
		 get { } //Length: 0
	}

	public bool UsePredictExtraTime
	{
		 get { } //Length: 3
	}

	public long get_Duration() { }

	public long get_EndTs() { }

	public bool get_IsActive() { }

	public bool get_IsShowAim() { }

	public LocalizedString get_Label() { }

	public bool get_UsePredictExtraTime() { }

}

