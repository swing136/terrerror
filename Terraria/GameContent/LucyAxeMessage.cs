using System;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent
{
	// Token: 0x02000565 RID: 1381
	public static class LucyAxeMessage
	{
		// Token: 0x0600311A RID: 12570 RVA: 0x005BEA5C File Offset: 0x005BCC5C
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

		// Token: 0x0600311B RID: 12571 RVA: 0x005BEAB4 File Offset: 0x005BCCB4
		public static void Initialize()
		{
			ItemSlot.OnItemTransferred += LucyAxeMessage.ItemSlot_OnItemTransferred;
			Player.Hooks.OnEnterWorld += LucyAxeMessage.Hooks_OnEnterWorld;
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x005BEAD8 File Offset: 0x005BCCD8
		private static void Hooks_OnEnterWorld(Player player)
		{
			if (player == Main.LocalPlayer)
			{
				LucyAxeMessage.GiveIdleMessageCooldown();
			}
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x005BEAE8 File Offset: 0x005BCCE8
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

		// Token: 0x0600311E RID: 12574 RVA: 0x005BEB24 File Offset: 0x005BCD24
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

		// Token: 0x0600311F RID: 12575 RVA: 0x005BEB7C File Offset: 0x005BCD7C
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

		// Token: 0x06003120 RID: 12576 RVA: 0x005BEBF7 File Offset: 0x005BCDF7
		private static void GiveIdleMessageCooldown()
		{
			LucyAxeMessage.PutMessageTypeOnCooldown(LucyAxeMessage.MessageSource.Idle, Main.rand.Next(7200, 14400));
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x005BEC13 File Offset: 0x005BCE13
		public static void PutMessageTypeOnCooldown(LucyAxeMessage.MessageSource source, int timeInFrames)
		{
			LucyAxeMessage._messageCooldownsByType[(int)source] = timeInFrames;
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x005BEC1D File Offset: 0x005BCE1D
		private static bool CountsAsStorage(int itemSlotContext)
		{
			return itemSlotContext == 3 || itemSlotContext == 6 || itemSlotContext == 15;
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x005BEC2F File Offset: 0x005BCE2F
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

		// Token: 0x06003124 RID: 12580 RVA: 0x005BEC54 File Offset: 0x005BCE54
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

		// Token: 0x06003125 RID: 12581 RVA: 0x005BECCC File Offset: 0x005BCECC
		private static void SpawnEmoteBubble()
		{
			EmoteBubble.MakeLocalPlayerEmote(149);
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x005BECD8 File Offset: 0x005BCED8
		public static void CreateFromNet(LucyAxeMessage.MessageSource source, byte variation, Vector2 position, Vector2 velocity)
		{
			LucyAxeMessage.SpawnPopupText(source, (int)variation, position, velocity);
			LucyAxeMessage.PlaySound(source, position);
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x005BECEA File Offset: 0x005BCEEA
		private static void PlaySound(LucyAxeMessage.MessageSource source, Vector2 position)
		{
			SoundEngine.PlaySound(SoundID.LucyTheAxeTalk, position, 0f, 1f);
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x005BED04 File Offset: 0x005BCF04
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

		// Token: 0x06003129 RID: 12585 RVA: 0x005BED64 File Offset: 0x005BCF64
		private static string GetTextForVariation(LucyAxeMessage.MessageSource source, int variationUnwrapped)
		{
			string categoryName = LucyAxeMessage.GetCategoryName(source);
			return LanguageManager.Instance.IndexedFromCategory(categoryName, variationUnwrapped).Value;
		}

		// Token: 0x040060E9 RID: 24809
		private static byte _variation;

		// Token: 0x040060EA RID: 24810
		private static int[] _messageCooldownsByType = new int[7];

		// Token: 0x02000566 RID: 1382
		public enum MessageSource
		{
			// Token: 0x040060EC RID: 24812
			Idle,
			// Token: 0x040060ED RID: 24813
			Storage,
			// Token: 0x040060EE RID: 24814
			ThrownAway,
			// Token: 0x040060EF RID: 24815
			PickedUp,
			// Token: 0x040060F0 RID: 24816
			ChoppedTree,
			// Token: 0x040060F1 RID: 24817
			ChoppedGemTree,
			// Token: 0x040060F2 RID: 24818
			ChoppedCactus,
			// Token: 0x040060F3 RID: 24819
			Count
		}
	}
}
