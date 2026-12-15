using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x020000A1 RID: 161
	public sealed class ModelBone
	{
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x0002E630 File Offset: 0x0002C830
		// (set) Token: 0x060013B6 RID: 5046 RVA: 0x0002E638 File Offset: 0x0002C838
		public ModelBoneCollection Children { get; private set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x0002E641 File Offset: 0x0002C841
		// (set) Token: 0x060013B8 RID: 5048 RVA: 0x0002E649 File Offset: 0x0002C849
		public int Index { get; internal set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x0002E652 File Offset: 0x0002C852
		// (set) Token: 0x060013BA RID: 5050 RVA: 0x0002E65A File Offset: 0x0002C85A
		public string Name { get; internal set; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x0002E663 File Offset: 0x0002C863
		// (set) Token: 0x060013BC RID: 5052 RVA: 0x0002E66B File Offset: 0x0002C86B
		public ModelBone Parent { get; internal set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x0002E674 File Offset: 0x0002C874
		// (set) Token: 0x060013BE RID: 5054 RVA: 0x0002E67C File Offset: 0x0002C87C
		public Matrix Transform { get; set; }

		// Token: 0x060013BF RID: 5055 RVA: 0x0002E685 File Offset: 0x0002C885
		internal ModelBone()
		{
			this.Children = new ModelBoneCollection(new List<ModelBone>());
			this.meshes = new List<ModelMesh>();
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0002E6BE File Offset: 0x0002C8BE
		internal void AddMesh(ModelMesh mesh)
		{
			this.meshes.Add(mesh);
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0002E6CC File Offset: 0x0002C8CC
		internal void AddChild(ModelBone modelBone)
		{
			this.children.Add(modelBone);
			this.Children = new ModelBoneCollection(this.children);
		}

		// Token: 0x04000907 RID: 2311
		private List<ModelBone> children = new List<ModelBone>();

		// Token: 0x04000908 RID: 2312
		private List<ModelMesh> meshes = new List<ModelMesh>();
	}
}
