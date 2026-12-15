namespace Game.Battle.VendorTree;

public class VendorTreeUnlockedItemsUpdater : IUpdater
{
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x10
	private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes; //Field offset: 0x18
	private readonly VendorTreeNodeViewDescriptions _vendorTreeNodeViewDescriptions; //Field offset: 0x20
	private readonly HashSet<String> _previouslyUnlockedItems; //Field offset: 0x28
	private readonly LocationDescription _location; //Field offset: 0x30
	private readonly RealmVersion _realmVersion; //Field offset: 0x38

	public VendorTreeUnlockedItemsUpdater(PlayerPrefsModel playerPrefsModel, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, VendorTreeNodeViewDescriptions vendorTreeNodeViewDescriptions, LocationDescription location, RealmVersion realmVersion) { }

	private void InitializePreviouslyUnlockedItems() { }

	public override void Update() { }

}

