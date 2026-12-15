namespace UI;

public struct MoneyFloat : IEquatable<MoneyFloat>
{
	public float Amount; //Field offset: 0x0
	public Sign Sign; //Field offset: 0x4
	public Currency Currency; //Field offset: 0x8
	public Decorator Decor; //Field offset: 0xC

	public override bool Equals(MoneyFloat other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

