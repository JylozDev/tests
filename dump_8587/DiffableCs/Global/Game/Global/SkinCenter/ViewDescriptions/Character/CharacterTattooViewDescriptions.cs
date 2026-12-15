namespace Game.Global.SkinCenter.ViewDescriptions.Character;

[CreateAssetMenu(fileName = "CharacterTattooViewDescriptions", menuName = "ScriptableObjects/ViewDescription/Customizer/CharacterTattooViewDescriptions")]
public class CharacterTattooViewDescriptions : SkinCenterCellViewDescriptions<TattooDescription, CharacterTattooSetViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterEmptyCellViewDescription <EmptyCell>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CharacterBodyViewDescription <Body>k__BackingField; //Field offset: 0x30

	public private CharacterBodyViewDescription Body
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterEmptyCellViewDescription EmptyCell
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterTattooViewDescriptions() { }

	[CompilerGenerated]
	public CharacterBodyViewDescription get_Body() { }

	[CompilerGenerated]
	public SkinCenterEmptyCellViewDescription get_EmptyCell() { }

	[CompilerGenerated]
	private void set_Body(CharacterBodyViewDescription value) { }

	[CompilerGenerated]
	private void set_EmptyCell(SkinCenterEmptyCellViewDescription value) { }

}

