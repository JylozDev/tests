namespace Game.Battle.Role;

public class CharacterRoleViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<PlayerRoleDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Tip>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Switch <RoleSwitch>k__BackingField; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<PlayerRoleDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch RoleSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Tip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterRoleViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<PlayerRoleDescription> get_Identified() { }

	[CompilerGenerated]
	public Switch get_RoleSwitch() { }

	[CompilerGenerated]
	public LocalizedString get_Tip() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<PlayerRoleDescription> value) { }

	[CompilerGenerated]
	private void set_RoleSwitch(Switch value) { }

	[CompilerGenerated]
	private void set_Tip(LocalizedString value) { }

}

