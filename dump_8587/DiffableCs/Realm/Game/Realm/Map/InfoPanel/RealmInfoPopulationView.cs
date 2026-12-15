namespace Game.Realm.Map.InfoPanel;

public class RealmInfoPopulationView : RealmInfoModuleView
{
	private enum PopulationState : int
	{
		NoOwner = 0,
		HasOwner = 1,
		Full = 2,
	}

	private const string _hiddenCount = "*"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text _countText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text _maxCountText; //Field offset: 0x38
	[SerializeField]
	private EnumStateElement<PopulationState> _state; //Field offset: 0x40

	public RealmInfoPopulationView() { }

	public void Set(int count, int maxCount, bool hasOwner) { }

	public void SetHidden(int maxCount, bool hasOwner) { }

}

