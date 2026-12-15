namespace Models.Models.CharacterHideObjectState;

public class CharacterHideObjectStateModel : ICharacterHiddenStateModel
{
	private readonly IPrimitiveData<Int32> _hideObjectEntityIdData; //Field offset: 0x10

	public int HideObjectEntityId
	{
		 get { } //Length: 70
	}

	public override bool IsHidden
	{
		 get { } //Length: 77
	}

	public CharacterHideObjectStateModel(IPrimitiveData<Int32> hideObjectEntityIdData) { }

	public int get_HideObjectEntityId() { }

	public override bool get_IsHidden() { }

	public void Hide(int entityId) { }

	public void Leave() { }

	private void SetEntityId(int entityId) { }

}

