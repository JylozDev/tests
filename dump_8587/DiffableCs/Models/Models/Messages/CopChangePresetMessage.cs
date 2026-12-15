namespace Models.Messages;

public class CopChangePresetMessage : Message
{
	private readonly IPrimitiveData<CopPresetDescription> _preset; //Field offset: 0x20

	public CopPresetDescription Preset
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CopChangePresetMessage(CopPresetDescription preset) { }

	public CopChangePresetMessage() { }

	public CopPresetDescription get_Preset() { }

	public virtual string get_Type() { }

}

