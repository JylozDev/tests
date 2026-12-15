namespace Game.Global.UI;

public class PublicIdLabelUpdater : IUpdater
{
	private readonly IChangeBufferValue<Boolean> _streamerMode; //Field offset: 0x10
	private readonly Action<String> _setPublicId; //Field offset: 0x18
	private readonly Text _hiddenInfoLabel; //Field offset: 0x20
	private readonly string _publicId; //Field offset: 0x28
	private bool _isStreamerMode; //Field offset: 0x30

	public PublicIdLabelUpdater(GlobalModel globalModel, Action<String> setPublicId, Text hiddenInfoLabel) { }

	private void SetPublicId() { }

	public override void Update() { }

}

