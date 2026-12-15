namespace UI;

public struct Money : IEquatable<Money>
{
	internal enum Decorator : int
	{
		None = 0,
		SpecialColor = 1,
		Enough = 2,
		NotEnough = 3,
	}

	public long Amount; //Field offset: 0x0
	public Sign Sign; //Field offset: 0x8
	public Currency Currency; //Field offset: 0xC
	public Decorator Decor; //Field offset: 0x10
	public NumberSuffixViewDescriptions NumberSuffix; //Field offset: 0x18

	public override bool Equals(Money other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

