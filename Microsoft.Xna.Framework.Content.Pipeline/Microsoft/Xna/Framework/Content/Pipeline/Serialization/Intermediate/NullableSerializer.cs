using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000181 RID: 385
	[ContentTypeSerializer]
	internal class NullableSerializer<T> : ContentTypeSerializer<T?> where T : struct
	{
		// Token: 0x060008C0 RID: 2240 RVA: 0x0002BB48 File Offset: 0x0002AF48
		protected internal override void Initialize(IntermediateSerializer serializer)
		{
			this.underlyingTypeSerializer = serializer.GetTypeSerializer(typeof(T));
			this.underlyingFormat = new ContentSerializerAttribute();
			this.underlyingFormat.FlattenContent = true;
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0002BB84 File Offset: 0x0002AF84
		internal override Type BoxedTargetType
		{
			get
			{
				return typeof(T);
			}
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0002BB9C File Offset: 0x0002AF9C
		protected internal override void Serialize(IntermediateWriter output, T? value, ContentSerializerAttribute format)
		{
			output.WriteRawObject<T>(value.Value, this.underlyingFormat, this.underlyingTypeSerializer);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0002BBC4 File Offset: 0x0002AFC4
		protected internal override T? Deserialize(IntermediateReader input, ContentSerializerAttribute format, T? existingInstance)
		{
			return new T?(input.ReadRawObject<T>(this.underlyingFormat, this.underlyingTypeSerializer));
		}

		// Token: 0x040003CE RID: 974
		private ContentTypeSerializer underlyingTypeSerializer;

		// Token: 0x040003CF RID: 975
		private ContentSerializerAttribute underlyingFormat;
	}
}
