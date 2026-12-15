namespace Game.Battle.Sounds;

public class CharacterSexSoundViewDescription : EnumViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private Event <Male>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <Female>k__BackingField; //Field offset: 0x28

	public private Event Female
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event Male
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterSexSoundViewDescription() { }

	public Event Get(CharacterSexDescription sex) { }

	[CompilerGenerated]
	public Event get_Female() { }

	[CompilerGenerated]
	public Event get_Male() { }

	[CompilerGenerated]
	private void set_Female(Event value) { }

	[CompilerGenerated]
	private void set_Male(Event value) { }

}

