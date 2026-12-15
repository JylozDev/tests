namespace UnityEngine.UIElements.UIR;

internal enum EntryType : ushort
{
	DrawSolidMesh = 0,
	DrawTexturedMesh = 1,
	DrawDynamicTexturedMesh = 2,
	DrawTextMesh = 3,
	DrawGradients = 4,
	DrawImmediate = 5,
	DrawImmediateCull = 6,
	DrawChildren = 7,
	BeginStencilMask = 8,
	EndStencilMask = 9,
	PopStencilMask = 10,
	PushClippingRect = 11,
	PopClippingRect = 12,
	PushScissors = 13,
	PopScissors = 14,
	PushGroupMatrix = 15,
	PopGroupMatrix = 16,
	PushDefaultMaterial = 17,
	PopDefaultMaterial = 18,
	CutRenderChain = 19,
	DedicatedPlaceholder = 20,
}

