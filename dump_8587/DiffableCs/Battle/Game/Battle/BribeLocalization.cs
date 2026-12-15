namespace Game.Battle;

public class BribeLocalization : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NoBankAccountNotification>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NotEnoughMoneyNotification>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Text<Money> <MaxBribeNotification>k__BackingField; //Field offset: 0x28

	public private Text<Money> MaxBribeNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NoBankAccountNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NotEnoughMoneyNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BribeLocalization() { }

	[CompilerGenerated]
	public Text<Money> get_MaxBribeNotification() { }

	[CompilerGenerated]
	public LocalizedString get_NoBankAccountNotification() { }

	[CompilerGenerated]
	public LocalizedString get_NotEnoughMoneyNotification() { }

	[CompilerGenerated]
	private void set_MaxBribeNotification(Text<Money> value) { }

	[CompilerGenerated]
	private void set_NoBankAccountNotification(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotEnoughMoneyNotification(LocalizedString value) { }

}

