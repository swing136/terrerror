using System;

namespace Open.Nat
{
	// Token: 0x0200002D RID: 45
	internal class Guard
	{
		// Token: 0x060000ED RID: 237 RVA: 0x00005802 File Offset: 0x00003A02
		private Guard()
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000580A File Offset: 0x00003A0A
		internal static void IsInRange(int paramValue, int lowerBound, int upperBound, string paramName)
		{
			if (paramValue < lowerBound || paramValue > upperBound)
			{
				throw new ArgumentOutOfRangeException(paramName);
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000581B File Offset: 0x00003A1B
		internal static void IsTrue(bool exp, string paramName)
		{
			if (!exp)
			{
				throw new ArgumentOutOfRangeException(paramName);
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00005827 File Offset: 0x00003A27
		internal static void IsNotNull(object obj, string paramName)
		{
			if (obj == null)
			{
				throw new ArgumentNullException(paramName);
			}
		}
	}
}
