namespace Game.Global.SkinCenter.ViewDescriptions.Character;

[CreateAssetMenu(fileName = "CharacterFTattooViewDescriptions", menuName = "ScriptableObjects/ViewDescription/Customizer/CharacterFTattooViewDescriptions")]
public class CharacterFTattooViewDescriptions : SkinCenterCellViewDescriptions<TattooDescription, CharacterTattooSetViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterEmptyCellViewDescription <EmptyCell>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CharacterFBodyViewDescription <FBody>k__BackingField; //Field offset: 0x30

	public private SkinCenterEmptyCellViewDescription EmptyCell
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CharacterFBodyViewDescription FBody
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterFTattooViewDescriptions() { }

	[CompilerGenerated]
	public SkinCenterEmptyCellViewDescription get_EmptyCell() { }

	[CompilerGenerated]
	public CharacterFBodyViewDescription get_FBody() { }

	[CompilerGenerated]
	private void set_EmptyCell(SkinCenterEmptyCellViewDescription value) { }

	[CompilerGenerated]
	private void set_FBody(CharacterFBodyViewDescription value) { }

}

