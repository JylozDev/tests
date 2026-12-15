namespace Models.Messages;

public class RespawnMessage : Message
{
	private readonly IPrimitiveData<OutbuildingSlotDescription> _outbuildingSlot; //Field offset: 0x20
	private readonly IPrimitiveData<FirstAidCabinetSlotDescription> _firstAidCabinetSlot; //Field offset: 0x28
	private readonly IPrimitiveData<CopPresetDescription> _copPreset; //Field offset: 0x30

	public CopPresetDescription CopPreset
	{
		 get { } //Length: 70
	}

	public FirstAidCabinetSlotDescription FirstAidCabinetSlot
	{
		 get { } //Length: 181
	}

	public OutbuildingSlotDescription OutbuildingSlot
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public RespawnMessage(OutbuildingSlotDescription outbuildingSlot, FirstAidCabinetSlotDescription firstAidCabinetSlot, CopPresetDescription copPreset) { }

	public RespawnMessage() { }

	public CopPresetDescription get_CopPreset() { }

	public FirstAidCabinetSlotDescription get_FirstAidCabinetSlot() { }

	public OutbuildingSlotDescription get_OutbuildingSlot() { }

	public virtual string get_Type() { }

}

