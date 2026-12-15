using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000B4 RID: 180
	public class NodeContent : ContentItem
	{
		// Token: 0x060003CB RID: 971 RVA: 0x000160CC File Offset: 0x000154CC
		public NodeContent()
		{
			this.children = new NodeContentCollection(this);
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00016104 File Offset: 0x00015504
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00016118 File Offset: 0x00015518
		[ContentSerializerIgnore]
		public NodeContent Parent
		{
			get
			{
				return this.parent;
			}
			internal set
			{
				this.parent = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0001612C File Offset: 0x0001552C
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00016140 File Offset: 0x00015540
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

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00016154 File Offset: 0x00015554
		public Matrix AbsoluteTransform
		{
			get
			{
				if (this.parent == null)
				{
					return this.transform;
				}
				return this.transform * this.parent.AbsoluteTransform;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00016188 File Offset: 0x00015588
		[ContentSerializer(Optional = true, CollectionItemName = "Child")]
		public NodeContentCollection Children
		{
			get
			{
				return this.children;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0001619C File Offset: 0x0001559C
		[ContentSerializer(Optional = true)]
		public AnimationContentDictionary Animations
		{
			get
			{
				return this.animations;
			}
		}

		// Token: 0x04000246 RID: 582
		private NodeContent parent;

		// Token: 0x04000247 RID: 583
		private Matrix transform = Matrix.Identity;

		// Token: 0x04000248 RID: 584
		private NodeContentCollection children;

		// Token: 0x04000249 RID: 585
		private AnimationContentDictionary animations = new AnimationContentDictionary();
	}
}
