using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A8 RID: 424
	internal class ReflectiveSerializer : ContentTypeSerializer
	{
		// Token: 0x06000916 RID: 2326 RVA: 0x0002C738 File Offset: 0x0002BB38
		public ReflectiveSerializer(Type targetType) : base(targetType)
		{
			this.instanceConstructor = ReflectionEmitUtils.GenerateConstructor(targetType);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0002C764 File Offset: 0x0002BB64
		protected internal override void Initialize(IntermediateSerializer serializer)
		{
			if (base.TargetType.BaseType != null)
			{
				this.baseSerializer = serializer.GetTypeSerializer(base.TargetType.BaseType);
			}
			MemberHelperBase<IntermediateSerializer>.CreateMemberHelpers<ReflectiveSerializerMemberHelper>(serializer, base.TargetType, this.memberHelpers);
			if (CollectionUtils.IsCollection(base.TargetType, false))
			{
				this.collectionHelper = serializer.GetCollectionHelper(base.TargetType);
			}
			object[] customAttributes = base.TargetType.GetCustomAttributes(typeof(ContentSerializerCollectionItemNameAttribute), true);
			if (customAttributes.Length == 1)
			{
				this.collectionItemName = ((ContentSerializerCollectionItemNameAttribute)customAttributes[0]).CollectionItemName;
			}
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0002C800 File Offset: 0x0002BC00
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
			format = this.ApplyCustomFormatting(format);
			if (this.baseSerializer != null)
			{
				this.baseSerializer.Serialize(output, value, format);
			}
			foreach (ReflectiveSerializerMemberHelper reflectiveSerializerMemberHelper in this.memberHelpers)
			{
				reflectiveSerializerMemberHelper.Serialize(output, value);
			}
			if (this.collectionHelper != null)
			{
				this.collectionHelper.Serialize(output, format, value);
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0002C8F8 File Offset: 0x0002BCF8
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
			format = this.ApplyCustomFormatting(format);
			object obj = existingInstance;
			if (obj == null)
			{
				if (this.instanceConstructor == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoDefaultConstructor, new object[]
					{
						base.TargetType
					}));
				}
				obj = this.instanceConstructor();
			}
			if (this.baseSerializer != null)
			{
				object obj2 = this.baseSerializer.Deserialize(input, format, obj);
				if (obj2 != obj)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.DeserializerConstructedNewInstance, new object[]
					{
						this.baseSerializer.GetType(),
						this.baseSerializer.TargetType
					}));
				}
			}
			foreach (ReflectiveSerializerMemberHelper reflectiveSerializerMemberHelper in this.memberHelpers)
			{
				reflectiveSerializerMemberHelper.Deserialize(input, obj);
			}
			if (this.collectionHelper != null)
			{
				this.collectionHelper.Deserialize(input, format, obj);
			}
			return obj;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0002CA2C File Offset: 0x0002BE2C
		private ContentSerializerAttribute ApplyCustomFormatting(ContentSerializerAttribute format)
		{
			if (!format.HasCollectionItemName && this.collectionItemName != null)
			{
				format = format.Clone();
				format.CollectionItemName = this.collectionItemName;
			}
			return format;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0002CA60 File Offset: 0x0002BE60
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return base.TargetType.IsClass && ((this.baseSerializer != null && this.baseSerializer.CanDeserializeIntoExistingObject) || this.memberHelpers.Count > 0 || this.collectionHelper != null);
			}
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0002CAB0 File Offset: 0x0002BEB0
		public override bool ObjectIsEmpty(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (this.baseSerializer != null && !this.baseSerializer.ObjectIsEmpty(value))
			{
				return false;
			}
			foreach (ReflectiveSerializerMemberHelper reflectiveSerializerMemberHelper in this.memberHelpers)
			{
				if (!reflectiveSerializerMemberHelper.ObjectIsEmpty(value))
				{
					return false;
				}
			}
			return this.collectionHelper == null || this.collectionHelper.ObjectIsEmpty(value);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0002CB58 File Offset: 0x0002BF58
		protected internal override void ScanChildren(IntermediateSerializer serializer, ContentTypeSerializer.ChildCallback callback, object value)
		{
			if (this.baseSerializer != null)
			{
				this.baseSerializer.ScanChildren(serializer, callback, value);
			}
			foreach (ReflectiveSerializerMemberHelper reflectiveSerializerMemberHelper in this.memberHelpers)
			{
				reflectiveSerializerMemberHelper.ScanValue(callback, value);
			}
			if (this.collectionHelper != null)
			{
				this.collectionHelper.ScanElements(callback, value);
			}
		}

		// Token: 0x040003D0 RID: 976
		private ContentTypeSerializer baseSerializer;

		// Token: 0x040003D1 RID: 977
		private List<ReflectiveSerializerMemberHelper> memberHelpers = new List<ReflectiveSerializerMemberHelper>();

		// Token: 0x040003D2 RID: 978
		private CollectionHelper collectionHelper;

		// Token: 0x040003D3 RID: 979
		private string collectionItemName;

		// Token: 0x040003D4 RID: 980
		private ReflectionEmitUtils.ConstructorMethod instanceConstructor;
	}
}
