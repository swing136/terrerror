using System;
using System.Linq;
using System.Reflection;

namespace Terraria.Testing.Cloning
{
	// Token: 0x020002EB RID: 747
	internal class StructTypeInfo
	{
		// Token: 0x060024D1 RID: 9425 RVA: 0x00551D35 File Offset: 0x0054FF35
		public StructTypeInfo(Type type)
		{
			this.CloneByValue = (type.IsPrimitive || !DeepCloning.GetAllInstanceFields(type).Any(new Func<FieldInfo, bool>(DeepCloning.NeedsFieldClone)));
		}

		// Token: 0x04001E89 RID: 7817
		public readonly bool CloneByValue;
	}
}
