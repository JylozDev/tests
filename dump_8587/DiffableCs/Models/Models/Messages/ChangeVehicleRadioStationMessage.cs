namespace Models.Messages;

public class ChangeVehicleRadioStationMessage : Message
{
	private readonly IPrimitiveData<RadioStationDescription> _radioStation; //Field offset: 0x20

	public RadioStationDescription RadioStation
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public ChangeVehicleRadioStationMessage(RadioStationDescription radioStation) { }

	public ChangeVehicleRadioStationMessage() { }

	public RadioStationDescription get_RadioStation() { }

	public virtual string get_Type() { }

}

