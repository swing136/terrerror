using System;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A9 RID: 425
	internal class ReflectiveSerializerMemberHelper : MemberHelperBase<IntermediateSerializer>
	{
		// Token: 0x0600091E RID: 2334 RVA: 0x0002CBE4 File Offset: 0x0002BFE4
		protected override void Initialize(IntermediateSerializer serializer, FieldInfo fieldInfo, bool canWrite)
		{
			this.valueGetter = ReflectionEmitUtils.GenerateGetter(fieldInfo);
			if (canWrite)
			{
				this.valueSetter = ReflectionEmitUtils.GenerateSetter(fieldInfo);
			}
			this.InitializeCommon(serializer, fieldInfo, fieldInfo.FieldType);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0002CC1C File Offset: 0x0002C01C
		protected override void Initialize(IntermediateSerializer serializer, PropertyInfo propertyInfo)
		{
			this.valueGetter = ReflectionEmitUtils.GenerateGetter(propertyInfo);
			if (propertyInfo.CanWrite)
			{
				this.valueSetter = ReflectionEmitUtils.GenerateSetter(propertyInfo);
			}
			this.InitializeCommon(serializer, propertyInfo, propertyInfo.PropertyType);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002CC58 File Offset: 0x0002C058
		private void InitializeCommon(IntermediateSerializer serializer, MemberInfo memberInfo, Type memberType)
		{
			this.typeSerializer = serializer.GetTypeSerializer(memberType);
			Attribute customAttribute = Attribute.GetCustomAttribute(memberInfo, typeof(ContentSerializerAttribute));
			if (customAttribute == null)
			{
				this.formatAttribute = new ContentSerializerAttribute();
				this.formatAttribute.ElementName = memberInfo.Name;
				return;
			}
			this.formatAttribute = (ContentSerializerAttribute)customAttribute;
			if (this.formatAttribute.ElementName == null)
			{
				this.formatAttribute = this.formatAttribute.Clone();
				this.formatAttribute.ElementName = memberInfo.Name;
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0002CCE0 File Offset: 0x0002C0E0
		public void Serialize(IntermediateWriter output, object parentInstance)
		{
			object obj = this.valueGetter(parentInstance);
			if (obj == null && !this.formatAttribute.AllowNull)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NullElementNotAllowed, new object[]
				{
					this.formatAttribute.ElementName
				}));
			}
			if (this.formatAttribute.Optional)
			{
				if (obj == null)
				{
					return;
				}
				if (this.valueSetter == null && this.typeSerializer.ObjectIsEmpty(obj))
				{
					return;
				}
			}
			if (this.formatAttribute.SharedResource)
			{
				output.WriteSharedResource<object>(obj, this.formatAttribute);
				return;
			}
			output.WriteObject<object>(obj, this.formatAttribute, this.typeSerializer);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0002CD8C File Offset: 0x0002C18C
		public void Deserialize(IntermediateReader input, object parentInstance)
		{
			if (!this.formatAttribute.FlattenContent)
			{
				if (this.formatAttribute.Optional)
				{
					if (!input.MoveToElement(this.formatAttribute.ElementName))
					{
						return;
					}
				}
				else
				{
					input.Xml.MoveToContent();
				}
			}
			if (this.formatAttribute.SharedResource)
			{
				this.DeserializeSharedResource(input, parentInstance);
				return;
			}
			this.DeserializeRegularObject(input, parentInstance);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0002CDF4 File Offset: 0x0002C1F4
		private void DeserializeRegularObject(IntermediateReader input, object parentInstance)
		{
			if (this.valueSetter != null)
			{
				object value = input.ReadObject<object>(this.formatAttribute, this.typeSerializer);
				this.valueSetter(parentInstance, value);
				return;
			}
			object obj = this.valueGetter(parentInstance);
			if (obj == null)
			{
				throw input.CreateInvalidContentException(Resources.CantSerializeReadOnlyNull, new object[]
				{
					this.formatAttribute.ElementName
				});
			}
			input.ReadObject<object>(this.formatAttribute, this.typeSerializer, obj);
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0002CE74 File Offset: 0x0002C274
		private void DeserializeSharedResource(IntermediateReader input, object parentInstance)
		{
			if (this.valueSetter == null)
			{
				throw new InvalidOperationException(Resources.ReadOnlySharedResource);
			}
			Action<object> fixup = delegate(object value)
			{
				if (!this.typeSerializer.IsTargetType(value))
				{
					throw input.CreateInvalidContentException(Resources.WrongSharedResourceType, new object[]
					{
						this.typeSerializer.TargetType,
						value.GetType()
					});
				}
				this.valueSetter(parentInstance, value);
			};
			input.ReadSharedResource<object>(this.formatAttribute, fixup);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0002CED0 File Offset: 0x0002C2D0
		public bool ObjectIsEmpty(object parent)
		{
			object obj = this.valueGetter(parent);
			return obj == null || (!(obj.GetType() != this.typeSerializer.BoxedTargetType) && this.typeSerializer.ObjectIsEmpty(obj));
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0002CF18 File Offset: 0x0002C318
		public void ScanValue(ContentTypeSerializer.ChildCallback callback, object parent)
		{
			object obj = this.valueGetter(parent);
			if (obj == null)
			{
				return;
			}
			if (this.formatAttribute.SharedResource)
			{
				callback(null, obj);
				return;
			}
			callback(this.typeSerializer, obj);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0002CF5C File Offset: 0x0002C35C
		protected override bool CanDeserializeIntoExistingObject(IntermediateSerializer serializer, Type memberType)
		{
			return serializer.GetTypeSerializer(memberType).CanDeserializeIntoExistingObject;
		}

		// Token: 0x040003D5 RID: 981
		private ContentTypeSerializer typeSerializer;

		// Token: 0x040003D6 RID: 982
		private ReflectionEmitUtils.GetterMethod valueGetter;

		// Token: 0x040003D7 RID: 983
		private ReflectionEmitUtils.SetterMethod valueSetter;

		// Token: 0x040003D8 RID: 984
		private ContentSerializerAttribute formatAttribute;
	}
}
