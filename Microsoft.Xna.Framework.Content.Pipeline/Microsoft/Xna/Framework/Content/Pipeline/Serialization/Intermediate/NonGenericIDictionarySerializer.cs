using System;
using System.Collections;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200017F RID: 383
	internal class NonGenericIDictionarySerializer : ContentTypeSerializer
	{
		// Token: 0x060008B4 RID: 2228 RVA: 0x0002B770 File Offset: 0x0002AB70
		public NonGenericIDictionarySerializer(Type targetType) : base(targetType)
		{
			this.keyFormat = new ContentSerializerAttribute();
			this.valueFormat = new ContentSerializerAttribute();
			this.keyFormat.ElementName = "Key";
			this.valueFormat.ElementName = "Value";
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0002B7BC File Offset: 0x0002ABBC
		protected internal override void Serialize(IntermediateWriter output, object value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			foreach (object obj in this.CastType(value))
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				output.Xml.WriteStartElement(format.CollectionItemName);
				output.WriteObject<object>(dictionaryEntry.Key, this.keyFormat);
				output.WriteObject<object>(dictionaryEntry.Value, this.valueFormat);
				output.Xml.WriteEndElement();
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0002B87C File Offset: 0x0002AC7C
		protected internal override object Deserialize(IntermediateReader input, ContentSerializerAttribute format, object existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			IDictionary dictionary;
			if (existingInstance == null)
			{
				dictionary = (IDictionary)Activator.CreateInstance(base.TargetType);
			}
			else
			{
				dictionary = this.CastType(existingInstance);
			}
			while (input.MoveToElement(format.CollectionItemName))
			{
				input.Xml.ReadStartElement();
				object key = input.ReadObject<object>(this.keyFormat);
				object value = input.ReadObject<object>(this.valueFormat);
				dictionary.Add(key, value);
				input.Xml.ReadEndElement();
			}
			return dictionary;
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x0002B90C File Offset: 0x0002AD0C
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0002B91C File Offset: 0x0002AD1C
		public override bool ObjectIsEmpty(object value)
		{
			return this.CastType(value).Count == 0;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002B938 File Offset: 0x0002AD38
		private IDictionary CastType(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!base.TargetType.IsAssignableFrom(value.GetType()))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongArgumentType, new object[]
				{
					base.TargetType,
					value.GetType()
				}));
			}
			return (IDictionary)value;
		}

		// Token: 0x040003CC RID: 972
		private ContentSerializerAttribute keyFormat;

		// Token: 0x040003CD RID: 973
		private ContentSerializerAttribute valueFormat;
	}
}
