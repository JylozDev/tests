namespace Models.Messages;

public abstract class CopChangeRoleMessage : Message
{

	public abstract CopPresetDescription CopPreset
	{
		 get { } //Length: 0
	}

	public abstract PlayerRoleDescription RequiredRole
	{
		 get { } //Length: 0
	}

	protected CopChangeRoleMessage() { }

	public abstract CopPresetDescription get_CopPreset() { }

	public abstract PlayerRoleDescription get_RequiredRole() { }

}

