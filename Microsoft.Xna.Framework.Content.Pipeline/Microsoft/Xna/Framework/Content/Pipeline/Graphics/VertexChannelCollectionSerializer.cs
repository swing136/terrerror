using System;
using System.Collections;
using System.Reflection;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000CF RID: 207
	[ContentTypeSerializer]
	internal class VertexChannelCollectionSerializer : CollectionSerializer<VertexChannelCollection, VertexChannel>
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x000195B4 File Offset: 0x000189B4
		public VertexChannelCollectionSerializer()
		{
			this.readFormat = new ContentSerializerAttribute();
			this.readFormat.ElementName = "VertexChannel";
			this.readFormat.CollectionItemName = "Vertex";
			this.writeFormat = this.readFormat.Clone();
			this.writeFormat.FlattenContent = true;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00019610 File Offset: 0x00018A10
		protected internal override void Serialize(IntermediateWriter output, VertexChannelCollection value, ContentSerializerAttribute format)
		{
			foreach (VertexChannel vertexChannel in value)
			{
				output.Xml.WriteStartElement(this.writeFormat.ElementName);
				output.Xml.WriteAttributeString("Name", vertexChannel.Name);
				output.Xml.WriteStartAttribute("ElementType");
				output.WriteTypeName(vertexChannel.ElementType);
				output.Xml.WriteEndAttribute();
				ContentTypeSerializer typeSerializer = output.Serializer.GetTypeSerializer(vertexChannel.InternalData.GetType());
				output.WriteRawObject<IList>(vertexChannel.InternalData, this.writeFormat, typeSerializer);
				output.Xml.WriteEndElement();
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000196EC File Offset: 0x00018AEC
		protected internal override VertexChannelCollection Deserialize(IntermediateReader input, ContentSerializerAttribute format, VertexChannelCollection existingInstance)
		{
			if (existingInstance == null)
			{
				throw new ArgumentNullException("existingInstance");
			}
			while (input.MoveToElement(this.readFormat.ElementName))
			{
				string attribute = input.Xml.GetAttribute("Name");
				if (string.IsNullOrEmpty(attribute))
				{
					throw input.CreateInvalidContentException(Resources.MissingAttribute, new object[]
					{
						"Name"
					});
				}
				if (!input.Xml.MoveToAttribute("ElementType"))
				{
					throw input.CreateInvalidContentException(Resources.MissingAttribute, new object[]
					{
						"ElementType"
					});
				}
				Type type = input.ReadTypeName();
				input.Xml.MoveToElement();
				Type type2 = typeof(VertexChannel<>).MakeGenericType(new Type[]
				{
					type
				});
				VertexChannel vertexChannel = (VertexChannel)Activator.CreateInstance(type2, BindingFlags.Instance | BindingFlags.NonPublic, null, new object[]
				{
					attribute
				}, null);
				ContentTypeSerializer typeSerializer = input.Serializer.GetTypeSerializer(vertexChannel.InternalData.GetType());
				input.ReadRawObject<IList>(this.readFormat, typeSerializer, vertexChannel.InternalData);
				existingInstance.Add(vertexChannel);
			}
			return existingInstance;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00019810 File Offset: 0x00018C10
		protected internal override void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, VertexChannelCollection value)
		{
			foreach (VertexChannel vertexChannel in value)
			{
				Array array = Array.CreateInstance(vertexChannel.ElementType, vertexChannel.Count);
				vertexChannel.CopyTo(array, 0);
				callback(null, array);
			}
		}

		// Token: 0x04000283 RID: 643
		private ContentSerializerAttribute writeFormat;

		// Token: 0x04000284 RID: 644
		private ContentSerializerAttribute readFormat;
	}
}
