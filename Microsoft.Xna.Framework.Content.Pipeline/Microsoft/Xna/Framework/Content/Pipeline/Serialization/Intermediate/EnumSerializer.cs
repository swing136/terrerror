using System;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000170 RID: 368
	internal class EnumSerializer : ContentTypeSerializer
	{
		// Token: 0x06000883 RID: 2179 RVA: 0x0002ABE4 File Offset: 0x00029FE4
		public EnumSerializer(Type targetType) : base(targetType)
		{
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0002ABF8 File Offset: 0x00029FF8
		protected internal override void Serialize(IntermediateWriter output, object value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!base.IsTargetType(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongArgumentType, new object[]
				{
					base.TargetType,
					value.GetType()
				}));
			}
			output.Xml.WriteString(value.ToString());
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0002AC6C File Offset: 0x0002A06C
		protected internal override object Deserialize(IntermediateReader input, ContentSerializerAttribute format, object existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			string text = input.Xml.ReadContentAsString();
			object result;
			try
			{
				result = Enum.Parse(base.TargetType, text);
			}
			catch (ArgumentException innerException)
			{
				throw input.CreateInvalidContentException(innerException, Resources.InvalidEnumValue, new object[]
				{
					text,
					base.TargetType
				});
			}
			return result;
		}
	}
}
