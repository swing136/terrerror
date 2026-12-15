using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Input
{
	// Token: 0x02000066 RID: 102
	public static class Keyboard
	{
		// Token: 0x0600106D RID: 4205 RVA: 0x00023192 File Offset: 0x00021392
		public static KeyboardState GetState()
		{
			return new KeyboardState(Keyboard.keys);
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0002319E File Offset: 0x0002139E
		public static KeyboardState GetState(PlayerIndex playerIndex)
		{
			return new KeyboardState(Keyboard.keys);
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x000231AA File Offset: 0x000213AA
		public static Keys GetKeyFromScancodeEXT(Keys scancode)
		{
			return FNAPlatform.GetKeyFromScancode(scancode);
		}

		// Token: 0x040006B2 RID: 1714
		internal static List<Keys> keys = new List<Keys>();
	}
}
