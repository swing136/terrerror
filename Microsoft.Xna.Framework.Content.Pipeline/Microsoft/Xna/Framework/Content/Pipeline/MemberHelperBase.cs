using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000160 RID: 352
	internal abstract class MemberHelperBase<TSerializer>
	{
		// Token: 0x06000800 RID: 2048 RVA: 0x00027DF4 File Offset: 0x000271F4
		public static void CreateMemberHelpers<TDerived>(TSerializer serializer, Type declaringType, List<TDerived> memberHelpers) where TDerived : MemberHelperBase<TSerializer>, new()
		{
			BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			PropertyInfo[] properties = declaringType.GetProperties(bindingAttr);
			FieldInfo[] fields = declaringType.GetFields(bindingAttr);
			foreach (PropertyInfo propertyInfo in properties)
			{
				TDerived item = Activator.CreateInstance<TDerived>();
				if (item.TryInitialize(serializer, declaringType, propertyInfo))
				{
					memberHelpers.Add(item);
				}
			}
			foreach (FieldInfo fieldInfo in fields)
			{
				TDerived item2 = Activator.CreateInstance<TDerived>();
				if (item2.TryInitialize(serializer, declaringType, fieldInfo))
				{
					memberHelpers.Add(item2);
				}
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00027E8C File Offset: 0x0002728C
		private bool TryInitialize(TSerializer serializer, Type declaringType, FieldInfo fieldInfo)
		{
			bool canRead = true;
			bool canWrite = !fieldInfo.IsInitOnly && !fieldInfo.IsLiteral;
			if (this.ShouldSerializeMember(serializer, declaringType, fieldInfo, fieldInfo.FieldType, fieldInfo.IsPublic, canRead, canWrite))
			{
				this.Initialize(serializer, fieldInfo, canWrite);
				return true;
			}
			MemberHelperBase<TSerializer>.ValidateSkippedMember(fieldInfo);
			return false;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00027EDC File Offset: 0x000272DC
		private bool TryInitialize(TSerializer serializer, Type declaringType, PropertyInfo propertyInfo)
		{
			if (this.ShouldSerializeProperty(serializer, declaringType, propertyInfo))
			{
				this.Initialize(serializer, propertyInfo);
				return true;
			}
			MemberHelperBase<TSerializer>.ValidateSkippedMember(propertyInfo);
			return false;
		}

		// Token: 0x06000803 RID: 2051
		protected abstract void Initialize(TSerializer serializer, FieldInfo fieldInfo, bool canWrite);

		// Token: 0x06000804 RID: 2052
		protected abstract void Initialize(TSerializer serializer, PropertyInfo propertyInfo);

		// Token: 0x06000805 RID: 2053 RVA: 0x00027F08 File Offset: 0x00027308
		private bool ShouldSerializeMember(TSerializer serializer, Type declaringType, MemberInfo memberInfo, Type memberType, bool isPublic, bool canRead, bool canWrite)
		{
			return canRead && !memberInfo.IsDefined(typeof(ContentSerializerIgnoreAttribute), false) && (isPublic || Attribute.GetCustomAttribute(memberInfo, typeof(ContentSerializerAttribute)) != null) && (canWrite || this.CanDeserializeIntoExistingObject(serializer, memberType)) && (!declaringType.IsValueType || !MemberHelperBase<TSerializer>.IsSharedResource(memberInfo));
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00027F6C File Offset: 0x0002736C
		private bool ShouldSerializeProperty(TSerializer serializer, Type declaringType, PropertyInfo propertyInfo)
		{
			if (propertyInfo.GetIndexParameters().Length > 0)
			{
				return false;
			}
			bool isPublic = true;
			foreach (MethodInfo methodInfo in propertyInfo.GetAccessors(true))
			{
				if (methodInfo.GetBaseDefinition() != methodInfo)
				{
					return false;
				}
				if (!methodInfo.IsPublic)
				{
					isPublic = false;
				}
			}
			return this.ShouldSerializeMember(serializer, declaringType, propertyInfo, propertyInfo.PropertyType, isPublic, propertyInfo.CanRead, propertyInfo.CanWrite);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00027FE0 File Offset: 0x000273E0
		protected static bool IsSharedResource(MemberInfo memberInfo)
		{
			Attribute customAttribute = Attribute.GetCustomAttribute(memberInfo, typeof(ContentSerializerAttribute));
			return customAttribute != null && ((ContentSerializerAttribute)customAttribute).SharedResource;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00028010 File Offset: 0x00027410
		private static void ValidateSkippedMember(MemberInfo memberInfo)
		{
			if (Attribute.GetCustomAttribute(memberInfo, typeof(ContentSerializerAttribute)) != null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.CantSerializeMember, new object[]
				{
					memberInfo.Name,
					memberInfo.DeclaringType
				}));
			}
		}

		// Token: 0x06000809 RID: 2057
		protected abstract bool CanDeserializeIntoExistingObject(TSerializer serializer, Type memberType);
	}
}
