using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x0200003F RID: 63
	internal class EffectAssignment
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x000025F4 File Offset: 0x000019F4
		public EffectAssignment(uint state, uint index, uint type, uint data)
		{
			this.State = state;
			this.Index = index;
			this.TypeOffset = type;
			this.DataOffset = data;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000025A0 File Offset: 0x000019A0
		public EffectAssignment(EffectAssignment assignment)
		{
			this.State = assignment.State;
			this.Index = assignment.Index;
			this.TypeOffset = assignment.TypeOffset;
			this.DataOffset = assignment.DataOffset;
			this.TypeHeader = assignment.TypeHeader;
		}

		// Token: 0x040000BE RID: 190
		public uint State;

		// Token: 0x040000BF RID: 191
		public uint Index;

		// Token: 0x040000C0 RID: 192
		public uint TypeOffset;

		// Token: 0x040000C1 RID: 193
		public uint DataOffset;

		// Token: 0x040000C2 RID: 194
		public STypeHeader TypeHeader;

		// Token: 0x040000C3 RID: 195
		public bool IsExpression;
	}
}
