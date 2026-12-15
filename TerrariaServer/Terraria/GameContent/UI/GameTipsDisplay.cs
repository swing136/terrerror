using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria.Localization;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005CF RID: 1487
	public class GameTipsDisplay
	{
		// Token: 0x060033F0 RID: 13296 RVA: 0x005D9CC8 File Offset: 0x005D7EC8
		public GameTipsDisplay(ITipProvider tipProvider)
		{
			this._tipProvider = tipProvider;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x005D9CF0 File Offset: 0x005D7EF0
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

		// Token: 0x060033F2 RID: 13298 RVA: 0x005D9DD8 File Offset: 0x005D7FD8
		public void ClearTips()
		{
			this._currentTips.Clear();
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x005D9DE8 File Offset: 0x005D7FE8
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

		// Token: 0x060033F4 RID: 13300 RVA: 0x005DA074 File Offset: 0x005D8274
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

		// Token: 0x040063BA RID: 25530
		private readonly List<GameTipsDisplay.GameTip> _currentTips = new List<GameTipsDisplay.GameTip>();

		// Token: 0x040063BB RID: 25531
		private ITipProvider _tipProvider;

		// Token: 0x040063BC RID: 25532
		public float TipOffsetY = -150f;

		// Token: 0x020005D0 RID: 1488
		private class GameTip
		{
			// Token: 0x17000453 RID: 1107
			// (get) Token: 0x060033F5 RID: 13301 RVA: 0x005DA0B4 File Offset: 0x005D82B4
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

			// Token: 0x060033F6 RID: 13302 RVA: 0x005DA0CA File Offset: 0x005D82CA
			public bool IsExpired(double currentTime)
			{
				return currentTime >= this.SpawnTime + (double)this.Duration;
			}

			// Token: 0x060033F7 RID: 13303 RVA: 0x005DA0E0 File Offset: 0x005D82E0
			public bool IsExpiring(double currentTime)
			{
				return currentTime >= this.SpawnTime + (double)this.Duration - 1.0;
			}

			// Token: 0x060033F8 RID: 13304 RVA: 0x005DA100 File Offset: 0x005D8300
			public GameTip(string textKey, double spawnTime)
			{
				this._textKey = Language.GetText(textKey);
				this.SpawnTime = spawnTime;
				this.ScreenAnchorX = 2.5f;
				this.Duration = 11.5f;
				this._formattedText = this._textKey.Value;
			}

			// Token: 0x060033F9 RID: 13305 RVA: 0x005DA150 File Offset: 0x005D8350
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

			// Token: 0x040063BD RID: 25533
			private const float APPEAR_FROM = 2.5f;

			// Token: 0x040063BE RID: 25534
			private const float APPEAR_TO = 0.5f;

			// Token: 0x040063BF RID: 25535
			private const float DISAPPEAR_TO = -1.5f;

			// Token: 0x040063C0 RID: 25536
			private const float APPEAR_TIME = 0.5f;

			// Token: 0x040063C1 RID: 25537
			private const float DISAPPEAR_TIME = 1f;

			// Token: 0x040063C2 RID: 25538
			private const float DURATION = 11.5f;

			// Token: 0x040063C3 RID: 25539
			private LocalizedText _textKey;

			// Token: 0x040063C4 RID: 25540
			private string _formattedText;

			// Token: 0x040063C5 RID: 25541
			public float ScreenAnchorX;

			// Token: 0x040063C6 RID: 25542
			public readonly float Duration;

			// Token: 0x040063C7 RID: 25543
			public readonly double SpawnTime;
		}
	}
}
