namespace Models.Messages;

public class CopToCitizenMessage : CopChangeRoleMessage
{

	public virtual CopPresetDescription CopPreset
	{
		 get { } //Length: 3
	}

	public virtual PlayerRoleDescription RequiredRole
	{
		 get { } //Length: 82
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CopToCitizenMessage() { }

	public virtual CopPresetDescription get_CopPreset() { }

	public virtual PlayerRoleDescription get_RequiredRole() { }

	public virtual string get_Type() { }

}

