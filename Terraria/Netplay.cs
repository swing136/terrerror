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
	// Token: 0x02000061 RID: 97
	public class Netplay
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060003D2 RID: 978 RVA: 0x000464A4 File Offset: 0x000446A4
		// (remove) Token: 0x060003D3 RID: 979 RVA: 0x000464D8 File Offset: 0x000446D8
		public static event Action OnDisconnect;

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0004650B File Offset: 0x0004470B
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00046512 File Offset: 0x00044712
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

		// Token: 0x060003D6 RID: 982 RVA: 0x00046520 File Offset: 0x00044720
		private static void UpdateServerInMainThread()
		{
			for (int i = 0; i < 256; i++)
			{
				NetMessage.CheckBytes(i);
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00046544 File Offset: 0x00044744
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

		// Token: 0x060003D8 RID: 984 RVA: 0x00046590 File Offset: 0x00044790
		private static void ResetNetDiag()
		{
			Main.ActiveNetDiagnosticsUI.Reset();
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0004659C File Offset: 0x0004479C
		public static void ResetSections()
		{
			foreach (RemoteClient remoteClient in Netplay.Clients)
			{
				Array.Clear(remoteClient.TileSections, 0, remoteClient.TileSections.Length);
			}
		}

		// Token: 0x060003DA RID: 986 RVA: 0x000465D8 File Offset: 0x000447D8
		public static void AddBan(int plr)
		{
			RemoteAddress remoteAddress = Netplay.Clients[plr].Socket.GetRemoteAddress();
			using (StreamWriter streamWriter = new StreamWriter(Netplay.BanFilePath, true))
			{
				streamWriter.WriteLine("//" + Main.player[plr].name);
				streamWriter.WriteLine(remoteAddress.GetIdentifier());
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00046648 File Offset: 0x00044848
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

		// Token: 0x060003DC RID: 988 RVA: 0x000466BC File Offset: 0x000448BC
		private static void OpenPort(int port)
		{
			if (Main.dedServ)
			{
				UPNPUtility.OpenPort(port);
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x000466CB File Offset: 0x000448CB
		private static void ClosePort(int port)
		{
			if (Main.dedServ)
			{
				UPNPUtility.ClosePort();
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000B7AA File Offset: 0x000099AA
		private static void ServerFullWriteCallBack(object state)
		{
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000466D9 File Offset: 0x000448D9
		private static void OnConnectionAccepted(ISocket client)
		{
			Netplay._pendingConnections.Enqueue(client);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000466E8 File Offset: 0x000448E8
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

		// Token: 0x060003E1 RID: 993 RVA: 0x00046778 File Offset: 0x00044978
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

		// Token: 0x060003E2 RID: 994 RVA: 0x00046852 File Offset: 0x00044A52
		public static void OnConnectedToSocialServer(ISocket client)
		{
			Netplay.StartSocialClient(client);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0004685C File Offset: 0x00044A5C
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

		// Token: 0x060003E4 RID: 996 RVA: 0x000468BB File Offset: 0x00044ABB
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

		// Token: 0x060003E5 RID: 997 RVA: 0x000468F4 File Offset: 0x00044AF4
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

		// Token: 0x060003E6 RID: 998 RVA: 0x00046A38 File Offset: 0x00044C38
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

		// Token: 0x060003E7 RID: 999 RVA: 0x00046A90 File Offset: 0x00044C90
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

		// Token: 0x060003E8 RID: 1000 RVA: 0x00046B2C File Offset: 0x00044D2C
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

		// Token: 0x060003E9 RID: 1001 RVA: 0x00046B69 File Offset: 0x00044D69
		public static bool DoesPlayerSlotCountAsAHost(int plr)
		{
			return Netplay.Clients[plr].State == 10 && Netplay.Clients[plr].Socket.GetRemoteAddress().IsLocalHost();
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00046B93 File Offset: 0x00044D93
		private static void UpdateClientInMainThread()
		{
			if (Main.netMode == 1 && Netplay.Connection.IsActive)
			{
				NetMessage.CheckBytes(256);
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00046BB4 File Offset: 0x00044DB4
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

		// Token: 0x060003EC RID: 1004 RVA: 0x00046C6C File Offset: 0x00044E6C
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

		// Token: 0x060003ED RID: 1005 RVA: 0x00046E90 File Offset: 0x00045090
		public static void DeleteDedicatedServer(int recentServer)
		{
			for (int i = recentServer; i < Main.maxMP - 1; i++)
			{
				Main.RecentServer[i] = Main.RecentServer[i + 1];
			}
			Main.RecentServer[Main.maxMP - 1].World = "";
			Main.SaveRecent();
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00046EE8 File Offset: 0x000450E8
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

		// Token: 0x060003EF RID: 1007 RVA: 0x00046F88 File Offset: 0x00045188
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

		// Token: 0x060003F0 RID: 1008 RVA: 0x00046FD4 File Offset: 0x000451D4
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

		// Token: 0x060003F1 RID: 1009 RVA: 0x0004702C File Offset: 0x0004522C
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

		// Token: 0x060003F2 RID: 1010 RVA: 0x000470E8 File Offset: 0x000452E8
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

		// Token: 0x060003F3 RID: 1011 RVA: 0x0004713C File Offset: 0x0004533C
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

		// Token: 0x060003F4 RID: 1012 RVA: 0x000471F0 File Offset: 0x000453F0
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

		// Token: 0x060003F5 RID: 1013 RVA: 0x000472E8 File Offset: 0x000454E8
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

		// Token: 0x060003F6 RID: 1014 RVA: 0x00047860 File Offset: 0x00045A60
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

		// Token: 0x060003F7 RID: 1015 RVA: 0x0004788E File Offset: 0x00045A8E
		public static void StartSocialClient(ISocket socket)
		{
			Netplay.CleanupClientThreads();
			Thread thread = new Thread(new ParameterizedThreadStart(Netplay.SocialClientLoop));
			thread.Name = "Social Client Thread";
			thread.IsBackground = true;
			Netplay.AttachClientThread(thread);
			thread.Start(socket);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x000478C4 File Offset: 0x00045AC4
		public static bool LooksLikeSessionId(string id)
		{
			return !string.IsNullOrEmpty(id) && id.Length == 9 && id[4] == '-';
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000478E8 File Offset: 0x00045AE8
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

		// Token: 0x060003FA RID: 1018 RVA: 0x0004794C File Offset: 0x00045B4C
		private static void AttachClientThread(Thread thread)
		{
			Netplay.clientThreads.Add(thread);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0004795C File Offset: 0x00045B5C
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

		// Token: 0x060003FC RID: 1020 RVA: 0x00047A5C File Offset: 0x00045C5C
		public static bool SetRemoteIP(string remoteAddress)
		{
			return Netplay.SetRemoteIPOld(remoteAddress);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00047A64 File Offset: 0x00045C64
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

		// Token: 0x060003FE RID: 1022 RVA: 0x00047AE4 File Offset: 0x00045CE4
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

		// Token: 0x060003FF RID: 1023 RVA: 0x00047B70 File Offset: 0x00045D70
		public static void InvalidateAllOngoingIPSetAttempts()
		{
			Netplay._currentRequestId++;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00047B7E File Offset: 0x00045D7E
		private static bool AcceptedFamilyType(AddressFamily family)
		{
			return family == AddressFamily.InterNetwork;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00047B88 File Offset: 0x00045D88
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

		// Token: 0x06000402 RID: 1026 RVA: 0x00047C14 File Offset: 0x00045E14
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

		// Token: 0x06000403 RID: 1027 RVA: 0x00047C8A File Offset: 0x00045E8A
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

		// Token: 0x06000404 RID: 1028 RVA: 0x00047CA4 File Offset: 0x00045EA4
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

		// Token: 0x06000405 RID: 1029 RVA: 0x00047CE7 File Offset: 0x00045EE7
		public static int GetSectionX(int x)
		{
			return x / 200;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00047CF0 File Offset: 0x00045EF0
		public static int GetSectionY(int y)
		{
			return y / 150;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00047CFC File Offset: 0x00045EFC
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

		// Token: 0x06000408 RID: 1032
		[DllImport("libc", SetLastError = true)]
		private static extern int setsockopt(IntPtr socket, int level, int optname, string optval, uint optlen);

		// Token: 0x06000409 RID: 1033
		[DllImport("libc", SetLastError = true)]
		private static extern int setsockopt(IntPtr socket, int level, int optname, ref uint optval, uint optlen);

		// Token: 0x0600040A RID: 1034
		[DllImport("libc")]
		private static extern uint if_nametoindex(string ifname);

		// Token: 0x0600040B RID: 1035 RVA: 0x00047FD0 File Offset: 0x000461D0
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

		// Token: 0x0600040C RID: 1036 RVA: 0x00048061 File Offset: 0x00046261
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

		// Token: 0x0600040D RID: 1037 RVA: 0x0004809A File Offset: 0x0004629A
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

		// Token: 0x0400037D RID: 893
		public const int MaxConnections = 256;

		// Token: 0x0400037E RID: 894
		public const int NetBufferSize = 1024;

		// Token: 0x0400037F RID: 895
		public const int DefaultPort = 7777;

		// Token: 0x04000381 RID: 897
		public static string BanFilePath = "banlist.txt";

		// Token: 0x04000382 RID: 898
		public static string ServerPassword = "";

		// Token: 0x04000383 RID: 899
		public static RemoteClient[] Clients = new RemoteClient[256];

		// Token: 0x04000384 RID: 900
		public static RemoteServer Connection = new RemoteServer();

		// Token: 0x04000385 RID: 901
		private static IPAddress _serverIP;

		// Token: 0x04000386 RID: 902
		public static string ServerIPText = "";

		// Token: 0x04000387 RID: 903
		public static bool IsHostAndPlay;

		// Token: 0x04000388 RID: 904
		public static string HostToken;

		// Token: 0x04000389 RID: 905
		public static ISocket TcpListener;

		// Token: 0x0400038A RID: 906
		public static ISocket GNSListener;

		// Token: 0x0400038B RID: 907
		private static readonly ConcurrentQueue<ISocket> _pendingConnections = new ConcurrentQueue<ISocket>();

		// Token: 0x0400038C RID: 908
		public static int ListenPort = 7777;

		// Token: 0x0400038D RID: 909
		public static bool IsListening = true;

		// Token: 0x0400038E RID: 910
		public static bool UseUPNP = true;

		// Token: 0x0400038F RID: 911
		public static bool UseGNS = true;

		// Token: 0x04000390 RID: 912
		public static bool SaveOnServerExit = true;

		// Token: 0x04000391 RID: 913
		public static volatile bool Disconnect;

		// Token: 0x04000392 RID: 914
		public static volatile bool ClientLoopThreadRunning;

		// Token: 0x04000393 RID: 915
		public static bool SpamCheck = false;

		// Token: 0x04000394 RID: 916
		public static bool HasFullyConnectedClients;

		// Token: 0x04000395 RID: 917
		private static Thread _serverThread;

		// Token: 0x04000396 RID: 918
		public static MessageBuffer fullBuffer = new MessageBuffer();

		// Token: 0x04000397 RID: 919
		private static RemoteAddress DirectConnectionAddress;

		// Token: 0x04000398 RID: 920
		private static ISocket DirectTCPSocket;

		// Token: 0x04000399 RID: 921
		private static ISocket DirectUDPSocket;

		// Token: 0x0400039A RID: 922
		private static volatile Netplay.DirectConnectionMode DirectMode;

		// Token: 0x0400039B RID: 923
		private static object DirectModeWriteLock = new object();

		// Token: 0x0400039C RID: 924
		private static List<Thread> clientThreads = new List<Thread>();

		// Token: 0x0400039D RID: 925
		private static int _currentRequestId;

		// Token: 0x0400039E RID: 926
		private static long swTicksLast;

		// Token: 0x0400039F RID: 927
		private static UdpClient BroadcastClient = null;

		// Token: 0x040003A0 RID: 928
		public static string HostingName;

		// Token: 0x040003A1 RID: 929
		private static Thread broadcastThread = null;

		// Token: 0x02000062 RID: 98
		public struct RecentServerInformation
		{
			// Token: 0x040003A2 RID: 930
			public string IP;

			// Token: 0x040003A3 RID: 931
			public int Port;

			// Token: 0x040003A4 RID: 932
			public string World;

			// Token: 0x040003A5 RID: 933
			public short GameMode;

			// Token: 0x040003A6 RID: 934
			public bool HardMode;

			// Token: 0x040003A7 RID: 935
			public bool Crimson;

			// Token: 0x040003A8 RID: 936
			public int SizeX;

			// Token: 0x040003A9 RID: 937
			public bool Favorite;

			// Token: 0x040003AA RID: 938
			public string Password;

			// Token: 0x040003AB RID: 939
			public bool SkyWorldSeed;
		}

		// Token: 0x02000063 RID: 99
		private enum DirectConnectionMode
		{
			// Token: 0x040003AD RID: 941
			None,
			// Token: 0x040003AE RID: 942
			TCP,
			// Token: 0x040003AF RID: 943
			UDP
		}

		// Token: 0x02000064 RID: 100
		private class SetRemoteIPRequestInfo
		{
			// Token: 0x040003B0 RID: 944
			public int RequestId;

			// Token: 0x040003B1 RID: 945
			public Action SuccessCallback;

			// Token: 0x040003B2 RID: 946
			public string RemoteAddress;
		}
	}
}
