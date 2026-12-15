namespace Game.Global.SkinCenter.ViewDescriptions.Character.Contents;

[CreateAssetMenu(fileName = "CharacterMarkTexturesContent", menuName = "ScriptableObjects/ViewDescription/Customizer/Contents/MarkTextures")]
public class CharacterMarkTexturesContent : ScriptableObject
{
	public Texture2D Texture; //Field offset: 0x18
	public Texture2D NormalMap; //Field offset: 0x20
	public Texture2D MaskMap; //Field offset: 0x28

	public CharacterMarkTexturesContent() { }

}

