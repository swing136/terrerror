using System;
using System.Linq;
using System.Reflection;

namespace Terraria.Testing.Cloning
{
	// Token: 0x02000296 RID: 662
	internal class ClassTypeInfo
	{
		// Token: 0x06002117 RID: 8471 RVA: 0x0052A460 File Offset: 0x00528660
		public ClassTypeInfo(Type type, ClassTypeConfig config, ref ClassTypeInfo _out)
		{
			this.Type = config.Type;
			ClassTypeInfo[] source = DeepCloning.AncestorConfigTypes(type).Select(new Func<Type, ClassTypeInfo>(DeepCloning.FreezeClassInfo)).ToArray<ClassTypeInfo>();
			bool cloneByReference;
			if (!Attribute.IsDefined(type, typeof(CloneByReference)) && !config.CloneByReference)
			{
				cloneByReference = source.Any((ClassTypeInfo c) => c.CloneByReference);
			}
			else
			{
				cloneByReference = true;
			}
			this.CloneByReference = cloneByReference;
			if (!this.CloneByReference)
			{
				bool privateFieldsUnique;
				if (!config.PrivateFieldsUnique)
				{
					privateFieldsUnique = source.Any((ClassTypeInfo c) => c.PrivateFieldsUnique);
				}
				else
				{
					privateFieldsUnique = true;
				}
				this.PrivateFieldsUnique = privateFieldsUnique;
				this.NeedsPolymorphicClone = (type.IsArray ? (!type.GetElementType().IsValueType && !type.GetElementType().IsSealed) : (!type.IsSealed));
			}
			_out = this;
			if (this.CloneByReference || type.IsGenericTypeDefinition)
			{
				return;
			}
			this.CloneByValue = (type.IsArray ? (!DeepCloning.NeedsDynamicClone(type.GetElementType())) : (!DeepCloning.GetAllInstanceFields(type).Any(new Func<FieldInfo, bool>(DeepCloning.NeedsFieldClone))));
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x0052A5A5 File Offset: 0x005287A5
		public MethodInfo GetHelperMethod(string name)
		{
			return typeof(DeepClassCloning<>).MakeGenericType(new Type[]
			{
				this.Type
			}).GetMethod(name, BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x04001C0E RID: 7182
		public readonly Type Type;

		// Token: 0x04001C0F RID: 7183
		public readonly bool CloneByReference;

		// Token: 0x04001C10 RID: 7184
		public readonly bool PrivateFieldsUnique;

		// Token: 0x04001C11 RID: 7185
		public readonly bool NeedsPolymorphicClone;

		// Token: 0x04001C12 RID: 7186
		public readonly bool CloneByValue;
	}
}
