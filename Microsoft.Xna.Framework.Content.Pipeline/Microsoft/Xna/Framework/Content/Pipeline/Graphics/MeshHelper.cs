using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline.Interop;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000C6 RID: 198
	public static class MeshHelper
	{
		// Token: 0x0600043A RID: 1082 RVA: 0x000177D8 File Offset: 0x00016BD8
		public static void CalculateNormals(MeshContent mesh, bool overwriteExistingNormals)
		{
			if (mesh == null)
			{
				throw new ArgumentNullException("mesh");
			}
			if (!overwriteExistingNormals && MeshHelper.AlreadyHasNormals(mesh))
			{
				return;
			}
			Vector3[] array = new Vector3[mesh.Positions.Count];
			foreach (GeometryContent geometryContent in mesh.Geometry)
			{
				MeshHelper.AccumulateTriangleNormals(geometryContent.Indices, geometryContent.Vertices, array);
			}
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = MeshHelper.SafeNormalize(array[i]);
			}
			foreach (GeometryContent geometryContent2 in mesh.Geometry)
			{
				MeshHelper.CreateNormalChannel(geometryContent2.Vertices, array, overwriteExistingNormals);
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000178E8 File Offset: 0x00016CE8
		private static bool AlreadyHasNormals(MeshContent mesh)
		{
			foreach (GeometryContent geometryContent in mesh.Geometry)
			{
				if (!geometryContent.Vertices.Channels.Contains(VertexChannelNames.Normal()))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00017958 File Offset: 0x00016D58
		private static void AccumulateTriangleNormals(IndexCollection indices, VertexContent vertices, Vector3[] vertexNormals)
		{
			IndirectPositionCollection positions = vertices.Positions;
			VertexChannel<int> positionIndices = vertices.PositionIndices;
			for (int i = 0; i < indices.Count; i += 3)
			{
				Vector3 value = positions[indices[i]];
				Vector3 vector = positions[indices[i + 1]];
				Vector3 value2 = positions[indices[i + 2]];
				Vector3 value3 = MeshHelper.SafeNormalize(Vector3.Cross(value2 - vector, vector - value));
				for (int j = 0; j < 3; j++)
				{
					vertexNormals[positionIndices[indices[i + j]]] += value3;
				}
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00017A0C File Offset: 0x00016E0C
		private static void CreateNormalChannel(VertexContent vertices, Vector3[] vertexNormals, bool overwriteExistingNormals)
		{
			VertexChannelCollection channels = vertices.Channels;
			if (overwriteExistingNormals)
			{
				channels.Remove(VertexChannelNames.Normal());
			}
			else if (channels.Contains(VertexChannelNames.Normal()))
			{
				return;
			}
			VertexChannel<Vector3> vertexChannel = channels.Add<Vector3>(VertexChannelNames.Normal(), null);
			VertexChannel<int> positionIndices = vertices.PositionIndices;
			for (int i = 0; i < vertexChannel.Count; i++)
			{
				vertexChannel[i] = vertexNormals[positionIndices[i]];
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00017A80 File Offset: 0x00016E80
		private static Vector3 SafeNormalize(Vector3 value)
		{
			float num = value.Length();
			if (num == 0f)
			{
				return Vector3.Zero;
			}
			return value / num;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00017AAC File Offset: 0x00016EAC
		internal static void RecreateVerticesAndIndices(GeometryContent geometry, int[] vertexReorderMap, int[] newIndices)
		{
			int num = vertexReorderMap.Length;
			VertexContent vertices = geometry.Vertices;
			int[] array = new int[geometry.Vertices.PositionIndices.Count];
			geometry.Vertices.PositionIndices.CopyTo(array, 0);
			VertexChannelCollection vertexChannelCollection = new VertexChannelCollection(geometry.Vertices);
			foreach (VertexChannel vertexChannel in vertices.Channels)
			{
				vertexChannelCollection.Add(vertexChannel.Name, vertexChannel.ElementType, vertexChannel);
			}
			vertices.RemoveRange(0, vertices.VertexCount);
			vertices.Channels.Clear();
			for (int i = 0; i < num; i++)
			{
				vertices.Add(array[vertexReorderMap[i]]);
			}
			for (int j = 0; j < vertexChannelCollection.Count; j++)
			{
				VertexChannel vertexChannel2 = vertexChannelCollection[j];
				object[] array2 = new object[num];
				for (int k = 0; k < num; k++)
				{
					array2[k] = vertexChannel2[vertexReorderMap[k]];
				}
				vertices.Channels.Add(vertexChannel2.Name, vertexChannel2.ElementType, array2);
			}
			for (int l = 0; l < geometry.Indices.Count; l++)
			{
				geometry.Indices[l] = newIndices[l];
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00017C18 File Offset: 0x00017018
		public static void CalculateTangentFrames(MeshContent mesh, string textureCoordinateChannelName, string tangentChannelName, string binormalChannelName)
		{
			if (mesh == null)
			{
				throw new ArgumentNullException("mesh");
			}
			if (string.IsNullOrEmpty(textureCoordinateChannelName))
			{
				throw new ArgumentNullException("textureCoordinateChannelName");
			}
			foreach (GeometryContent geometryContent in mesh.Geometry)
			{
				VertexChannelCollection channels = geometryContent.Vertices.Channels;
				if (!channels.Contains(VertexChannelNames.Normal()))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.RequiredVertexChannelNotFound, new object[]
					{
						VertexChannelNames.Normal()
					}), mesh.Identity);
				}
				if (channels[VertexChannelNames.Normal()].ElementType != typeof(Vector3))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.NormalWrongType, new object[]
					{
						VertexChannelNames.Normal(),
						channels[VertexChannelNames.Normal()].ElementType
					}));
				}
				if (!channels.Contains(textureCoordinateChannelName))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.RequiredVertexChannelNotFound, new object[]
					{
						textureCoordinateChannelName
					}), mesh.Identity);
				}
				if (channels[textureCoordinateChannelName].ElementType != typeof(Vector2))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.TextureCoordinateWrongType, new object[]
					{
						textureCoordinateChannelName,
						channels[textureCoordinateChannelName].ElementType
					}));
				}
				if (!string.IsNullOrEmpty(tangentChannelName) && channels.Contains(tangentChannelName))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelAlreadyExists, new object[]
					{
						tangentChannelName
					}), mesh.Identity);
				}
				if (!string.IsNullOrEmpty(binormalChannelName) && channels.Contains(binormalChannelName))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelAlreadyExists, new object[]
					{
						binormalChannelName
					}), mesh.Identity);
				}
			}
			foreach (GeometryContent geometryContent2 in mesh.Geometry)
			{
				VertexContent vertices = geometryContent2.Vertices;
				int[] newIndices;
				int[] vertexReorderMap;
				Vector3[] channelData;
				Vector3[] channelData2;
				MeshInterop.GenerateTangentFrame(vertices.Positions, geometryContent2.Indices, vertices.Channels.Get<Vector3>(VertexChannelNames.Normal()), vertices.Channels.Get<Vector2>(textureCoordinateChannelName), 0.01f, 0.25f, 0.01f, out newIndices, out vertexReorderMap, out channelData, out channelData2);
				MeshHelper.RecreateVerticesAndIndices(geometryContent2, vertexReorderMap, newIndices);
				if (!string.IsNullOrEmpty(tangentChannelName))
				{
					geometryContent2.Vertices.Channels.Add<Vector3>(tangentChannelName, channelData);
				}
				if (!string.IsNullOrEmpty(binormalChannelName))
				{
					geometryContent2.Vertices.Channels.Add<Vector3>(binormalChannelName, channelData2);
				}
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00017F0C File Offset: 0x0001730C
		public static void OptimizeForCache(MeshContent mesh)
		{
			if (mesh == null)
			{
				throw new ArgumentNullException("mesh");
			}
			foreach (GeometryContent geometryContent in mesh.Geometry)
			{
				if (geometryContent.Indices.Count >= 3)
				{
					int[] newIndices;
					int[] vertexReorderMap;
					MeshInterop.OptimizeForCache(geometryContent.Indices, geometryContent.Vertices.VertexCount, out newIndices, out vertexReorderMap);
					MeshHelper.RecreateVerticesAndIndices(geometryContent, vertexReorderMap, newIndices);
				}
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00017F9C File Offset: 0x0001739C
		public static void SwapWindingOrder(MeshContent mesh)
		{
			if (mesh == null)
			{
				throw new ArgumentNullException("mesh");
			}
			foreach (GeometryContent geometryContent in mesh.Geometry)
			{
				for (int i = 0; i < geometryContent.Indices.Count; i += 3)
				{
					int value = geometryContent.Indices[i];
					geometryContent.Indices[i] = geometryContent.Indices[i + 2];
					geometryContent.Indices[i + 2] = value;
				}
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00018048 File Offset: 0x00017448
		public static void MergeDuplicatePositions(MeshContent mesh, float tolerance)
		{
			if (mesh == null)
			{
				throw new ArgumentNullException("mesh");
			}
			PositionCollection positions = mesh.Positions;
			MeshHelper.SortedPosition[] array = new MeshHelper.SortedPosition[positions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new MeshHelper.SortedPosition(positions[i], i);
			}
			Array.Sort<MeshHelper.SortedPosition>(array);
			int[] array2 = new int[positions.Count];
			for (int j = 0; j < positions.Count; j++)
			{
				array2[array[j].Index] = j;
			}
			int[] array3 = new int[positions.Count];
			List<Vector3> list = new List<Vector3>();
			float toleranceSquared = tolerance * tolerance;
			for (int k = 0; k < positions.Count; k++)
			{
				Vector3 vector = positions[k];
				int num = array2[k];
				int num2 = MeshHelper.FindPosition(vector, array, num, tolerance, toleranceSquared);
				if (num2 < 0)
				{
					array3[k] = list.Count;
					list.Add(vector);
					array[num].HasBeenOutput = true;
				}
				else
				{
					array3[k] = array3[num2];
				}
			}
			if (list.Count != positions.Count)
			{
				positions.Clear();
				foreach (Vector3 item in list)
				{
					positions.Add(item);
				}
				foreach (GeometryContent geometryContent in mesh.Geometry)
				{
					VertexContent vertices = geometryContent.Vertices;
					VertexChannel<int> positionIndices = vertices.PositionIndices;
					for (int l = 0; l < vertices.VertexCount; l++)
					{
						positionIndices[l] = array3[positionIndices[l]];
					}
				}
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00018240 File Offset: 0x00017640
		private static int FindPosition(Vector3 position, MeshHelper.SortedPosition[] sortedPositions, int sortedIndex, float tolerance, float toleranceSquared)
		{
			float x = position.X;
			for (int i = sortedIndex; i >= 0; i--)
			{
				MeshHelper.SortedPosition sortedPosition = sortedPositions[i];
				if (x - sortedPosition.Position.X > tolerance)
				{
					break;
				}
				if (sortedPosition.HasBeenOutput && Vector3.DistanceSquared(sortedPosition.Position, position) <= toleranceSquared)
				{
					return sortedPosition.Index;
				}
			}
			for (int j = sortedIndex + 1; j < sortedPositions.Length; j++)
			{
				MeshHelper.SortedPosition sortedPosition2 = sortedPositions[j];
				if (sortedPosition2.Position.X - x > tolerance)
				{
					break;
				}
				if (sortedPosition2.HasBeenOutput && Vector3.DistanceSquared(sortedPosition2.Position, position) <= toleranceSquared)
				{
					return sortedPosition2.Index;
				}
			}
			return -1;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000182F4 File Offset: 0x000176F4
		public static void MergeDuplicateVertices(MeshContent mesh)
		{
			if (mesh == null)
			{
				throw new ArgumentNullException("mesh");
			}
			foreach (GeometryContent geometry in mesh.Geometry)
			{
				MeshHelper.MergeDuplicateVertices(geometry);
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001835C File Offset: 0x0001775C
		public static void MergeDuplicateVertices(GeometryContent geometry)
		{
			if (geometry == null)
			{
				throw new ArgumentNullException("geometry");
			}
			VertexContent vertices = geometry.Vertices;
			List<int> list = new List<int>(vertices.PositionIndices);
			MeshHelper.HashedVertexComparer hashedVertexComparer = new MeshHelper.HashedVertexComparer(list);
			foreach (VertexChannel vertexChannel in vertices.Channels)
			{
				hashedVertexComparer.Add((MeshHelper.VertexChannelHelper)Activator.CreateInstance(typeof(MeshHelper.VertexChannelHelper<>).MakeGenericType(new Type[]
				{
					vertexChannel.ElementType
				}), new object[]
				{
					vertexChannel
				}));
			}
			int[] array = new int[vertices.VertexCount];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = list[i].GetHashCode();
			}
			foreach (MeshHelper.VertexChannelHelper vertexChannelHelper in hashedVertexComparer)
			{
				vertexChannelHelper.AccumulateHashCodes(array);
			}
			int[] array2 = new int[vertices.VertexCount];
			List<int> list2 = new List<int>();
			Dictionary<MeshHelper.HashedVertex, int> dictionary = new Dictionary<MeshHelper.HashedVertex, int>(hashedVertexComparer);
			for (int j = 0; j < vertices.VertexCount; j++)
			{
				MeshHelper.HashedVertex key = new MeshHelper.HashedVertex(j, array[j]);
				int num;
				if (dictionary.TryGetValue(key, out num))
				{
					array2[j] = num;
				}
				else
				{
					dictionary.Add(key, list2.Count);
					array2[j] = list2.Count;
					list2.Add(j);
				}
			}
			if (list2.Count != vertices.VertexCount)
			{
				vertices.Channels.Clear();
				vertices.RemoveRange(0, vertices.VertexCount);
				vertices.AddRange(MeshHelper.SelectIndexedValues<int>(list, list2));
				foreach (MeshHelper.VertexChannelHelper vertexChannelHelper2 in hashedVertexComparer)
				{
					vertexChannelHelper2.StoreOutput(vertices.Channels, list2);
				}
				for (int k = 0; k < geometry.Indices.Count; k++)
				{
					geometry.Indices[k] = array2[geometry.Indices[k]];
				}
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000185D8 File Offset: 0x000179D8
		private static IEnumerable<T> SelectIndexedValues<T>(IList<T> list, List<int> indices)
		{
			foreach (int i in indices)
			{
				yield return list[i];
			}
			yield break;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x000185FC File Offset: 0x000179FC
		public static void TransformScene(NodeContent scene, Matrix transform)
		{
			if (scene == null)
			{
				throw new ArgumentNullException("scene");
			}
			Matrix inverseTransform = Matrix.Invert(transform);
			bool isMirror = MeshHelper.IsMirror(transform);
			MeshHelper.TransformNode(scene, transform, inverseTransform, isMirror);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00018630 File Offset: 0x00017A30
		private static void TransformNode(NodeContent node, Matrix transform, Matrix inverseTransform, bool isMirror)
		{
			foreach (NodeContent node2 in node.Children)
			{
				MeshHelper.TransformNode(node2, transform, inverseTransform, isMirror);
			}
			MeshContent meshContent = node as MeshContent;
			if (meshContent != null)
			{
				MeshHelper.TransformMesh(meshContent, transform, isMirror);
			}
			node.Transform = inverseTransform * node.Transform * transform;
			foreach (AnimationContent animationContent in node.Animations.Values)
			{
				foreach (AnimationChannel animationChannel in animationContent.Channels.Values)
				{
					for (int i = 0; i < animationChannel.Count; i++)
					{
						animationChannel[i].Transform = inverseTransform * animationChannel[i].Transform * transform;
					}
				}
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00018784 File Offset: 0x00017B84
		private static void TransformMesh(MeshContent mesh, Matrix transform, bool isMirror)
		{
			for (int i = 0; i < mesh.Positions.Count; i++)
			{
				mesh.Positions[i] = Vector3.Transform(mesh.Positions[i], transform);
			}
			Matrix matrix = Matrix.Transpose(Matrix.Invert(transform));
			foreach (GeometryContent geometryContent in mesh.Geometry)
			{
				foreach (VertexChannel vertexChannel in geometryContent.Vertices.Channels)
				{
					if (MeshHelper.IsNormals(vertexChannel) && vertexChannel.ElementType == typeof(Vector3))
					{
						VertexChannel<Vector3> vertexChannel2 = (VertexChannel<Vector3>)vertexChannel;
						for (int j = 0; j < vertexChannel2.Count; j++)
						{
							vertexChannel2[j] = MeshHelper.SafeNormalize(Vector3.TransformNormal(vertexChannel2[j], matrix));
						}
					}
				}
			}
			if (isMirror)
			{
				MeshHelper.SwapWindingOrder(mesh);
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000188C8 File Offset: 0x00017CC8
		private static bool IsMirror(Matrix transform)
		{
			Vector3 vector = Vector3.Cross(transform.Forward, transform.Up);
			float num = Vector3.Dot(vector, transform.Right);
			return num < 0f;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00018900 File Offset: 0x00017D00
		private static bool IsNormals(VertexChannel channel)
		{
			VertexElementUsage vertexElementUsage;
			return VertexChannelNames.TryDecodeUsage(channel.Name, out vertexElementUsage) && (vertexElementUsage == VertexElementUsage.Normal || vertexElementUsage == VertexElementUsage.Tangent || vertexElementUsage == VertexElementUsage.Binormal);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001892C File Offset: 0x00017D2C
		public static BoneContent FindSkeleton(NodeContent node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			while (node != null)
			{
				BoneContent boneContent = node as BoneContent;
				if (boneContent != null)
				{
					while (boneContent.Parent is BoneContent)
					{
						boneContent = (BoneContent)boneContent.Parent;
					}
					return boneContent;
				}
				foreach (NodeContent nodeContent in node.Children)
				{
					BoneContent boneContent2 = nodeContent as BoneContent;
					if (boneContent2 != null)
					{
						if (boneContent != null)
						{
							throw new InvalidContentException(Resources.DuplicateSkeleton, node.Identity);
						}
						boneContent = boneContent2;
					}
				}
				if (boneContent != null)
				{
					return boneContent;
				}
				node = node.Parent;
			}
			return null;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000189E8 File Offset: 0x00017DE8
		public static IList<BoneContent> FlattenSkeleton(BoneContent skeleton)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton");
			}
			List<BoneContent> list = new List<BoneContent>();
			MeshHelper.FlattenSkeleton(skeleton, list);
			return list;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00018A14 File Offset: 0x00017E14
		private static void FlattenSkeleton(BoneContent bone, List<BoneContent> bones)
		{
			bones.Add(bone);
			foreach (NodeContent nodeContent in bone.Children)
			{
				BoneContent boneContent = nodeContent as BoneContent;
				if (boneContent != null)
				{
					MeshHelper.FlattenSkeleton(boneContent, bones);
				}
			}
		}

		// Token: 0x020000C7 RID: 199
		private struct SortedPosition : IComparable<MeshHelper.SortedPosition>
		{
			// Token: 0x06000450 RID: 1104 RVA: 0x00018A80 File Offset: 0x00017E80
			public SortedPosition(Vector3 position, int index)
			{
				this.Position = position;
				this.Index = index;
				this.HasBeenOutput = false;
			}

			// Token: 0x06000451 RID: 1105 RVA: 0x00018AA4 File Offset: 0x00017EA4
			public int CompareTo(MeshHelper.SortedPosition other)
			{
				return this.Position.X.CompareTo(other.Position.X);
			}

			// Token: 0x04000278 RID: 632
			public Vector3 Position;

			// Token: 0x04000279 RID: 633
			public int Index;

			// Token: 0x0400027A RID: 634
			public bool HasBeenOutput;
		}

		// Token: 0x020000C8 RID: 200
		private struct HashedVertex
		{
			// Token: 0x06000452 RID: 1106 RVA: 0x00018AD0 File Offset: 0x00017ED0
			public HashedVertex(int index, int hashcode)
			{
				this.Index = index;
				this.HashCode = hashcode;
			}

			// Token: 0x0400027B RID: 635
			public int Index;

			// Token: 0x0400027C RID: 636
			public int HashCode;
		}

		// Token: 0x020000C9 RID: 201
		private class HashedVertexComparer : List<MeshHelper.VertexChannelHelper>, IEqualityComparer<MeshHelper.HashedVertex>
		{
			// Token: 0x06000453 RID: 1107 RVA: 0x00018AEC File Offset: 0x00017EEC
			public HashedVertexComparer(List<int> positionIndices)
			{
				this.positionIndices = positionIndices;
			}

			// Token: 0x06000454 RID: 1108 RVA: 0x00018B08 File Offset: 0x00017F08
			public bool Equals(MeshHelper.HashedVertex x, MeshHelper.HashedVertex y)
			{
				int index = x.Index;
				int index2 = y.Index;
				if (this.positionIndices[index] != this.positionIndices[index2])
				{
					return false;
				}
				foreach (MeshHelper.VertexChannelHelper vertexChannelHelper in this)
				{
					if (!vertexChannelHelper.CompareVertices(index, index2))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06000455 RID: 1109 RVA: 0x00018B9C File Offset: 0x00017F9C
			public int GetHashCode(MeshHelper.HashedVertex obj)
			{
				return obj.HashCode;
			}

			// Token: 0x0400027D RID: 637
			private List<int> positionIndices;
		}

		// Token: 0x020000CA RID: 202
		private abstract class VertexChannelHelper
		{
			// Token: 0x06000456 RID: 1110
			public abstract void AccumulateHashCodes(int[] hashCodes);

			// Token: 0x06000457 RID: 1111
			public abstract bool CompareVertices(int i, int j);

			// Token: 0x06000458 RID: 1112
			public abstract void StoreOutput(VertexChannelCollection channelCollection, List<int> indices);
		}

		// Token: 0x020000CB RID: 203
		private class VertexChannelHelper<T> : MeshHelper.VertexChannelHelper
		{
			// Token: 0x0600045A RID: 1114 RVA: 0x00018BC4 File Offset: 0x00017FC4
			public VertexChannelHelper(VertexChannel<T> channel)
			{
				this.channel = channel;
				this.vertexComparer = EqualityComparer<T>.Default;
			}

			// Token: 0x0600045B RID: 1115 RVA: 0x00018BEC File Offset: 0x00017FEC
			public override void AccumulateHashCodes(int[] hashCodes)
			{
				for (int i = 0; i < hashCodes.Length; i++)
				{
					int num = i;
					int num2 = hashCodes[num];
					T t = this.channel[i];
					hashCodes[num] = (num2 ^ t.GetHashCode());
				}
			}

			// Token: 0x0600045C RID: 1116 RVA: 0x00018C34 File Offset: 0x00018034
			public override bool CompareVertices(int i, int j)
			{
				return this.vertexComparer.Equals(this.channel[i], this.channel[j]);
			}

			// Token: 0x0600045D RID: 1117 RVA: 0x00018C64 File Offset: 0x00018064
			public override void StoreOutput(VertexChannelCollection channelCollection, List<int> indices)
			{
				channelCollection.Add<T>(this.channel.Name, MeshHelper.SelectIndexedValues<T>(this.channel, indices));
			}

			// Token: 0x0400027E RID: 638
			private VertexChannel<T> channel;

			// Token: 0x0400027F RID: 639
			private IEqualityComparer<T> vertexComparer;
		}
	}
}
