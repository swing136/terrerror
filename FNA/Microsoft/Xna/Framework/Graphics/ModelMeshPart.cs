using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A6 RID: 166
	public sealed class ModelMeshPart
	{
		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x0002EA34 File Offset: 0x0002CC34
		// (set) Token: 0x060013DE RID: 5086 RVA: 0x0002EA3C File Offset: 0x0002CC3C
		public Effect Effect
		{
			get
			{
				return this.INTERNAL_effect;
			}
			set
			{
				if (value == this.INTERNAL_effect)
				{
					return;
				}
				if (this.INTERNAL_effect != null)
				{
					bool flag = true;
					foreach (ModelMeshPart modelMeshPart in this.parent.MeshParts)
					{
						if (modelMeshPart != this && modelMeshPart.INTERNAL_effect == this.INTERNAL_effect)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						this.parent.Effects.Remove(this.INTERNAL_effect);
					}
				}
				this.INTERNAL_effect = value;
				if (this.INTERNAL_effect != null && !this.parent.Effects.Contains(this.INTERNAL_effect))
				{
					this.parent.Effects.Add(value);
				}
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x0002EB08 File Offset: 0x0002CD08
		// (set) Token: 0x060013E0 RID: 5088 RVA: 0x0002EB10 File Offset: 0x0002CD10
		public IndexBuffer IndexBuffer { get; internal set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0002EB19 File Offset: 0x0002CD19
		// (set) Token: 0x060013E2 RID: 5090 RVA: 0x0002EB21 File Offset: 0x0002CD21
		public int NumVertices { get; internal set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0002EB2A File Offset: 0x0002CD2A
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x0002EB32 File Offset: 0x0002CD32
		public int PrimitiveCount { get; internal set; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x0002EB3B File Offset: 0x0002CD3B
		// (set) Token: 0x060013E6 RID: 5094 RVA: 0x0002EB43 File Offset: 0x0002CD43
		public int StartIndex { get; internal set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x0002EB4C File Offset: 0x0002CD4C
		// (set) Token: 0x060013E8 RID: 5096 RVA: 0x0002EB54 File Offset: 0x0002CD54
		public object Tag { get; set; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060013E9 RID: 5097 RVA: 0x0002EB5D File Offset: 0x0002CD5D
		// (set) Token: 0x060013EA RID: 5098 RVA: 0x0002EB65 File Offset: 0x0002CD65
		public VertexBuffer VertexBuffer { get; internal set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x0002EB6E File Offset: 0x0002CD6E
		// (set) Token: 0x060013EC RID: 5100 RVA: 0x0002EB76 File Offset: 0x0002CD76
		public int VertexOffset { get; internal set; }

		// Token: 0x060013ED RID: 5101 RVA: 0x0002EB7F File Offset: 0x0002CD7F
		internal ModelMeshPart()
		{
		}

		// Token: 0x04000917 RID: 2327
		internal ModelMesh parent;

		// Token: 0x04000918 RID: 2328
		private Effect INTERNAL_effect;
	}
}
