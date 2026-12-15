using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;

namespace Microsoft.Xna.Framework.Content.Pipeline.Processors
{
	// Token: 0x020000FE RID: 254
	[LocalizedContentProcessor("ModelProcessorDisplayName")]
	public class ModelProcessor : ContentProcessor<NodeContent, ModelContent>
	{
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00020178 File Offset: 0x0001F578
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0002018C File Offset: 0x0001F58C
		[DefaultValue(1f)]
		[LocalizedDisplayName("ModelProcessorParameterScale")]
		[LocalizedDescription("ModelProcessorParameterScaleDescription")]
		public virtual float Scale
		{
			get
			{
				return this.scale;
			}
			set
			{
				this.scale = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x000201A0 File Offset: 0x0001F5A0
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x000201B4 File Offset: 0x0001F5B4
		[LocalizedDescription("ModelProcessorParameterGenerateTangentFramesDescription")]
		[DefaultValue(false)]
		[LocalizedDisplayName("ModelProcessorParameterGenerateTangentFrames")]
		public virtual bool GenerateTangentFrames
		{
			get
			{
				return this.generateTangentFrames;
			}
			set
			{
				this.generateTangentFrames = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x000201C8 File Offset: 0x0001F5C8
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x000201DC File Offset: 0x0001F5DC
		[LocalizedDescription("ModelProcessorParameterSwapWindingOrderDescription")]
		[LocalizedDisplayName("ModelProcessorParameterSwapWindingOrder")]
		[DefaultValue(false)]
		public virtual bool SwapWindingOrder
		{
			get
			{
				return this.swapWindingOrder;
			}
			set
			{
				this.swapWindingOrder = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x000201F0 File Offset: 0x0001F5F0
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x00020204 File Offset: 0x0001F604
		[LocalizedDisplayName("ModelProcessorParameterXAxisRotation")]
		[DefaultValue(0f)]
		[LocalizedDescription("ModelProcessorParameterXAxisRotationDescription")]
		public virtual float RotationX
		{
			get
			{
				return this.rotationX;
			}
			set
			{
				this.rotationX = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00020218 File Offset: 0x0001F618
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0002022C File Offset: 0x0001F62C
		[LocalizedDescription("ModelProcessorParameterYAxisRotationDescription")]
		[LocalizedDisplayName("ModelProcessorParameterYAxisRotation")]
		[DefaultValue(0f)]
		public virtual float RotationY
		{
			get
			{
				return this.rotationY;
			}
			set
			{
				this.rotationY = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00020240 File Offset: 0x0001F640
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00020254 File Offset: 0x0001F654
		[LocalizedDisplayName("ModelProcessorParameterZAxisRotation")]
		[DefaultValue(0f)]
		[LocalizedDescription("ModelProcessorParameterZAxisRotationDescription")]
		public virtual float RotationZ
		{
			get
			{
				return this.rotationZ;
			}
			set
			{
				this.rotationZ = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00020268 File Offset: 0x0001F668
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0002027C File Offset: 0x0001F67C
		[DefaultValue(true)]
		[LocalizedDescription("ModelProcessorParameterGenerateMipmapsDescription")]
		[LocalizedDisplayName("TextureProcessorParameterGenerateMipmaps")]
		public virtual bool GenerateMipmaps
		{
			get
			{
				return this.generateMipmaps;
			}
			set
			{
				this.generateMipmaps = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00020290 File Offset: 0x0001F690
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x000202A4 File Offset: 0x0001F6A4
		[DefaultValue(TextureProcessorOutputFormat.DxtCompressed)]
		[LocalizedDisplayName("TextureProcessorParameterTextureFormat")]
		[LocalizedDescription("TextureProcessorParameterTextureFormatDescription")]
		public virtual TextureProcessorOutputFormat TextureFormat
		{
			get
			{
				return this.destinationFormat;
			}
			set
			{
				this.destinationFormat = value;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x000202B8 File Offset: 0x0001F6B8
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x000202CC File Offset: 0x0001F6CC
		[LocalizedDescription("ModelProcessorParameterColorKeyEnabledDescription")]
		[LocalizedDisplayName("TextureProcessorParameterColorKeyEnabled")]
		[DefaultValue(true)]
		public virtual bool ColorKeyEnabled
		{
			get
			{
				return this.colorKeyEnabled;
			}
			set
			{
				this.colorKeyEnabled = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x000202E0 File Offset: 0x0001F6E0
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x000202F4 File Offset: 0x0001F6F4
		[DefaultValue(typeof(Color), "255, 0, 255, 255")]
		[LocalizedDescription("ModelProcessorParameterColorKeyColorDescription")]
		[LocalizedDisplayName("TextureProcessorParameterColorKeyColor")]
		public virtual Color ColorKeyColor
		{
			get
			{
				return this.colorKeyColor;
			}
			set
			{
				this.colorKeyColor = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00020308 File Offset: 0x0001F708
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0002031C File Offset: 0x0001F71C
		[DefaultValue(false)]
		[LocalizedDisplayName("ModelProcessorParameterResizeTexturesToPowerOfTwo")]
		[LocalizedDescription("ModelProcessorParameterResizeTexturesToPowerOfTwoDescription")]
		public virtual bool ResizeTexturesToPowerOfTwo
		{
			get
			{
				return this.resizeTexturesToPowerOfTwo;
			}
			set
			{
				this.resizeTexturesToPowerOfTwo = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00020330 File Offset: 0x0001F730
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x00020344 File Offset: 0x0001F744
		[DefaultValue(true)]
		[LocalizedDisplayName("ModelProcessorParameterPremultiplyTextureAlpha")]
		[LocalizedDescription("ModelProcessorParameterPremultiplyTextureAlphaDescription")]
		public virtual bool PremultiplyTextureAlpha
		{
			get
			{
				return this.premultiplyTextureAlpha;
			}
			set
			{
				this.premultiplyTextureAlpha = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x00020358 File Offset: 0x0001F758
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0002036C File Offset: 0x0001F76C
		[LocalizedDescription("ModelProcessorParameterPremultiplyVertexColorsDescription")]
		[DefaultValue(true)]
		[LocalizedDisplayName("ModelProcessorParameterPremultiplyVertexColors")]
		public virtual bool PremultiplyVertexColors
		{
			get
			{
				return this.premultiplyVertexColors;
			}
			set
			{
				this.premultiplyVertexColors = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x00020380 File Offset: 0x0001F780
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x00020394 File Offset: 0x0001F794
		[LocalizedDisplayName("MaterialProcessorParameterDefaultEffect")]
		[LocalizedDescription("MaterialProcessorParameterDefaultEffectDescription")]
		[DefaultValue(MaterialProcessorDefaultEffect.BasicEffect)]
		public virtual MaterialProcessorDefaultEffect DefaultEffect
		{
			get
			{
				return this.defaultEffect;
			}
			set
			{
				this.defaultEffect = value;
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x000203A8 File Offset: 0x0001F7A8
		public override ModelContent Process(NodeContent input, ContentProcessorContext context)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			ModelContent result;
			try
			{
				if (this.RotationX != 0f || this.RotationY != 0f || this.RotationZ != 0f || this.Scale != 1f)
				{
					Matrix matrix = Matrix.CreateRotationZ(MathHelper.ToRadians(this.RotationZ));
					Matrix matrix2 = Matrix.CreateRotationX(MathHelper.ToRadians(this.RotationX));
					Matrix matrix3 = Matrix.CreateRotationY(MathHelper.ToRadians(this.RotationY));
					Matrix transform = matrix * matrix2 * matrix3 * Matrix.CreateScale(this.Scale);
					MeshHelper.TransformScene(input, transform);
				}
				this.bones = new List<ModelBoneContent>();
				this.meshBonePairs = new List<ModelProcessor.MeshBonePair>();
				this.vertexBuffers = new List<VertexBufferContent>();
				this.indices = new IndexCollection();
				this.recurseDetector = new Dictionary<object, bool>(new ReferenceEqualityComparer<object>());
				this.alreadySeenMaterials = new Dictionary<MaterialContent, MaterialContent>();
				ModelBoneContent root = this.TraverseHierarchy(null, input);
				this.ProcessGeometryUsingMaterials(context);
				List<ModelMeshContent> list = new List<ModelMeshContent>(this.meshBonePairs.Count);
				foreach (ModelProcessor.MeshBonePair meshBonePair in this.meshBonePairs)
				{
					list.Add(this.ProcessMesh(meshBonePair, context));
				}
				result = new ModelContent(root, this.bones, list);
			}
			finally
			{
				this.bones = null;
				this.meshBonePairs = null;
				this.vertexBuffers = null;
				this.indices = null;
				this.recurseDetector = null;
				this.alreadySeenMaterials = null;
			}
			return result;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0002057C File Offset: 0x0001F97C
		protected virtual void ProcessGeometryUsingMaterial(MaterialContent material, IEnumerable<GeometryContent> geometryCollection, ContentProcessorContext context)
		{
			if (material == null)
			{
				material = new BasicMaterialContent();
				foreach (GeometryContent geometryContent in geometryCollection)
				{
					geometryContent.Material = material;
				}
			}
			MaterialProcessorDefaultEffect? materialProcessorDefaultEffect = null;
			if (material is BasicMaterialContent)
			{
				materialProcessorDefaultEffect = new MaterialProcessorDefaultEffect?(this.DefaultEffect);
			}
			else if (material is SkinnedMaterialContent)
			{
				materialProcessorDefaultEffect = new MaterialProcessorDefaultEffect?(MaterialProcessorDefaultEffect.SkinnedEffect);
			}
			else if (material is EnvironmentMapMaterialContent)
			{
				materialProcessorDefaultEffect = new MaterialProcessorDefaultEffect?(MaterialProcessorDefaultEffect.EnvironmentMapEffect);
			}
			else if (material is DualTextureMaterialContent)
			{
				materialProcessorDefaultEffect = new MaterialProcessorDefaultEffect?(MaterialProcessorDefaultEffect.DualTextureEffect);
			}
			else if (material is AlphaTestMaterialContent)
			{
				materialProcessorDefaultEffect = new MaterialProcessorDefaultEffect?(MaterialProcessorDefaultEffect.AlphaTestEffect);
			}
			if (materialProcessorDefaultEffect != null)
			{
				bool flag = false;
				int num;
				bool flag2;
				switch (materialProcessorDefaultEffect.Value)
				{
				case MaterialProcessorDefaultEffect.SkinnedEffect:
					num = 1;
					flag2 = false;
					flag = true;
					break;
				case MaterialProcessorDefaultEffect.EnvironmentMapEffect:
					num = 1;
					flag2 = false;
					break;
				case MaterialProcessorDefaultEffect.DualTextureEffect:
					num = 2;
					flag2 = true;
					break;
				case MaterialProcessorDefaultEffect.AlphaTestEffect:
					num = 1;
					flag2 = true;
					break;
				default:
					num = (material.Textures.ContainsKey("Texture") ? 1 : 0);
					flag2 = true;
					break;
				}
				foreach (GeometryContent geometryContent2 in geometryCollection)
				{
					VertexChannelCollection channels = geometryContent2.Vertices.Channels;
					for (int i = 0; i < num; i++)
					{
						if (!channels.Contains(VertexChannelNames.TextureCoordinate(i)))
						{
							string message = string.Format(CultureInfo.CurrentCulture, Resources.TextureButNoTextureCoordinates, new object[]
							{
								geometryContent2.Parent.Name,
								materialProcessorDefaultEffect,
								i
							});
							throw new InvalidContentException(message, geometryContent2.Identity);
						}
					}
					if (flag)
					{
						bool flag3 = channels.Contains(VertexChannelNames.Weights());
						bool flag4 = channels.Contains(VertexChannelNames.EncodeName(VertexElementUsage.BlendIndices, 0)) && channels.Contains(VertexChannelNames.EncodeName(VertexElementUsage.BlendWeight, 0));
						if (!flag3 && !flag4)
						{
							string message2 = string.Format(CultureInfo.CurrentCulture, Resources.SkinningButNoWeights, new object[]
							{
								geometryContent2.Parent.Name
							});
							throw new InvalidContentException(message2, geometryContent2.Identity);
						}
					}
				}
				if (flag2)
				{
					ModelProcessor.SetVertexColorEnabled(material, geometryCollection);
				}
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000207E8 File Offset: 0x0001FBE8
		protected virtual MaterialContent ConvertMaterial(MaterialContent material, ContentProcessorContext context)
		{
			OpaqueDataDictionary opaqueDataDictionary = new OpaqueDataDictionary();
			opaqueDataDictionary["ColorKeyColor"] = this.ColorKeyColor;
			opaqueDataDictionary["ColorKeyEnabled"] = this.ColorKeyEnabled;
			opaqueDataDictionary["TextureFormat"] = this.TextureFormat;
			opaqueDataDictionary["GenerateMipmaps"] = this.GenerateMipmaps;
			opaqueDataDictionary["ResizeTexturesToPowerOfTwo"] = this.ResizeTexturesToPowerOfTwo;
			opaqueDataDictionary["PremultiplyTextureAlpha"] = this.PremultiplyTextureAlpha;
			opaqueDataDictionary["DefaultEffect"] = this.DefaultEffect;
			return context.Convert<MaterialContent, MaterialContent>(material, typeof(MaterialProcessor).Name, opaqueDataDictionary);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x000208AC File Offset: 0x0001FCAC
		protected virtual void ProcessVertexChannel(GeometryContent geometry, int vertexChannelIndex, ContentProcessorContext context)
		{
			string name = geometry.Vertices.Channels[vertexChannelIndex].Name;
			string text = VertexChannelNames.DecodeBaseName(name);
			string a;
			if ((a = text) != null)
			{
				if (a == "Color")
				{
					this.ProcessColorChannel(geometry, vertexChannelIndex);
					return;
				}
				if (!(a == "Weights"))
				{
					return;
				}
				ModelProcessor.ProcessWeightsChannel(geometry, vertexChannelIndex);
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00020908 File Offset: 0x0001FD08
		private ModelBoneContent TraverseHierarchy(ModelBoneContent parentBone, NodeContent node)
		{
			if (this.recurseDetector.ContainsKey(node))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.FoundCyclicReference, new object[]
				{
					node
				}));
			}
			ModelBoneContent modelBoneContent = new ModelBoneContent(node.Name, this.bones.Count, node.Transform, parentBone);
			this.recurseDetector.Add(node, true);
			this.bones.Add(modelBoneContent);
			List<ModelBoneContent> list = new List<ModelBoneContent>(node.Children.Count);
			foreach (NodeContent node2 in node.Children)
			{
				list.Add(this.TraverseHierarchy(modelBoneContent, node2));
			}
			this.recurseDetector.Remove(node);
			modelBoneContent.Children = new ModelBoneContentCollection(list);
			MeshContent meshContent = node as MeshContent;
			if (meshContent != null)
			{
				this.meshBonePairs.Add(new ModelProcessor.MeshBonePair(modelBoneContent, meshContent));
			}
			return modelBoneContent;
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00020A1C File Offset: 0x0001FE1C
		private ModelMeshContent ProcessMesh(ModelProcessor.MeshBonePair meshBonePair, ContentProcessorContext context)
		{
			MeshContent mesh = meshBonePair.mesh;
			if (this.GenerateTangentFrames)
			{
				bool flag = !mesh.GeometryContainsChannel(VertexChannelNames.Tangent(0));
				bool flag2 = !mesh.GeometryContainsChannel(VertexChannelNames.Binormal(0));
				if (flag || flag2)
				{
					string tangentChannelName = flag ? VertexChannelNames.Tangent(0) : null;
					string binormalChannelName = flag2 ? VertexChannelNames.Binormal(0) : null;
					MeshHelper.CalculateTangentFrames(mesh, VertexChannelNames.TextureCoordinate(0), tangentChannelName, binormalChannelName);
				}
			}
			if (this.SwapWindingOrder)
			{
				MeshHelper.SwapWindingOrder(mesh);
			}
			this.ProcessVertexChannels(mesh, context);
			MeshHelper.OptimizeForCache(mesh);
			ModelProcessor.MeshPartInfo[] array = new ModelProcessor.MeshPartInfo[mesh.Geometry.Count];
			int originalIndex = 0;
			Dictionary<MaterialContent, int> dictionary = new Dictionary<MaterialContent, int>();
			foreach (GeometryContent geometryContent in mesh.Geometry)
			{
				ModelProcessor.MeshPartInfo meshPartInfo = new ModelProcessor.MeshPartInfo(geometryContent, originalIndex);
				meshPartInfo.vertexBuffer = geometryContent.Vertices.CreateVertexBuffer();
				meshPartInfo.vertexElementId = this.AddVertexDeclaration(meshPartInfo.vertexBuffer.VertexDeclaration);
				if (geometryContent.Material != null && !dictionary.TryGetValue(geometryContent.Material, out meshPartInfo.materialIndex))
				{
					meshPartInfo.materialIndex = dictionary.Count + 1;
					dictionary.Add(geometryContent.Material, meshPartInfo.materialIndex);
				}
				array[originalIndex++] = meshPartInfo;
			}
			Array.Sort<ModelProcessor.MeshPartInfo>(array, new ModelProcessor.MeshPartInfoComparer());
			List<ModelMeshPartContent> list = new List<ModelMeshPartContent>(mesh.Geometry.Count);
			foreach (ModelProcessor.MeshPartInfo meshPartInfo2 in array)
			{
				GeometryContent geometry = meshPartInfo2.geometry;
				VertexBufferContent vertexBufferContent = null;
				int vertexOffset = 0;
				if (meshPartInfo2.vertexBuffer.VertexData.Length > 0)
				{
					vertexBufferContent = this.vertexBuffers[meshPartInfo2.vertexElementId];
					vertexOffset = vertexBufferContent.VertexData.Length / vertexBufferContent.VertexDeclaration.VertexStride.Value;
					vertexBufferContent.Write<byte>(vertexBufferContent.VertexData.Length, 1, meshPartInfo2.vertexBuffer.VertexData);
				}
				IndexCollection indexCollection = null;
				int startIndex = 0;
				if (geometry.Indices.Count > 0)
				{
					indexCollection = this.indices;
					startIndex = indexCollection.Count;
					indexCollection.AddRange(geometry.Indices);
				}
				int vertexCount = meshPartInfo2.geometry.Vertices.VertexCount;
				int primitiveCount = (geometry.Indices.Count >= 3) ? (geometry.Indices.Count / 3) : 0;
				ModelMeshPartContent modelMeshPartContent = new ModelMeshPartContent(vertexBufferContent, indexCollection, vertexOffset, vertexCount, startIndex, primitiveCount);
				list.Add(modelMeshPartContent);
				MaterialContent material = meshPartInfo2.geometry.Material;
				if (material != null)
				{
					MaterialContent materialContent;
					if (!this.alreadySeenMaterials.TryGetValue(material, out materialContent))
					{
						materialContent = this.ConvertMaterial(material, context);
						this.alreadySeenMaterials.Add(material, materialContent);
					}
					modelMeshPartContent.Material = materialContent;
				}
			}
			BoundingSphere boundingSphere = (mesh.Positions.Count > 0) ? BoundingSphere.CreateFromPoints(mesh.Positions) : new BoundingSphere(Vector3.Zero, 0f);
			return new ModelMeshContent(meshBonePair.mesh.Name, mesh, meshBonePair.parent, boundingSphere, list);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00020D50 File Offset: 0x00020150
		private int AddVertexDeclaration(VertexDeclarationContent declaration)
		{
			for (int i = 0; i < this.vertexBuffers.Count; i++)
			{
				VertexDeclarationContent vertexDeclaration = this.vertexBuffers[i].VertexDeclaration;
				if (vertexDeclaration.VertexElements.Count == declaration.VertexElements.Count && vertexDeclaration.VertexStride == declaration.VertexStride)
				{
					bool flag = true;
					for (int j = 0; j < vertexDeclaration.VertexElements.Count; j++)
					{
						if (vertexDeclaration.VertexElements[j] != declaration.VertexElements[j])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return i;
					}
				}
			}
			this.vertexBuffers.Add(new VertexBufferContent
			{
				VertexDeclaration = declaration
			});
			return this.vertexBuffers.Count - 1;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00020E44 File Offset: 0x00020244
		private void ProcessGeometryUsingMaterials(ContentProcessorContext context)
		{
			Dictionary<MaterialContent, List<GeometryContent>> dictionary = new Dictionary<MaterialContent, List<GeometryContent>>();
			List<GeometryContent> list = null;
			foreach (ModelProcessor.MeshBonePair meshBonePair in this.meshBonePairs)
			{
				foreach (GeometryContent geometryContent in meshBonePair.mesh.Geometry)
				{
					MaterialContent material = geometryContent.Material;
					if (material == null)
					{
						if (list == null)
						{
							list = new List<GeometryContent>();
						}
						list.Add(geometryContent);
					}
					else
					{
						List<GeometryContent> list2;
						if (!dictionary.TryGetValue(material, out list2))
						{
							list2 = new List<GeometryContent>();
							dictionary.Add(material, list2);
						}
						list2.Add(geometryContent);
					}
				}
			}
			foreach (KeyValuePair<MaterialContent, List<GeometryContent>> keyValuePair in dictionary)
			{
				this.ProcessGeometryUsingMaterial(keyValuePair.Key, keyValuePair.Value, context);
			}
			if (list != null)
			{
				this.ProcessGeometryUsingMaterial(null, list, context);
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00020F9C File Offset: 0x0002039C
		private static void SetVertexColorEnabled(MaterialContent material, IEnumerable<GeometryContent> geometryCollection)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (GeometryContent geometryContent in geometryCollection)
			{
				if (geometryContent.Vertices.Channels.Contains(VertexChannelNames.Color(0)))
				{
					flag = true;
				}
				else
				{
					flag2 = true;
				}
			}
			if (flag && flag2)
			{
				MaterialContent materialContent = ModelProcessor.CloneMaterial(material);
				material.OpaqueData["VertexColorEnabled"] = true;
				materialContent.OpaqueData["VertexColorEnabled"] = false;
				using (IEnumerator<GeometryContent> enumerator2 = geometryCollection.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						GeometryContent geometryContent2 = enumerator2.Current;
						if (!geometryContent2.Vertices.Channels.Contains(VertexChannelNames.Color(0)))
						{
							geometryContent2.Material = materialContent;
						}
					}
					return;
				}
			}
			material.OpaqueData["VertexColorEnabled"] = flag;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000210C4 File Offset: 0x000204C4
		private static MaterialContent CloneMaterial(MaterialContent material)
		{
			MaterialContent materialContent = (MaterialContent)Activator.CreateInstance(material.GetType());
			foreach (KeyValuePair<string, object> keyValuePair in material.OpaqueData)
			{
				materialContent.OpaqueData.Add(keyValuePair.Key, keyValuePair.Value);
			}
			foreach (KeyValuePair<string, ExternalReference<TextureContent>> keyValuePair2 in material.Textures)
			{
				materialContent.Textures.Add(keyValuePair2.Key, keyValuePair2.Value);
			}
			return materialContent;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0002119C File Offset: 0x0002059C
		private void ProcessVertexChannels(MeshContent mesh, ContentProcessorContext context)
		{
			foreach (GeometryContent geometryContent in mesh.Geometry)
			{
				VertexChannelCollection channels = geometryContent.Vertices.Channels;
				List<VertexChannel> list = new List<VertexChannel>(channels);
				int num = 0;
				foreach (VertexChannel vertexChannel in list)
				{
					if (num < 0 || num >= channels.Count || channels[num] != vertexChannel)
					{
						num = channels.IndexOf(vertexChannel);
						if (num < 0)
						{
							continue;
						}
					}
					this.ProcessVertexChannel(geometryContent, num, context);
					num++;
				}
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00021284 File Offset: 0x00020684
		private void ProcessColorChannel(GeometryContent geometry, int vertexChannelIndex)
		{
			VertexChannelCollection channels = geometry.Vertices.Channels;
			try
			{
				channels.ConvertChannelContent<Color>(vertexChannelIndex);
			}
			catch (NotSupportedException innerException)
			{
				VertexChannel vertexChannel = channels[vertexChannelIndex];
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelWrongContentType, new object[]
				{
					vertexChannel.Name,
					vertexChannel.ElementType,
					typeof(Vector4)
				}), innerException);
			}
			if (this.PremultiplyVertexColors)
			{
				VertexChannel<Color> vertexChannel2 = channels.Get<Color>(vertexChannelIndex);
				for (int i = 0; i < vertexChannel2.Count; i++)
				{
					Color color = vertexChannel2[i];
					vertexChannel2[i] = Color.FromNonPremultiplied((int)color.R, (int)color.G, (int)color.B, (int)color.A);
				}
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00021364 File Offset: 0x00020764
		private static void ProcessWeightsChannel(GeometryContent geometry, int vertexChannelIndex)
		{
			BoneContent boneContent = MeshHelper.FindSkeleton(geometry.Parent);
			if (boneContent == null)
			{
				throw new InvalidContentException(Resources.SkeletonNotFound, geometry.Parent.Identity);
			}
			Dictionary<string, int> boneIndices = ModelProcessor.FlattenSkeleton(boneContent);
			VertexChannelCollection channels = geometry.Vertices.Channels;
			VertexChannel vertexChannel = channels[vertexChannelIndex];
			VertexChannel<BoneWeightCollection> vertexChannel2 = vertexChannel as VertexChannel<BoneWeightCollection>;
			if (vertexChannel2 == null)
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelWrongContentType, new object[]
				{
					vertexChannel.Name,
					vertexChannel.ElementType,
					typeof(BoneWeightCollection)
				}));
			}
			Byte4[] array = new Byte4[vertexChannel2.Count];
			Vector4[] array2 = new Vector4[vertexChannel2.Count];
			for (int i = 0; i < vertexChannel2.Count; i++)
			{
				BoneWeightCollection boneWeightCollection = vertexChannel2[i];
				if (boneWeightCollection == null)
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.NullVertexChannelEntry, new object[]
					{
						vertexChannel2.Name,
						typeof(BoneWeightCollection).Name
					}));
				}
				ModelProcessor.ConvertVertexWeights(boneWeightCollection, boneIndices, array, array2, i, geometry);
			}
			int usageIndex = VertexChannelNames.DecodeUsageIndex(vertexChannel2.Name);
			string text = VertexChannelNames.EncodeName(VertexElementUsage.BlendIndices, usageIndex);
			string text2 = VertexChannelNames.EncodeName(VertexElementUsage.BlendWeight, usageIndex);
			if (channels.Contains(text))
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ConvertWeightsOutputAlreadyExists, new object[]
				{
					vertexChannel2.Name,
					text
				}));
			}
			if (channels.Contains(text2))
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.ConvertWeightsOutputAlreadyExists, new object[]
				{
					vertexChannel2.Name,
					text2
				}));
			}
			channels.Insert<Byte4>(vertexChannelIndex + 1, text, array);
			channels.Insert<Vector4>(vertexChannelIndex + 2, text2, array2);
			channels.RemoveAt(vertexChannelIndex);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00021538 File Offset: 0x00020938
		private static Dictionary<string, int> FlattenSkeleton(BoneContent skeleton)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			IList<BoneContent> list = MeshHelper.FlattenSkeleton(skeleton);
			if (list.Count > 255)
			{
				throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.TooManyBones, new object[]
				{
					list.Count,
					byte.MaxValue
				}), skeleton.Identity);
			}
			for (int i = 0; i < list.Count; i++)
			{
				BoneContent boneContent = list[i];
				if (!string.IsNullOrEmpty(boneContent.Name))
				{
					if (dictionary.ContainsKey(boneContent.Name))
					{
						throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateBoneName, new object[]
						{
							boneContent.Name
						}), skeleton.Identity);
					}
					dictionary.Add(boneContent.Name, i);
				}
			}
			return dictionary;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00021614 File Offset: 0x00020A14
		private static void ConvertVertexWeights(BoneWeightCollection inputWeights, Dictionary<string, int> boneIndices, Byte4[] outputIndices, Vector4[] outputWeights, int vertexIndex, GeometryContent geometry)
		{
			inputWeights.NormalizeWeights(4);
			for (int i = 0; i < inputWeights.Count; i++)
			{
				BoneWeight boneWeight = inputWeights[i];
				if (!boneIndices.TryGetValue(boneWeight.BoneName, out ModelProcessor.tempIndices[i]))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexHasUnknownBoneName, new object[]
					{
						boneWeight.BoneName
					}), geometry.Parent.Identity);
				}
				ModelProcessor.tempWeights[i] = boneWeight.Weight;
			}
			for (int j = inputWeights.Count; j < 4; j++)
			{
				ModelProcessor.tempIndices[j] = 0;
				ModelProcessor.tempWeights[j] = 0f;
			}
			outputIndices[vertexIndex] = new Byte4((float)ModelProcessor.tempIndices[0], (float)ModelProcessor.tempIndices[1], (float)ModelProcessor.tempIndices[2], (float)ModelProcessor.tempIndices[3]);
			outputWeights[vertexIndex] = new Vector4(ModelProcessor.tempWeights[0], ModelProcessor.tempWeights[1], ModelProcessor.tempWeights[2], ModelProcessor.tempWeights[3]);
		}

		// Token: 0x040002FC RID: 764
		private const int maxWeights = 4;

		// Token: 0x040002FD RID: 765
		private float scale = 1f;

		// Token: 0x040002FE RID: 766
		private bool generateTangentFrames;

		// Token: 0x040002FF RID: 767
		private bool swapWindingOrder;

		// Token: 0x04000300 RID: 768
		private float rotationX;

		// Token: 0x04000301 RID: 769
		private float rotationY;

		// Token: 0x04000302 RID: 770
		private float rotationZ;

		// Token: 0x04000303 RID: 771
		private bool generateMipmaps = true;

		// Token: 0x04000304 RID: 772
		private TextureProcessorOutputFormat destinationFormat = TextureProcessorOutputFormat.DxtCompressed;

		// Token: 0x04000305 RID: 773
		private bool colorKeyEnabled = true;

		// Token: 0x04000306 RID: 774
		private Color colorKeyColor = Color.Magenta;

		// Token: 0x04000307 RID: 775
		private bool resizeTexturesToPowerOfTwo;

		// Token: 0x04000308 RID: 776
		private bool premultiplyTextureAlpha = true;

		// Token: 0x04000309 RID: 777
		private bool premultiplyVertexColors = true;

		// Token: 0x0400030A RID: 778
		private MaterialProcessorDefaultEffect defaultEffect;

		// Token: 0x0400030B RID: 779
		private Dictionary<MaterialContent, MaterialContent> alreadySeenMaterials;

		// Token: 0x0400030C RID: 780
		private List<ModelBoneContent> bones;

		// Token: 0x0400030D RID: 781
		private List<ModelProcessor.MeshBonePair> meshBonePairs;

		// Token: 0x0400030E RID: 782
		private List<VertexBufferContent> vertexBuffers;

		// Token: 0x0400030F RID: 783
		private IndexCollection indices;

		// Token: 0x04000310 RID: 784
		private Dictionary<object, bool> recurseDetector;

		// Token: 0x04000311 RID: 785
		private static int[] tempIndices = new int[4];

		// Token: 0x04000312 RID: 786
		private static float[] tempWeights = new float[4];

		// Token: 0x020000FF RID: 255
		private class MeshBonePair
		{
			// Token: 0x06000632 RID: 1586 RVA: 0x00021794 File Offset: 0x00020B94
			public MeshBonePair(ModelBoneContent parent, MeshContent mesh)
			{
				this.parent = parent;
				this.mesh = mesh;
			}

			// Token: 0x04000313 RID: 787
			public ModelBoneContent parent;

			// Token: 0x04000314 RID: 788
			public MeshContent mesh;
		}

		// Token: 0x02000100 RID: 256
		private class MeshPartInfo
		{
			// Token: 0x06000633 RID: 1587 RVA: 0x000217B8 File Offset: 0x00020BB8
			public MeshPartInfo(GeometryContent geometry, int originalIndex)
			{
				this.originalIndex = originalIndex;
				this.geometry = geometry;
			}

			// Token: 0x04000315 RID: 789
			public GeometryContent geometry;

			// Token: 0x04000316 RID: 790
			public VertexBufferContent vertexBuffer;

			// Token: 0x04000317 RID: 791
			public int vertexElementId;

			// Token: 0x04000318 RID: 792
			public int originalIndex;

			// Token: 0x04000319 RID: 793
			public int materialIndex;
		}

		// Token: 0x02000101 RID: 257
		private class MeshPartInfoComparer : IComparer<ModelProcessor.MeshPartInfo>
		{
			// Token: 0x06000634 RID: 1588 RVA: 0x000217DC File Offset: 0x00020BDC
			public int Compare(ModelProcessor.MeshPartInfo x, ModelProcessor.MeshPartInfo y)
			{
				int num = (x.vertexElementId == y.vertexElementId) ? 0 : ((x.vertexElementId > y.vertexElementId) ? 1 : -1);
				if (num == 0)
				{
					num = ((x.materialIndex == y.materialIndex) ? 0 : ((x.materialIndex > y.materialIndex) ? 1 : -1));
				}
				if (num == 0)
				{
					num = ((x.originalIndex == y.originalIndex) ? 0 : ((x.originalIndex > y.originalIndex) ? 1 : -1));
				}
				return num;
			}
		}
	}
}
