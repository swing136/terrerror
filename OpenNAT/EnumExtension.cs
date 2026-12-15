using System;

namespace Open.Nat
{
	// Token: 0x0200002A RID: 42
	internal static class EnumExtension
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x000056DC File Offset: 0x000038DC
		public static bool HasFlag(this Enum value, Enum flag)
		{
			int num = (int)value;
			int num2 = (int)flag;
			return (num & num2) == num2;
		}
	}
}
