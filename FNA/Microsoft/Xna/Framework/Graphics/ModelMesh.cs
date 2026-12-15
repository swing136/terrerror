using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A4 RID: 164
	public sealed class ModelMesh
	{
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060013CB RID: 5067 RVA: 0x0002E7C5 File Offset: 0x0002C9C5
		// (set) Token: 0x060013CC RID: 5068 RVA: 0x0002E7CD File Offset: 0x0002C9CD
		public BoundingSphere BoundingSphere { get; internal set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060013CD RID: 5069 RVA: 0x0002E7D6 File Offset: 0x0002C9D6
		// (set) Token: 0x060013CE RID: 5070 RVA: 0x0002E7DE File Offset: 0x0002C9DE
		public ModelEffectCollection Effects { get; private set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060013CF RID: 5071 RVA: 0x0002E7E7 File Offset: 0x0002C9E7
		// (set) Token: 0x060013D0 RID: 5072 RVA: 0x0002E7EF File Offset: 0x0002C9EF
		public ModelMeshPartCollection MeshParts { get; private set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0002E7F8 File Offset: 0x0002C9F8
		// (set) Token: 0x060013D2 RID: 5074 RVA: 0x0002E800 File Offset: 0x0002CA00
		public string Name { get; internal set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x0002E809 File Offset: 0x0002CA09
		// (set) Token: 0x060013D4 RID: 5076 RVA: 0x0002E811 File Offset: 0x0002CA11
		public ModelBone ParentBone { get; internal set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x0002E81A File Offset: 0x0002CA1A
		// (set) Token: 0x060013D6 RID: 5078 RVA: 0x0002E822 File Offset: 0x0002CA22
		public object Tag { get; set; }

		// Token: 0x060013D7 RID: 5079 RVA: 0x0002E82C File Offset: 0x0002CA2C
		internal ModelMesh(GraphicsDevice graphicsDevice, List<ModelMeshPart> parts)
		{
			this.graphicsDevice = graphicsDevice;
			this.MeshParts = new ModelMeshPartCollection(parts);
			foreach (ModelMeshPart modelMeshPart in parts)
			{
				modelMeshPart.parent = this;
			}
			this.Effects = new ModelEffectCollection();
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x0002E89C File Offset: 0x0002CA9C
		public void Draw()
		{
			foreach (ModelMeshPart modelMeshPart in this.MeshParts)
			{
				Effect effect = modelMeshPart.Effect;
				if (modelMeshPart.PrimitiveCount > 0)
				{
					this.graphicsDevice.SetVertexBuffer(modelMeshPart.VertexBuffer);
					this.graphicsDevice.Indices = modelMeshPart.IndexBuffer;
					foreach (EffectPass effectPass in effect.CurrentTechnique.Passes)
					{
						effectPass.Apply();
						this.graphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, modelMeshPart.VertexOffset, 0, modelMeshPart.NumVertices, modelMeshPart.StartIndex, modelMeshPart.PrimitiveCount);
					}
				}
			}
		}

		// Token: 0x0400090F RID: 2319
		private GraphicsDevice graphicsDevice;
	}
}
