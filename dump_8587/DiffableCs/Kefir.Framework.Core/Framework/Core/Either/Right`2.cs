namespace Framework.Core.Either;

[Nullable(0)]
[NullableContext(1)]
public class Right : IEither<TLeft, TRight>
{
	[CompilerGenerated]
	private readonly TRight <AsRight>k__BackingField; //Field offset: 0x0

	public override TLeft AsLeft
	{
		 get { } //Length: 57
	}

	public override TRight AsRight
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsLeft
	{
		 get { } //Length: 3
	}

	public override bool IsRight
	{
		 get { } //Length: 3
	}

	public Right`2(TRight right) { }

	public override TLeft get_AsLeft() { }

	[CompilerGenerated]
	public override TRight get_AsRight() { }

	public override bool get_IsLeft() { }

	public override bool get_IsRight() { }

}

