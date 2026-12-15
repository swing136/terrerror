using System;

namespace Terraria.Social.Base
{
	// Token: 0x0200036F RID: 879
	public abstract class OverlaySocialModule : ISocialModule
	{
		// Token: 0x06002848 RID: 10312
		public abstract void Initialize();

		// Token: 0x06002849 RID: 10313
		public abstract void Shutdown();

		// Token: 0x0600284A RID: 10314
		public abstract bool IsGamepadTextInputActive();

		// Token: 0x0600284B RID: 10315
		public abstract bool ShowGamepadTextInput(string description, uint maxLength, bool multiLine = false, string existingText = "", bool password = false);

		// Token: 0x0600284C RID: 10316
		public abstract string GetGamepadText();
	}
}
