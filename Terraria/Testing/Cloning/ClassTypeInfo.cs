using System;
using System.Linq;
using System.Reflection;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002E9 RID: 745
	internal class ClassTypeInfo
	{
		// Token: 0x060024CB RID: 9419 RVA: 0x00551BAC File Offset: 0x0054FDAC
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

		// Token: 0x060024CC RID: 9420 RVA: 0x00551CF1 File Offset: 0x0054FEF1
		public MethodInfo GetHelperMethod(string name)
		{
			return typeof(DeepClassCloning<>).MakeGenericType(new Type[]
			{
				this.Type
			}).GetMethod(name, BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x04001E81 RID: 7809
		public readonly Type Type;

		// Token: 0x04001E82 RID: 7810
		public readonly bool CloneByReference;

		// Token: 0x04001E83 RID: 7811
		public readonly bool PrivateFieldsUnique;

		// Token: 0x04001E84 RID: 7812
		public readonly bool NeedsPolymorphicClone;

		// Token: 0x04001E85 RID: 7813
		public readonly bool CloneByValue;
	}
}
