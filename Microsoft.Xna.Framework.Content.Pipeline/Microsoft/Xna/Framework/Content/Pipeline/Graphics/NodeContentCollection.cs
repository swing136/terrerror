using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000DB RID: 219
	public sealed class NodeContentCollection : ChildCollection<NodeContent, NodeContent>
	{
		// Token: 0x0600051D RID: 1309 RVA: 0x0001AB90 File Offset: 0x00019F90
		internal NodeContentCollection(NodeContent parent) : base(parent)
		{
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001ABA4 File Offset: 0x00019FA4
		protected override NodeContent GetParent(NodeContent child)
		{
			return child.Parent;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001ABB8 File Offset: 0x00019FB8
		protected override void SetParent(NodeContent child, NodeContent parent)
		{
			child.Parent = parent;
		}
	}
}
