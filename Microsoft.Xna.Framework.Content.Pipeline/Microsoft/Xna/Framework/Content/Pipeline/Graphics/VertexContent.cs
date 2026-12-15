using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000D2 RID: 210
	public sealed class VertexContent
	{
		// Token: 0x060004B9 RID: 1209 RVA: 0x00019DF8 File Offset: 0x000191F8
		internal VertexContent(GeometryContent parent)
		{
			this.positionIndices = new VertexChannel<int>("PositionIndices");
			this.positions = new IndirectPositionCollection(parent, this.positionIndices);
			this.channels = new VertexChannelCollection(this);
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x00019E3C File Offset: 0x0001923C
		[ContentSerializerIgnore]
		public VertexChannel<int> PositionIndices
		{
			get
			{
				return this.positionIndices;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x00019E50 File Offset: 0x00019250
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
		[ContentSerializer(ElementName = "PositionIndices")]
		private List<int> PositionIndicesSerializationHelper
		{
			get
			{
				return this.positionIndices.internalData;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00019E68 File Offset: 0x00019268
		[ContentSerializerIgnore]
		public IndirectPositionCollection Positions
		{
			get
			{
				return this.positions;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00019E7C File Offset: 0x0001927C
		[ContentSerializer(Optional = true)]
		public VertexChannelCollection Channels
		{
			get
			{
				return this.channels;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00019E90 File Offset: 0x00019290
		public int VertexCount
		{
			get
			{
				return this.positionIndices.Count;
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00019EA8 File Offset: 0x000192A8
		public int Add(int positionIndex)
		{
			int vertexCount = this.VertexCount;
			this.Insert(vertexCount, positionIndex);
			return vertexCount;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00019EC8 File Offset: 0x000192C8
		public void AddRange(IEnumerable<int> positionIndexCollection)
		{
			this.InsertRange(this.VertexCount, positionIndexCollection);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00019EE4 File Offset: 0x000192E4
		public void Insert(int index, int positionIndex)
		{
			this.InsertRange(index, new int[]
			{
				positionIndex
			});
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00019F04 File Offset: 0x00019304
		public void InsertRange(int index, IEnumerable<int> positionIndexCollection)
		{
			if (index < 0 || index > this.VertexCount)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (positionIndexCollection == null)
			{
				throw new ArgumentNullException("positionIndexCollection");
			}
			int vertexCount = this.VertexCount;
			this.positionIndices.InsertRange(index, positionIndexCollection);
			int count = this.VertexCount - vertexCount;
			foreach (VertexChannel vertexChannel in this.channels)
			{
				vertexChannel.InsertRange(index, count);
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00019FA4 File Offset: 0x000193A4
		public void RemoveAt(int index)
		{
			this.RemoveRange(index, 1);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00019FBC File Offset: 0x000193BC
		public void RemoveRange(int index, int count)
		{
			if (index < 0 || index > this.VertexCount)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count < 0 || index + count > this.VertexCount)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.positionIndices.RemoveRange(index, count);
			foreach (VertexChannel vertexChannel in this.channels)
			{
				vertexChannel.RemoveRange(index, count);
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001A058 File Offset: 0x00019458
		[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters")]
		public VertexBufferContent CreateVertexBuffer()
		{
			List<VertexElement> list = new List<VertexElement>();
			list.Add(new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0));
			int num = VertexBufferContent.SizeOf(typeof(Vector3));
			foreach (VertexChannel vertexChannel in this.channels)
			{
				VertexElementFormat elementFormat;
				if (!VectorConverter.TryGetVertexElementFormat(vertexChannel.ElementType, out elementFormat))
				{
					string[] array = Array.ConvertAll<Type, string>(VectorConverter.GetSupportedVertexElementFormats(), (Type type) => type.Name);
					Array.Sort<string>(array);
					string text = string.Join(", ", array);
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.CreateVertexBufferBadType, new object[]
					{
						vertexChannel.Name,
						vertexChannel.ElementType,
						text
					}));
				}
				VertexElementUsage elementUsage;
				if (!VertexChannelNames.TryDecodeUsage(vertexChannel.Name, out elementUsage))
				{
					throw new InvalidContentException(string.Format(CultureInfo.CurrentCulture, Resources.CreateVertexBufferBadUsage, new object[]
					{
						vertexChannel.Name
					}));
				}
				int num2 = VertexChannelNames.DecodeUsageIndex(vertexChannel.Name);
				list.Add(new VertexElement(num, elementFormat, elementUsage, (int)((byte)num2)));
				num += VertexBufferContent.SizeOf(vertexChannel.ElementType);
			}
			VertexBufferContent vertexBufferContent = new VertexBufferContent(this.VertexCount * num);
			list.ForEach(new Action<VertexElement>(vertexBufferContent.VertexDeclaration.VertexElements.Add));
			vertexBufferContent.VertexDeclaration.VertexStride = new int?(num);
			vertexBufferContent.Write<Vector3>(0, num, this.positions);
			int num3 = 1;
			foreach (VertexChannel vertexChannel2 in this.channels)
			{
				vertexBufferContent.Write(list[num3].Offset, num, vertexChannel2.ElementType, vertexChannel2);
				num3++;
			}
			return vertexBufferContent;
		}

		// Token: 0x04000287 RID: 647
		private VertexChannel<int> positionIndices;

		// Token: 0x04000288 RID: 648
		private IndirectPositionCollection positions;

		// Token: 0x04000289 RID: 649
		private VertexChannelCollection channels;
	}
}
