using System;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020000A9 RID: 169
	public abstract class ContentTypeSerializer<T> : ContentTypeSerializer
	{
		// Token: 0x0600037C RID: 892 RVA: 0x00015518 File Offset: 0x00014918
		protected ContentTypeSerializer() : base(typeof(T))
		{
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00015538 File Offset: 0x00014938
		protected ContentTypeSerializer(string xmlTypeName) : base(typeof(T), xmlTypeName)
		{
		}

		// Token: 0x0600037E RID: 894
		protected internal abstract void Serialize(IntermediateWriter output, T value, ContentSerializerAttribute format);

		// Token: 0x0600037F RID: 895 RVA: 0x00015558 File Offset: 0x00014958
		protected internal override void Serialize(IntermediateWriter output, object value, ContentSerializerAttribute format)
		{
			this.Serialize(output, ContentTypeSerializer<T>.CastType(value), format);
		}

		// Token: 0x06000380 RID: 896
		protected internal abstract T Deserialize(IntermediateReader input, ContentSerializerAttribute format, T existingInstance);

		// Token: 0x06000381 RID: 897 RVA: 0x00015574 File Offset: 0x00014974
		protected internal override object Deserialize(IntermediateReader input, ContentSerializerAttribute format, object existingInstance)
		{
			T existingInstance2;
			if (existingInstance == null)
			{
				existingInstance2 = default(T);
			}
			else
			{
				existingInstance2 = ContentTypeSerializer<T>.CastType(existingInstance);
			}
			return this.Deserialize(input, format, existingInstance2);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000155A4 File Offset: 0x000149A4
		public virtual bool ObjectIsEmpty(T value)
		{
			return base.ObjectIsEmpty(value);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x000155C0 File Offset: 0x000149C0
		public override bool ObjectIsEmpty(object value)
		{
			return this.ObjectIsEmpty(ContentTypeSerializer<T>.CastType(value));
		}

		// Token: 0x06000384 RID: 900 RVA: 0x000155DC File Offset: 0x000149DC
		protected internal virtual void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, T value)
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000155EC File Offset: 0x000149EC
		protected internal override void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, object value)
		{
			this.ScanChildren(serializer, callback, ContentTypeSerializer<T>.CastType(value));
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00015608 File Offset: 0x00014A08
		private static T CastType(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is T))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongArgumentType, new object[]
				{
					typeof(T),
					value.GetType()
				}));
			}
			return (T)((object)value);
		}
	}
}
