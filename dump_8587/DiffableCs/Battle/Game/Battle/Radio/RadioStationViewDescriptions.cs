namespace Game.Battle.Radio;

public class RadioStationViewDescriptions : ViewDescriptions<RadioStationDescription, RadioStationViewDescription>
{
	[SerializeField]
	public Event RadioEnabled; //Field offset: 0x28
	[SerializeField]
	public LocalizedString DisableText; //Field offset: 0x30

	public RadioStationViewDescriptions() { }

	public RadioStationDescription GetNext(RadioStationDescription key) { }

}

