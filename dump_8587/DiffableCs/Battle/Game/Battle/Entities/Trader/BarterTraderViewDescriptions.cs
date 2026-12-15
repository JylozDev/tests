namespace Game.Battle.Entities.Trader;

public class BarterTraderViewDescriptions : ViewDescriptions<BarterTraderDescription, BarterTraderViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private Event <OpenBarterSound>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <CloseBarterSound>k__BackingField; //Field offset: 0x30

	public private Event CloseBarterSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OpenBarterSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BarterTraderViewDescriptions() { }

	[CompilerGenerated]
	public Event get_CloseBarterSound() { }

	[CompilerGenerated]
	public Event get_OpenBarterSound() { }

	[CompilerGenerated]
	private void set_CloseBarterSound(Event value) { }

	[CompilerGenerated]
	private void set_OpenBarterSound(Event value) { }

}

