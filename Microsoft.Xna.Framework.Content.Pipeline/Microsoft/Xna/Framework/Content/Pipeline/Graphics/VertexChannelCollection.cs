using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000CE RID: 206
	public sealed class VertexChannelCollection : IList<VertexChannel>, ICollection<VertexChannel>, IEnumerable<VertexChannel>, IEnumerable
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x00018E64 File Offset: 0x00018264
		internal VertexChannelCollection(VertexContent parent)
		{
			this.parent = parent;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00018E8C File Offset: 0x0001828C
		public VertexChannel<ElementType> Add<ElementType>(string name, IEnumerable<ElementType> channelData)
		{
			return this.Insert<ElementType>(this.channels.Count, name, channelData);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00018EAC File Offset: 0x000182AC
		public VertexChannel Add(string name, Type elementType, IEnumerable channelData)
		{
			return this.Insert(this.channels.Count, name, elementType, channelData);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00018ED0 File Offset: 0x000182D0
		public VertexChannel<ElementType> Insert<ElementType>(int index, string name, IEnumerable<ElementType> channelData)
		{
			if (index < 0 || index > this.channels.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (this.Contains(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateVertexChannel, new object[]
				{
					name
				}));
			}
			VertexChannel<ElementType> vertexChannel = new VertexChannel<ElementType>(name);
			if (channelData != null)
			{
				vertexChannel.InsertRange(0, channelData);
				if (vertexChannel.Count != this.parent.VertexCount)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongVertexChannelSize, new object[]
					{
						name,
						vertexChannel.Count,
						this.parent.VertexCount
					}));
				}
			}
			else
			{
				vertexChannel.InsertRange(0, this.parent.VertexCount);
			}
			this.channels.Insert(index, vertexChannel);
			return vertexChannel;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00018FC0 File Offset: 0x000183C0
		public VertexChannel Insert(int index, string name, Type elementType, IEnumerable channelData)
		{
			if (index < 0 || index > this.channels.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (elementType == null)
			{
				throw new ArgumentNullException("elementType");
			}
			if (this.Contains(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateVertexChannel, new object[]
				{
					name
				}));
			}
			Type type = typeof(VertexChannel<>).MakeGenericType(new Type[]
			{
				elementType
			});
			VertexChannel vertexChannel = (VertexChannel)Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.NonPublic, null, new object[]
			{
				name
			}, null);
			if (channelData != null)
			{
				vertexChannel.AddRange(channelData);
				if (vertexChannel.InternalData.Count != this.parent.VertexCount)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongVertexChannelSize, new object[]
					{
						name,
						vertexChannel.InternalData.Count,
						this.parent.VertexCount
					}));
				}
			}
			else
			{
				vertexChannel.InsertRange(0, this.parent.VertexCount);
			}
			this.channels.Insert(index, vertexChannel);
			return vertexChannel;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00019104 File Offset: 0x00018504
		internal void Add(VertexChannel channel)
		{
			if (this.Contains(channel.Name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateVertexChannel, new object[]
				{
					channel.Name
				}));
			}
			if (channel.InternalData.Count != this.parent.VertexCount)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongVertexChannelSize, new object[]
				{
					channel.Name,
					channel.InternalData.Count,
					this.parent.VertexCount
				}));
			}
			this.channels.Add(channel);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000191B8 File Offset: 0x000185B8
		public VertexChannel<TargetType> ConvertChannelContent<TargetType>(int index)
		{
			VertexChannel vertexChannel = this[index];
			this.RemoveAt(index);
			VertexChannel<TargetType> result;
			try
			{
				result = this.Insert<TargetType>(index, vertexChannel.Name, vertexChannel.ReadConvertedContent<TargetType>());
			}
			catch
			{
				this.Insert(index, vertexChannel.Name, vertexChannel.ElementType, vertexChannel);
				throw;
			}
			return result;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00019224 File Offset: 0x00018624
		public VertexChannel<TargetType> ConvertChannelContent<TargetType>(string name)
		{
			int num = this.IndexOf(name);
			if (num < 0)
			{
				throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelNotFound, new object[]
				{
					name
				}));
			}
			return this.ConvertChannelContent<TargetType>(num);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00019268 File Offset: 0x00018668
		public bool Contains(string name)
		{
			return this.IndexOf(name) >= 0;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00019284 File Offset: 0x00018684
		public int IndexOf(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			return this.channels.FindIndex((VertexChannel channel) => channel.Name == name);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x000192D0 File Offset: 0x000186D0
		public bool Remove(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			int num = this.IndexOf(name);
			if (num < 0)
			{
				return false;
			}
			this.channels.RemoveAt(num);
			return true;
		}

		// Token: 0x170001C9 RID: 457
		public VertexChannel this[string name]
		{
			get
			{
				if (string.IsNullOrEmpty(name))
				{
					throw new ArgumentNullException("name");
				}
				int num = this.IndexOf(name);
				if (num < 0)
				{
					throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelNotFound, new object[]
					{
						name
					}));
				}
				return this.channels[num];
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00019368 File Offset: 0x00018768
		public VertexChannel<T> Get<T>(string name)
		{
			VertexChannel vertexChannel = this[name];
			if (vertexChannel.ElementType != typeof(T))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelWrongContentType, new object[]
				{
					name,
					vertexChannel.ElementType,
					typeof(T)
				}));
			}
			return (VertexChannel<T>)vertexChannel;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x000193D4 File Offset: 0x000187D4
		public VertexChannel<T> Get<T>(int index)
		{
			VertexChannel vertexChannel = this[index];
			if (vertexChannel.ElementType != typeof(T))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.VertexChannelWrongContentType, new object[]
				{
					index,
					vertexChannel.ElementType,
					typeof(T)
				}));
			}
			return (VertexChannel<T>)vertexChannel;
		}

		// Token: 0x170001CA RID: 458
		public VertexChannel this[int index]
		{
			get
			{
				return this.channels[index];
			}
			set
			{
				throw new NotSupportedException(Resources.VertexChannelCollectionAddViaInterface);
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00019478 File Offset: 0x00018878
		public IEnumerator<VertexChannel> GetEnumerator()
		{
			return this.channels.GetEnumerator();
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00019498 File Offset: 0x00018898
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.channels.GetEnumerator();
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000194B8 File Offset: 0x000188B8
		public void Clear()
		{
			this.channels.Clear();
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x000194D0 File Offset: 0x000188D0
		public bool Contains(VertexChannel item)
		{
			return this.channels.Contains(item);
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x000194EC File Offset: 0x000188EC
		public int Count
		{
			get
			{
				return this.channels.Count;
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00019504 File Offset: 0x00018904
		public int IndexOf(VertexChannel item)
		{
			return this.channels.IndexOf(item);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00019520 File Offset: 0x00018920
		public bool Remove(VertexChannel item)
		{
			return this.channels.Remove(item);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001953C File Offset: 0x0001893C
		public void RemoveAt(int index)
		{
			this.channels.RemoveAt(index);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00019558 File Offset: 0x00018958
		void ICollection<VertexChannel>.CopyTo(VertexChannel[] array, int arrayIndex)
		{
			this.channels.CopyTo(array, arrayIndex);
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00019574 File Offset: 0x00018974
		bool ICollection<VertexChannel>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00019584 File Offset: 0x00018984
		void ICollection<VertexChannel>.Add(VertexChannel item)
		{
			throw new NotSupportedException(Resources.VertexChannelCollectionAddViaInterface);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0001959C File Offset: 0x0001899C
		void IList<VertexChannel>.Insert(int index, VertexChannel item)
		{
			throw new NotSupportedException(Resources.VertexChannelCollectionAddViaInterface);
		}

		// Token: 0x04000281 RID: 641
		private List<VertexChannel> channels = new List<VertexChannel>();

		// Token: 0x04000282 RID: 642
		private VertexContent parent;
	}
}
