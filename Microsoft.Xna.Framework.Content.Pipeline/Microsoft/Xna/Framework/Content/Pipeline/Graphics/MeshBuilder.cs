using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000C1 RID: 193
	public sealed class MeshBuilder
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00016F84 File Offset: 0x00016384
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00016F98 File Offset: 0x00016398
		public bool SwapWindingOrder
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

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00016FAC File Offset: 0x000163AC
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x00016FC0 File Offset: 0x000163C0
		public bool MergeDuplicatePositions
		{
			get
			{
				return this.positionMergingEnabled;
			}
			set
			{
				this.positionMergingEnabled = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00016FD4 File Offset: 0x000163D4
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x00016FE8 File Offset: 0x000163E8
		public float MergePositionTolerance
		{
			get
			{
				return this.positionMergingTolerance;
			}
			set
			{
				this.positionMergingTolerance = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00016FFC File Offset: 0x000163FC
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00017014 File Offset: 0x00016414
		public string Name
		{
			get
			{
				return this.meshToBuild.Name;
			}
			set
			{
				this.meshToBuild.Name = value;
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00017030 File Offset: 0x00016430
		public static MeshBuilder StartMesh(string name)
		{
			return new MeshBuilder(new MeshContent
			{
				Name = name
			});
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00017050 File Offset: 0x00016450
		private MeshBuilder(MeshContent toCreate)
		{
			this.meshToBuild = toCreate;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00017098 File Offset: 0x00016498
		public int CreatePosition(float x, float y, float z)
		{
			return this.CreatePosition(new Vector3(x, y, z));
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x000170B4 File Offset: 0x000164B4
		public int CreatePosition(Vector3 pos)
		{
			if (this.currentState == MeshBuilder.MeshBuilderState.AddingTriangles)
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.MeshBuilderNotInSetupState, new object[]
				{
					"CreatePosition",
					"AddTriangleVertex"
				});
				throw new InvalidOperationException(message);
			}
			if (this.currentState == MeshBuilder.MeshBuilderState.Finished)
			{
				string message2 = string.Format(CultureInfo.CurrentCulture, Resources.MeshBuilderInFinishedState, new object[]
				{
					"CreatePosition",
					"FinishMesh"
				});
				throw new InvalidOperationException(message2);
			}
			int count = this.meshToBuild.Positions.Count;
			this.meshToBuild.Positions.Add(pos);
			return count;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00017158 File Offset: 0x00016558
		public int CreateVertexChannel<T>(string usage)
		{
			if (this.currentState == MeshBuilder.MeshBuilderState.AddingTriangles)
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.MeshBuilderNotInSetupState, new object[]
				{
					"CreateVertexChannel<T>",
					"AddTriangleVertex"
				});
				throw new InvalidOperationException(message);
			}
			if (this.currentState == MeshBuilder.MeshBuilderState.Finished)
			{
				string message2 = string.Format(CultureInfo.CurrentCulture, Resources.MeshBuilderInFinishedState, new object[]
				{
					"CreateVertexChannel<T>",
					"FinishMesh"
				});
				throw new InvalidOperationException(message2);
			}
			this.templateGeometry.Vertices.Channels.Add<T>(usage, null);
			int usageIndex = this.templateGeometry.Vertices.Channels.IndexOf(usage);
			while (usageIndex >= this.currentVertexChannelData.Count)
			{
				this.currentVertexChannelData.Add(null);
			}
			this.currentVertexChannelData[usageIndex] = default(T);
			MeshBuilder.VertexChannelFiller item = delegate()
			{
				this.currentGeometry.Vertices.Channels.Get<T>(usageIndex)[this.currentIndex.Value] = (T)((object)this.currentVertexChannelData[usageIndex]);
			};
			this.vertexChannelFillers.Add(item);
			return usageIndex;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001727C File Offset: 0x0001667C
		public void AddTriangleVertex(int indexIntoVertexCollection)
		{
			if (this.currentState == MeshBuilder.MeshBuilderState.Finished)
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.MeshBuilderInFinishedState, new object[]
				{
					"AddTriangleVertex",
					"FinishMesh"
				});
				throw new InvalidOperationException(message);
			}
			if (this.currentState == MeshBuilder.MeshBuilderState.SettingUp)
			{
				this.currentState = MeshBuilder.MeshBuilderState.AddingTriangles;
			}
			if (this.currentGeometry == null || this.currentGeometry.Indices.Count % 3 == 0)
			{
				this.SelectCurrentGeometry(this.currentMaterial, this.currentBlindData);
			}
			this.currentIndex = new int?(this.currentGeometry.Vertices.Add(indexIntoVertexCollection));
			this.currentGeometry.Indices.Add(this.currentIndex.Value);
			foreach (MeshBuilder.VertexChannelFiller vertexChannelFiller in this.vertexChannelFillers)
			{
				vertexChannelFiller();
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00017388 File Offset: 0x00016788
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public void SetMaterial(MaterialContent material)
		{
			this.currentMaterial = material;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0001739C File Offset: 0x0001679C
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public void SetOpaqueData(OpaqueDataDictionary opaqueData)
		{
			this.currentBlindData = opaqueData;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000173B0 File Offset: 0x000167B0
		public void SetVertexChannelData(int vertexDataIndex, object channelData)
		{
			VertexChannel vertexChannel = this.templateGeometry.Vertices.Channels[vertexDataIndex];
			if (channelData.GetType() != vertexChannel.ElementType)
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.MeshBuilderTypesDoNotMatch, new object[]
				{
					"SetVertexChannelData",
					channelData.GetType(),
					vertexDataIndex,
					vertexChannel.ElementType
				});
				throw new InvalidOperationException(message);
			}
			this.currentVertexChannelData[vertexDataIndex] = channelData;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00017438 File Offset: 0x00016838
		public MeshContent FinishMesh()
		{
			if (this.currentGeometry != null)
			{
				MeshBuilder.CheckGeometryObjectForValidIndexCount(this.currentGeometry);
			}
			MeshContent meshContent = this.meshToBuild;
			if (this.positionMergingEnabled)
			{
				MeshHelper.MergeDuplicatePositions(meshContent, this.positionMergingTolerance);
			}
			MeshHelper.MergeDuplicateVertices(meshContent);
			if (this.SwapWindingOrder)
			{
				MeshHelper.SwapWindingOrder(meshContent);
			}
			MeshHelper.CalculateNormals(meshContent, false);
			this.currentState = MeshBuilder.MeshBuilderState.Finished;
			return meshContent;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00017498 File Offset: 0x00016898
		private void SelectCurrentGeometry(MaterialContent material, OpaqueDataDictionary blindData)
		{
			MeshBuilder.MaterialAndBlindDataKey key = new MeshBuilder.MaterialAndBlindDataKey(material, blindData);
			if (this.mapFromMaterialAndBlindDataToGeometry.ContainsKey(key))
			{
				this.currentGeometry = this.mapFromMaterialAndBlindDataToGeometry[key];
				return;
			}
			GeometryContent geometryContent = new GeometryContent();
			this.mapFromMaterialAndBlindDataToGeometry.Add(key, geometryContent);
			geometryContent.Material = material;
			if (blindData != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in blindData)
				{
					geometryContent.OpaqueData[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			foreach (VertexChannel vertexChannel in this.templateGeometry.Vertices.Channels)
			{
				geometryContent.Vertices.Channels.Add(vertexChannel.Name, vertexChannel.ElementType, null);
			}
			this.meshToBuild.Geometry.Add(geometryContent);
			this.currentGeometry = geometryContent;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000175CC File Offset: 0x000169CC
		private static void CheckGeometryObjectForValidIndexCount(GeometryContent geometry)
		{
			if (geometry.Indices.Count % 3 != 0)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.MeshBuilderWrongNumberOfIndices, new object[]
				{
					"AddTriangleVertex"
				}));
			}
		}

		// Token: 0x04000263 RID: 611
		private MeshContent meshToBuild;

		// Token: 0x04000264 RID: 612
		private GeometryContent templateGeometry = new GeometryContent();

		// Token: 0x04000265 RID: 613
		private GeometryContent currentGeometry;

		// Token: 0x04000266 RID: 614
		private int? currentIndex;

		// Token: 0x04000267 RID: 615
		private Dictionary<MeshBuilder.MaterialAndBlindDataKey, GeometryContent> mapFromMaterialAndBlindDataToGeometry = new Dictionary<MeshBuilder.MaterialAndBlindDataKey, GeometryContent>();

		// Token: 0x04000268 RID: 616
		private MeshBuilder.MeshBuilderState currentState;

		// Token: 0x04000269 RID: 617
		private MaterialContent currentMaterial;

		// Token: 0x0400026A RID: 618
		private OpaqueDataDictionary currentBlindData;

		// Token: 0x0400026B RID: 619
		private List<object> currentVertexChannelData = new List<object>();

		// Token: 0x0400026C RID: 620
		private List<MeshBuilder.VertexChannelFiller> vertexChannelFillers = new List<MeshBuilder.VertexChannelFiller>();

		// Token: 0x0400026D RID: 621
		private bool swapWindingOrder;

		// Token: 0x0400026E RID: 622
		private bool positionMergingEnabled;

		// Token: 0x0400026F RID: 623
		private float positionMergingTolerance;

		// Token: 0x020000C2 RID: 194
		private enum MeshBuilderState
		{
			// Token: 0x04000271 RID: 625
			SettingUp,
			// Token: 0x04000272 RID: 626
			AddingTriangles,
			// Token: 0x04000273 RID: 627
			Finished
		}

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x06000430 RID: 1072
		private delegate void VertexChannelFiller();

		// Token: 0x020000C4 RID: 196
		internal class MaterialAndBlindDataKey : IEquatable<MeshBuilder.MaterialAndBlindDataKey>
		{
			// Token: 0x06000433 RID: 1075 RVA: 0x00017610 File Offset: 0x00016A10
			public MaterialAndBlindDataKey(MaterialContent material, OpaqueDataDictionary blindData)
			{
				this.material = material;
				this.blindData = blindData;
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x00017634 File Offset: 0x00016A34
			public bool Equals(MeshBuilder.MaterialAndBlindDataKey other)
			{
				if (this.material != null && other.material != null)
				{
					if (!this.material.Equals(other.material))
					{
						return false;
					}
				}
				else if ((this.material == null && other.material != null) || (this.material != null && other.material == null))
				{
					return false;
				}
				return (this.blindData == null && other.blindData == null) || (this.blindData != null && other.blindData != null && this.blindData.Equals(other.blindData));
			}

			// Token: 0x06000435 RID: 1077 RVA: 0x000176C0 File Offset: 0x00016AC0
			public override int GetHashCode()
			{
				int num = 0;
				if (this.material != null)
				{
					num = this.material.GetHashCode();
				}
				int num2 = 0;
				if (this.blindData != null)
				{
					num2 = this.blindData.GetContentAsXml().GetHashCode();
				}
				return num ^ num2;
			}

			// Token: 0x04000274 RID: 628
			private MaterialContent material;

			// Token: 0x04000275 RID: 629
			private OpaqueDataDictionary blindData;
		}
	}
}
