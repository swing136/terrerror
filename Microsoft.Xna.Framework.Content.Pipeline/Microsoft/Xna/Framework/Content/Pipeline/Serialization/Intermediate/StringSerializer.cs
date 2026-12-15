using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000198 RID: 408
	[ContentTypeSerializer]
	internal class StringSerializer : ContentTypeSerializer<string>
	{
		// Token: 0x060008E6 RID: 2278 RVA: 0x0002C068 File Offset: 0x0002B468
		public StringSerializer() : base("string")
		{
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0002C080 File Offset: 0x0002B480
		protected internal override void Serialize(IntermediateWriter output, string value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			output.Xml.WriteString(value);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0002C0B8 File Offset: 0x0002B4B8
		protected internal override string Deserialize(IntermediateReader input, ContentSerializerAttribute format, string existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return input.Xml.ReadContentAsString();
		}
	}
}
