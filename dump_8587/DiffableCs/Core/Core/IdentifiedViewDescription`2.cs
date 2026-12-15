namespace Core;

public abstract class IdentifiedViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<TDescription> <Identified>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private TValue <Description>k__BackingField; //Field offset: 0x0

	public private TValue Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 27
	}

	public private IdentifiedProperty<TDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected IdentifiedViewDescription`2() { }

	[CompilerGenerated]
	public TValue get_Description() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<TDescription> get_Identified() { }

	[CompilerGenerated]
	private void set_Description(TValue value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<TDescription> value) { }

}

