using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000BE RID: 190
	[ContentSerializerCollectionItemName("Batch")]
	public sealed class GeometryContentCollection : ChildCollection<MeshContent, GeometryContent>
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x00016C9C File Offset: 0x0001609C
		internal GeometryContentCollection(MeshContent parent) : base(parent)
		{
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00016CB0 File Offset: 0x000160B0
		protected override MeshContent GetParent(GeometryContent child)
		{
			return child.Parent;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00016CC4 File Offset: 0x000160C4
		protected override void SetParent(GeometryContent child, MeshContent parent)
		{
			child.Parent = parent;
		}
	}
}
