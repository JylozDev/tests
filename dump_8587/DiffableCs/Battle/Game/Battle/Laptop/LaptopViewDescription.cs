namespace Game.Battle.Laptop;

public class LaptopViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<TierDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	public LocalizedString Title; //Field offset: 0x18
	[SerializeField]
	public LocalizedString Description; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<TierDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LaptopViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<TierDescription> get_Identified() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<TierDescription> value) { }

}

