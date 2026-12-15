using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x0200010D RID: 269
	public sealed class ModelBoneContent
	{
		// Token: 0x06000688 RID: 1672 RVA: 0x0002294C File Offset: 0x00021D4C
		internal ModelBoneContent(string name, int index, Matrix transform, ModelBoneContent parent)
		{
			this.name = name;
			this.index = index;
			this.transform = transform;
			this.parent = parent;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0002297C File Offset: 0x00021D7C
		private ModelBoneContent()
		{
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00022990 File Offset: 0x00021D90
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x000229A4 File Offset: 0x00021DA4
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x000229B8 File Offset: 0x00021DB8
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x000229CC File Offset: 0x00021DCC
		[ContentSerializerIgnore]
		public Matrix Transform
		{
			get
			{
				return this.transform;
			}
			set
			{
				this.transform = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x000229E0 File Offset: 0x00021DE0
		[ContentSerializerIgnore]
		public ModelBoneContent Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x000229F4 File Offset: 0x00021DF4
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x00022A08 File Offset: 0x00021E08
		public ModelBoneContentCollection Children
		{
			get
			{
				return this.children;
			}
			internal set
			{
				this.children = value;
			}
		}

		// Token: 0x0400032E RID: 814
		[ContentSerializer(ElementName = "Name")]
		private string name;

		// Token: 0x0400032F RID: 815
		[ContentSerializer(ElementName = "Index")]
		private int index;

		// Token: 0x04000330 RID: 816
		[ContentSerializer(ElementName = "Transform")]
		private Matrix transform;

		// Token: 0x04000331 RID: 817
		[ContentSerializer(ElementName = "Parent", SharedResource = true)]
		private ModelBoneContent parent;

		// Token: 0x04000332 RID: 818
		[ContentSerializer(ElementName = "Children")]
		private ModelBoneContentCollection children;
	}
}
