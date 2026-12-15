using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x0200010F RID: 271
	public sealed class ModelContent
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x00022A30 File Offset: 0x00021E30
		internal ModelContent(ModelBoneContent root, IList<ModelBoneContent> bones, IList<ModelMeshContent> meshes)
		{
			this.root = root;
			this.bones = new ModelBoneContentCollection(bones);
			this.meshes = new ModelMeshContentCollection(meshes);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00022A64 File Offset: 0x00021E64
		private ModelContent()
		{
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00022A78 File Offset: 0x00021E78
		[ContentSerializerIgnore]
		public ModelBoneContent Root
		{
			get
			{
				return this.root;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x00022A8C File Offset: 0x00021E8C
		public ModelBoneContentCollection Bones
		{
			get
			{
				return this.bones;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x00022AA0 File Offset: 0x00021EA0
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x00022AB4 File Offset: 0x00021EB4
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

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x00022AC8 File Offset: 0x00021EC8
		[ContentSerializerIgnore]
		public ModelMeshContentCollection Meshes
		{
			get
			{
				return this.meshes;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x00022ADC File Offset: 0x00021EDC
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x00022AF4 File Offset: 0x00021EF4
		[ContentSerializer(ElementName = "Meshes", CollectionItemName = "Mesh")]
		private List<ModelMeshContent> MeshesSerializationHelper
		{
			get
			{
				return new List<ModelMeshContent>(this.meshes);
			}
			set
			{
				this.meshes = new ModelMeshContentCollection(value);
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00022B10 File Offset: 0x00021F10
		internal void Write(ContentWriter output)
		{
			this.WriteBones(output);
			this.WriteMeshes(output);
			this.WriteBoneIndex(output, this.root);
			output.WriteObject<object>(this.tag);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00022B44 File Offset: 0x00021F44
		private void WriteBones(ContentWriter output)
		{
			output.Write(this.bones.Count);
			foreach (ModelBoneContent modelBoneContent in this.bones)
			{
				output.WriteObject<string>(modelBoneContent.Name);
				output.Write(modelBoneContent.Transform);
			}
			foreach (ModelBoneContent modelBoneContent2 in this.bones)
			{
				this.WriteBoneIndex(output, modelBoneContent2.Parent);
				output.Write(modelBoneContent2.Children.Count);
				foreach (ModelBoneContent bone in modelBoneContent2.Children)
				{
					this.WriteBoneIndex(output, bone);
				}
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00022C6C File Offset: 0x0002206C
		private void WriteBoneIndex(ContentWriter output, ModelBoneContent bone)
		{
			int num = this.bones.Count + 1;
			int num2 = (bone == null) ? 0 : (bone.Index + 1);
			if (num <= 255)
			{
				output.Write((byte)num2);
				return;
			}
			output.Write(num2);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00022CB0 File Offset: 0x000220B0
		private void WriteMeshes(ContentWriter output)
		{
			output.Write(this.meshes.Count);
			foreach (ModelMeshContent modelMeshContent in this.meshes)
			{
				output.WriteObject<string>(modelMeshContent.Name);
				this.WriteBoneIndex(output, modelMeshContent.ParentBone);
				output.Write(modelMeshContent.BoundingSphere.Center);
				output.Write(modelMeshContent.BoundingSphere.Radius);
				output.WriteObject<object>(modelMeshContent.Tag);
				ModelContent.WriteMeshParts(output, modelMeshContent.MeshParts);
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00022D68 File Offset: 0x00022168
		private static void WriteMeshParts(ContentWriter output, IList<ModelMeshPartContent> meshParts)
		{
			ProfileCapabilities instance = ProfileCapabilities.GetInstance(output.TargetProfile);
			output.Write(meshParts.Count);
			foreach (ModelMeshPartContent modelMeshPartContent in meshParts)
			{
				if (modelMeshPartContent.PrimitiveCount > instance.MaxPrimitiveCount)
				{
					instance.ThrowNotSupportedException(Resources.ProfileMaxPrimitiveCount, instance.MaxPrimitiveCount, modelMeshPartContent.PrimitiveCount);
				}
				output.Write(modelMeshPartContent.VertexOffset);
				output.Write(modelMeshPartContent.NumVertices);
				output.Write(modelMeshPartContent.StartIndex);
				output.Write(modelMeshPartContent.PrimitiveCount);
				output.WriteObject<object>(modelMeshPartContent.Tag);
				output.WriteSharedResource<VertexBufferContent>(modelMeshPartContent.VertexBuffer);
				output.WriteSharedResource<IndexCollection>(modelMeshPartContent.IndexBuffer);
				output.WriteSharedResource<MaterialContent>(modelMeshPartContent.Material);
			}
		}

		// Token: 0x04000333 RID: 819
		[ContentSerializer(ElementName = "Root", SharedResource = true)]
		private ModelBoneContent root;

		// Token: 0x04000334 RID: 820
		[ContentSerializer(ElementName = "Bones")]
		private ModelBoneContentCollection bones;

		// Token: 0x04000335 RID: 821
		private object tag;

		// Token: 0x04000336 RID: 822
		private ModelMeshContentCollection meshes;
	}
}
