using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000173 RID: 371
	internal abstract class XmlListItemSerializer<T> : ContentTypeSerializer<T>, IXmlListItemSerializer
	{
		// Token: 0x0600088C RID: 2188 RVA: 0x0002AD7C File Offset: 0x0002A17C
		protected XmlListItemSerializer()
		{
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0002AD90 File Offset: 0x0002A190
		protected XmlListItemSerializer(string xmlTypeName) : base(xmlTypeName)
		{
		}

		// Token: 0x0600088E RID: 2190
		protected internal abstract T Deserialize(XmlListReader input);

		// Token: 0x0600088F RID: 2191 RVA: 0x0002ADA4 File Offset: 0x0002A1A4
		object IXmlListItemSerializer.Deserialize(XmlListReader list)
		{
			return this.Deserialize(list);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0002ADC0 File Offset: 0x0002A1C0
		protected internal override T Deserialize(IntermediateReader input, ContentSerializerAttribute format, T existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			XmlListReader xmlListReader = new XmlListReader(input);
			T result = this.Deserialize(xmlListReader);
			if (!xmlListReader.AtEnd)
			{
				throw input.CreateInvalidContentException(Resources.TooManyEntriesInXmlList, new object[0]);
			}
			return result;
		}
	}
}
