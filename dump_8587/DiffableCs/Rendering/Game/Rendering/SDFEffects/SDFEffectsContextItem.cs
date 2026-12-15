namespace Game.Rendering.SDFEffects;

public class SDFEffectsContextItem : ContextItem
{
	public List<SDFEffectView> OneFrameWaterEmitters; //Field offset: 0x10
	public BufferHandle EmitterSDFs; //Field offset: 0x18
	public BufferHandle EmitterCellCounts; //Field offset: 0x24
	public BufferHandle EmitterCellSdfIndices; //Field offset: 0x30
	public float2 GridOriginWS; //Field offset: 0x3C
	public int SdfCount; //Field offset: 0x44
	public int CellSdfStride; //Field offset: 0x48

	public SDFEffectsContextItem() { }

	public virtual void Reset() { }

}

