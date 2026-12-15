using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001AA RID: 426
	[ContentTypeSerializer]
	internal class TypeSerializer : ContentTypeSerializer<Type>
	{
		// Token: 0x06000929 RID: 2345 RVA: 0x0002CF8C File Offset: 0x0002C38C
		protected internal override void Serialize(IntermediateWriter output, Type value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.WriteTypeName(value);
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0002CFB0 File Offset: 0x0002C3B0
		protected internal override Type Deserialize(IntermediateReader input, ContentSerializerAttribute format, Type existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return input.ReadTypeName();
		}
	}
}
