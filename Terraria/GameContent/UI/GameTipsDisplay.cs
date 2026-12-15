using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.Localization;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI
{
	// Token: 0x0200078B RID: 1931
	public class GameTipsDisplay
	{
		// Token: 0x06003BA3 RID: 15267 RVA: 0x0060551C File Offset: 0x0060371C
		public GameTipsDisplay(ITipProvider tipProvider)
		{
			this._tipProvider = tipProvider;
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x00605544 File Offset: 0x00603744
		public void Update()
		{
			double time = Main.gameTimeCache.TotalGameTime.TotalSeconds;
			this._currentTips.RemoveAll((GameTipsDisplay.GameTip x) => x.IsExpired(time));
			bool flag = true;
			using (List<GameTipsDisplay.GameTip>.Enumerator enumerator = this._currentTips.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsExpiring(time))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				this.AddNewTip(time);
			}
			foreach (GameTipsDisplay.GameTip gameTip in this._currentTips)
			{
				gameTip.Update(time);
			}
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x0060562C File Offset: 0x0060382C
		public void ClearTips()
		{
			this._currentTips.Clear();
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x0060563C File Offset: 0x0060383C
		public void Draw()
		{
			SpriteBatch spriteBatch = Main.spriteBatch;
			float num = (float)Main.screenWidth;
			float y = (float)Main.screenHeight + this.TipOffsetY;
			float num2 = (float)Main.screenWidth * 0.5f;
			foreach (GameTipsDisplay.GameTip gameTip in this._currentTips)
			{
				if (gameTip.ScreenAnchorX >= -0.5f && gameTip.ScreenAnchorX <= 1.5f)
				{
					DynamicSpriteFont value = FontAssets.MouseText.Value;
					string text = value.CreateWrappedText(gameTip.Text, num2, Language.ActiveCulture.CultureInfo);
					if (text.Split(new char[]
					{
						'\n'
					}).Length > 2)
					{
						text = value.CreateWrappedText(gameTip.Text, num2 * 1.5f - 50f, Language.ActiveCulture.CultureInfo);
					}
					if (Main.vampireSeed)
					{
						text = Language.GetTextValue("Misc.Vampirism");
					}
					else if (WorldGen.getGoodWorldGen)
					{
						string text2 = "";
						for (int i = text.Length - 1; i >= 0; i--)
						{
							text2 += text.Substring(i, 1);
						}
						text = text2;
					}
					else if (WorldGen.drunkWorldGenText)
					{
						text = string.Concat(Main.rand.Next(999999999));
						for (int j = 0; j < 14; j++)
						{
							if (Main.rand.Next(2) == 0)
							{
								text += Main.rand.Next(999999999);
							}
						}
					}
					Vector2 vector = value.MeasureString(text);
					float num3 = 1.1f;
					float num4 = 110f;
					if (vector.Y > num4)
					{
						num3 = num4 / vector.Y;
					}
					Vector2 vector2 = new Vector2(num * gameTip.ScreenAnchorX, y);
					vector2 -= vector * num3 * 0.5f;
					if (WorldGen.tenthAnniversaryWorldGen && !Main.zenithWorld)
					{
						ChatManager.DrawColorCodedStringWithShadow(spriteBatch, value, text, vector2, Color.HotPink, 0f, Vector2.Zero, new Vector2(num3, num3), -1f, 2f);
					}
					else
					{
						ChatManager.DrawColorCodedStringWithShadow(spriteBatch, value, text, vector2, Color.White, 0f, Vector2.Zero, new Vector2(num3, num3), -1f, 2f);
					}
				}
			}
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x006058C8 File Offset: 0x00603AC8
		private void AddNewTip(double currentTime)
		{
			string textKey = "UI.Back";
			string key = this._tipProvider.RollAvailableTip().Key;
			if (Language.Exists(key))
			{
				textKey = key;
			}
			this._currentTips.Add(new GameTipsDisplay.GameTip(textKey, currentTime));
		}

		// Token: 0x04006801 RID: 26625
		private readonly List<GameTipsDisplay.GameTip> _currentTips = new List<GameTipsDisplay.GameTip>();

		// Token: 0x04006802 RID: 26626
		private ITipProvider _tipProvider;

		// Token: 0x04006803 RID: 26627
		public float TipOffsetY = -150f;

		// Token: 0x0200078C RID: 1932
		private class GameTip
		{
			// Token: 0x170004AC RID: 1196
			// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x00605908 File Offset: 0x00603B08
			public string Text
			{
				get
				{
					if (this._textKey == null)
					{
						return "What?!";
					}
					return this._formattedText;
				}
			}

			// Token: 0x06003BA9 RID: 15273 RVA: 0x0060591E File Offset: 0x00603B1E
			public bool IsExpired(double currentTime)
			{
				return currentTime >= this.SpawnTime + (double)this.Duration;
			}

			// Token: 0x06003BAA RID: 15274 RVA: 0x00605934 File Offset: 0x00603B34
			public bool IsExpiring(double currentTime)
			{
				return currentTime >= this.SpawnTime + (double)this.Duration - 1.0;
			}

			// Token: 0x06003BAB RID: 15275 RVA: 0x00605954 File Offset: 0x00603B54
			public GameTip(string textKey, double spawnTime)
			{
				this._textKey = Language.GetText(textKey);
				this.SpawnTime = spawnTime;
				this.ScreenAnchorX = 2.5f;
				this.Duration = 11.5f;
				this._formattedText = this._textKey.Value;
			}

			// Token: 0x06003BAC RID: 15276 RVA: 0x006059A4 File Offset: 0x00603BA4
			public void Update(double currentTime)
			{
				double num = currentTime - this.SpawnTime;
				if (num < 0.5)
				{
					this.ScreenAnchorX = MathHelper.SmoothStep(2.5f, 0.5f, (float)Utils.GetLerpValue(0.0, 0.5, num, true));
					return;
				}
				if (num >= (double)(this.Duration - 1f))
				{
					this.ScreenAnchorX = MathHelper.SmoothStep(0.5f, -1.5f, (float)Utils.GetLerpValue((double)(this.Duration - 1f), (double)this.Duration, num, true));
					return;
				}
				this.ScreenAnchorX = 0.5f;
			}

			// Token: 0x04006804 RID: 26628
			private const float APPEAR_FROM = 2.5f;

			// Token: 0x04006805 RID: 26629
			private const float APPEAR_TO = 0.5f;

			// Token: 0x04006806 RID: 26630
			private const float DISAPPEAR_TO = -1.5f;

			// Token: 0x04006807 RID: 26631
			private const float APPEAR_TIME = 0.5f;

			// Token: 0x04006808 RID: 26632
			private const float DISAPPEAR_TIME = 1f;

			// Token: 0x04006809 RID: 26633
			private const float DURATION = 11.5f;

			// Token: 0x0400680A RID: 26634
			private LocalizedText _textKey;

			// Token: 0x0400680B RID: 26635
			private string _formattedText;

			// Token: 0x0400680C RID: 26636
			public float ScreenAnchorX;

			// Token: 0x0400680D RID: 26637
			public readonly float Duration;

			// Token: 0x0400680E RID: 26638
			public readonly double SpawnTime;
		}
	}
}
