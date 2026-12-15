namespace Game.Battle;

public class SecurityPanelViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<SecurityPanelDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private SecurityPanelType <SecurityPanelType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Switch <HackSwitch>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Switch <RepairSwitch>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x30

	public private Switch HackSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<SecurityPanelDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch RepairSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SecurityPanelType SecurityPanelType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SecurityPanelViewDescription() { }

	[CompilerGenerated]
	public Switch get_HackSwitch() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<SecurityPanelDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public Switch get_RepairSwitch() { }

	[CompilerGenerated]
	public SecurityPanelType get_SecurityPanelType() { }

	[CompilerGenerated]
	private void set_HackSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<SecurityPanelDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_RepairSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_SecurityPanelType(SecurityPanelType value) { }

}

