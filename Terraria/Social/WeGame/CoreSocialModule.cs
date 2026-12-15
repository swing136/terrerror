using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using rail;
using ReLogic.OS;
using Terraria.Utilities;

namespace Terraria.Social.WeGame
{
	// Token: 0x02000313 RID: 787
	public class CoreSocialModule : ISocialModule
	{
		// Token: 0x060025FB RID: 9723
		[DllImport("kernel32.dll", ExactSpelling = true)]
		private static extern uint GetCurrentThreadId();

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060025FC RID: 9724 RVA: 0x005551D4 File Offset: 0x005533D4
		// (remove) Token: 0x060025FD RID: 9725 RVA: 0x00555208 File Offset: 0x00553408
		public static event Action OnTick;

		// Token: 0x060025FE RID: 9726 RVA: 0x0055523C File Offset: 0x0055343C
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

		// Token: 0x060025FF RID: 9727 RVA: 0x005552DB File Offset: 0x005534DB
		public static void RailEventTick()
		{
			rail_api.RailFireEvents();
			if (Monitor.TryEnter(CoreSocialModule._railTickLock))
			{
				Monitor.Pulse(CoreSocialModule._railTickLock);
				Monitor.Exit(CoreSocialModule._railTickLock);
			}
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x00555302 File Offset: 0x00553502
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

		// Token: 0x06002601 RID: 9729 RVA: 0x00555340 File Offset: 0x00553540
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

		// Token: 0x06002602 RID: 9730 RVA: 0x00555394 File Offset: 0x00553594
		public static void RailEventCallBack(RAILEventID eventId, EventBase data)
		{
			if (eventId == 2)
			{
				CoreSocialModule.ProcessRailSystemStateChange(((RailSystemStateChanged)data).state);
			}
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x005553AA File Offset: 0x005535AA
		public static void SaveAndQuitCallBack()
		{
			Main.WeGameRequireExitGame();
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x005553B1 File Offset: 0x005535B1
		private static void ProcessRailSystemStateChange(RailSystemState state)
		{
			if (state == 2 || state == 3)
			{
				Terraria.Utilities.MessageBox.Show("检测到WeGame异常，游戏将自动保存进度并退出游戏", "Terraria--WeGame Error", Terraria.Utilities.MessageBoxButtons.OK, Terraria.Utilities.MessageBoxIcon.Error);
				WorldGen.SaveAndQuit(new Action(CoreSocialModule.SaveAndQuitCallBack));
			}
		}

		// Token: 0x04001F13 RID: 7955
		private RailCallBackHelper _callbackHelper = new RailCallBackHelper();

		// Token: 0x04001F15 RID: 7957
		private static object _railTickLock = new object();

		// Token: 0x04001F16 RID: 7958
		private bool isRailValid;
	}
}
