using System;
using Terraria.Social.Base;

namespace Terraria.Social.WeGame
{
	// Token: 0x0200031E RID: 798
	public class OverlaySocialModule : OverlaySocialModule
	{
		// Token: 0x06002682 RID: 9858 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Initialize()
		{
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Shutdown()
		{
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x00557116 File Offset: 0x00555316
		public override bool IsGamepadTextInputActive()
		{
			return this._gamepadTextInputActive;
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public override bool ShowGamepadTextInput(string description, uint maxLength, bool multiLine = false, string existingText = "", bool password = false)
		{
			return false;
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x0055711E File Offset: 0x0055531E
		public override string GetGamepadText()
		{
			return "";
		}

		// Token: 0x04001F42 RID: 8002
		private bool _gamepadTextInputActive;
	}
}
