namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents;

[CreateAssetMenu(fileName = "CharacterHeadContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/Head")]
public class CharacterHeadContent : ScriptableObject
{
	public Material Material; //Field offset: 0x18
	public Material BrowsMaterial; //Field offset: 0x20
	public Material TattooMaterial; //Field offset: 0x28
	public Mesh[] Lods; //Field offset: 0x30
	public Mesh[] BrowsLods; //Field offset: 0x38
	public Mesh[] EyelashesLods; //Field offset: 0x40
	public Mesh[] BaldLods; //Field offset: 0x48
	public Mesh[] BristleLods; //Field offset: 0x50

	public CharacterHeadContent() { }

}

