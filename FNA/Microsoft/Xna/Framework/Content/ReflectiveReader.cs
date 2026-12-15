using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content
{
	// Token: 0x02000129 RID: 297
	internal class ReflectiveReader<T> : ContentTypeReader
	{
		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x0003A828 File Offset: 0x00038A28
		public override bool CanDeserializeIntoExistingObject
		{
			get
			{
				return base.TargetType.IsClass;
			}
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x0003A835 File Offset: 0x00038A35
		internal ReflectiveReader() : base(typeof(T))
		{
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0003A848 File Offset: 0x00038A48
		protected internal override void Initialize(ContentTypeReaderManager manager)
		{
			base.Initialize(manager);
			Type baseType = base.TargetType.BaseType;
			if (baseType != null && baseType != typeof(object))
			{
				this.baseTypeReader = manager.GetTypeReader(baseType);
			}
			this.constructor = base.TargetType.GetDefaultConstructor();
			PropertyInfo[] properties = base.TargetType.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo[] fields = base.TargetType.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			this.readers = new List<ReflectiveReader<T>.ReadElement>(fields.Length + properties.Length);
			foreach (PropertyInfo propertyInfo in properties)
			{
				MethodInfo getMethod = propertyInfo.GetGetMethod(true);
				if (!(getMethod == null) && !(getMethod != getMethod.GetBaseDefinition()))
				{
					ReflectiveReader<T>.ReadElement elementReader = ReflectiveReader<T>.GetElementReader(manager, propertyInfo);
					if (elementReader != null)
					{
						this.readers.Add(elementReader);
					}
				}
			}
			foreach (FieldInfo member in fields)
			{
				ReflectiveReader<T>.ReadElement elementReader2 = ReflectiveReader<T>.GetElementReader(manager, member);
				if (elementReader2 != null)
				{
					this.readers.Add(elementReader2);
				}
			}
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x0003A960 File Offset: 0x00038B60
		protected internal override object Read(ContentReader input, object existingInstance)
		{
			T t;
			if (existingInstance != null)
			{
				t = (T)((object)existingInstance);
			}
			else if (this.constructor == null)
			{
				t = (T)((object)Activator.CreateInstance(typeof(T)));
			}
			else
			{
				t = (T)((object)this.constructor.Invoke(null));
			}
			if (this.baseTypeReader != null)
			{
				this.baseTypeReader.Read(input, t);
			}
			object obj = t;
			foreach (ReflectiveReader<T>.ReadElement readElement in this.readers)
			{
				readElement(input, obj);
			}
			t = (T)((object)obj);
			return t;
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x0003AA24 File Offset: 0x00038C24
		private static ReflectiveReader<T>.ReadElement GetElementReader(ContentTypeReaderManager manager, MemberInfo member)
		{
			PropertyInfo property = member as PropertyInfo;
			FieldInfo fieldInfo = member as FieldInfo;
			if (property != null)
			{
				if (!property.CanRead)
				{
					return null;
				}
				if (property.GetIndexParameters().Length != 0)
				{
					return null;
				}
			}
			if (Attribute.GetCustomAttribute(member, typeof(ContentSerializerIgnoreAttribute)) != null)
			{
				return null;
			}
			ContentSerializerAttribute contentSerializerAttribute = Attribute.GetCustomAttribute(member, typeof(ContentSerializerAttribute)) as ContentSerializerAttribute;
			if (contentSerializerAttribute == null)
			{
				if (property != null)
				{
					MethodInfo getMethod = property.GetGetMethod(true);
					if (getMethod != null && !getMethod.IsPublic)
					{
						return null;
					}
					MethodInfo setMethod = property.GetSetMethod(true);
					if (setMethod != null && !setMethod.IsPublic)
					{
						return null;
					}
					if (!property.CanWrite)
					{
						ContentTypeReader typeReader = manager.GetTypeReader(property.PropertyType);
						if (typeReader == null || !typeReader.CanDeserializeIntoExistingObject)
						{
							return null;
						}
					}
				}
				else
				{
					if (!fieldInfo.IsPublic)
					{
						return null;
					}
					if (fieldInfo.IsInitOnly)
					{
						return null;
					}
				}
			}
			Action<object, object> setter;
			Type type;
			if (property != null)
			{
				type = property.PropertyType;
				if (property.CanWrite)
				{
					setter = delegate(object o, object v)
					{
						property.SetValue(o, v, null);
					};
				}
				else
				{
					setter = delegate(object o, object v)
					{
					};
				}
			}
			else
			{
				type = fieldInfo.FieldType;
				setter = new Action<object, object>(fieldInfo.SetValue);
			}
			if (contentSerializerAttribute != null && contentSerializerAttribute.SharedResource)
			{
				return delegate(ContentReader input, object parent)
				{
					Action<object> fixup = delegate(object value)
					{
						setter(parent, value);
					};
					input.ReadSharedResource<object>(fixup);
				};
			}
			ContentTypeReader reader = manager.GetTypeReader(type);
			if (reader == null)
			{
				throw new ContentLoadException(string.Format("Content reader could not be found for {0} type.", type.FullName));
			}
			Func<object, object> construct = (object parent) => null;
			if (property != null && !property.CanWrite)
			{
				construct = ((object parent) => property.GetValue(parent, null));
			}
			return delegate(ContentReader input, object parent)
			{
				object existingInstance = construct(parent);
				object arg = input.ReadObject<object>(reader, existingInstance);
				setter(parent, arg);
			};
		}

		// Token: 0x04000ABE RID: 2750
		private List<ReflectiveReader<T>.ReadElement> readers;

		// Token: 0x04000ABF RID: 2751
		private ConstructorInfo constructor;

		// Token: 0x04000AC0 RID: 2752
		private ContentTypeReader baseTypeReader;

		// Token: 0x020003DF RID: 991
		// (Invoke) Token: 0x06001B08 RID: 6920
		private delegate void ReadElement(ContentReader input, object parent);
	}
}
