namespace UnityEngine.UIElements;

internal struct LayoutData : IStyleDataGroup<LayoutData>, IEquatable<LayoutData>
{
	public Align alignContent; //Field offset: 0x0
	public Align alignItems; //Field offset: 0x4
	public Align alignSelf; //Field offset: 0x8
	public Ratio aspectRatio; //Field offset: 0xC
	public float borderBottomWidth; //Field offset: 0x10
	public float borderLeftWidth; //Field offset: 0x14
	public float borderRightWidth; //Field offset: 0x18
	public float borderTopWidth; //Field offset: 0x1C
	public Length bottom; //Field offset: 0x20
	public DisplayStyle display; //Field offset: 0x28
	public Length flexBasis; //Field offset: 0x2C
	public FlexDirection flexDirection; //Field offset: 0x34
	public float flexGrow; //Field offset: 0x38
	public float flexShrink; //Field offset: 0x3C
	public Wrap flexWrap; //Field offset: 0x40
	public Length height; //Field offset: 0x44
	public Justify justifyContent; //Field offset: 0x4C
	public Length left; //Field offset: 0x50
	public Length marginBottom; //Field offset: 0x58
	public Length marginLeft; //Field offset: 0x60
	public Length marginRight; //Field offset: 0x68
	public Length marginTop; //Field offset: 0x70
	public Length maxHeight; //Field offset: 0x78
	public Length maxWidth; //Field offset: 0x80
	public Length minHeight; //Field offset: 0x88
	public Length minWidth; //Field offset: 0x90
	public Length paddingBottom; //Field offset: 0x98
	public Length paddingLeft; //Field offset: 0xA0
	public Length paddingRight; //Field offset: 0xA8
	public Length paddingTop; //Field offset: 0xB0
	public Position position; //Field offset: 0xB8
	public Length right; //Field offset: 0xBC
	public Length top; //Field offset: 0xC4
	public Length width; //Field offset: 0xCC

	public override LayoutData Copy() { }

	public override void CopyFrom(ref LayoutData other) { }

	public override bool Equals(LayoutData other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(LayoutData lhs, LayoutData rhs) { }

}

