using System;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent
{
	// Token: 0x02000515 RID: 1301
	public static class LucyAxeMessage
	{
		// Token: 0x06002FC8 RID: 12232 RVA: 0x005B6EEC File Offset: 0x005B50EC
		private static string GetCategoryName(LucyAxeMessage.MessageSource source)
		{
			switch (source)
			{
			default:
				return "LucyTheAxe_Idle";
			case LucyAxeMessage.MessageSource.Storage:
				return "LucyTheAxe_Storage";
			case LucyAxeMessage.MessageSource.ThrownAway:
				return "LucyTheAxe_ThrownAway";
			case LucyAxeMessage.MessageSource.PickedUp:
				return "LucyTheAxe_PickedUp";
			case LucyAxeMessage.MessageSource.ChoppedTree:
				return "LucyTheAxe_ChoppedTree";
			case LucyAxeMessage.MessageSource.ChoppedGemTree:
				return "LucyTheAxe_GemTree";
			case LucyAxeMessage.MessageSource.ChoppedCactus:
				return "LucyTheAxe_ChoppedCactus";
			}
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x005B6F44 File Offset: 0x005B5144
		public static void Initialize()
		{
			ItemSlot.OnItemTransferred += LucyAxeMessage.ItemSlot_OnItemTransferred;
			Player.Hooks.OnEnterWorld += LucyAxeMessage.Hooks_OnEnterWorld;
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x005B6F68 File Offset: 0x005B5168
		private static void Hooks_OnEnterWorld(Player player)
		{
			if (player == Main.LocalPlayer)
			{
				LucyAxeMessage.GiveIdleMessageCooldown();
			}
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x005B6F78 File Offset: 0x005B5178
		public static void UpdateMessageCooldowns()
		{
			for (int i = 0; i < LucyAxeMessage._messageCooldownsByType.Length; i++)
			{
				if (LucyAxeMessage._messageCooldownsByType[i] > 0)
				{
					LucyAxeMessage._messageCooldownsByType[i]--;
				}
			}
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x005B6FB4 File Offset: 0x005B51B4
		public static void TryPlayingIdleMessage()
		{
			LucyAxeMessage.MessageSource messageSource = LucyAxeMessage.MessageSource.Idle;
			if (LucyAxeMessage._messageCooldownsByType[(int)messageSource] > 0)
			{
				return;
			}
			Player localPlayer = Main.LocalPlayer;
			LucyAxeMessage.Create(messageSource, localPlayer.Top, new Vector2(Main.rand.NextFloatDirection() * 7f, -2f + Main.rand.NextFloat() * -2f));
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x005B700C File Offset: 0x005B520C
		private static void ItemSlot_OnItemTransferred(ItemSlot.ItemTransferInfo info)
		{
			if (info.ItemType != 5095)
			{
				return;
			}
			bool flag = LucyAxeMessage.CountsAsStorage(info.FromContenxt);
			bool flag2 = LucyAxeMessage.CountsAsStorage(info.ToContext);
			if (flag == flag2)
			{
				return;
			}
			LucyAxeMessage.MessageSource messageSource = flag ? LucyAxeMessage.MessageSource.PickedUp : LucyAxeMessage.MessageSource.Storage;
			if (LucyAxeMessage._messageCooldownsByType[(int)messageSource] > 0)
			{
				return;
			}
			LucyAxeMessage.PutMessageTypeOnCooldown(messageSource, 420);
			Player localPlayer = Main.LocalPlayer;
			LucyAxeMessage.Create(messageSource, localPlayer.Top, new Vector2((float)(localPlayer.direction * 7), -2f));
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x005B7087 File Offset: 0x005B5287
		private static void GiveIdleMessageCooldown()
		{
			LucyAxeMessage.PutMessageTypeOnCooldown(LucyAxeMessage.MessageSource.Idle, Main.rand.Next(7200, 14400));
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x005B70A3 File Offset: 0x005B52A3
		public static void PutMessageTypeOnCooldown(LucyAxeMessage.MessageSource source, int timeInFrames)
		{
			LucyAxeMessage._messageCooldownsByType[(int)source] = timeInFrames;
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x005B70AD File Offset: 0x005B52AD
		private static bool CountsAsStorage(int itemSlotContext)
		{
			return itemSlotContext == 3 || itemSlotContext == 6 || itemSlotContext == 15;
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x005B70BF File Offset: 0x005B52BF
		public static void TryCreatingMessageWithCooldown(LucyAxeMessage.MessageSource messageSource, Vector2 position, Vector2 velocity, int cooldownTimeInTicks)
		{
			if (Main.netMode == 2)
			{
				return;
			}
			if (LucyAxeMessage._messageCooldownsByType[(int)messageSource] > 0)
			{
				return;
			}
			LucyAxeMessage.PutMessageTypeOnCooldown(messageSource, cooldownTimeInTicks);
			LucyAxeMessage.Create(messageSource, position, velocity);
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x005B70E4 File Offset: 0x005B52E4
		public static void Create(LucyAxeMessage.MessageSource source, Vector2 position, Vector2 velocity)
		{
			if (Main.netMode == 2)
			{
				return;
			}
			LucyAxeMessage.GiveIdleMessageCooldown();
			LucyAxeMessage.SpawnPopupText(source, (int)LucyAxeMessage._variation, position, velocity);
			LucyAxeMessage.PlaySound(source, position);
			LucyAxeMessage.SpawnEmoteBubble();
			if (Main.netMode == 1)
			{
				NetMessage.SendData(141, -1, -1, null, (int)source, (float)LucyAxeMessage._variation, velocity.X, velocity.Y, (int)position.X, (int)position.Y, 0);
			}
			LucyAxeMessage._variation += 1;
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x005B715C File Offset: 0x005B535C
		private static void SpawnEmoteBubble()
		{
			EmoteBubble.MakeLocalPlayerEmote(149);
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x005B7168 File Offset: 0x005B5368
		public static void CreateFromNet(LucyAxeMessage.MessageSource source, byte variation, Vector2 position, Vector2 velocity)
		{
			LucyAxeMessage.SpawnPopupText(source, (int)variation, position, velocity);
			LucyAxeMessage.PlaySound(source, position);
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x005B717A File Offset: 0x005B537A
		private static void PlaySound(LucyAxeMessage.MessageSource source, Vector2 position)
		{
			SoundEngine.PlaySound(SoundID.LucyTheAxeTalk, position, 0f, 1f);
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x005B7194 File Offset: 0x005B5394
		private static void SpawnPopupText(LucyAxeMessage.MessageSource source, int variationUnwrapped, Vector2 position, Vector2 velocity)
		{
			string textForVariation = LucyAxeMessage.GetTextForVariation(source, variationUnwrapped);
			PopupText.NewText(new AdvancedPopupRequest
			{
				Text = textForVariation,
				DurationInFrames = 420,
				Velocity = velocity,
				Color = new Color(184, 96, 98) * 1.15f
			}, position);
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x005B71F4 File Offset: 0x005B53F4
		private static string GetTextForVariation(LucyAxeMessage.MessageSource source, int variationUnwrapped)
		{
			string categoryName = LucyAxeMessage.GetCategoryName(source);
			return LanguageManager.Instance.IndexedFromCategory(categoryName, variationUnwrapped).Value;
		}

		// Token: 0x04005FFC RID: 24572
		private static byte _variation;

		// Token: 0x04005FFD RID: 24573
		private static int[] _messageCooldownsByType = new int[7];

		// Token: 0x02000516 RID: 1302
		public enum MessageSource
		{
			// Token: 0x04005FFF RID: 24575
			Idle,
			// Token: 0x04006000 RID: 24576
			Storage,
			// Token: 0x04006001 RID: 24577
			ThrownAway,
			// Token: 0x04006002 RID: 24578
			PickedUp,
			// Token: 0x04006003 RID: 24579
			ChoppedTree,
			// Token: 0x04006004 RID: 24580
			ChoppedGemTree,
			// Token: 0x04006005 RID: 24581
			ChoppedCactus,
			// Token: 0x04006006 RID: 24582
			Count
		}
	}
}
