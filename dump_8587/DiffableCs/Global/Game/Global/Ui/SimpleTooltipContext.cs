namespace Game.Global.UI;

public class SimpleTooltipContext : ITooltipContext
{
	[CompilerGenerated]
	private readonly LocalizedString <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RarityItem <Rarity>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LocalizedString <Description>k__BackingField; //Field offset: 0x20

	public LocalizedString Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RarityItem Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SimpleTooltipContext(LocalizedString name, RarityItem rarity, LocalizedString description) { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public RarityItem get_Rarity() { }

}

