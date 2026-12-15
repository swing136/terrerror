using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Achievements;
using Terraria.GameInput;
using Terraria.Social;
using Terraria.Social.Base;

namespace Terraria.UI
{
	// Token: 0x0200027B RID: 635
	public class InGameNotificationsTracker
	{
		// Token: 0x0600210D RID: 8461 RVA: 0x005394CC File Offset: 0x005376CC
		public static void Initialize()
		{
			Main.Achievements.OnAchievementCompleted += InGameNotificationsTracker.AddCompleted;
			SocialAPI.JoinRequests.OnRequestAdded += InGameNotificationsTracker.JoinRequests_OnRequestAdded;
			SocialAPI.JoinRequests.OnRequestRemoved += InGameNotificationsTracker.JoinRequests_OnRequestRemoved;
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x0053951B File Offset: 0x0053771B
		private static void JoinRequests_OnRequestAdded(UserJoinToServerRequest request)
		{
			InGameNotificationsTracker.AddJoinRequest(request);
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x00539524 File Offset: 0x00537724
		private static void JoinRequests_OnRequestRemoved(UserJoinToServerRequest request)
		{
			for (int i = InGameNotificationsTracker._notifications.Count - 1; i >= 0; i--)
			{
				if (InGameNotificationsTracker._notifications[i].CreationObject == request)
				{
					InGameNotificationsTracker._notifications.RemoveAt(i);
				}
			}
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x00539568 File Offset: 0x00537768
		public static void DrawInGame(SpriteBatch sb)
		{
			float num = (float)(Main.screenHeight - 40);
			if (PlayerInput.UsingGamepad)
			{
				num -= 25f;
			}
			Vector2 vector = new Vector2((float)(Main.screenWidth / 2), num);
			foreach (IInGameNotification inGameNotification in InGameNotificationsTracker._notifications)
			{
				inGameNotification.DrawInGame(sb, vector);
				inGameNotification.PushAnchor(ref vector);
				if (vector.Y < -100f)
				{
					break;
				}
			}
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x005395FC File Offset: 0x005377FC
		public static void DrawInIngameOptions(SpriteBatch spriteBatch, Rectangle area, ref int gamepadPointIdLocalIndexToUse)
		{
			int num = 4;
			int num2 = area.Height / 5 - num;
			Rectangle area2 = new Rectangle(area.X, area.Y, area.Width - 6, num2);
			int num3 = 0;
			foreach (IInGameNotification inGameNotification in InGameNotificationsTracker._notifications)
			{
				inGameNotification.DrawInNotificationsArea(spriteBatch, area2, ref gamepadPointIdLocalIndexToUse);
				area2.Y += num2 + num;
				num3++;
				if (num3 >= 5)
				{
					break;
				}
			}
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x00539694 File Offset: 0x00537894
		public static void AddCompleted(Achievement achievement)
		{
			if (Main.netMode == 2)
			{
				return;
			}
			InGameNotificationsTracker._notifications.Add(new InGamePopups.AchievementUnlockedPopup(achievement));
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x005396AF File Offset: 0x005378AF
		public static void AddJoinRequest(UserJoinToServerRequest request)
		{
			if (Main.netMode == 2)
			{
				return;
			}
			InGameNotificationsTracker._notifications.Add(new InGamePopups.PlayerWantsToJoinGamePopup(request));
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x005396CA File Offset: 0x005378CA
		public static void Clear()
		{
			InGameNotificationsTracker._notifications.Clear();
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x005396D8 File Offset: 0x005378D8
		public static void Update()
		{
			for (int i = 0; i < InGameNotificationsTracker._notifications.Count; i++)
			{
				InGameNotificationsTracker._notifications[i].Update();
				if (InGameNotificationsTracker._notifications[i].ShouldBeRemoved)
				{
					InGameNotificationsTracker._notifications.Remove(InGameNotificationsTracker._notifications[i]);
					i--;
				}
			}
		}

		// Token: 0x04001A82 RID: 6786
		private static List<IInGameNotification> _notifications = new List<IInGameNotification>();
	}
}
