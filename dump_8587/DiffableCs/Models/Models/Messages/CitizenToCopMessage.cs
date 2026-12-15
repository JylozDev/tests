namespace Models.Messages;

public class CitizenToCopMessage : CopChangeRoleMessage
{
	private readonly IPrimitiveData<CopPresetDescription> _copPreset; //Field offset: 0x20

	public virtual CopPresetDescription CopPreset
	{
		 get { } //Length: 70
	}

	public virtual PlayerRoleDescription RequiredRole
	{
		 get { } //Length: 82
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CitizenToCopMessage(CopPresetDescription copPreset) { }

	public CitizenToCopMessage() { }

	public virtual CopPresetDescription get_CopPreset() { }

	public virtual PlayerRoleDescription get_RequiredRole() { }

	public virtual string get_Type() { }

}

