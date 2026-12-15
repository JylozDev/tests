namespace Game.Battle.EntityModel.CargoExchanger;

[CreateAssetMenu(fileName = "CargoExchangerViewDescriptions", menuName = "ScriptableObjects/ViewDescription/CargoExchangerViewDescriptions")]
public class CargoExchangerViewDescriptions : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NameString>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <PutCargoExchangerEvent>k__BackingField; //Field offset: 0x20

	public private LocalizedString NameString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event PutCargoExchangerEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoExchangerViewDescriptions() { }

	[CompilerGenerated]
	public LocalizedString get_NameString() { }

	[CompilerGenerated]
	public Event get_PutCargoExchangerEvent() { }

	[CompilerGenerated]
	private void set_NameString(LocalizedString value) { }

	[CompilerGenerated]
	private void set_PutCargoExchangerEvent(Event value) { }

}

