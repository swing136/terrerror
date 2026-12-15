using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005CA RID: 1482
	public class CustomCurrencySingleCoin : CustomCurrencySystem
	{
		// Token: 0x060033DD RID: 13277 RVA: 0x005D91B8 File Offset: 0x005D73B8
		public CustomCurrencySingleCoin(int coinItemID, long currencyCap)
		{
			base.Include(coinItemID, 1);
			base.SetCurrencyCap(currencyCap);
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x005D9204 File Offset: 0x005D7404
		public override bool TryPurchasing(long price, List<Item[]> inv, List<Point> slotCoins, List<Point> slotsEmpty, List<Point> slotEmptyBank, List<Point> slotEmptyBank2, List<Point> slotEmptyBank3, List<Point> slotEmptyBank4)
		{
			List<Tuple<Point, Item>> cache = base.ItemCacheCreate(inv);
			long num = price;
			for (int i = 0; i < slotCoins.Count; i++)
			{
				Point point = slotCoins[i];
				long num2 = num;
				if ((long)inv[point.X][point.Y].stack < num2)
				{
					num2 = (long)inv[point.X][point.Y].stack;
				}
				num -= num2;
				inv[point.X][point.Y].stack -= (int)num2;
				if (inv[point.X][point.Y].stack == 0)
				{
					switch (point.X)
					{
					case 0:
						slotsEmpty.Add(point);
						break;
					case 1:
						slotEmptyBank.Add(point);
						break;
					case 2:
						slotEmptyBank2.Add(point);
						break;
					case 3:
						slotEmptyBank3.Add(point);
						break;
					case 4:
						slotEmptyBank4.Add(point);
						break;
					}
					slotCoins.Remove(point);
					i--;
				}
				if (num == 0L)
				{
					break;
				}
			}
			if (num != 0L)
			{
				base.ItemCacheRestore(cache, inv);
				return false;
			}
			return true;
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x005D9328 File Offset: 0x005D7528
		public override void DrawSavingsMoney(SpriteBatch sb, string text, float shopx, float shopy, long totalCoins, bool horizontal = false)
		{
			int num = this._valuePerUnit.Keys.ElementAt(0);
			Main.instance.LoadItem(num);
			Texture2D value = TextureAssets.Item[num].Value;
			CoinSlot.CoinDrawState coinDrawState = default(CoinSlot.CoinDrawState);
			coinDrawState.coinAnimFrame = 0;
			coinDrawState.coinYOffset = 0f;
			coinDrawState.stackTextScale = 1f;
			CoinSlot.UpdateCustom(num, (int)totalCoins, out coinDrawState);
			if (horizontal)
			{
				Vector2 vector = new Vector2(shopx + ChatManager.GetStringSize(FontAssets.MouseText.Value, text, Vector2.One, -1f).X + 45f, shopy + 50f - coinDrawState.coinYOffset);
				sb.Draw(value, vector, null, Color.White, 0f, value.Size() / 2f, this.CurrencyDrawScale, SpriteEffects.None, 0f);
				Utils.DrawBorderStringFourWay(sb, FontAssets.ItemStack.Value, totalCoins.ToString(), vector.X - 11f, vector.Y, Color.White, Color.Black, new Vector2(0.3f), 0.75f * coinDrawState.stackTextScale);
				return;
			}
			int num2 = (totalCoins > 99L) ? -6 : 0;
			sb.Draw(value, new Vector2(shopx + 11f, shopy + 75f - coinDrawState.coinYOffset), null, Color.White, 0f, value.Size() / 2f, this.CurrencyDrawScale, SpriteEffects.None, 0f);
			Utils.DrawBorderStringFourWay(sb, FontAssets.ItemStack.Value, totalCoins.ToString(), shopx + (float)num2, shopy + 75f, Color.White, Color.Black, new Vector2(0.3f), 0.75f * coinDrawState.stackTextScale);
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x005D9504 File Offset: 0x005D7704
		public override void GetPriceText(string[] lines, ref int currentLine, long price)
		{
			Color color = this.CurrencyTextColor * ((float)Main.mouseTextColor / 255f);
			int num = currentLine;
			currentLine = num + 1;
			lines[num] = string.Format("[c/{0:X2}{1:X2}{2:X2}:{3} {4} {5}]", new object[]
			{
				color.R,
				color.G,
				color.B,
				Lang.tip[50].Value,
				price,
				Language.GetTextValue(this.CurrencyTextKey)
			});
		}

		// Token: 0x040063B1 RID: 25521
		public float CurrencyDrawScale = 0.8f;

		// Token: 0x040063B2 RID: 25522
		public string CurrencyTextKey = "Currency.DefenderMedals_PriceText";

		// Token: 0x040063B3 RID: 25523
		public Color CurrencyTextColor = new Color(240, 100, 120);
	}
}
