namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class SkinCenterEmptyCellViewDescription : ISkinCenterCellViewDescription, IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private string <Id>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x18
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x20

	public override bool Empty
	{
		 get { } //Length: 3
	}

	public private override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override LocalizedString Name
	{
		 get { } //Length: 3
	}

	public override RarityItem Rare
	{
		 get { } //Length: 3
	}

	public private NotInstantiateLoadedContent<Sprite> Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterEmptyCellViewDescription() { }

	public override bool CanInteractWithSkin() { }

	public override bool get_Empty() { }

	[CompilerGenerated]
	public override string get_Id() { }

	public override LocalizedString get_Name() { }

	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

