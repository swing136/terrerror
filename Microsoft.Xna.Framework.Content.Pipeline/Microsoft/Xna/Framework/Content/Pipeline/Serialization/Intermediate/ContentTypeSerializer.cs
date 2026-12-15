using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020000A7 RID: 167
	public abstract class ContentTypeSerializer
	{
		// Token: 0x0600036B RID: 875 RVA: 0x00015410 File Offset: 0x00014810
		protected ContentTypeSerializer(Type targetType) : this(targetType, null)
		{
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00015428 File Offset: 0x00014828
		protected ContentTypeSerializer(Type targetType, string xmlTypeName)
		{
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			this.targetType = targetType;
			this.xmlTypeName = xmlTypeName;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00015460 File Offset: 0x00014860
		protected internal virtual void Initialize(IntermediateSerializer serializer)
		{
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00015470 File Offset: 0x00014870
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00015484 File Offset: 0x00014884
		internal virtual Type BoxedTargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00015498 File Offset: 0x00014898
		public string XmlTypeName
		{
			get
			{
				return this.xmlTypeName;
			}
		}

		// Token: 0x06000371 RID: 881
		protected internal abstract void Serialize(IntermediateWriter output, object value, ContentSerializerAttribute format);

		// Token: 0x06000372 RID: 882
		protected internal abstract object Deserialize(IntermediateReader input, ContentSerializerAttribute format, object existingInstance);

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000373 RID: 883 RVA: 0x000154AC File Offset: 0x000148AC
		public virtual bool CanDeserializeIntoExistingObject
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000154BC File Offset: 0x000148BC
		public virtual bool ObjectIsEmpty(object value)
		{
			return false;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x000154CC File Offset: 0x000148CC
		internal bool IsTargetType(Type type)
		{
			return this.targetType.IsAssignableFrom(type);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000154E8 File Offset: 0x000148E8
		internal bool IsTargetType(object value)
		{
			return value != null && this.IsTargetType(value.GetType());
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00015508 File Offset: 0x00014908
		protected internal virtual void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, object value)
		{
		}

		// Token: 0x0400023B RID: 571
		private Type targetType;

		// Token: 0x0400023C RID: 572
		private string xmlTypeName;

		// Token: 0x020000A8 RID: 168
		// (Invoke) Token: 0x06000379 RID: 889
		protected internal delegate void ChildCallback(ContentTypeSerializer typeSerializer, object value);
	}
}
