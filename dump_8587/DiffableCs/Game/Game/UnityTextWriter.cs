namespace Game;

public class UnityTextWriter : TextWriter
{
	private readonly StringBuilder _buffer; //Field offset: 0x30

	public virtual Encoding Encoding
	{
		 get { } //Length: 7
	}

	public UnityTextWriter() { }

	public virtual void Flush() { }

	public virtual Encoding get_Encoding() { }

	public virtual void Write(string value) { }

	public virtual void Write(char value) { }

	public virtual void Write(Char[] value, int index, int count) { }

}

