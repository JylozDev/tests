namespace UMX3rdParty.Clipper2Lib;

[Nullable(0)]
[NullableContext(2)]
internal class Active
{
	public Point64 bot; //Field offset: 0x10
	public Point64 top; //Field offset: 0x28
	public long curX; //Field offset: 0x40
	public double dx; //Field offset: 0x48
	public int windDx; //Field offset: 0x50
	public int windCount; //Field offset: 0x54
	public int windCount2; //Field offset: 0x58
	public OutRec outrec; //Field offset: 0x60
	public Active prevInAEL; //Field offset: 0x68
	public Active nextInAEL; //Field offset: 0x70
	public Active prevInSEL; //Field offset: 0x78
	public Active nextInSEL; //Field offset: 0x80
	public Active jump; //Field offset: 0x88
	public Vertex vertexTop; //Field offset: 0x90
	public LocalMinima localMin; //Field offset: 0x98
	internal bool isLeftBound; //Field offset: 0xA8
	internal JoinWith joinWith; //Field offset: 0xAC

	public Active() { }

}

