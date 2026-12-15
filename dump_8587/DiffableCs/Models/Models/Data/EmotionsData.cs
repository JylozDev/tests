namespace Models.Data;

public class EmotionsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ReadOnlyEnum<EmotionDescription> emotions; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal IPrimitiveData<EmotionDescription> <.ctor>b__0(EmotionSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<EmotionSlotDescription, IPrimitiveData`1<EmotionDescription>> <EmotionSlots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SetData<EmotionDescription> <OwnedEmotions>k__BackingField; //Field offset: 0x28

	public ReferenceMapData<EmotionSlotDescription, IPrimitiveData`1<EmotionDescription>> EmotionSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<EmotionDescription> OwnedEmotions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EmotionsData() { }

	[CompilerGenerated]
	public ReferenceMapData<EmotionSlotDescription, IPrimitiveData`1<EmotionDescription>> get_EmotionSlots() { }

	[CompilerGenerated]
	public SetData<EmotionDescription> get_OwnedEmotions() { }

}

