using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.ID;

namespace Terraria.UI
{
	// Token: 0x020001DA RID: 474
	public class CoinSlot
	{
		// Token: 0x06001C12 RID: 7186 RVA: 0x0050CD05 File Offset: 0x0050AF05
		public static void UpdateSavings(int slot, int count, out CoinSlot.CoinDrawState drawState)
		{
			CoinSlot.Savings[slot].UpdateState(71 + slot, count, CoinSlot.SavingsCoinJumpScale, out drawState);
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x0050CD24 File Offset: 0x0050AF24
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

		// Token: 0x06001C14 RID: 7188 RVA: 0x0050CD68 File Offset: 0x0050AF68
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

		// Token: 0x06001C15 RID: 7189 RVA: 0x0050CE44 File Offset: 0x0050B044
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

		// Token: 0x06001C16 RID: 7190 RVA: 0x0050CF08 File Offset: 0x0050B108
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

		// Token: 0x06001C17 RID: 7191 RVA: 0x0050CF5C File Offset: 0x0050B15C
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

		// Token: 0x04001758 RID: 5976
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

		// Token: 0x04001759 RID: 5977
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

		// Token: 0x0400175A RID: 5978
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

		// Token: 0x0400175B RID: 5979
		private static int JumpApex = 12;

		// Token: 0x0400175C RID: 5980
		private static int JumpTrigger_TextAnimRangeStart = 9;

		// Token: 0x0400175D RID: 5981
		private static int JumpTrigger_TextAnimRangeEnd = 13;

		// Token: 0x0400175E RID: 5982
		private static float ItemSlotCoinJumpScale = 10f;

		// Token: 0x0400175F RID: 5983
		private static float SavingsCoinJumpScale = 10f;

		// Token: 0x04001760 RID: 5984
		private static int JumpAnimHoldTime = 12;

		// Token: 0x04001761 RID: 5985
		private static int SpinAnimRangeStart = 9;

		// Token: 0x04001762 RID: 5986
		private static int SpinAnimRangeEnd = 13;

		// Token: 0x04001763 RID: 5987
		private static CoinSlot.CoinEntry[] Savings = new CoinSlot.CoinEntry[4];

		// Token: 0x04001764 RID: 5988
		private static CoinSlot.CoinEntry[] ChestEntries = new CoinSlot.CoinEntry[200];

		// Token: 0x04001765 RID: 5989
		private static CoinSlot.CoinEntry[] InventoryEntries = new CoinSlot.CoinEntry[59];

		// Token: 0x04001766 RID: 5990
		private static Dictionary<int, CoinSlot.CoinEntryRef> Custom = new Dictionary<int, CoinSlot.CoinEntryRef>();

		// Token: 0x020001DB RID: 475
		private struct CoinEntry
		{
			// Token: 0x06001C1A RID: 7194 RVA: 0x0050D0B8 File Offset: 0x0050B2B8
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

			// Token: 0x06001C1B RID: 7195 RVA: 0x0050D0EC File Offset: 0x0050B2EC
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

			// Token: 0x06001C1C RID: 7196 RVA: 0x0050D338 File Offset: 0x0050B538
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

			// Token: 0x04001767 RID: 5991
			public int Type;

			// Token: 0x04001768 RID: 5992
			public int Stack;

			// Token: 0x04001769 RID: 5993
			public int TextAnimFrame;

			// Token: 0x0400176A RID: 5994
			public int JumpAnimFrame;

			// Token: 0x0400176B RID: 5995
			public int SpinAnimFrame;

			// Token: 0x0400176C RID: 5996
			public int DrawActive;

			// Token: 0x0400176D RID: 5997
			public int JumpAnimHold;

			// Token: 0x0400176E RID: 5998
			public int FadeItemType;
		}

		// Token: 0x020001DC RID: 476
		private class CoinEntryRef
		{
			// Token: 0x0400176F RID: 5999
			public CoinSlot.CoinEntry val;
		}

		// Token: 0x020001DD RID: 477
		public struct CoinDrawState
		{
			// Token: 0x04001770 RID: 6000
			public int coinAnimFrame;

			// Token: 0x04001771 RID: 6001
			public float coinYOffset;

			// Token: 0x04001772 RID: 6002
			public float stackTextScale;

			// Token: 0x04001773 RID: 6003
			public float stackTextDrawFadeOverload;

			// Token: 0x04001774 RID: 6004
			public int fadeItem;

			// Token: 0x04001775 RID: 6005
			public float fadeScale;
		}
	}
}
