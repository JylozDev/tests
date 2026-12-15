namespace Game.Global.Prison;

[CreateAssetMenu(fileName = "CharacterViewDescription", menuName = "ScriptableObjects/ViewDescription/Customizer/CharacterViewDescription", order = 0)]
public class CharacterViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[Header("Man")]
	[SerializeField]
	private CharacterBodyViewDescription <ManBody>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Header("Woman")]
	[SerializeField]
	private CharacterFBodyViewDescription <WomanBody>k__BackingField; //Field offset: 0x20

	public private CharacterBodyViewDescription ManBody
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CharacterFBodyViewDescription WomanBody
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterViewDescription() { }

	[CompilerGenerated]
	public CharacterBodyViewDescription get_ManBody() { }

	[CompilerGenerated]
	public CharacterFBodyViewDescription get_WomanBody() { }

	[CompilerGenerated]
	private void set_ManBody(CharacterBodyViewDescription value) { }

	[CompilerGenerated]
	private void set_WomanBody(CharacterFBodyViewDescription value) { }

}

