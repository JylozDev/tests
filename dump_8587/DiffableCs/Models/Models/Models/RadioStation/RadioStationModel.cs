namespace Models.Models.RadioStation;

public class RadioStationModel
{
	private readonly IPrimitiveData<RadioStationDescription> _data; //Field offset: 0x10

	public RadioStationDescription Value
	{
		 get { } //Length: 181
		 set { } //Length: 73
	}

	public RadioStationModel(IPrimitiveData<RadioStationDescription> data) { }

	public RadioStationDescription get_Value() { }

	public void set_Value(RadioStationDescription value) { }

}

