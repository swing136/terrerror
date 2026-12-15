using System;
using System.Collections;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000180 RID: 384
	internal class NonGenericIListSerializer : ContentTypeSerializer
	{
		// Token: 0x060008BA RID: 2234 RVA: 0x0002B99C File Offset: 0x0002AD9C
		public NonGenericIListSerializer(Type targetType) : base(targetType)
		{
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0002B9B0 File Offset: 0x0002ADB0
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
			ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
			contentSerializerAttribute.ElementName = format.CollectionItemName;
			foreach (object value2 in this.CastType(value))
			{
				output.WriteObject<object>(value2, contentSerializerAttribute);
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0002BA40 File Offset: 0x0002AE40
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
			IList list;
			if (existingInstance == null)
			{
				list = (IList)Activator.CreateInstance(base.TargetType);
			}
			else
			{
				list = this.CastType(existingInstance);
			}
			ContentSerializerAttribute contentSerializerAttribute = new ContentSerializerAttribute();
			contentSerializerAttribute.ElementName = format.CollectionItemName;
			while (input.MoveToElement(format.CollectionItemName))
			{
				list.Add(input.ReadObject<object>(contentSerializerAttribute));
			}
			return list;
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0002BAB8 File Offset: 0x0002AEB8
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0002BAC8 File Offset: 0x0002AEC8
		public override bool ObjectIsEmpty(object value)
		{
			return this.CastType(value).Count == 0;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0002BAE4 File Offset: 0x0002AEE4
		private IList CastType(object value)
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
			return (IList)value;
		}
	}
}
