namespace Game.Battle.Entities.Player.Talks;

public class TalkViewDescriptions : ViewDescriptions<TalkDescription, TalkViewDescription>
{
	private struct FadeValue
	{
		public Vector2 Value; //Field offset: 0x0

	}

	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<String> <TalkTemplate>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private long <MillisecDelayShowVariants>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private long <MillisecForOneSymbol>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <DefaultTextSize>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <LocalizedTextSize>k__BackingField; //Field offset: 0x44
	[SerializeField]
	private FadeValue _fade; //Field offset: 0x48

	public private float DefaultTextSize
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public Vector2 Fade
	{
		 get { } //Length: 19
	}

	public private float LocalizedTextSize
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private long MillisecDelayShowVariants
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private long MillisecForOneSymbol
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private ReadOnly<String> TalkTemplate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public TalkViewDescriptions() { }

	[CompilerGenerated]
	public float get_DefaultTextSize() { }

	public Vector2 get_Fade() { }

	[CompilerGenerated]
	public float get_LocalizedTextSize() { }

	[CompilerGenerated]
	public long get_MillisecDelayShowVariants() { }

	[CompilerGenerated]
	public long get_MillisecForOneSymbol() { }

	[CompilerGenerated]
	public ReadOnly<String> get_TalkTemplate() { }

	[CompilerGenerated]
	private void set_DefaultTextSize(float value) { }

	[CompilerGenerated]
	private void set_LocalizedTextSize(float value) { }

	[CompilerGenerated]
	private void set_MillisecDelayShowVariants(long value) { }

	[CompilerGenerated]
	private void set_MillisecForOneSymbol(long value) { }

	[CompilerGenerated]
	private void set_TalkTemplate(ReadOnly<String> value) { }

}

