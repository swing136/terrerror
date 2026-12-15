using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A0 RID: 160
	public class Model
	{
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x0002E377 File Offset: 0x0002C577
		// (set) Token: 0x060013A9 RID: 5033 RVA: 0x0002E37F File Offset: 0x0002C57F
		public ModelBoneCollection Bones { get; private set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x0002E388 File Offset: 0x0002C588
		// (set) Token: 0x060013AB RID: 5035 RVA: 0x0002E390 File Offset: 0x0002C590
		public ModelMeshCollection Meshes { get; private set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060013AC RID: 5036 RVA: 0x0002E399 File Offset: 0x0002C599
		// (set) Token: 0x060013AD RID: 5037 RVA: 0x0002E3A1 File Offset: 0x0002C5A1
		public ModelBone Root { get; internal set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x0002E3AA File Offset: 0x0002C5AA
		// (set) Token: 0x060013AF RID: 5039 RVA: 0x0002E3B2 File Offset: 0x0002C5B2
		public object Tag { get; set; }

		// Token: 0x060013B0 RID: 5040 RVA: 0x0002E3BB File Offset: 0x0002C5BB
		internal Model(GraphicsDevice graphicsDevice, List<ModelBone> bones, List<ModelMesh> meshes)
		{
			this.Bones = new ModelBoneCollection(bones);
			this.Meshes = new ModelMeshCollection(meshes);
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x0002E3DC File Offset: 0x0002C5DC
		public void Draw(Matrix world, Matrix view, Matrix projection)
		{
			int count = this.Bones.Count;
			if (Model.sharedDrawBoneMatrices == null || Model.sharedDrawBoneMatrices.Length < count)
			{
				Model.sharedDrawBoneMatrices = new Matrix[count];
			}
			this.CopyAbsoluteBoneTransformsTo(Model.sharedDrawBoneMatrices);
			foreach (ModelMesh modelMesh in this.Meshes)
			{
				foreach (Effect effect in modelMesh.Effects)
				{
					IEffectMatrices effectMatrices = effect as IEffectMatrices;
					if (effectMatrices == null)
					{
						throw new InvalidOperationException();
					}
					effectMatrices.World = Model.sharedDrawBoneMatrices[modelMesh.ParentBone.Index] * world;
					effectMatrices.View = view;
					effectMatrices.Projection = projection;
				}
				modelMesh.Draw();
			}
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x0002E4DC File Offset: 0x0002C6DC
		public void CopyAbsoluteBoneTransformsTo(Matrix[] destinationBoneTransforms)
		{
			if (destinationBoneTransforms == null)
			{
				throw new ArgumentNullException("destinationBoneTransforms");
			}
			if (destinationBoneTransforms.Length < this.Bones.Count)
			{
				throw new ArgumentOutOfRangeException("destinationBoneTransforms");
			}
			int count = this.Bones.Count;
			for (int i = 0; i < count; i++)
			{
				ModelBone modelBone = this.Bones[i];
				if (modelBone.Parent == null)
				{
					destinationBoneTransforms[i] = modelBone.Transform;
				}
				else
				{
					int index = modelBone.Parent.Index;
					Matrix transform = modelBone.Transform;
					Matrix.Multiply(ref transform, ref destinationBoneTransforms[index], out destinationBoneTransforms[i]);
				}
			}
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0002E578 File Offset: 0x0002C778
		public void CopyBoneTransformsFrom(Matrix[] sourceBoneTransforms)
		{
			if (sourceBoneTransforms == null)
			{
				throw new ArgumentNullException("sourceBoneTransforms");
			}
			if (sourceBoneTransforms.Length < this.Bones.Count)
			{
				throw new ArgumentOutOfRangeException("sourceBoneTransforms");
			}
			for (int i = 0; i < sourceBoneTransforms.Length; i++)
			{
				this.Bones[i].Transform = sourceBoneTransforms[i];
			}
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0002E5D4 File Offset: 0x0002C7D4
		public void CopyBoneTransformsTo(Matrix[] destinationBoneTransforms)
		{
			if (destinationBoneTransforms == null)
			{
				throw new ArgumentNullException("destinationBoneTransforms");
			}
			if (destinationBoneTransforms.Length < this.Bones.Count)
			{
				throw new ArgumentOutOfRangeException("destinationBoneTransforms");
			}
			for (int i = 0; i < destinationBoneTransforms.Length; i++)
			{
				destinationBoneTransforms[i] = this.Bones[i].Transform;
			}
		}

		// Token: 0x04000901 RID: 2305
		private static Matrix[] sharedDrawBoneMatrices;
	}
}
