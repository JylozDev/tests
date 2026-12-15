namespace Game.Global;

public class RealmNamesViewDescription : ScriptableObject
{
	[SerializeField]
	private List<LocalizedString> _firstNameCollection; //Field offset: 0x18
	[SerializeField]
	private List<LocalizedString> _secondNameCollection; //Field offset: 0x20

	public RealmNamesViewDescription() { }

	public void GetNamesByIndex(int i, int j, out LocalizedString name1st, out LocalizedString name2nd) { }

}

