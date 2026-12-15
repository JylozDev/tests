namespace Game.Battle.Entities.BattleCharacter;

[DefaultMember("Item")]
public class CharacterAnimatorControllersPools : IDisposable
{
	private readonly CharacterAnimatorControllerViewDescriptions _viewDescriptions; //Field offset: 0x10
	private readonly Dictionary<CharacterSexDescription, AnimatorControllersPool> _pools; //Field offset: 0x18

	public AnimatorControllersPool Item
	{
		 get { } //Length: 239
	}

	public CharacterAnimatorControllersPools(CharacterAnimatorControllerViewDescriptions viewDescriptions) { }

	public override void Dispose() { }

	public AnimatorControllersPool get_Item(CharacterSexDescription sex) { }

}

