using System;
using System.Linq;
using System.Reflection;

namespace Terraria.Testing.Cloning
{
	// Token: 0x02000298 RID: 664
	internal class StructTypeInfo
	{
		// Token: 0x0600211D RID: 8477 RVA: 0x0052A5E9 File Offset: 0x005287E9
		public StructTypeInfo(Type type)
		{
			this.CloneByValue = (type.IsPrimitive || !DeepCloning.GetAllInstanceFields(type).Any(new Func<FieldInfo, bool>(DeepCloning.NeedsFieldClone)));
		}

		// Token: 0x04001C16 RID: 7190
		public readonly bool CloneByValue;
	}
}
