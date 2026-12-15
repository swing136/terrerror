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
	// Token: 0x020001E3 RID: 483
	public class InGameNotificationsTracker
	{
		// Token: 0x06001C4A RID: 7242 RVA: 0x0050E8B8 File Offset: 0x0050CAB8
		public static void Initialize()
		{
			Main.Achievements.OnAchievementCompleted += InGameNotificationsTracker.AddCompleted;
			SocialAPI.JoinRequests.OnRequestAdded += InGameNotificationsTracker.JoinRequests_OnRequestAdded;
			SocialAPI.JoinRequests.OnRequestRemoved += InGameNotificationsTracker.JoinRequests_OnRequestRemoved;
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x0050E907 File Offset: 0x0050CB07
		private static void JoinRequests_OnRequestAdded(UserJoinToServerRequest request)
		{
			InGameNotificationsTracker.AddJoinRequest(request);
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x0050E910 File Offset: 0x0050CB10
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

		// Token: 0x06001C4D RID: 7245 RVA: 0x0050E954 File Offset: 0x0050CB54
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

		// Token: 0x06001C4E RID: 7246 RVA: 0x0050E9E8 File Offset: 0x0050CBE8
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

		// Token: 0x06001C4F RID: 7247 RVA: 0x0050EA80 File Offset: 0x0050CC80
		public static void AddCompleted(Achievement achievement)
		{
			if (Main.netMode == 2)
			{
				return;
			}
			InGameNotificationsTracker._notifications.Add(new InGamePopups.AchievementUnlockedPopup(achievement));
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x0050EA9B File Offset: 0x0050CC9B
		public static void AddJoinRequest(UserJoinToServerRequest request)
		{
			if (Main.netMode == 2)
			{
				return;
			}
			InGameNotificationsTracker._notifications.Add(new InGamePopups.PlayerWantsToJoinGamePopup(request));
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x0050EAB6 File Offset: 0x0050CCB6
		public static void Clear()
		{
			InGameNotificationsTracker._notifications.Clear();
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x0050EAC4 File Offset: 0x0050CCC4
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

		// Token: 0x0400177E RID: 6014
		private static List<IInGameNotification> _notifications = new List<IInGameNotification>();
	}
}
