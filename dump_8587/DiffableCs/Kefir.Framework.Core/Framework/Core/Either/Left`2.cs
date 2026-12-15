namespace Framework.Core.Either;

[Nullable(0)]
[NullableContext(1)]
public class Left : IEither<TLeft, TRight>
{
	[CompilerGenerated]
	private readonly TLeft <AsLeft>k__BackingField; //Field offset: 0x0

	public override TLeft AsLeft
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public override TRight AsRight
	{
		 get { } //Length: 57
	}

	public override bool IsLeft
	{
		 get { } //Length: 3
	}

	public override bool IsRight
	{
		 get { } //Length: 3
	}

	public Left`2(TLeft left) { }

	[CompilerGenerated]
	public override TLeft get_AsLeft() { }

	public override TRight get_AsRight() { }

	public override bool get_IsLeft() { }

	public override bool get_IsRight() { }

}

