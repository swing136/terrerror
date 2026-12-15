using System;
using System.Threading;
using ReLogic.OS;
using Steamworks;
using Terraria.Localization;
using Terraria.Utilities;

namespace Terraria.Social.Steam
{
	// Token: 0x020002F3 RID: 755
	public class CoreSocialModule : ISocialModule
	{
		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060023B5 RID: 9141 RVA: 0x005326F4 File Offset: 0x005308F4
		// (remove) Token: 0x060023B6 RID: 9142 RVA: 0x00532728 File Offset: 0x00530928
		public static event Action OnTick;

		// Token: 0x060023B7 RID: 9143 RVA: 0x0053275C File Offset: 0x0053095C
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

		// Token: 0x060023B8 RID: 9144 RVA: 0x00532836 File Offset: 0x00530A36
		private void PulseSteamTick()
		{
			if (Monitor.TryEnter(this._steamTickLock))
			{
				Monitor.Pulse(this._steamTickLock);
				Monitor.Exit(this._steamTickLock);
			}
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x0053285B File Offset: 0x00530A5B
		private void PulseSteamCallback()
		{
			if (Monitor.TryEnter(this._steamCallbackLock))
			{
				Monitor.Pulse(this._steamCallbackLock);
				Monitor.Exit(this._steamCallbackLock);
			}
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x00532880 File Offset: 0x00530A80
		public static void Pulse()
		{
			CoreSocialModule._instance.PulseSteamTick();
			CoreSocialModule._instance.PulseSteamCallback();
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x00532896 File Offset: 0x00530A96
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

		// Token: 0x060023BC RID: 9148 RVA: 0x005328D5 File Offset: 0x00530AD5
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

		// Token: 0x060023BD RID: 9149 RVA: 0x0053290D File Offset: 0x00530B0D
		public void Shutdown()
		{
			this.IsSteamValid = false;
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x00532916 File Offset: 0x00530B16
		public void OnOverlayActivated(GameOverlayActivated_t result)
		{
			Main.instance.IsMouseVisible = (result.m_bActive == 1);
		}

		// Token: 0x04001D31 RID: 7473
		private static CoreSocialModule _instance;

		// Token: 0x04001D32 RID: 7474
		public const int SteamAppId = 105600;

		// Token: 0x04001D33 RID: 7475
		private bool IsSteamValid;

		// Token: 0x04001D35 RID: 7477
		private object _steamTickLock = new object();

		// Token: 0x04001D36 RID: 7478
		private object _steamCallbackLock = new object();

		// Token: 0x04001D37 RID: 7479
		private Callback<GameOverlayActivated_t> _onOverlayActivated;
	}
}
