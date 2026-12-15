using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Threading;
using Microsoft.Xna.Framework.Graphics;
using Steamworks;
using Terraria;
using Terraria.Social;
using Terraria.Utilities;

// Token: 0x02000011 RID: 17
public static class ServerAutoFinder
{
	// Token: 0x0600004D RID: 77 RVA: 0x00002F0C File Offset: 0x0000110C
	private static void BroadcastRecieveThread()
	{
		ServerAutoFinder.TempResults.Clear();
		Thread.Sleep(1000);
		ServerAutoFinder.Stage = ServerAutoFinder.ServerAutoFinderStage.SettingUp;
		for (;;)
		{
			try
			{
				ServerAutoFinder.broadcastClient = new UdpClient(AddressFamily.InterNetwork);
				ServerAutoFinder.broadcastClient.ExclusiveAddressUse = false;
				ServerAutoFinder.broadcastClient.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
				ServerAutoFinder.broadcastClient.Client.Bind(new IPEndPoint(IPAddress.Any, ServerAutoFinder.BroadcastPort));
			}
			catch (SocketException exception)
			{
				CrashWatcher.ReportNetworkException(exception);
				Thread.Sleep(5000);
				continue;
			}
			catch (SecurityException exception2)
			{
				CrashWatcher.ReportNetworkException(exception2);
				Thread.Sleep(5000);
				continue;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			break;
		}
		ServerAutoFinder.Stage = ServerAutoFinder.ServerAutoFinderStage.Searching;
		for (;;)
		{
			IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
			byte[] buffer = null;
			try
			{
				buffer = ServerAutoFinder.broadcastClient.Receive(ref ipendPoint);
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
			using (MemoryStream memoryStream = new MemoryStream(buffer))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					try
					{
						if (binaryReader.ReadInt32() == 1010)
						{
							IPAddress address = ipendPoint.Address;
							int num = binaryReader.ReadInt32();
							string text = binaryReader.ReadString();
							string text2 = binaryReader.ReadString();
							ushort worldXSize = binaryReader.ReadUInt16();
							bool flag = binaryReader.ReadBoolean();
							int num2 = binaryReader.ReadInt32();
							byte maxPlayers = binaryReader.ReadByte();
							byte numberOfPlayers = binaryReader.ReadByte();
							text2 = address.ToString();
							bool hardMode = false;
							if (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
							{
								hardMode = binaryReader.ReadBoolean();
							}
							bool skyWorld = false;
							if (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
							{
								skyWorld = binaryReader.ReadBoolean();
							}
							List<ServerAutoFinder.SearchServerResult> tempResults = ServerAutoFinder.TempResults;
							lock (tempResults)
							{
								bool flag3 = false;
								for (int i = 0; i < ServerAutoFinder.TempResults.Count; i++)
								{
									if (ServerAutoFinder.TempResults[i].ServerAddress.Equals(address) && ServerAutoFinder.TempResults[i].ServerPort == num)
									{
										ServerAutoFinder.TempResults[i].LastRecieved = DateTime.Now;
										ServerAutoFinder.TempResults[i].NumberOfPlayers = (int)numberOfPlayers;
										ServerAutoFinder.TempResults[i].MaxPlayers = (int)maxPlayers;
										flag3 = true;
										break;
									}
									if (ServerAutoFinder.TempResults[i].ServerPort == num && ServerAutoFinder.TempResults[i].HostName == text2 && ServerAutoFinder.TempResults[i].WorldName == text)
									{
										flag3 = true;
										break;
									}
								}
								if (!flag3)
								{
									ServerAutoFinder.SearchServerResult searchServerResult = new ServerAutoFinder.SearchServerResult();
									searchServerResult.WorldName = text;
									searchServerResult.ServerAddress = address;
									searchServerResult.ServerPort = num;
									searchServerResult.LastRecieved = DateTime.Now;
									searchServerResult.WorldXSize = worldXSize;
									searchServerResult.HostName = text2;
									searchServerResult.MaxPlayers = (int)maxPlayers;
									searchServerResult.NumberOfPlayers = (int)numberOfPlayers;
									searchServerResult.Corruption = !flag;
									searchServerResult.GameMode = (short)num2;
									searchServerResult.HardMode = hardMode;
									searchServerResult.Crossplay = true;
									searchServerResult.SkyWorld = skyWorld;
									ServerAutoFinder.TempResults.Add(searchServerResult);
								}
							}
						}
					}
					catch (Exception exception3)
					{
						CrashWatcher.ReportNetworkException(exception3);
					}
				}
			}
		}
	}

	// Token: 0x0600004E RID: 78 RVA: 0x000032F8 File Offset: 0x000014F8
	public static void UpdateResults()
	{
		DateTime now = DateTime.Now;
		if ((now - ServerAutoFinder.LastListUpdate).TotalSeconds > 0.5)
		{
			ServerAutoFinder.LastListUpdate = now;
			List<ServerAutoFinder.SearchServerResult> obj = ServerAutoFinder.TempResults;
			lock (obj)
			{
				ServerAutoFinder.Results.Clear();
				for (int i = 0; i < ServerAutoFinder.TempResults.Count; i++)
				{
					ServerAutoFinder.SearchServerResult searchServerResult = ServerAutoFinder.TempResults[i];
					if ((DateTime.Now - searchServerResult.LastRecieved).TotalSeconds > 10.0)
					{
						ServerAutoFinder.TempResults.RemoveAt(i);
						i--;
					}
					else
					{
						ServerAutoFinder.SearchServerResult searchServerResult2 = new ServerAutoFinder.SearchServerResult();
						searchServerResult2.WorldName = searchServerResult.WorldName;
						searchServerResult2.LastRecieved = searchServerResult.LastRecieved;
						searchServerResult2.ServerAddress = searchServerResult.ServerAddress;
						searchServerResult2.ServerPort = searchServerResult.ServerPort;
						searchServerResult2.HostName = searchServerResult.HostName;
						searchServerResult2.MaxPlayers = searchServerResult.MaxPlayers;
						searchServerResult2.NumberOfPlayers = searchServerResult.NumberOfPlayers;
						searchServerResult2.Corruption = searchServerResult.Corruption;
						searchServerResult2.GameMode = searchServerResult.GameMode;
						searchServerResult2.HardMode = searchServerResult.HardMode;
						searchServerResult2.WorldXSize = searchServerResult.WorldXSize;
						searchServerResult2.Crossplay = searchServerResult.Crossplay;
						searchServerResult2.FriendsPlayingCount = searchServerResult.FriendsPlayingCount;
						Array.Copy(searchServerResult.FriendsPlaying, searchServerResult2.FriendsPlaying, searchServerResult2.FriendsPlayingCount);
						ServerAutoFinder.Results.Add(searchServerResult2);
					}
				}
			}
			ServerAutoFinder.DisplayFriendResults.Clear();
			obj = ServerAutoFinder.FriendResults;
			lock (obj)
			{
				ServerAutoFinder.DisplayFriendResults.AddRange(ServerAutoFinder.FriendResults);
			}
		}
	}

	// Token: 0x0600004F RID: 79 RVA: 0x0000350C File Offset: 0x0000170C
	public static ServerAutoFinder.FriendInformation GetFriendData(CSteamID friendId)
	{
		ServerAutoFinder.FriendInformation friendInformation;
		if (!ServerAutoFinder.friendInformation.TryGetValue(friendId, out friendInformation))
		{
			friendInformation = new ServerAutoFinder.FriendInformation();
			friendInformation.FriendId = friendId;
			friendInformation.Name = SteamFriends.GetFriendPersonaName(friendId);
			friendInformation.Image = null;
			int mediumFriendAvatar = SteamFriends.GetMediumFriendAvatar(friendId);
			uint num;
			uint num2;
			if (SteamUtils.GetImageSize(mediumFriendAvatar, ref num, ref num2))
			{
				byte[] array = new byte[num * num2 * 4U];
				if (SteamUtils.GetImageRGBA(mediumFriendAvatar, array, (int)(num * num2 * 4U)))
				{
					friendInformation.Image = new Texture2D(Main.instance.GraphicsDevice, (int)num, (int)num2);
					friendInformation.Image.SetData<byte>(array);
				}
			}
			ServerAutoFinder.friendInformation[friendId] = friendInformation;
		}
		return friendInformation;
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000035A8 File Offset: 0x000017A8
	private static CSteamID[] GetSteamFriends()
	{
		int friendCount = SteamFriends.GetFriendCount(65535);
		if (friendCount > 0)
		{
			CSteamID[] array = new CSteamID[friendCount];
			for (int i = 0; i < friendCount; i++)
			{
				CSteamID friendByIndex = SteamFriends.GetFriendByIndex(i, 65535);
				ServerAutoFinder.GetFriendData(friendByIndex);
				array[i] = friendByIndex;
			}
			return array;
		}
		return null;
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000035F8 File Offset: 0x000017F8
	public static ServerAutoFinder.SearchServerResult[] FindUserSessions(CSteamID[] users)
	{
		if (users != null && users.Length != 0)
		{
			ServerAutoFinder.sessions.Clear();
			ServerAutoFinder.sessionPending.Clear();
			ServerAutoFinder.opCompleteEvent.Reset();
			Interlocked.Exchange(ref ServerAutoFinder.sessionsRemaining, users.Length);
			CGameID cgameID;
			cgameID..ctor((AppId_t)105600U);
			foreach (CSteamID csteamID in users)
			{
				bool flag = false;
				FriendGameInfo_t friendGameInfo_t;
				if (SteamFriends.GetFriendGamePlayed(csteamID, ref friendGameInfo_t) && friendGameInfo_t.m_gameID == cgameID && friendGameInfo_t.m_steamIDLobby.IsValid())
				{
					ServerAutoFinder.SearchServerResult searchServerResult;
					if (ServerAutoFinder.sessions.TryGetValue(friendGameInfo_t.m_steamIDLobby.m_SteamID, out searchServerResult))
					{
						if (searchServerResult.FriendsPlayingCount < searchServerResult.FriendsPlaying.Length)
						{
							searchServerResult.FriendsPlaying[searchServerResult.FriendsPlayingCount] = csteamID;
							searchServerResult.FriendsPlayingCount++;
						}
					}
					else
					{
						searchServerResult = new ServerAutoFinder.SearchServerResult();
						searchServerResult.SourceSession = friendGameInfo_t.m_steamIDLobby.m_SteamID;
						searchServerResult.FriendsPlaying[0] = csteamID;
						searchServerResult.FriendsPlayingCount = 1;
						ServerAutoFinder.sessions[friendGameInfo_t.m_steamIDLobby.m_SteamID] = searchServerResult;
						ServerAutoFinder.sessionPending[friendGameInfo_t.m_steamIDLobby.m_SteamID] = searchServerResult;
						if (SteamMatchmaking.RequestLobbyData(friendGameInfo_t.m_steamIDLobby))
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					ServerAutoFinder.DecrementSessionsLeft();
				}
			}
			ServerAutoFinder.opCompleteEvent.WaitOne();
			List<ServerAutoFinder.SearchServerResult> list = new List<ServerAutoFinder.SearchServerResult>();
			foreach (KeyValuePair<ulong, ServerAutoFinder.SearchServerResult> keyValuePair in ServerAutoFinder.sessions)
			{
				if (keyValuePair.Value.NumberOfPlayers != 0)
				{
					list.Add(keyValuePair.Value);
				}
			}
			return list.ToArray();
		}
		return null;
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000037E8 File Offset: 0x000019E8
	private static void OnLobbyDataUpdate(LobbyDataUpdate_t lobbyData)
	{
		ServerAutoFinder.SearchServerResult searchServerResult;
		if (ServerAutoFinder.sessionPending.TryGetValue(lobbyData.m_ulSteamIDLobby, out searchServerResult))
		{
			if (lobbyData.m_bSuccess != 0)
			{
				CSteamID csteamID;
				csteamID..ctor(lobbyData.m_ulSteamIDLobby);
				bool flag;
				bool.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "InviteOnly"), out flag);
				if (!flag)
				{
					int.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "NumberOfPlayers"), out searchServerResult.NumberOfPlayers);
					int.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "serverPort"), out searchServerResult.ServerPort);
					searchServerResult.HostName = SteamMatchmaking.GetLobbyData(csteamID, "HostName");
					searchServerResult.WorldName = SteamMatchmaking.GetLobbyData(csteamID, "WorldName");
					ushort.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "WorldXSize"), out searchServerResult.WorldXSize);
					int.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "MaxPlayers"), out searchServerResult.MaxPlayers);
					short.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "GameMode"), out searchServerResult.GameMode);
					bool.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "Corruption"), out searchServerResult.Corruption);
					bool.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "HardMode"), out searchServerResult.HardMode);
					bool.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "Crossplay"), out searchServerResult.Crossplay);
					bool.TryParse(SteamMatchmaking.GetLobbyData(csteamID, "Skyworld"), out searchServerResult.SkyWorld);
				}
				else
				{
					searchServerResult.NumberOfPlayers = 0;
				}
			}
			ServerAutoFinder.sessionPending.TryRemove(lobbyData.m_ulSteamIDLobby, out searchServerResult);
			ServerAutoFinder.DecrementSessionsLeft();
		}
	}

	// Token: 0x06000053 RID: 83 RVA: 0x0000394F File Offset: 0x00001B4F
	private static void DecrementSessionsLeft()
	{
		if (Interlocked.Decrement(ref ServerAutoFinder.sessionsRemaining) == 0)
		{
			ServerAutoFinder.opCompleteEvent.Set();
		}
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00003968 File Offset: 0x00001B68
	private static void LookForFriendPlatformGames()
	{
		for (;;)
		{
			ServerAutoFinder.SearchServerResult[] array = ServerAutoFinder.FindUserSessions(ServerAutoFinder.GetSteamFriends());
			List<ServerAutoFinder.SearchServerResult> friendResults = ServerAutoFinder.FriendResults;
			lock (friendResults)
			{
				ServerAutoFinder.FriendResults.Clear();
				if (array != null)
				{
					ServerAutoFinder.FriendResults.AddRange(array);
				}
			}
			Thread.Sleep(5000);
		}
	}

	// Token: 0x06000055 RID: 85 RVA: 0x000039D0 File Offset: 0x00001BD0
	public static void StartSearching()
	{
		if (ServerAutoFinder.m_LobbyDataUpdate == null)
		{
			ServerAutoFinder.m_LobbyDataUpdate = Callback<LobbyDataUpdate_t>.Create(new Callback<LobbyDataUpdate_t>.DispatchDelegate(ServerAutoFinder.OnLobbyDataUpdate));
		}
		if (ServerAutoFinder.broadcastThread != null)
		{
			ServerAutoFinder.StopSearching();
		}
		ServerAutoFinder.Stage = ServerAutoFinder.ServerAutoFinderStage.Initial;
		ServerAutoFinder.broadcastThread = new Thread(new ThreadStart(ServerAutoFinder.BroadcastRecieveThread));
		ServerAutoFinder.broadcastThread.IsBackground = true;
		ServerAutoFinder.broadcastThread.Start();
		if (SocialAPI.Mode == SocialMode.Steam)
		{
			ServerAutoFinder.friendThread = new Thread(new ThreadStart(ServerAutoFinder.LookForFriendPlatformGames));
			ServerAutoFinder.friendThread.IsBackground = true;
			ServerAutoFinder.friendThread.Start();
		}
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00003A6C File Offset: 0x00001C6C
	public static void StopSearching()
	{
		if (ServerAutoFinder.broadcastThread != null)
		{
			ServerAutoFinder.broadcastThread.Abort();
			ServerAutoFinder.broadcastThread = null;
			if (ServerAutoFinder.broadcastClient != null)
			{
				ServerAutoFinder.broadcastClient.Close();
				ServerAutoFinder.broadcastClient = null;
			}
		}
		if (ServerAutoFinder.friendThread != null)
		{
			ServerAutoFinder.friendThread.Abort();
			ServerAutoFinder.friendThread = null;
		}
		ServerAutoFinder.TempResults.Clear();
		ServerAutoFinder.Results.Clear();
		ServerAutoFinder.FriendResults.Clear();
		ServerAutoFinder.DisplayFriendResults.Clear();
	}

	// Token: 0x0400002A RID: 42
	public static readonly int BroadcastPort = 8888;

	// Token: 0x0400002B RID: 43
	public static ServerAutoFinder.ServerAutoFinderStage Stage = ServerAutoFinder.ServerAutoFinderStage.Initial;

	// Token: 0x0400002C RID: 44
	private static ConcurrentDictionary<CSteamID, ServerAutoFinder.FriendInformation> friendInformation = new ConcurrentDictionary<CSteamID, ServerAutoFinder.FriendInformation>();

	// Token: 0x0400002D RID: 45
	private static int sessionsRemaining = 0;

	// Token: 0x0400002E RID: 46
	private static ConcurrentDictionary<ulong, ServerAutoFinder.SearchServerResult> sessionPending = new ConcurrentDictionary<ulong, ServerAutoFinder.SearchServerResult>();

	// Token: 0x0400002F RID: 47
	private static ConcurrentDictionary<ulong, ServerAutoFinder.SearchServerResult> sessions = new ConcurrentDictionary<ulong, ServerAutoFinder.SearchServerResult>();

	// Token: 0x04000030 RID: 48
	private static AutoResetEvent opCompleteEvent = new AutoResetEvent(false);

	// Token: 0x04000031 RID: 49
	private static UdpClient broadcastClient = null;

	// Token: 0x04000032 RID: 50
	private static Thread broadcastThread = null;

	// Token: 0x04000033 RID: 51
	private static Thread friendThread = null;

	// Token: 0x04000034 RID: 52
	private static Callback<LobbyDataUpdate_t> m_LobbyDataUpdate;

	// Token: 0x04000035 RID: 53
	private static List<ServerAutoFinder.SearchServerResult> TempResults = new List<ServerAutoFinder.SearchServerResult>();

	// Token: 0x04000036 RID: 54
	private static List<ServerAutoFinder.SearchServerResult> FriendResults = new List<ServerAutoFinder.SearchServerResult>();

	// Token: 0x04000037 RID: 55
	private static DateTime LastListUpdate = new DateTime(0L);

	// Token: 0x04000038 RID: 56
	public static List<ServerAutoFinder.SearchServerResult> Results = new List<ServerAutoFinder.SearchServerResult>();

	// Token: 0x04000039 RID: 57
	public static List<ServerAutoFinder.SearchServerResult> DisplayFriendResults = new List<ServerAutoFinder.SearchServerResult>();

	// Token: 0x02000012 RID: 18
	public enum ServerAutoFinderStage
	{
		// Token: 0x0400003B RID: 59
		Initial,
		// Token: 0x0400003C RID: 60
		SettingUp,
		// Token: 0x0400003D RID: 61
		Searching
	}

	// Token: 0x02000013 RID: 19
	public class FriendInformation
	{
		// Token: 0x0400003E RID: 62
		public CSteamID FriendId;

		// Token: 0x0400003F RID: 63
		public string Name;

		// Token: 0x04000040 RID: 64
		public Texture2D Image;
	}

	// Token: 0x02000014 RID: 20
	public class SearchServerResult
	{
		// Token: 0x04000041 RID: 65
		public string WorldName;

		// Token: 0x04000042 RID: 66
		public IPAddress ServerAddress;

		// Token: 0x04000043 RID: 67
		public int ServerPort;

		// Token: 0x04000044 RID: 68
		public DateTime LastRecieved;

		// Token: 0x04000045 RID: 69
		public ushort WorldXSize;

		// Token: 0x04000046 RID: 70
		public int NumberOfPlayers;

		// Token: 0x04000047 RID: 71
		public int MaxPlayers;

		// Token: 0x04000048 RID: 72
		public short GameMode;

		// Token: 0x04000049 RID: 73
		public bool Corruption;

		// Token: 0x0400004A RID: 74
		public bool HardMode;

		// Token: 0x0400004B RID: 75
		public bool Crossplay;

		// Token: 0x0400004C RID: 76
		public bool SkyWorld;

		// Token: 0x0400004D RID: 77
		public string HostName;

		// Token: 0x0400004E RID: 78
		public ulong SourceSession;

		// Token: 0x0400004F RID: 79
		public readonly CSteamID[] FriendsPlaying = new CSteamID[4];

		// Token: 0x04000050 RID: 80
		public int FriendsPlayingCount;
	}
}
