using System;
using Steamworks;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x020002E1 RID: 737
	public class OverlaySocialModule : OverlaySocialModule
	{
		// Token: 0x0600234B RID: 9035 RVA: 0x005310BC File Offset: 0x0052F2BC
		public override void Initialize()
		{
			this._gamepadTextInputDismissed = Callback<GamepadTextInputDismissed_t>.Create(new Callback<GamepadTextInputDismissed_t>.DispatchDelegate(this.OnGamepadTextInputDismissed));
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Shutdown()
		{
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x005310D5 File Offset: 0x0052F2D5
		public override bool IsGamepadTextInputActive()
		{
			return this._gamepadTextInputActive;
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x005310DD File Offset: 0x0052F2DD
		public override bool ShowGamepadTextInput(string description, uint maxLength, bool multiLine = false, string existingText = "", bool password = false)
		{
			if (this._gamepadTextInputActive)
			{
				return false;
			}
			bool flag = SteamUtils.ShowGamepadTextInput(password ? 1 : 0, multiLine ? 1 : 0, description, maxLength, existingText);
			if (flag)
			{
				this._gamepadTextInputActive = true;
			}
			return flag;
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x0053110C File Offset: 0x0052F30C
		public override string GetGamepadText()
		{
			uint enteredGamepadTextLength = SteamUtils.GetEnteredGamepadTextLength();
			string result;
			SteamUtils.GetEnteredGamepadTextInput(ref result, enteredGamepadTextLength);
			return result;
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x00531129 File Offset: 0x0052F329
		private void OnGamepadTextInputDismissed(GamepadTextInputDismissed_t result)
		{
			this._gamepadTextInputActive = false;
		}

		// Token: 0x04001D08 RID: 7432
		private Callback<GamepadTextInputDismissed_t> _gamepadTextInputDismissed;

		// Token: 0x04001D09 RID: 7433
		private bool _gamepadTextInputActive;
	}
}
