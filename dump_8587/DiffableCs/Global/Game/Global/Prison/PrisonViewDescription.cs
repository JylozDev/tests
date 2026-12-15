namespace Game.Global.Prison;

[CreateAssetMenu(fileName = "PrisonViewDescription", menuName = "ScriptableObjects/PrisonViewDescription")]
public class PrisonViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private PrisonLocalization <PrisonLocalization>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private PrisonSoundViewDescription <PrisonSoundViewDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private NicknameValidationDescription <NicknameValidationDescription>k__BackingField; //Field offset: 0x28

	public private NicknameValidationDescription NicknameValidationDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrisonLocalization PrisonLocalization
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PrisonSoundViewDescription PrisonSoundViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PrisonViewDescription() { }

	[CompilerGenerated]
	public NicknameValidationDescription get_NicknameValidationDescription() { }

	[CompilerGenerated]
	public PrisonLocalization get_PrisonLocalization() { }

	[CompilerGenerated]
	public PrisonSoundViewDescription get_PrisonSoundViewDescription() { }

	[CompilerGenerated]
	private void set_NicknameValidationDescription(NicknameValidationDescription value) { }

	[CompilerGenerated]
	private void set_PrisonLocalization(PrisonLocalization value) { }

	[CompilerGenerated]
	private void set_PrisonSoundViewDescription(PrisonSoundViewDescription value) { }

}

