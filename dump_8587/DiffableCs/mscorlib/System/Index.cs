namespace System;

[IsReadOnly]
public struct Index : IEquatable<Index>
{
	private readonly int _value; //Field offset: 0x0

	public bool IsFromEnd
	{
		 get { } //Length: 6
	}

	public static Index Start
	{
		 get { } //Length: 3
	}

	public int Value
	{
		 get { } //Length: 12
	}

	private Index(int value) { }

	public virtual bool Equals(object value) { }

	public override bool Equals(Index other) { }

	public static Index FromStart(int value) { }

	public bool get_IsFromEnd() { }

	public static Index get_Start() { }

	public int get_Value() { }

	public virtual int GetHashCode() { }

	public int GetOffset(int length) { }

	public static Index op_Implicit(int value) { }

	public virtual string ToString() { }

	private string ToStringFromEnd() { }

}

