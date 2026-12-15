using System;
using System.Threading;
using ReLogic.OS;
using Steamworks;
using Terraria.Localization;
using Terraria.Utilities;

namespace Terraria.Social.Steam
{
	// Token: 0x02000348 RID: 840
	public class CoreSocialModule : ISocialModule
	{
		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06002778 RID: 10104 RVA: 0x0055A024 File Offset: 0x00558224
		// (remove) Token: 0x06002779 RID: 10105 RVA: 0x0055A058 File Offset: 0x00558258
		public static event Action OnTick;

		// Token: 0x0600277A RID: 10106 RVA: 0x0055A08C File Offset: 0x0055828C
		public void Initialize()
		{
			CoreSocialModule._instance = this;
			if (!Main.dedServ && SteamAPI.RestartAppIfNecessary(new AppId_t(105600U)))
			{
				Environment.Exit(1);
				return;
			}
			if (!SteamAPI.Init())
			{
				MessageBox.Show(Language.GetTextValue("Error.LaunchFromSteam"), Language.GetTextValue("Error.Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
				Environment.Exit(1);
			}
			SteamInput.Init(false);
			this.IsSteamValid = true;
			new Thread(new ParameterizedThreadStart(this.SteamCallbackLoop))
			{
				IsBackground = true
			}.Start();
			new Thread(new ParameterizedThreadStart(this.SteamTickLoop))
			{
				IsBackground = true
			}.Start();
			Main.OnTickForThirdPartySoftwareOnly += CoreSocialModule.Pulse;
			if (Platform.IsOSX && !Main.dedServ)
			{
				this._onOverlayActivated = Callback<GameOverlayActivated_t>.Create(new Callback<GameOverlayActivated_t>.DispatchDelegate(this.OnOverlayActivated));
			}
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x0055A166 File Offset: 0x00558366
		private void PulseSteamTick()
		{
			if (Monitor.TryEnter(this._steamTickLock))
			{
				Monitor.Pulse(this._steamTickLock);
				Monitor.Exit(this._steamTickLock);
			}
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x0055A18B File Offset: 0x0055838B
		private void PulseSteamCallback()
		{
			if (Monitor.TryEnter(this._steamCallbackLock))
			{
				Monitor.Pulse(this._steamCallbackLock);
				Monitor.Exit(this._steamCallbackLock);
			}
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x0055A1B0 File Offset: 0x005583B0
		public static void Pulse()
		{
			CoreSocialModule._instance.PulseSteamTick();
			CoreSocialModule._instance.PulseSteamCallback();
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x0055A1C6 File Offset: 0x005583C6
		private void SteamTickLoop(object context)
		{
			Monitor.Enter(this._steamTickLock);
			while (this.IsSteamValid)
			{
				if (CoreSocialModule.OnTick != null)
				{
					CoreSocialModule.OnTick();
				}
				Monitor.Wait(this._steamTickLock);
			}
			Monitor.Exit(this._steamTickLock);
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x0055A205 File Offset: 0x00558405
		private void SteamCallbackLoop(object context)
		{
			Monitor.Enter(this._steamCallbackLock);
			while (this.IsSteamValid)
			{
				SteamAPI.RunCallbacks();
				Monitor.Wait(this._steamCallbackLock);
			}
			Monitor.Exit(this._steamCallbackLock);
			SteamAPI.Shutdown();
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x0055A23D File Offset: 0x0055843D
		public void Shutdown()
		{
			this.IsSteamValid = false;
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x0055A246 File Offset: 0x00558446
		public void OnOverlayActivated(GameOverlayActivated_t result)
		{
			Main.instance.IsMouseVisible = (result.m_bActive == 1);
		}

		// Token: 0x04001FAA RID: 8106
		private static CoreSocialModule _instance;

		// Token: 0x04001FAB RID: 8107
		public const int SteamAppId = 105600;

		// Token: 0x04001FAC RID: 8108
		private bool IsSteamValid;

		// Token: 0x04001FAE RID: 8110
		private object _steamTickLock = new object();

		// Token: 0x04001FAF RID: 8111
		private object _steamCallbackLock = new object();

		// Token: 0x04001FB0 RID: 8112
		private Callback<GameOverlayActivated_t> _onOverlayActivated;
	}
}
