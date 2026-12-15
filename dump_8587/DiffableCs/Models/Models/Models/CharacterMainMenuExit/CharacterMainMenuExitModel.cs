namespace Models.Models.CharacterMainMenuExit;

public class CharacterMainMenuExitModel
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x10
	private readonly IPrimitiveData<MainMenuExitReasonDescription> _exitReasonDescription; //Field offset: 0x18

	public bool IsActive
	{
		 get { } //Length: 127
	}

	public MainMenuExitReasonDescription Reason
	{
		 get { } //Length: 181
	}

	public long Ts
	{
		 get { } //Length: 70
	}

	public CharacterMainMenuExitModel(IPrimitiveData<Int64> ts, IPrimitiveData<MainMenuExitReasonDescription> exitReasonDescription) { }

	public void Clear() { }

	public bool get_IsActive() { }

	public MainMenuExitReasonDescription get_Reason() { }

	public long get_Ts() { }

	public void Set(long ts, MainMenuExitReasonDescription reason) { }

}

