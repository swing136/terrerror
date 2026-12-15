using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using rail;
using ReLogic.OS;
using Terraria.Utilities;

namespace Terraria.Social.WeGame
{
	// Token: 0x020002C0 RID: 704
	public class CoreSocialModule : ISocialModule
	{
		// Token: 0x06002247 RID: 8775
		[DllImport("kernel32.dll", ExactSpelling = true)]
		private static extern uint GetCurrentThreadId();

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06002248 RID: 8776 RVA: 0x0052DB10 File Offset: 0x0052BD10
		// (remove) Token: 0x06002249 RID: 8777 RVA: 0x0052DB44 File Offset: 0x0052BD44
		public static event Action OnTick;

		// Token: 0x0600224A RID: 8778 RVA: 0x0052DB78 File Offset: 0x0052BD78
		public void Initialize()
		{
			RailGameID railGameID = new RailGameID();
			railGameID.id_ = 2000328UL;
			string[] array;
			if (Main.dedServ)
			{
				array = Environment.GetCommandLineArgs();
			}
			else
			{
				array = new string[]
				{
					" "
				};
			}
			if (rail_api.RailNeedRestartAppForCheckingEnvironment(railGameID, array.Length, array))
			{
				Environment.Exit(1);
			}
			if (!rail_api.RailInitialize())
			{
				Environment.Exit(1);
			}
			this._callbackHelper.RegisterCallback(2, new RailEventCallBackHandler(CoreSocialModule.RailEventCallBack));
			this.isRailValid = true;
			ThreadPool.QueueUserWorkItem(new WaitCallback(this.TickThread), null);
			Main.OnTickForThirdPartySoftwareOnly += CoreSocialModule.RailEventTick;
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x0052DC17 File Offset: 0x0052BE17
		public static void RailEventTick()
		{
			rail_api.RailFireEvents();
			if (Monitor.TryEnter(CoreSocialModule._railTickLock))
			{
				Monitor.Pulse(CoreSocialModule._railTickLock);
				Monitor.Exit(CoreSocialModule._railTickLock);
			}
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0052DC3E File Offset: 0x0052BE3E
		private void TickThread(object context)
		{
			Monitor.Enter(CoreSocialModule._railTickLock);
			while (this.isRailValid)
			{
				if (CoreSocialModule.OnTick != null)
				{
					CoreSocialModule.OnTick();
				}
				Monitor.Wait(CoreSocialModule._railTickLock);
			}
			Monitor.Exit(CoreSocialModule._railTickLock);
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x0052DC7C File Offset: 0x0052BE7C
		public void Shutdown()
		{
			if (Platform.IsWindows)
			{
				Application.ApplicationExit += delegate(object obj, EventArgs evt)
				{
					this.isRailValid = false;
				};
			}
			else
			{
				this.isRailValid = false;
				AppDomain.CurrentDomain.ProcessExit += delegate(object obj, EventArgs evt)
				{
					this.isRailValid = false;
				};
			}
			this._callbackHelper.UnregisterAllCallback();
			rail_api.RailFinalize();
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x0052DCD0 File Offset: 0x0052BED0
		public static void RailEventCallBack(RAILEventID eventId, EventBase data)
		{
			if (eventId == 2)
			{
				CoreSocialModule.ProcessRailSystemStateChange(((RailSystemStateChanged)data).state);
			}
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x0052DCE6 File Offset: 0x0052BEE6
		public static void SaveAndQuitCallBack()
		{
			Main.WeGameRequireExitGame();
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x0052DCED File Offset: 0x0052BEED
		private static void ProcessRailSystemStateChange(RailSystemState state)
		{
			if (state == 2 || state == 3)
			{
				Terraria.Utilities.MessageBox.Show("检测到WeGame异常，游戏将自动保存进度并退出游戏", "Terraria--WeGame Error", Terraria.Utilities.MessageBoxButtons.OK, Terraria.Utilities.MessageBoxIcon.Error);
				WorldGen.SaveAndQuit(new Action(CoreSocialModule.SaveAndQuitCallBack));
			}
		}

		// Token: 0x04001CA0 RID: 7328
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001CA2 RID: 7330
		private static object _railTickLock = new object();

		// Token: 0x04001CA3 RID: 7331
		private bool isRailValid;
	}
}
