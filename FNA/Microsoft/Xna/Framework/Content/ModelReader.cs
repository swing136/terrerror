using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000122 RID: 290
	internal class ModelReader : ContentTypeReader<Model>
	{
		// Token: 0x06001757 RID: 5975 RVA: 0x0003A41C File Offset: 0x0003861C
		private static int ReadBoneReference(ContentReader reader, uint boneCount)
		{
			uint num;
			if (boneCount < 255U)
			{
				num = (uint)reader.ReadByte();
			}
			else
			{
				num = reader.ReadUInt32();
			}
			if (num != 0U)
			{
				return (int)(num - 1U);
			}
			return -1;
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x0003A44C File Offset: 0x0003864C
		protected internal override Model Read(ContentReader reader, Model existingInstance)
		{
			uint num = reader.ReadUInt32();
			List<ModelBone> list = new List<ModelBone>((int)num);
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				string name = reader.ReadObject<string>();
				Matrix transform = reader.ReadMatrix();
				ModelBone item = new ModelBone
				{
					Transform = transform,
					Index = (int)num2,
					Name = name
				};
				list.Add(item);
			}
			int num3 = 0;
			while ((long)num3 < (long)((ulong)num))
			{
				ModelBone modelBone = list[num3];
				int num4 = ModelReader.ReadBoneReference(reader, num);
				if (num4 != -1)
				{
					modelBone.Parent = list[num4];
				}
				uint num5 = reader.ReadUInt32();
				if (num5 != 0U)
				{
					for (uint num6 = 0U; num6 < num5; num6 += 1U)
					{
						int num7 = ModelReader.ReadBoneReference(reader, num);
						if (num7 != -1)
						{
							modelBone.AddChild(list[num7]);
						}
					}
				}
				num3++;
			}
			List<ModelMesh> list2 = new List<ModelMesh>();
			int num8 = reader.ReadInt32();
			GraphicsDevice graphicsDevice = reader.ContentManager.GetGraphicsDevice();
			for (int i = 0; i < num8; i++)
			{
				string name2 = reader.ReadObject<string>();
				int index = ModelReader.ReadBoneReference(reader, num);
				BoundingSphere boundingSphere = reader.ReadBoundingSphere();
				object tag = reader.ReadObject<object>();
				int num9 = reader.ReadInt32();
				List<ModelMeshPart> parts = new List<ModelMeshPart>(num9);
				uint num10 = 0U;
				while ((ulong)num10 < (ulong)((long)num9))
				{
					ModelMeshPart modelMeshPart;
					if (existingInstance != null)
					{
						modelMeshPart = existingInstance.Meshes[i].MeshParts[(int)num10];
					}
					else
					{
						modelMeshPart = new ModelMeshPart();
					}
					modelMeshPart.VertexOffset = reader.ReadInt32();
					modelMeshPart.NumVertices = reader.ReadInt32();
					modelMeshPart.StartIndex = reader.ReadInt32();
					modelMeshPart.PrimitiveCount = reader.ReadInt32();
					modelMeshPart.Tag = reader.ReadObject<object>();
					parts.Add(modelMeshPart);
					int jj = (int)num10;
					reader.ReadSharedResource<VertexBuffer>(delegate(VertexBuffer v)
					{
						parts[jj].VertexBuffer = v;
					});
					reader.ReadSharedResource<IndexBuffer>(delegate(IndexBuffer v)
					{
						parts[jj].IndexBuffer = v;
					});
					reader.ReadSharedResource<Effect>(delegate(Effect v)
					{
						parts[jj].Effect = v;
					});
					num10 += 1U;
				}
				if (existingInstance == null)
				{
					ModelMesh modelMesh = new ModelMesh(graphicsDevice, parts);
					modelMesh.Tag = tag;
					modelMesh.Name = name2;
					modelMesh.ParentBone = list[index];
					modelMesh.ParentBone.AddMesh(modelMesh);
					modelMesh.BoundingSphere = boundingSphere;
					list2.Add(modelMesh);
				}
			}
			if (existingInstance != null)
			{
				ModelReader.ReadBoneReference(reader, num);
				reader.ReadObject<object>();
				return existingInstance;
			}
			int index2 = ModelReader.ReadBoneReference(reader, num);
			return new Model(graphicsDevice, list, list2)
			{
				Root = list[index2],
				Tag = reader.ReadObject<object>()
			};
		}
	}
}
