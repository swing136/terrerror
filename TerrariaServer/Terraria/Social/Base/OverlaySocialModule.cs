using System;

namespace Terraria.Social.Base
{
	// Token: 0x0200030E RID: 782
	public abstract class OverlaySocialModule : ISocialModule
	{
		// Token: 0x06002445 RID: 9285
		public abstract void Initialize();

		// Token: 0x06002446 RID: 9286
		public abstract void Shutdown();

		// Token: 0x06002447 RID: 9287
		public abstract bool IsGamepadTextInputActive();

		// Token: 0x06002448 RID: 9288
		public abstract bool ShowGamepadTextInput(string description, uint maxLength, bool multiLine = false, string existingText = "", bool password = false);

		// Token: 0x06002449 RID: 9289
		public abstract string GetGamepadText();
	}
}
