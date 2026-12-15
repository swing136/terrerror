using System;
using Terraria.Social.Base;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002CB RID: 715
	public class OverlaySocialModule : OverlaySocialModule
	{
		// Token: 0x060022CE RID: 8910 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Initialize()
		{
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Shutdown()
		{
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x0052FA52 File Offset: 0x0052DC52
		public override bool IsGamepadTextInputActive()
		{
			return this._gamepadTextInputActive;
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public override bool ShowGamepadTextInput(string description, uint maxLength, bool multiLine = false, string existingText = "", bool password = false)
		{
			return false;
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x0052FA5A File Offset: 0x0052DC5A
		public override string GetGamepadText()
		{
			return "";
		}

		// Token: 0x04001CCF RID: 7375
		private bool _gamepadTextInputActive;
	}
}
