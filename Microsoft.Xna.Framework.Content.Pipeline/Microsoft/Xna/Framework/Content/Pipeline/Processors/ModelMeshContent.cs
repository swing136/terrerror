using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x02000111 RID: 273
	public sealed class ModelMeshContent
	{
		// Token: 0x060006A3 RID: 1699 RVA: 0x00022F8C File Offset: 0x0002238C
		internal ModelMeshContent(string name, MeshContent sourceMesh, ModelBoneContent parentBone, BoundingSphere boundingSphere, IList<ModelMeshPartContent> meshParts)
		{
			this.name = name;
			this.parentBone = parentBone;
			this.boundingSphere = boundingSphere;
			this.sourceMesh = sourceMesh;
			this.meshParts = new ModelMeshPartContentCollection(meshParts);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00022FCC File Offset: 0x000223CC
		private ModelMeshContent()
		{
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00022FE0 File Offset: 0x000223E0
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00022FF4 File Offset: 0x000223F4
		[ContentSerializerIgnore]
		public ModelBoneContent ParentBone
		{
			get
			{
				return this.parentBone;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00023008 File Offset: 0x00022408
		public BoundingSphere BoundingSphere
		{
			get
			{
				return this.boundingSphere;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0002301C File Offset: 0x0002241C
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00023030 File Offset: 0x00022430
		[ContentSerializer(SharedResource = true)]
		public object Tag
		{
			get
			{
				return this.tag;
			}
			set
			{
				this.tag = value;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00023044 File Offset: 0x00022444
		[ContentSerializerIgnore]
		public ModelMeshPartContentCollection MeshParts
		{
			get
			{
				return this.meshParts;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00023058 File Offset: 0x00022458
		[ContentSerializerIgnore]
		public MeshContent SourceMesh
		{
			get
			{
				return this.sourceMesh;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0002306C File Offset: 0x0002246C
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x00023084 File Offset: 0x00022484
		[ContentSerializer(ElementName = "MeshParts", CollectionItemName = "MeshPart")]
		private List<ModelMeshPartContent> MeshPartsSerializationHelper
		{
			get
			{
				return new List<ModelMeshPartContent>(this.meshParts);
			}
			set
			{
				this.meshParts = new ModelMeshPartContentCollection(value);
			}
		}

		// Token: 0x04000338 RID: 824
		[ContentSerializer(ElementName = "Name")]
		private string name;

		// Token: 0x04000339 RID: 825
		[ContentSerializer(ElementName = "ParentBone", SharedResource = true)]
		private ModelBoneContent parentBone;

		// Token: 0x0400033A RID: 826
		[ContentSerializer(ElementName = "BoundingSphere")]
		private BoundingSphere boundingSphere;

		// Token: 0x0400033B RID: 827
		private object tag;

		// Token: 0x0400033C RID: 828
		private ModelMeshPartContentCollection meshParts;

		// Token: 0x0400033D RID: 829
		private MeshContent sourceMesh;
	}
}
