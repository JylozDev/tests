namespace Game.Global.Inputs;

public class InputsEnabledModel
{
	[CompilerGenerated]
	private readonly InputEnabledModel <Battle>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InputEnabledModel <CharacterControl>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InputEnabledModel[] <Models>k__BackingField; //Field offset: 0x20

	public InputEnabledModel Battle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InputEnabledModel CharacterControl
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InputEnabledModel[] Models
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InputsEnabledModel(InputActions inputActions) { }

	public void DisableAll() { }

	public void EnableAll() { }

	[CompilerGenerated]
	public InputEnabledModel get_Battle() { }

	[CompilerGenerated]
	public InputEnabledModel get_CharacterControl() { }

	[CompilerGenerated]
	public InputEnabledModel[] get_Models() { }

}

