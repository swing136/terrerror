using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent.NetModules;
using Terraria.GameContent.UI.Chat;
using Terraria.Localization;
using Terraria.Net;

namespace Terraria.Chat
{
	// Token: 0x02000B06 RID: 2822
	public static class ChatHelper
	{
		// Token: 0x060051C9 RID: 20937 RVA: 0x006F949C File Offset: 0x006F769C
		public static void DisplayMessageOnClient(NetworkText text, Color color, int playerId)
		{
			if (Main.dedServ)
			{
				NetPacket packet = NetTextModule.SerializeServerMessage(text, color, byte.MaxValue);
				NetManager.Instance.SendToClient(packet, playerId);
				return;
			}
			ChatHelper.DisplayMessage(text, color, byte.MaxValue);
		}

		// Token: 0x060051CA RID: 20938 RVA: 0x006F94D6 File Offset: 0x006F76D6
		public static void SendChatMessageToClient(NetworkText text, Color color, int playerId)
		{
			ChatHelper.SendChatMessageToClientAs(byte.MaxValue, text, color, playerId);
		}

		// Token: 0x060051CB RID: 20939 RVA: 0x006F94E8 File Offset: 0x006F76E8
		public static void SendChatMessageToClientAs(byte messageAuthor, NetworkText text, Color color, int playerId)
		{
			if (Main.dedServ)
			{
				NetPacket packet = NetTextModule.SerializeServerMessage(text, color, messageAuthor);
				NetManager.Instance.SendToClient(packet, playerId);
			}
			if (playerId == Main.myPlayer)
			{
				ChatHelper.DisplayMessage(text, color, messageAuthor);
			}
		}

		// Token: 0x060051CC RID: 20940 RVA: 0x006F9521 File Offset: 0x006F7721
		public static void BroadcastChatMessage(NetworkText text, Color color, int excludedPlayer = -1)
		{
			ChatHelper.BroadcastChatMessageAs(byte.MaxValue, text, color, excludedPlayer);
		}

		// Token: 0x060051CD RID: 20941 RVA: 0x006F9530 File Offset: 0x006F7730
		public static void BroadcastChatMessageAs(byte messageAuthor, NetworkText text, Color color, int excludedPlayer = -1)
		{
			if (Main.netMode == 1)
			{
				return;
			}
			if (Main.dedServ)
			{
				NetPacket packet = NetTextModule.SerializeServerMessage(text, color, messageAuthor);
				NetManager.Instance.Broadcast(packet, new NetManager.BroadcastCondition(ChatHelper.OnlySendToPlayersWhoAreLoggedIn), excludedPlayer);
				return;
			}
			if (excludedPlayer != Main.myPlayer)
			{
				ChatHelper.DisplayMessage(text, color, messageAuthor);
			}
		}

		// Token: 0x060051CE RID: 20942 RVA: 0x006F957F File Offset: 0x006F777F
		public static bool OnlySendToPlayersWhoAreLoggedIn(int clientIndex)
		{
			return Netplay.Clients[clientIndex].State == 10;
		}

		// Token: 0x060051CF RID: 20943 RVA: 0x006F9594 File Offset: 0x006F7794
		public static void SendChatMessageFromClient(ChatMessage message)
		{
			if (!message.IsConsumed)
			{
				NetPacket packet = NetTextModule.SerializeClientMessage(message);
				NetManager.Instance.SendToServer(packet);
			}
		}

		// Token: 0x060051D0 RID: 20944 RVA: 0x006F95BC File Offset: 0x006F77BC
		public static void DisplayMessage(NetworkText text, Color color, byte messageAuthor)
		{
			string text2 = text.ToString();
			if (messageAuthor < 255)
			{
				Main.player[(int)messageAuthor].chatOverhead.NewMessage(text2, Main.PlayerOverheadChatMessageDisplayTime);
				Main.player[(int)messageAuthor].chatOverhead.color = color;
				text2 = NameTagHandler.GenerateTag(Main.player[(int)messageAuthor].name) + " " + text2;
			}
			if (ChatHelper.ShouldCacheMessage())
			{
				ChatHelper.CacheMessage(text2, color);
				return;
			}
			Main.NewTextMultiline(text2, false, color, -1);
		}

		// Token: 0x060051D1 RID: 20945 RVA: 0x006F9636 File Offset: 0x006F7836
		private static void CacheMessage(string message, Color color)
		{
			ChatHelper._cachedMessages.Add(new Tuple<string, Color>(message, color));
		}

		// Token: 0x060051D2 RID: 20946 RVA: 0x006F964C File Offset: 0x006F784C
		public static void ShowCachedMessages()
		{
			List<Tuple<string, Color>> cachedMessages = ChatHelper._cachedMessages;
			lock (cachedMessages)
			{
				foreach (Tuple<string, Color> tuple in ChatHelper._cachedMessages)
				{
					Main.NewTextMultiline(tuple.Item1, false, tuple.Item2, -1);
				}
			}
		}

		// Token: 0x060051D3 RID: 20947 RVA: 0x006F96D0 File Offset: 0x006F78D0
		public static void ClearDelayedMessagesCache()
		{
			ChatHelper._cachedMessages.Clear();
		}

		// Token: 0x060051D4 RID: 20948 RVA: 0x006F96DC File Offset: 0x006F78DC
		private static bool ShouldCacheMessage()
		{
			return Main.netMode == 1 && Main.gameMenu;
		}

		// Token: 0x040078D5 RID: 30933
		private static List<Tuple<string, Color>> _cachedMessages = new List<Tuple<string, Color>>();
	}
}
