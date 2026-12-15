using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.ID;

namespace Terraria.UI
{
	// Token: 0x02000222 RID: 546
	public class CoinSlot
	{
		// Token: 0x06001F6D RID: 8045 RVA: 0x0052F933 File Offset: 0x0052DB33
		public static void UpdateSavings(int slot, int count, out CoinSlot.CoinDrawState drawState)
		{
			CoinSlot.Savings[slot].UpdateState(71 + slot, count, CoinSlot.SavingsCoinJumpScale, out drawState);
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x0052F950 File Offset: 0x0052DB50
		public static void UpdateCustom(int customCurrencyID, int count, out CoinSlot.CoinDrawState drawState)
		{
			CoinSlot.CoinEntryRef coinEntryRef;
			if (!CoinSlot.Custom.TryGetValue(customCurrencyID, out coinEntryRef))
			{
				coinEntryRef = new CoinSlot.CoinEntryRef();
				CoinSlot.Custom[customCurrencyID] = coinEntryRef;
			}
			coinEntryRef.val.UpdateState(customCurrencyID, count, CoinSlot.SavingsCoinJumpScale, out drawState);
		}

		// Token: 0x06001F6F RID: 8047 RVA: 0x0052F994 File Offset: 0x0052DB94
		public static float DrawItemCoin(SpriteBatch spriteBatch, Vector2 screenPositionForItemCenter, int coinType, int coinFrame, float scale, float sizeLimit, Color itemColor, float itemFade = 1f)
		{
			int num = coinType - 71;
			Texture2D value = TextureAssets.Coin[num].Value;
			Rectangle rectangle = value.Frame(1, 8, 0, coinFrame, 0, 0);
			Color white = Color.White;
			Color white2 = Color.White;
			float num2 = 1f;
			if ((float)rectangle.Width > sizeLimit || (float)rectangle.Height > sizeLimit)
			{
				if (rectangle.Width > rectangle.Height)
				{
					num2 = sizeLimit / (float)rectangle.Width;
				}
				else
				{
					num2 = sizeLimit / (float)rectangle.Height;
				}
			}
			float num3 = scale * num2;
			SpriteEffects effects = SpriteEffects.None;
			Vector2 origin = rectangle.Size() / 2f;
			Color value2 = ContentSamples.ItemsByType[coinType].GetAlpha(itemColor).MultiplyRGBA(white);
			spriteBatch.Draw(value, screenPositionForItemCenter, new Rectangle?(rectangle), value2 * itemFade, 0f, origin, num3, effects, 0f);
			return num3;
		}

		// Token: 0x06001F70 RID: 8048 RVA: 0x0052FA70 File Offset: 0x0052DC70
		public static void UpdateSlotAnims()
		{
			for (int i = 0; i < CoinSlot.Savings.Length; i++)
			{
				CoinSlot.Savings[i].UpdateAnim();
			}
			for (int j = 0; j < CoinSlot.ChestEntries.Length; j++)
			{
				CoinSlot.ChestEntries[j].UpdateAnim();
			}
			for (int k = 0; k < CoinSlot.InventoryEntries.Length; k++)
			{
				CoinSlot.InventoryEntries[k].UpdateAnim();
			}
			foreach (KeyValuePair<int, CoinSlot.CoinEntryRef> keyValuePair in CoinSlot.Custom)
			{
				keyValuePair.Value.val.UpdateAnim();
			}
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x0052FB34 File Offset: 0x0052DD34
		public static void ForceSlotState(int slot, int context, Item item)
		{
			if (context <= 2)
			{
				CoinSlot.InventoryEntries[slot].ForceState(item.type, item.stack);
				return;
			}
			if (context - 3 > 1)
			{
				return;
			}
			CoinSlot.ChestEntries[slot].ForceState(item.type, item.stack);
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x0052FB88 File Offset: 0x0052DD88
		public static void UpdateDrawState(int slot, int context, Item item, out CoinSlot.CoinDrawState drawState)
		{
			if (context <= 2)
			{
				CoinSlot.InventoryEntries[slot].UpdateState(item.type, item.stack, CoinSlot.ItemSlotCoinJumpScale, out drawState);
				return;
			}
			if (context - 3 > 1)
			{
				drawState.fadeItem = 0;
				drawState.fadeScale = 1f;
				drawState.coinAnimFrame = 0;
				drawState.coinYOffset = 0f;
				drawState.stackTextScale = 1f;
				drawState.stackTextDrawFadeOverload = -1f;
				return;
			}
			CoinSlot.ChestEntries[slot].UpdateState(item.type, item.stack, CoinSlot.ItemSlotCoinJumpScale, out drawState);
		}

		// Token: 0x0400198B RID: 6539
		private static float[] FadeAnimKeys = new float[]
		{
			0.3f,
			0.4f,
			0.5f,
			0.6f,
			0.7f,
			0.8f,
			0.9f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f,
			1f
		};

		// Token: 0x0400198C RID: 6540
		private static float[] TextAnimKeys = new float[]
		{
			1f,
			1.0107f,
			1.0391f,
			1.0791f,
			1.125f,
			1.1709f,
			1.2109f,
			1.2393f,
			1.25f,
			1.2393f,
			1.2109f,
			1.1709f,
			1.125f,
			1.0791f,
			1.0391f,
			1.0107f,
			1f
		};

		// Token: 0x0400198D RID: 6541
		private static float[] JumpAnimKeys = new float[]
		{
			0f,
			0.23748f,
			0.43408f,
			0.59366f,
			0.72007f,
			0.81717f,
			0.88881f,
			0.93885f,
			0.97115f,
			0.98955f,
			0.99793f,
			1f,
			1f,
			1f,
			0.99793f,
			0.98955f,
			0.97115f,
			0.93885f,
			0.88881f,
			0.81717f,
			0.72007f,
			0.59366f,
			0.43408f,
			0.23748f,
			0f
		};

		// Token: 0x0400198E RID: 6542
		private static int JumpApex = 12;

		// Token: 0x0400198F RID: 6543
		private static int JumpTrigger_TextAnimRangeStart = 9;

		// Token: 0x04001990 RID: 6544
		private static int JumpTrigger_TextAnimRangeEnd = 13;

		// Token: 0x04001991 RID: 6545
		private static float ItemSlotCoinJumpScale = 10f;

		// Token: 0x04001992 RID: 6546
		private static float SavingsCoinJumpScale = 10f;

		// Token: 0x04001993 RID: 6547
		private static int JumpAnimHoldTime = 12;

		// Token: 0x04001994 RID: 6548
		private static int SpinAnimRangeStart = 9;

		// Token: 0x04001995 RID: 6549
		private static int SpinAnimRangeEnd = 13;

		// Token: 0x04001996 RID: 6550
		private static CoinSlot.CoinEntry[] Savings = new CoinSlot.CoinEntry[4];

		// Token: 0x04001997 RID: 6551
		private static CoinSlot.CoinEntry[] ChestEntries = new CoinSlot.CoinEntry[200];

		// Token: 0x04001998 RID: 6552
		private static CoinSlot.CoinEntry[] InventoryEntries = new CoinSlot.CoinEntry[59];

		// Token: 0x04001999 RID: 6553
		private static Dictionary<int, CoinSlot.CoinEntryRef> Custom = new Dictionary<int, CoinSlot.CoinEntryRef>();

		// Token: 0x02000223 RID: 547
		private struct CoinEntry
		{
			// Token: 0x06001F75 RID: 8053 RVA: 0x0052FCE4 File Offset: 0x0052DEE4
			public void ForceState(int itemType, int itemStack)
			{
				this.Type = itemType;
				this.Stack = itemStack;
				this.TextAnimFrame = 0;
				this.JumpAnimFrame = 0;
				this.JumpAnimHold = 0;
				this.SpinAnimFrame = 0;
				this.FadeItemType = 0;
			}

			// Token: 0x06001F76 RID: 8054 RVA: 0x0052FD18 File Offset: 0x0052DF18
			public void UpdateState(int itemType, int itemStack, float jumpScale, out CoinSlot.CoinDrawState drawState)
			{
				if (this.Type != itemType || this.DrawActive == 0)
				{
					bool flag = true;
					if (itemType != 0 && this.FadeItemType == itemType && this.DrawActive != 0)
					{
						flag = false;
					}
					if (itemType == 0 && this.DrawActive != 0 && ItemID.Sets.CommonCoin[this.Type])
					{
						this.FadeItemType = this.Type;
					}
					else
					{
						this.FadeItemType = 0;
					}
					if (this.FadeItemType != 0)
					{
						flag = false;
					}
					this.Type = itemType;
					if (this.DrawActive == 0)
					{
						this.Stack = itemStack;
					}
					if (flag)
					{
						this.TextAnimFrame = 0;
						this.JumpAnimFrame = 0;
						this.JumpAnimHold = 0;
						this.SpinAnimFrame = 0;
					}
				}
				this.DrawActive = 2;
				if (ItemID.Sets.CommonCoin[this.Type] || this.Type == 3817 || this.FadeItemType != 0)
				{
					if (this.Stack != itemStack)
					{
						this.Stack = itemStack;
						if (this.TextAnimFrame == 0)
						{
							this.TextAnimFrame = CoinSlot.TextAnimKeys.Length - 1;
						}
					}
					if (this.TextAnimFrame >= CoinSlot.JumpTrigger_TextAnimRangeStart && this.TextAnimFrame <= CoinSlot.JumpTrigger_TextAnimRangeEnd)
					{
						this.JumpAnimHold = CoinSlot.JumpAnimHoldTime;
						if (this.JumpAnimFrame == 0)
						{
							this.JumpAnimFrame = CoinSlot.JumpAnimKeys.Length - 1;
						}
					}
				}
				drawState.stackTextScale = CoinSlot.TextAnimKeys[this.TextAnimFrame];
				drawState.coinYOffset = CoinSlot.JumpAnimKeys[this.JumpAnimFrame] * jumpScale;
				drawState.coinAnimFrame = this.SpinAnimFrame / 2;
				drawState.fadeItem = this.FadeItemType;
				drawState.fadeScale = 1f;
				if (this.FadeItemType != 0)
				{
					if (this.TextAnimFrame > 0 || this.JumpAnimFrame >= CoinSlot.JumpApex || this.JumpAnimFrame >= CoinSlot.FadeAnimKeys.Length)
					{
						drawState.stackTextDrawFadeOverload = 1f;
					}
					else
					{
						drawState.stackTextDrawFadeOverload = CoinSlot.FadeAnimKeys[this.JumpAnimFrame];
					}
					drawState.fadeScale = drawState.stackTextDrawFadeOverload;
					return;
				}
				if (this.Stack != 1 || (this.TextAnimFrame <= 0 && this.JumpAnimFrame == 0))
				{
					drawState.stackTextDrawFadeOverload = -1f;
					return;
				}
				if (this.TextAnimFrame > 0 || this.JumpAnimFrame >= CoinSlot.JumpApex || this.JumpAnimFrame >= CoinSlot.FadeAnimKeys.Length)
				{
					drawState.stackTextDrawFadeOverload = 1f;
					return;
				}
				drawState.stackTextDrawFadeOverload = CoinSlot.FadeAnimKeys[this.JumpAnimFrame];
			}

			// Token: 0x06001F77 RID: 8055 RVA: 0x0052FF64 File Offset: 0x0052E164
			public void UpdateAnim()
			{
				if (this.DrawActive > 0)
				{
					this.DrawActive--;
				}
				if (this.FadeItemType > 0 && this.JumpAnimFrame == 0 && this.TextAnimFrame == 0)
				{
					this.FadeItemType = 0;
				}
				if (this.TextAnimFrame > 0)
				{
					this.TextAnimFrame--;
				}
				if (this.JumpAnimHold > 0)
				{
					this.JumpAnimHold--;
				}
				if (this.JumpAnimFrame > 0)
				{
					if (this.JumpAnimHold > 0)
					{
						if (this.JumpAnimFrame != CoinSlot.JumpApex)
						{
							if (this.JumpAnimFrame < CoinSlot.JumpApex)
							{
								this.JumpAnimFrame = CoinSlot.JumpApex + CoinSlot.JumpApex - this.JumpAnimFrame;
							}
							this.JumpAnimFrame--;
						}
					}
					else
					{
						this.JumpAnimFrame--;
					}
				}
				if (this.JumpAnimFrame >= CoinSlot.SpinAnimRangeStart && this.JumpAnimFrame <= CoinSlot.SpinAnimRangeEnd)
				{
					this.SpinAnimFrame = (this.SpinAnimFrame + 1) % 14;
					return;
				}
				if (this.SpinAnimFrame != 0)
				{
					this.SpinAnimFrame = (this.SpinAnimFrame + 1) % 14;
				}
			}

			// Token: 0x0400199A RID: 6554
			public int Type;

			// Token: 0x0400199B RID: 6555
			public int Stack;

			// Token: 0x0400199C RID: 6556
			public int TextAnimFrame;

			// Token: 0x0400199D RID: 6557
			public int JumpAnimFrame;

			// Token: 0x0400199E RID: 6558
			public int SpinAnimFrame;

			// Token: 0x0400199F RID: 6559
			public int DrawActive;

			// Token: 0x040019A0 RID: 6560
			public int JumpAnimHold;

			// Token: 0x040019A1 RID: 6561
			public int FadeItemType;
		}

		// Token: 0x02000224 RID: 548
		private class CoinEntryRef
		{
			// Token: 0x040019A2 RID: 6562
			public CoinSlot.CoinEntry val;
		}

		// Token: 0x02000225 RID: 549
		public struct CoinDrawState
		{
			// Token: 0x040019A3 RID: 6563
			public int coinAnimFrame;

			// Token: 0x040019A4 RID: 6564
			public float coinYOffset;

			// Token: 0x040019A5 RID: 6565
			public float stackTextScale;

			// Token: 0x040019A6 RID: 6566
			public float stackTextDrawFadeOverload;

			// Token: 0x040019A7 RID: 6567
			public int fadeItem;

			// Token: 0x040019A8 RID: 6568
			public float fadeScale;
		}
	}
}
