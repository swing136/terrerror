using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using ReLogic.OS;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.Map;
using Terraria.Net;
using Terraria.Net.Sockets;
using Terraria.Social;
using Terraria.Social.Steam;
using Terraria.Utilities;

namespace Terraria
{
	// Token: 0x02000088 RID: 136
	public class Netplay
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600093C RID: 2364 RVA: 0x001636CC File Offset: 0x001618CC
		// (remove) Token: 0x0600093D RID: 2365 RVA: 0x00163700 File Offset: 0x00161900
		public static event Action OnDisconnect;

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00163733 File Offset: 0x00161933
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x0016373A File Offset: 0x0016193A
		public static IPAddress ServerIP
		{
			get
			{
				return Netplay._serverIP;
			}
			private set
			{
				Netplay.IsHostAndPlay = false;
				Netplay._serverIP = value;
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00163748 File Offset: 0x00161948
		private static void UpdateServerInMainThread()
		{
			for (int i = 0; i < 256; i++)
			{
				NetMessage.CheckBytes(i);
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0016376C File Offset: 0x0016196C
		private static string GetLocalIPAddress()
		{
			string result = "";
			foreach (IPAddress ipaddress in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
			{
				if (Netplay.AcceptedFamilyType(ipaddress.AddressFamily))
				{
					result = ipaddress.ToString();
					break;
				}
			}
			return result;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x001637B8 File Offset: 0x001619B8
		private static void ResetNetDiag()
		{
			Main.ActiveNetDiagnosticsUI.Reset();
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x001637C4 File Offset: 0x001619C4
		public static void ResetSections()
		{
			foreach (RemoteClient remoteClient in Netplay.Clients)
			{
				Array.Clear(remoteClient.TileSections, 0, remoteClient.TileSections.Length);
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00163800 File Offset: 0x00161A00
		public static void AddBan(int plr)
		{
			RemoteAddress remoteAddress = Netplay.Clients[plr].Socket.GetRemoteAddress();
			using (StreamWriter streamWriter = new StreamWriter(Netplay.BanFilePath, true))
			{
				streamWriter.WriteLine("//" + Main.player[plr].name);
				streamWriter.WriteLine(remoteAddress.GetIdentifier());
			}
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00163870 File Offset: 0x00161A70
		public static bool IsBanned(RemoteAddress address)
		{
			try
			{
				string identifier = address.GetIdentifier();
				if (File.Exists(Netplay.BanFilePath))
				{
					using (StreamReader streamReader = new StreamReader(Netplay.BanFilePath))
					{
						string a;
						while ((a = streamReader.ReadLine()) != null)
						{
							if (a == identifier)
							{
								return true;
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x001638E4 File Offset: 0x00161AE4
		private static void OpenPort(int port)
		{
			if (Main.dedServ)
			{
				UPNPUtility.OpenPort(port);
			}
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x001638F3 File Offset: 0x00161AF3
		private static void ClosePort(int port)
		{
			if (Main.dedServ)
			{
				UPNPUtility.ClosePort();
			}
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0001997E File Offset: 0x00017B7E
		private static void ServerFullWriteCallBack(object state)
		{
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00163901 File Offset: 0x00161B01
		private static void OnConnectionAccepted(ISocket client)
		{
			Netplay._pendingConnections.Enqueue(client);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00163910 File Offset: 0x00161B10
		private static void ProcessPendingConnections()
		{
			ISocket socket;
			while (Netplay._pendingConnections.TryDequeue(out socket))
			{
				int num = Netplay.FindNextOpenClientSlot();
				if (num != -1)
				{
					Netplay.Clients[num].Reset();
					Netplay.Clients[num].Activate(socket);
					NetMessage.SendData(163, num, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
					Console.WriteLine(Language.GetTextValue("Net.ClientConnecting", socket.GetRemoteAddress()));
				}
				else
				{
					Netplay.KickClient(socket, NetworkText.FromKey("CLI.ServerIsFull", new object[0]));
				}
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x001639A0 File Offset: 0x00161BA0
		private static void KickClient(ISocket client, NetworkText kickMessage)
		{
			BinaryWriter writer = Netplay.fullBuffer.writer;
			if (writer == null)
			{
				Netplay.fullBuffer.ResetWriter();
				writer = Netplay.fullBuffer.writer;
			}
			writer.BaseStream.Position = 0L;
			long position = writer.BaseStream.Position;
			writer.BaseStream.Position += 2L;
			writer.Write(2);
			kickMessage.Serialize(writer);
			if (Main.dedServ)
			{
				Console.WriteLine(Language.GetTextValue("CLI.ClientWasBooted", client.GetRemoteAddress().ToString(), kickMessage));
			}
			int num = (int)writer.BaseStream.Position;
			writer.BaseStream.Position = position;
			writer.Write((short)num);
			writer.BaseStream.Position = (long)num;
			client.AsyncSend(Netplay.fullBuffer.writeBuffer, 0, num, new SocketSendCallback(Netplay.ServerFullWriteCallBack), client);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00163A7A File Offset: 0x00161C7A
		public static void OnConnectedToSocialServer(ISocket client)
		{
			Netplay.StartSocialClient(client);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00163A84 File Offset: 0x00161C84
		private static bool StartListening()
		{
			if (SocialAPI.Network != null)
			{
				SocialAPI.Network.StartListening(new SocketConnectionAccepted(Netplay.OnConnectionAccepted));
			}
			if (Netplay.GNSListener != null)
			{
				Netplay.GNSListener.StartListening(new SocketConnectionAccepted(Netplay.OnConnectionAccepted));
			}
			return Netplay.TcpListener.StartListening(new SocketConnectionAccepted(Netplay.OnConnectionAccepted));
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00163AE3 File Offset: 0x00161CE3
		public static void StartServer()
		{
			Netplay.InitializeServer();
			Netplay._serverThread = new Thread(new ThreadStart(Netplay.ServerLoop))
			{
				IsBackground = true,
				Name = "Server Loop Thread"
			};
			Netplay._serverThread.Start();
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00163B1C File Offset: 0x00161D1C
		private static void InitializeServer()
		{
			Netplay.Connection.ResetSpecialFlags();
			Netplay.ResetNetDiag();
			if (Main.rand == null)
			{
				Main.rand = new UnifiedRandom((int)DateTime.Now.Ticks);
			}
			Main.myPlayer = 255;
			Netplay.ServerIP = IPAddress.Any;
			Main.menuMode = 14;
			Main.statusText = Lang.menu[8].Value;
			Main.netMode = 2;
			Netplay.Disconnect = false;
			for (int i = 0; i < 256; i++)
			{
				Netplay.Clients[i] = new RemoteClient();
				Netplay.Clients[i].Reset();
				Netplay.Clients[i].Id = i;
				Netplay.Clients[i].ReadBuffer = new byte[1024];
			}
			Netplay.TcpListener = new TcpSocket();
			if (Netplay.UseGNS)
			{
				GNS_API.Startup();
				Netplay.GNSListener = new GNS_Socket();
			}
			if (!Netplay.Disconnect)
			{
				if (!Netplay.StartListening())
				{
					Main.statusText = Language.GetTextValue("Error.TriedToRunServerTwice");
					Netplay.SaveOnServerExit = false;
					Netplay.Disconnect = true;
				}
				Main.statusText = Language.GetTextValue("CLI.ServerStarted");
			}
			if (!Netplay.UseUPNP)
			{
				return;
			}
			try
			{
				Netplay.OpenPort(Netplay.ListenPort);
			}
			catch
			{
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00163C60 File Offset: 0x00161E60
		private static void ServerLoop()
		{
			int num = 0;
			Netplay.StartBroadCasting();
			while (!Netplay.Disconnect)
			{
				Netplay.ProcessPendingConnections();
				Netplay.UpdateConnectedClients();
				num = (num + 1) % 10;
				Thread.Sleep((num == 0) ? 1 : 0);
			}
			Netplay.StopBroadCasting();
			GNS_API.Shutdown();
			if (Netplay.UseUPNP)
			{
				Netplay.ClosePort(Netplay.ListenPort);
			}
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00163CB8 File Offset: 0x00161EB8
		private static void UpdateConnectedClients()
		{
			int num = 0;
			for (int i = 0; i < 256; i++)
			{
				RemoteClient remoteClient = Netplay.Clients[i];
				RemoteClient.ConnStatus status = remoteClient.Status;
				if (status != RemoteClient.ConnStatus.Active)
				{
					if (status == RemoteClient.ConnStatus.Terminated)
					{
						if (!remoteClient.Kicked && !remoteClient.IsAnnouncementCompleted)
						{
							Console.WriteLine(Language.GetTextValue("Net.ClientLostConnection", Netplay.Clients[i].Socket.GetRemoteAddress()));
						}
						remoteClient.Reset();
						if (Main.autoShutdown)
						{
							Netplay.InitiateShutdownIfHostIsDisconnected();
						}
					}
				}
				else
				{
					if (remoteClient.State == 10)
					{
						num++;
					}
					remoteClient.Update();
				}
			}
			Netplay.HasFullyConnectedClients = (num != 0);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00163D54 File Offset: 0x00161F54
		public static void InitiateShutdownIfHostIsDisconnected()
		{
			for (int i = 0; i < 255; i++)
			{
				if (Netplay.DoesPlayerSlotCountAsAHost(i))
				{
					return;
				}
			}
			Console.WriteLine(Language.GetTextValue("Net.ServerAutoShutdown"));
			Netplay.Disconnect = true;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00163D91 File Offset: 0x00161F91
		public static bool DoesPlayerSlotCountAsAHost(int plr)
		{
			return Netplay.Clients[plr].State == 10 && Netplay.Clients[plr].Socket.GetRemoteAddress().IsLocalHost();
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00163DBB File Offset: 0x00161FBB
		private static void UpdateClientInMainThread()
		{
			if (Main.netMode == 1 && Netplay.Connection.IsActive)
			{
				NetMessage.CheckBytes(256);
			}
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00163DDC File Offset: 0x00161FDC
		public static void AddNewServerEntry()
		{
			for (int i = Main.maxMP - 1; i > 0; i--)
			{
				Main.RecentServer[i] = Main.RecentServer[i - 1];
			}
			Netplay.RecentServerInformation recentServerInformation = default(Netplay.RecentServerInformation);
			recentServerInformation.IP = Netplay.ServerIPText;
			recentServerInformation.Port = Netplay.ListenPort;
			recentServerInformation.World = Language.GetTextValue("Crossplay.NewServerEntryWorldName");
			recentServerInformation.GameMode = 0;
			recentServerInformation.HardMode = false;
			recentServerInformation.Crimson = false;
			recentServerInformation.SizeX = 0;
			recentServerInformation.Favorite = false;
			recentServerInformation.Password = Netplay.ServerPassword;
			recentServerInformation.SkyWorldSeed = false;
			Main.RecentServer[0] = recentServerInformation;
			Main.SaveRecent();
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00163E94 File Offset: 0x00162094
		public static void AddCurrentServerToRecentList()
		{
			if (Netplay.Connection.Socket is SocialSocket)
			{
				return;
			}
			if (Netplay.ServerIPText == "127.0.0.1" || string.IsNullOrEmpty(Netplay.ServerIPText))
			{
				return;
			}
			if (Main.LocalModeServer)
			{
				return;
			}
			bool favorite = false;
			bool hardMode = false;
			string text = string.Empty;
			for (int i = 0; i < Main.maxMP; i++)
			{
				if (Main.RecentServer[i].IP.ToLower() == Netplay.ServerIPText.ToLower() && Main.RecentServer[i].Port == Netplay.ListenPort)
				{
					favorite = Main.RecentServer[i].Favorite;
					hardMode = Main.RecentServer[i].HardMode;
					text = Main.RecentServer[i].Password;
					for (int j = i; j < Main.maxMP - 1; j++)
					{
						Main.RecentServer[j] = Main.RecentServer[j + 1];
					}
					Main.RecentServer[Main.maxMP - 1].World = "";
					break;
				}
			}
			if (Main.ServerHasPassword && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(Netplay.ServerPassword))
			{
				text = Netplay.ServerPassword;
			}
			for (int k = Main.maxMP - 1; k > 0; k--)
			{
				Main.RecentServer[k] = Main.RecentServer[k - 1];
			}
			Netplay.RecentServerInformation recentServerInformation = default(Netplay.RecentServerInformation);
			recentServerInformation.IP = Netplay.ServerIPText;
			recentServerInformation.Port = Netplay.ListenPort;
			recentServerInformation.World = Main.worldName;
			recentServerInformation.GameMode = (short)Main.GameMode;
			recentServerInformation.HardMode = hardMode;
			recentServerInformation.Crimson = WorldGen.crimson;
			recentServerInformation.SizeX = Main.maxTilesX;
			recentServerInformation.Favorite = favorite;
			recentServerInformation.Password = text;
			recentServerInformation.SkyWorldSeed = Main.skyblockWorld;
			Main.RecentServer[0] = recentServerInformation;
			Main.SaveRecent();
			Main.getIP = Main.defaultIP;
			Main.getPort = Convert.ToString(Netplay.ListenPort);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x001640B8 File Offset: 0x001622B8
		public static void DeleteDedicatedServer(int recentServer)
		{
			for (int i = recentServer; i < Main.maxMP - 1; i++)
			{
				Main.RecentServer[i] = Main.RecentServer[i + 1];
			}
			Main.RecentServer[Main.maxMP - 1].World = "";
			Main.SaveRecent();
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00164110 File Offset: 0x00162310
		public static void deleteDedicatedServer(string ip, int port)
		{
			for (int i = 0; i < Main.maxMP; i++)
			{
				if (Main.RecentServer[i].IP.ToLower() == ip.ToLower() && Main.RecentServer[i].Port == port)
				{
					for (int j = i; j < Main.maxMP - 1; j++)
					{
						Main.RecentServer[j] = Main.RecentServer[j + 1];
					}
					Main.RecentServer[Main.maxMP - 1].World = "";
				}
			}
			Main.SaveRecent();
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x001641B0 File Offset: 0x001623B0
		public static void SocialClientLoop(object threadContext)
		{
			ISocket socket = (ISocket)threadContext;
			try
			{
				Netplay.ClientLoopSetup(socket.GetRemoteAddress());
				Netplay.Connection.Socket = socket;
				Netplay.InnerClientLoop();
			}
			finally
			{
				Netplay.ClientLoopThreadRunning = false;
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x001641FC File Offset: 0x001623FC
		private static void LockToMode(Netplay.DirectConnectionMode mode, ISocket socket)
		{
			object directModeWriteLock = Netplay.DirectModeWriteLock;
			lock (directModeWriteLock)
			{
				if (Netplay.DirectMode == Netplay.DirectConnectionMode.None)
				{
					Netplay.DirectMode = mode;
					Netplay.Connection.Socket = socket;
				}
			}
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00164254 File Offset: 0x00162454
		public static void UDPClientLoop()
		{
			try
			{
				bool flag = true;
				while (flag)
				{
					flag = false;
					try
					{
						Netplay.DirectUDPSocket.Connect(new TcpAddress(Netplay.ServerIP, Netplay.ListenPort));
						Netplay.LockToMode(Netplay.DirectConnectionMode.UDP, Netplay.DirectUDPSocket);
						flag = false;
					}
					catch (Exception exception)
					{
						CrashWatcher.ReportNetworkException(exception);
						if (Netplay.Disconnect || !Main.gameMenu)
						{
							Netplay.LockToMode(Netplay.DirectConnectionMode.TCP, Netplay.DirectTCPSocket);
						}
						else
						{
							flag = (Netplay.DirectMode == Netplay.DirectConnectionMode.None);
						}
					}
				}
				if (Netplay.DirectMode == Netplay.DirectConnectionMode.UDP)
				{
					Netplay.InnerClientLoop();
				}
				else
				{
					Netplay.DirectUDPSocket.Close();
				}
			}
			finally
			{
				if (Netplay.DirectMode == Netplay.DirectConnectionMode.UDP)
				{
					Netplay.ClientLoopThreadRunning = false;
				}
			}
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00164310 File Offset: 0x00162510
		public static void TcpClientLoop()
		{
			try
			{
				Netplay.TcpConnectLoop();
				if (Netplay.DirectMode == Netplay.DirectConnectionMode.TCP)
				{
					Netplay.InnerClientLoop();
				}
				else
				{
					Netplay.DirectTCPSocket.Close();
				}
			}
			finally
			{
				if (Netplay.DirectMode != Netplay.DirectConnectionMode.UDP)
				{
					Netplay.ClientLoopThreadRunning = false;
				}
			}
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00164364 File Offset: 0x00162564
		private static void TcpConnectLoop()
		{
			bool flag = true;
			while (flag)
			{
				flag = false;
				try
				{
					Netplay.DirectTCPSocket.Connect(Netplay.DirectConnectionAddress);
					Netplay.LockToMode(Netplay.DirectConnectionMode.TCP, Netplay.DirectTCPSocket);
					flag = false;
				}
				catch (Exception exception)
				{
					CrashWatcher.ReportNetworkException(exception);
					if (Netplay.Disconnect || !Main.gameMenu || !(Netplay.DirectTCPSocket is TcpSocket))
					{
						Netplay.LockToMode(Netplay.DirectConnectionMode.TCP, Netplay.DirectTCPSocket);
					}
					else
					{
						if (Platform.IsOSX)
						{
							Thread.Sleep(200);
						}
						flag = (Netplay.DirectMode == Netplay.DirectConnectionMode.None);
						if (Platform.IsOSX && flag)
						{
							Netplay.DirectTCPSocket.Close();
							Netplay.DirectTCPSocket = new TcpSocket();
						}
					}
				}
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00164418 File Offset: 0x00162618
		private static void ClientLoopSetup(RemoteAddress address)
		{
			Netplay.Connection.ResetSpecialFlags();
			Netplay.ResetNetDiag();
			Main.ServerSideCharacter = false;
			if (Main.rand == null)
			{
				Main.rand = new UnifiedRandom((int)DateTime.Now.Ticks);
			}
			Main.player[Main.myPlayer].hostile = false;
			Main.player[Main.myPlayer].clientClone(Main.clientPlayer);
			for (int i = 0; i < 255; i++)
			{
				if (i != Main.myPlayer)
				{
					Main.player[i] = new Player();
				}
			}
			Netplay.Disconnect = false;
			NetMessage.buffer[256].Reset();
			Netplay.Connection = new RemoteServer
			{
				ReadBuffer = new byte[1024]
			};
			Main.menuMode = 14;
			if (!Main.autoPass)
			{
				Main.statusText = Language.GetTextValue("Net.ConnectingTo", address.GetFriendlyName());
			}
			Main.netMode = 1;
			Main.TrySetPreparationState(Main.WorldPreparationState.AwaitingData);
			Netplay.ClientLoopThreadRunning = true;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00164510 File Offset: 0x00162710
		private static void InnerClientLoop()
		{
			try
			{
				int num = -1;
				while (!Netplay.Disconnect)
				{
					if (Netplay.Connection.IsConnected())
					{
						Netplay.Connection.IsActive = true;
						if (Netplay.Connection.State == 0)
						{
							Main.statusText = Language.GetTextValue("Net.FoundServer");
							Netplay.Connection.State = 1;
							NetMessage.SendData(1, -1, -1, null, 0, 0f, 0f, 0f, 0, 0, 0);
							Terraria.Net.Ping.Reset();
						}
						if (Netplay.Connection.State == 2 && num != Netplay.Connection.State)
						{
							Main.statusText = Language.GetTextValue("Net.SendingPlayerData");
						}
						if (Netplay.Connection.State == 3 && num != Netplay.Connection.State)
						{
							Main.statusText = Language.GetTextValue("Net.RequestingWorldInformation");
						}
						if (Netplay.Connection.State == 4)
						{
							WorldGen.worldCleared = false;
							Netplay.Connection.State = 5;
							if (Main.cloudBGActive >= 1f)
							{
								Main.cloudBGAlpha = 1f;
							}
							else
							{
								Main.cloudBGAlpha = 0f;
							}
							Main.windSpeedCurrent = Main.windSpeedTarget;
							Cloud.resetClouds();
							Main.cloudAlpha = Main.maxRaining;
							Main.ToggleGameplayUpdates(false);
							WorldGen.clearWorld();
							if (Main.mapEnabled)
							{
								Main.Map.Load();
							}
						}
						if (Netplay.Connection.State == 5 && Main.loadMapLock)
						{
							float num2 = (float)Main.loadMapLastX / (float)Main.maxTilesX;
							Main.statusText = string.Concat(new object[]
							{
								Lang.gen[68].Value,
								" ",
								(int)(num2 * 100f + 1f),
								"%"
							});
						}
						else if (Netplay.Connection.State == 5 && WorldGen.worldCleared)
						{
							Netplay.Connection.State = 6;
							Main.player[Main.myPlayer].FindSpawn();
							NetMessage.SendData(8, -1, -1, null, Main.player[Main.myPlayer].SpawnX, (float)Main.player[Main.myPlayer].SpawnY, (float)Main.player[Main.myPlayer].team, 0f, 0, 0, 0);
						}
						if (Netplay.Connection.State == 6 && num != Netplay.Connection.State)
						{
							Main.statusText = Language.GetTextValue("Net.RequestingTileData");
						}
						if (!Netplay.Connection.IsReading && !Netplay.Disconnect && Netplay.Connection.Socket.IsDataAvailable() && !Netplay.Connection.ReadBufferFull)
						{
							Netplay.Connection.IsReading = true;
							Netplay.Connection.Socket.AsyncReceive(Netplay.Connection.ReadBuffer, 0, Netplay.Connection.ReadBuffer.Length, new SocketReceiveCallback(Netplay.Connection.ClientReadCallBack), null);
						}
						if (Netplay.Connection.StatusMax > 0 && Netplay.Connection.StatusText != "")
						{
							if (Netplay.Connection.StatusCount >= Netplay.Connection.StatusMax)
							{
								Main.statusText = Language.GetTextValue("Net.StatusComplete", Netplay.Connection.StatusText);
								Netplay.Connection.StatusText = "";
								Netplay.Connection.StatusMax = 0;
								Netplay.Connection.StatusCount = 0;
							}
							else
							{
								int num3;
								int num4;
								Main.ActiveNetDiagnosticsUI.GetLastSentRecvBytes(out num3, out num4);
								Main.statusText = string.Format("{0}: {1}% ({2:0.0} kB/s)", Netplay.Connection.StatusText, Netplay.Connection.StatusCount * 100 / Netplay.Connection.StatusMax, (double)num4 / 1024.0);
							}
						}
						Thread.Sleep(1);
					}
					num = Netplay.Connection.State;
				}
				try
				{
					Netplay.Connection.IsActive = false;
					Netplay.Connection.Socket.Close();
				}
				catch
				{
				}
				GNS_API.Shutdown();
				if (!Main.gameMenu)
				{
					Main.menuMode = 14;
					Main.gameMenu = true;
					Main.SwitchNetMode(0);
					MapHelper.noStatusText = true;
					Player.SavePlayer(Main.ActivePlayerFileData, false, true);
					Player.ClearPlayerTempInfo();
					Main.ActivePlayerFileData.StopPlayTimer();
					SoundEngine.StopTrackedSounds();
					MapHelper.noStatusText = false;
				}
				if (Main.menuMode == 15 && Main.statusText == Language.GetTextValue("Net.LostConnection"))
				{
					Main.menuMode = 14;
				}
				if (Netplay.Connection.StatusText != "" && Netplay.Connection.StatusText != null)
				{
					Main.statusText = Language.GetTextValue("Net.LostConnection");
				}
				Netplay.Connection.StatusCount = 0;
				Netplay.Connection.StatusMax = 0;
				Netplay.Connection.StatusText = "";
				Main.SwitchNetMode(0);
			}
			catch (Exception value)
			{
				try
				{
					using (StreamWriter streamWriter = new StreamWriter("client-crashlog.txt", true))
					{
						streamWriter.WriteLine(DateTime.Now);
						streamWriter.WriteLine(value);
						streamWriter.WriteLine("");
					}
				}
				catch
				{
				}
				Netplay.Disconnect = true;
			}
			if (Netplay.OnDisconnect != null)
			{
				Netplay.OnDisconnect();
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00164A88 File Offset: 0x00162C88
		private static int FindNextOpenClientSlot()
		{
			for (int i = 0; i < Main.maxNetPlayers; i++)
			{
				if (Netplay.Clients[i].Status == RemoteClient.ConnStatus.Free)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00164AB6 File Offset: 0x00162CB6
		public static void StartSocialClient(ISocket socket)
		{
			Netplay.CleanupClientThreads();
			Thread thread = new Thread(new ParameterizedThreadStart(Netplay.SocialClientLoop));
			thread.Name = "Social Client Thread";
			thread.IsBackground = true;
			Netplay.AttachClientThread(thread);
			thread.Start(socket);
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00164AEC File Offset: 0x00162CEC
		public static bool LooksLikeSessionId(string id)
		{
			return !string.IsNullOrEmpty(id) && id.Length == 9 && id[4] == '-';
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00164B10 File Offset: 0x00162D10
		private static void CleanupClientThreads()
		{
			foreach (Thread thread in Netplay.clientThreads)
			{
				if (thread.IsAlive)
				{
					thread.Abort();
				}
			}
			Netplay.clientThreads.Clear();
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00164B74 File Offset: 0x00162D74
		private static void AttachClientThread(Thread thread)
		{
			Netplay.clientThreads.Add(thread);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00164B84 File Offset: 0x00162D84
		public static void StartTcpClient()
		{
			Netplay.CleanupClientThreads();
			Main.menuMode = 14;
			if (Netplay.UseGNS)
			{
				GNS_API.Startup();
			}
			Netplay.DirectConnectionAddress = null;
			Netplay.Connection.Socket = new TcpSocket();
			Netplay.DirectConnectionAddress = new TcpAddress(Netplay.ServerIP, Netplay.ListenPort);
			Netplay.ClientLoopSetup(Netplay.DirectConnectionAddress);
			Netplay.DirectMode = Netplay.DirectConnectionMode.None;
			Netplay.DirectTCPSocket = Netplay.Connection.Socket;
			if (Netplay.UseGNS)
			{
				Netplay.DirectUDPSocket = new GNS_Socket();
			}
			Thread thread = new Thread(new ThreadStart(Netplay.TcpClientLoop));
			thread.Name = "TCP Client Thread";
			thread.IsBackground = true;
			Netplay.AttachClientThread(thread);
			thread.Start();
			if (Netplay.UseGNS && Netplay.DirectConnectionAddress is TcpAddress && Netplay.ServerIPText != "127.0.0.1")
			{
				Thread thread2 = new Thread(new ThreadStart(Netplay.UDPClientLoop));
				thread2.Name = "UDP Client Thread";
				thread2.IsBackground = true;
				Netplay.AttachClientThread(thread2);
				thread2.Start();
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00164C84 File Offset: 0x00162E84
		public static bool SetRemoteIP(string remoteAddress)
		{
			return Netplay.SetRemoteIPOld(remoteAddress);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00164C8C File Offset: 0x00162E8C
		public static bool SetRemoteIPOld(string remoteAddress)
		{
			try
			{
				IPAddress ipaddress;
				if (IPAddress.TryParse(remoteAddress, out ipaddress))
				{
					Netplay.ServerIP = ipaddress;
					Netplay.ServerIPText = ipaddress.ToString();
					return true;
				}
				IPAddress[] addressList = Dns.GetHostEntry(remoteAddress).AddressList;
				for (int i = 0; i < addressList.Length; i++)
				{
					if (Netplay.AcceptedFamilyType(addressList[i].AddressFamily))
					{
						Netplay.ServerIP = addressList[i];
						Netplay.ServerIPText = remoteAddress;
						return true;
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00164D0C File Offset: 0x00162F0C
		public static void SetRemoteIPAsync(string remoteAddress)
		{
			try
			{
				IPAddress ipaddress;
				if (IPAddress.TryParse(remoteAddress, out ipaddress))
				{
					Netplay.ServerIP = ipaddress;
					Netplay.ServerIPText = ipaddress.ToString();
					Main.StartClientGameplay();
				}
				else
				{
					Netplay.InvalidateAllOngoingIPSetAttempts();
					Dns.BeginGetHostAddresses(remoteAddress, new AsyncCallback(Netplay.SetRemoteIPAsyncCallback), new Netplay.SetRemoteIPRequestInfo
					{
						RequestId = Netplay._currentRequestId,
						SuccessCallback = new Action(Main.StartClientGameplay),
						RemoteAddress = remoteAddress
					});
				}
			}
			catch (Exception exception)
			{
				CrashWatcher.ReportNetworkException(exception);
			}
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00164D98 File Offset: 0x00162F98
		public static void InvalidateAllOngoingIPSetAttempts()
		{
			Netplay._currentRequestId++;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00164DA6 File Offset: 0x00162FA6
		private static bool AcceptedFamilyType(AddressFamily family)
		{
			return family == AddressFamily.InterNetwork;
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00164DB0 File Offset: 0x00162FB0
		private static void SetRemoteIPAsyncCallback(IAsyncResult ar)
		{
			Netplay.SetRemoteIPRequestInfo setRemoteIPRequestInfo = (Netplay.SetRemoteIPRequestInfo)ar.AsyncState;
			if (setRemoteIPRequestInfo.RequestId != Netplay._currentRequestId)
			{
				return;
			}
			try
			{
				bool flag = false;
				IPAddress[] array = Dns.EndGetHostAddresses(ar);
				int num = 0;
				if (num < array.Length)
				{
					Netplay.AcceptedFamilyType(array[num].AddressFamily);
					Netplay.ServerIP = array[num];
					Netplay.ServerIPText = setRemoteIPRequestInfo.RemoteAddress;
					flag = true;
				}
				if (flag)
				{
					setRemoteIPRequestInfo.SuccessCallback();
				}
			}
			catch (Exception exception)
			{
				CrashWatcher.ReportNetworkException(exception);
			}
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x00164E3C File Offset: 0x0016303C
		public static void Initialize()
		{
			if (Main.dedServ)
			{
				for (int i = 0; i < 257; i++)
				{
					if (i < 256)
					{
						Netplay.Clients[i] = new RemoteClient();
					}
					NetMessage.buffer[i] = new MessageBuffer();
					NetMessage.buffer[i].whoAmI = i;
				}
			}
			NetMessage.buffer[256] = new MessageBuffer();
			NetMessage.buffer[256].whoAmI = 256;
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00164EB2 File Offset: 0x001630B2
		public static void UpdateInMainThread()
		{
			if (Main.dedServ)
			{
				Netplay.UpdateServerInMainThread();
			}
			else
			{
				Netplay.UpdateClientInMainThread();
			}
			Netplay.UpdateDataRates();
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00164ECC File Offset: 0x001630CC
		public static void UpdateDataRates()
		{
			long timestamp = Stopwatch.GetTimestamp();
			if (Utils.SWTicksToTimeSpan(timestamp - Netplay.swTicksLast).TotalSeconds < 1.0)
			{
				return;
			}
			Netplay.swTicksLast = timestamp;
			Main.ActiveNetDiagnosticsUI.RotateSendRecvCounters();
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00164F0F File Offset: 0x0016310F
		public static int GetSectionX(int x)
		{
			return x / 200;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00164F18 File Offset: 0x00163118
		public static int GetSectionY(int y)
		{
			return y / 150;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00164F24 File Offset: 0x00163124
		private static void BroadcastThread()
		{
			new DateTime(0L);
			int num = 0;
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					int value = 1010;
					binaryWriter.Write(value);
					binaryWriter.Write(Netplay.ListenPort);
					binaryWriter.Write(Main.worldName);
					Netplay.HostingName = string.Empty;
					binaryWriter.Write(Netplay.HostingName);
					binaryWriter.Write((ushort)Main.maxTilesX);
					binaryWriter.Write(Main.ActiveWorldFileData.HasCrimson);
					binaryWriter.Write(Main.ActiveWorldFileData.GameMode);
					binaryWriter.Write((byte)Main.maxNetPlayers);
					num = (int)memoryStream.Position;
					binaryWriter.Write(0);
					binaryWriter.Write(Main.ActiveWorldFileData.IsHardMode);
					binaryWriter.Flush();
					array = memoryStream.ToArray();
				}
			}
			for (;;)
			{
				int num2 = 0;
				for (int i = 0; i < 255; i++)
				{
					if (Main.player[i].active)
					{
						num2++;
					}
				}
				array[num] = (byte)num2;
				NetServerSocialModule netServerSocialModule = SocialAPI.Network as NetServerSocialModule;
				if (netServerSocialModule != null)
				{
					netServerSocialModule.UpdateSessionMetaData();
				}
				try
				{
					UdpClient udpClient = new UdpClient(new IPEndPoint(IPAddress.Any, 0));
					udpClient.EnableBroadcast = true;
					Netplay.BroadcastClient = udpClient;
					using (udpClient)
					{
						Netplay.BroadcastClient.Send(array, array.Length, new IPEndPoint(IPAddress.Broadcast, ServerAutoFinder.BroadcastPort));
					}
				}
				catch (Exception exception)
				{
					CrashWatcher.ReportNetworkException(exception);
				}
				foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (networkInterface.OperationalStatus == OperationalStatus.Up && networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback)
					{
						foreach (UnicastIPAddressInformation unicastIPAddressInformation in networkInterface.GetIPProperties().UnicastAddresses)
						{
							IPAddress address = unicastIPAddressInformation.Address;
							if (address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(address))
							{
								try
								{
									UdpClient udpClient3 = new UdpClient(new IPEndPoint(address, 0));
									udpClient3.EnableBroadcast = true;
									Netplay.BroadcastClient = udpClient3;
									using (udpClient3)
									{
										Netplay.BindToInterface(Netplay.BroadcastClient.Client, networkInterface);
										Netplay.BroadcastClient.Send(array, array.Length, new IPEndPoint(IPAddress.Broadcast, ServerAutoFinder.BroadcastPort));
									}
								}
								catch (Exception exception2)
								{
									CrashWatcher.ReportNetworkException(exception2);
								}
							}
						}
					}
				}
				Thread.Sleep(1000);
			}
		}

		// Token: 0x06000972 RID: 2418
		[DllImport("libc", SetLastError = true)]
		private static extern int setsockopt(IntPtr socket, int level, int optname, string optval, uint optlen);

		// Token: 0x06000973 RID: 2419
		[DllImport("libc", SetLastError = true)]
		private static extern int setsockopt(IntPtr socket, int level, int optname, ref uint optval, uint optlen);

		// Token: 0x06000974 RID: 2420
		[DllImport("libc")]
		private static extern uint if_nametoindex(string ifname);

		// Token: 0x06000975 RID: 2421 RVA: 0x001651F8 File Offset: 0x001633F8
		private static void BindToInterface(Socket socket, NetworkInterface nic)
		{
			if (Platform.IsLinux)
			{
				if (Netplay.setsockopt(socket.Handle, 1, 25, nic.Name, (uint)(Encoding.UTF8.GetByteCount(nic.Name) + 1)) != 0)
				{
					throw new SocketException(Marshal.GetLastWin32Error());
				}
			}
			else if (Platform.IsOSX)
			{
				uint num = Netplay.if_nametoindex(nic.Name);
				if (num == 0U)
				{
					throw new InvalidOperationException("No interface index for " + nic.Name);
				}
				if (Netplay.setsockopt(socket.Handle, 0, 25, ref num, 4U) != 0)
				{
					throw new SocketException(Marshal.GetLastWin32Error());
				}
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00165289 File Offset: 0x00163489
		public static void StartBroadCasting()
		{
			if (Netplay.broadcastThread != null)
			{
				Netplay.StopBroadCasting();
			}
			Netplay.broadcastThread = new Thread(new ThreadStart(Netplay.BroadcastThread));
			Netplay.broadcastThread.IsBackground = true;
			Netplay.broadcastThread.Start();
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x001652C2 File Offset: 0x001634C2
		public static void StopBroadCasting()
		{
			if (Netplay.broadcastThread != null)
			{
				Netplay.broadcastThread.Abort();
				Netplay.broadcastThread = null;
			}
			if (Netplay.BroadcastClient != null)
			{
				Netplay.BroadcastClient.Close();
				Netplay.BroadcastClient = null;
			}
		}

		// Token: 0x040009DE RID: 2526
		public const int MaxConnections = 256;

		// Token: 0x040009DF RID: 2527
		public const int NetBufferSize = 1024;

		// Token: 0x040009E0 RID: 2528
		public const int DefaultPort = 7777;

		// Token: 0x040009E2 RID: 2530
		public static string BanFilePath = "banlist.txt";

		// Token: 0x040009E3 RID: 2531
		public static string ServerPassword = "";

		// Token: 0x040009E4 RID: 2532
		public static RemoteClient[] Clients = new RemoteClient[256];

		// Token: 0x040009E5 RID: 2533
		public static RemoteServer Connection = new RemoteServer();

		// Token: 0x040009E6 RID: 2534
		private static IPAddress _serverIP;

		// Token: 0x040009E7 RID: 2535
		public static string ServerIPText = "";

		// Token: 0x040009E8 RID: 2536
		public static bool IsHostAndPlay;

		// Token: 0x040009E9 RID: 2537
		public static string HostToken;

		// Token: 0x040009EA RID: 2538
		public static ISocket TcpListener;

		// Token: 0x040009EB RID: 2539
		public static ISocket GNSListener;

		// Token: 0x040009EC RID: 2540
		private static readonly ConcurrentQueue<ISocket> _pendingConnections = new ConcurrentQueue<ISocket>();

		// Token: 0x040009ED RID: 2541
		public static int ListenPort = 7777;

		// Token: 0x040009EE RID: 2542
		public static bool IsListening = true;

		// Token: 0x040009EF RID: 2543
		public static bool UseUPNP = true;

		// Token: 0x040009F0 RID: 2544
		public static bool UseGNS = true;

		// Token: 0x040009F1 RID: 2545
		public static bool SaveOnServerExit = true;

		// Token: 0x040009F2 RID: 2546
		public static volatile bool Disconnect;

		// Token: 0x040009F3 RID: 2547
		public static volatile bool ClientLoopThreadRunning;

		// Token: 0x040009F4 RID: 2548
		public static bool SpamCheck = false;

		// Token: 0x040009F5 RID: 2549
		public static bool HasFullyConnectedClients;

		// Token: 0x040009F6 RID: 2550
		private static Thread _serverThread;

		// Token: 0x040009F7 RID: 2551
		public static MessageBuffer fullBuffer = new MessageBuffer();

		// Token: 0x040009F8 RID: 2552
		private static RemoteAddress DirectConnectionAddress;

		// Token: 0x040009F9 RID: 2553
		private static ISocket DirectTCPSocket;

		// Token: 0x040009FA RID: 2554
		private static ISocket DirectUDPSocket;

		// Token: 0x040009FB RID: 2555
		private static volatile Netplay.DirectConnectionMode DirectMode;

		// Token: 0x040009FC RID: 2556
		private static object DirectModeWriteLock = new object();

		// Token: 0x040009FD RID: 2557
		private static List<Thread> clientThreads = new List<Thread>();

		// Token: 0x040009FE RID: 2558
		private static int _currentRequestId;

		// Token: 0x040009FF RID: 2559
		private static long swTicksLast;

		// Token: 0x04000A00 RID: 2560
		private static UdpClient BroadcastClient = null;

		// Token: 0x04000A01 RID: 2561
		public static string HostingName;

		// Token: 0x04000A02 RID: 2562
		private static Thread broadcastThread = null;

		// Token: 0x02000089 RID: 137
		public struct RecentServerInformation
		{
			// Token: 0x04000A03 RID: 2563
			public string IP;

			// Token: 0x04000A04 RID: 2564
			public int Port;

			// Token: 0x04000A05 RID: 2565
			public string World;

			// Token: 0x04000A06 RID: 2566
			public short GameMode;

			// Token: 0x04000A07 RID: 2567
			public bool HardMode;

			// Token: 0x04000A08 RID: 2568
			public bool Crimson;

			// Token: 0x04000A09 RID: 2569
			public int SizeX;

			// Token: 0x04000A0A RID: 2570
			public bool Favorite;

			// Token: 0x04000A0B RID: 2571
			public string Password;

			// Token: 0x04000A0C RID: 2572
			public bool SkyWorldSeed;
		}

		// Token: 0x0200008A RID: 138
		private enum DirectConnectionMode
		{
			// Token: 0x04000A0E RID: 2574
			None,
			// Token: 0x04000A0F RID: 2575
			TCP,
			// Token: 0x04000A10 RID: 2576
			UDP
		}

		// Token: 0x0200008B RID: 139
		private class SetRemoteIPRequestInfo
		{
			// Token: 0x04000A11 RID: 2577
			public int RequestId;

			// Token: 0x04000A12 RID: 2578
			public Action SuccessCallback;

			// Token: 0x04000A13 RID: 2579
			public string RemoteAddress;
		}
	}
}
