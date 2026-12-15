using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x0200064A RID: 1610
	public class FancyClassicPlayerResourcesDisplaySet : IPlayerResourcesDisplaySet, IConfigKeyHolder
	{
		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600392E RID: 14638 RVA: 0x0060B1C1 File Offset: 0x006093C1
		// (set) Token: 0x0600392F RID: 14639 RVA: 0x0060B1C9 File Offset: 0x006093C9
		public string NameKey { get; private set; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06003930 RID: 14640 RVA: 0x0060B1D2 File Offset: 0x006093D2
		// (set) Token: 0x06003931 RID: 14641 RVA: 0x0060B1DA File Offset: 0x006093DA
		public string ConfigKey { get; private set; }

		// Token: 0x06003932 RID: 14642 RVA: 0x0060B1E4 File Offset: 0x006093E4
		public FancyClassicPlayerResourcesDisplaySet(string nameKey, string configKey, string resourceFolderName, AssetRequestMode mode)
		{
			this.NameKey = nameKey;
			this.ConfigKey = configKey;
			if (configKey == "NewWithText")
			{
				this._drawText = true;
			}
			else
			{
				this._drawText = false;
			}
			string str = "Images\\UI\\PlayerResourceSets\\" + resourceFolderName;
			this._heartLeft = Main.Assets.Request<Texture2D>(str + "\\Heart_Left", mode);
			this._heartMiddle = Main.Assets.Request<Texture2D>(str + "\\Heart_Middle", mode);
			this._heartRight = Main.Assets.Request<Texture2D>(str + "\\Heart_Right", mode);
			this._heartRightFancy = Main.Assets.Request<Texture2D>(str + "\\Heart_Right_Fancy", mode);
			this._heartFill = Main.Assets.Request<Texture2D>(str + "\\Heart_Fill", mode);
			this._heartFillHoney = Main.Assets.Request<Texture2D>(str + "\\Heart_Fill_B", mode);
			this._heartSingleFancy = Main.Assets.Request<Texture2D>(str + "\\Heart_Single_Fancy", mode);
			this._starTop = Main.Assets.Request<Texture2D>(str + "\\Star_A", mode);
			this._starMiddle = Main.Assets.Request<Texture2D>(str + "\\Star_B", mode);
			this._starBottom = Main.Assets.Request<Texture2D>(str + "\\Star_C", mode);
			this._starSingle = Main.Assets.Request<Texture2D>(str + "\\Star_Single", mode);
			this._starFill = Main.Assets.Request<Texture2D>(str + "\\Star_Fill", mode);
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x0060B38C File Offset: 0x0060958C
		public void Draw()
		{
			Player localPlayer = Main.LocalPlayer;
			SpriteBatch spriteBatch = Main.spriteBatch;
			this.PrepareFields(localPlayer);
			this.DrawLifeBar(spriteBatch);
			this.DrawManaBar(spriteBatch);
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x0060B3BC File Offset: 0x006095BC
		private void DrawLifeBar(SpriteBatch spriteBatch)
		{
			Vector2 vector = new Vector2((float)(Main.screenWidth - 300 + 4), 15f);
			if (this._drawText)
			{
				vector.Y += 6f;
				FancyClassicPlayerResourcesDisplaySet.DrawLifeBarText(spriteBatch, vector + new Vector2(-4f, 3f));
			}
			bool hoverLife = false;
			ResourceDrawSettings resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._heartCountRow1;
			resourceDrawSettings.ElementIndexOffset = 0;
			resourceDrawSettings.TopLeftAnchor = vector;
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.HeartPanelDrawer);
			resourceDrawSettings.OffsetPerDraw = Vector2.Zero;
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.UnitX;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.Draw(spriteBatch, ref hoverLife);
			resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._heartCountRow2;
			resourceDrawSettings.ElementIndexOffset = 10;
			resourceDrawSettings.TopLeftAnchor = vector + new Vector2(0f, 28f);
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.HeartPanelDrawer);
			resourceDrawSettings.OffsetPerDraw = Vector2.Zero;
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.UnitX;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.Draw(spriteBatch, ref hoverLife);
			resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._heartCountRow1;
			resourceDrawSettings.ElementIndexOffset = 0;
			resourceDrawSettings.TopLeftAnchor = vector + new Vector2(15f, 15f);
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.HeartFillingDrawer);
			resourceDrawSettings.OffsetPerDraw = Vector2.UnitX * 2f;
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.UnitX;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = new Vector2(0.5f, 0.5f);
			resourceDrawSettings.Draw(spriteBatch, ref hoverLife);
			resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._heartCountRow2;
			resourceDrawSettings.ElementIndexOffset = 10;
			resourceDrawSettings.TopLeftAnchor = vector + new Vector2(15f, 15f) + new Vector2(0f, 28f);
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.HeartFillingDrawer);
			resourceDrawSettings.OffsetPerDraw = Vector2.UnitX * 2f;
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.UnitX;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = new Vector2(0.5f, 0.5f);
			resourceDrawSettings.Draw(spriteBatch, ref hoverLife);
			this._hoverLife = hoverLife;
		}

		// Token: 0x06003935 RID: 14645 RVA: 0x0060B664 File Offset: 0x00609864
		private static void DrawLifeBarText(SpriteBatch spriteBatch, Vector2 topLeftAnchor)
		{
			Vector2 value = topLeftAnchor + new Vector2(130f, -24f);
			Player localPlayer = Main.LocalPlayer;
			Color color = new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor);
			string text = string.Concat(new object[]
			{
				Lang.inter[0].Value,
				" ",
				localPlayer.statLifeMax2,
				"/",
				localPlayer.statLifeMax2
			});
			Vector2 vector = FontAssets.MouseText.Value.MeasureString(text);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, Lang.inter[0].Value, value + new Vector2(-vector.X * 0.5f, 0f), color, 0f, default(Vector2), 1f, SpriteEffects.None, 0f, null, null);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, localPlayer.statLife + "/" + localPlayer.statLifeMax2, value + new Vector2(vector.X * 0.5f, 0f), color, 0f, new Vector2(FontAssets.MouseText.Value.MeasureString(localPlayer.statLife + "/" + localPlayer.statLifeMax2).X, 0f), 1f, SpriteEffects.None, 0f, null, null);
		}

		// Token: 0x06003936 RID: 14646 RVA: 0x0060B7F8 File Offset: 0x006099F8
		private void DrawManaBar(SpriteBatch spriteBatch)
		{
			Vector2 vector = new Vector2((float)(Main.screenWidth - 40), 22f);
			int starCount = this._starCount;
			bool hoverMana = false;
			ResourceDrawSettings resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._starCount;
			resourceDrawSettings.ElementIndexOffset = 0;
			resourceDrawSettings.TopLeftAnchor = vector;
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.StarPanelDrawer);
			resourceDrawSettings.OffsetPerDraw = Vector2.Zero;
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.UnitY;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.Draw(spriteBatch, ref hoverMana);
			resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._starCount;
			resourceDrawSettings.ElementIndexOffset = 0;
			resourceDrawSettings.TopLeftAnchor = vector + new Vector2(15f, 16f);
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.StarFillingDrawer);
			resourceDrawSettings.OffsetPerDraw = Vector2.UnitY * -2f;
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.UnitY;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = new Vector2(0.5f, 0.5f);
			resourceDrawSettings.Draw(spriteBatch, ref hoverMana);
			this._hoverMana = hoverMana;
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x0060B938 File Offset: 0x00609B38
		private static void DrawManaText(SpriteBatch spriteBatch)
		{
			Vector2 vector = FontAssets.MouseText.Value.MeasureString(Lang.inter[2].Value);
			Color color = new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor);
			int num = 50;
			if (vector.X >= 45f)
			{
				num = (int)vector.X + 5;
			}
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, Lang.inter[2].Value, new Vector2((float)(Main.screenWidth - num), 6f), color, 0f, default(Vector2), 1f, SpriteEffects.None, 0f, null, null);
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x0060B9E0 File Offset: 0x00609BE0
		private void HeartPanelDrawer(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> sprite, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sourceRect = null;
			offset = Vector2.Zero;
			sprite = this._heartLeft;
			drawScale = 1f;
			if (elementIndex == lastElementIndex && elementIndex == firstElementIndex)
			{
				sprite = this._heartSingleFancy;
				offset = new Vector2(-4f, -4f);
				return;
			}
			if (elementIndex == lastElementIndex && lastElementIndex == this._lastHeartPanelIndex)
			{
				sprite = this._heartRightFancy;
				offset = new Vector2(-8f, -4f);
				return;
			}
			if (elementIndex == lastElementIndex)
			{
				sprite = this._heartRight;
				return;
			}
			if (elementIndex != firstElementIndex)
			{
				sprite = this._heartMiddle;
			}
		}

		// Token: 0x06003939 RID: 14649 RVA: 0x0060BA84 File Offset: 0x00609C84
		private void HeartFillingDrawer(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> sprite, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sourceRect = null;
			offset = Vector2.Zero;
			sprite = this._heartLeft;
			if (elementIndex < this._playerLifeFruitCount)
			{
				sprite = this._heartFillHoney;
			}
			else
			{
				sprite = this._heartFill;
			}
			float lerpValue = Utils.GetLerpValue(this._lifePerHeart * (float)elementIndex, this._lifePerHeart * (float)(elementIndex + 1), this._currentPlayerLife, true);
			drawScale = lerpValue;
			if (elementIndex == this._lastHeartFillingIndex && lerpValue > 0f)
			{
				drawScale += Main.cursorScale - 1f;
			}
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x0060BB14 File Offset: 0x00609D14
		private void StarPanelDrawer(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> sprite, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sourceRect = null;
			offset = Vector2.Zero;
			sprite = this._starTop;
			drawScale = 1f;
			if (elementIndex == lastElementIndex && elementIndex == firstElementIndex)
			{
				sprite = this._starSingle;
				return;
			}
			if (elementIndex == lastElementIndex)
			{
				sprite = this._starBottom;
				offset = new Vector2(0f, 0f);
				return;
			}
			if (elementIndex != firstElementIndex)
			{
				sprite = this._starMiddle;
			}
		}

		// Token: 0x0600393B RID: 14651 RVA: 0x0060BB8C File Offset: 0x00609D8C
		private void StarFillingDrawer(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> sprite, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sourceRect = null;
			offset = Vector2.Zero;
			sprite = this._starFill;
			float lerpValue = Utils.GetLerpValue(this._manaPerStar * (float)elementIndex, this._manaPerStar * (float)(elementIndex + 1), this._currentPlayerMana, true);
			drawScale = lerpValue;
			if (elementIndex == this._lastStarFillingIndex && lerpValue > 0f)
			{
				drawScale += Main.cursorScale - 1f;
			}
		}

		// Token: 0x0600393C RID: 14652 RVA: 0x0060BC00 File Offset: 0x00609E00
		private void PrepareFields(Player player)
		{
			PlayerStatsSnapshot playerStatsSnapshot = new PlayerStatsSnapshot(player);
			this._playerLifeFruitCount = playerStatsSnapshot.LifeFruitCount;
			this._lifePerHeart = playerStatsSnapshot.LifePerSegment;
			this._currentPlayerLife = (float)playerStatsSnapshot.Life;
			this._manaPerStar = playerStatsSnapshot.ManaPerSegment;
			this._heartCountRow1 = Utils.Clamp<int>((int)((float)playerStatsSnapshot.LifeMax / this._lifePerHeart), 0, 10);
			this._heartCountRow2 = Utils.Clamp<int>((int)((float)(playerStatsSnapshot.LifeMax - 200) / this._lifePerHeart), 0, 10);
			int lastHeartFillingIndex = (int)((float)playerStatsSnapshot.Life / this._lifePerHeart);
			this._lastHeartFillingIndex = lastHeartFillingIndex;
			this._lastHeartPanelIndex = this._heartCountRow1 + this._heartCountRow2 - 1;
			this._starCount = (int)((float)playerStatsSnapshot.ManaMax / this._manaPerStar);
			this._currentPlayerMana = (float)playerStatsSnapshot.Mana;
			this._lastStarFillingIndex = (int)(this._currentPlayerMana / this._manaPerStar);
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x0060BCE8 File Offset: 0x00609EE8
		public void TryToHover()
		{
			if (this._hoverLife)
			{
				CommonResourceBarMethods.DrawLifeMouseOver();
			}
			if (this._hoverMana)
			{
				CommonResourceBarMethods.DrawManaMouseOver();
			}
		}

		// Token: 0x04006845 RID: 26693
		private float _currentPlayerLife;

		// Token: 0x04006846 RID: 26694
		private float _lifePerHeart;

		// Token: 0x04006847 RID: 26695
		private int _playerLifeFruitCount;

		// Token: 0x04006848 RID: 26696
		private int _lastHeartFillingIndex;

		// Token: 0x04006849 RID: 26697
		private int _lastHeartPanelIndex;

		// Token: 0x0400684A RID: 26698
		private int _heartCountRow1;

		// Token: 0x0400684B RID: 26699
		private int _heartCountRow2;

		// Token: 0x0400684C RID: 26700
		private int _starCount;

		// Token: 0x0400684D RID: 26701
		private int _lastStarFillingIndex;

		// Token: 0x0400684E RID: 26702
		private float _manaPerStar;

		// Token: 0x0400684F RID: 26703
		private float _currentPlayerMana;

		// Token: 0x04006850 RID: 26704
		private Asset<Texture2D> _heartLeft;

		// Token: 0x04006851 RID: 26705
		private Asset<Texture2D> _heartMiddle;

		// Token: 0x04006852 RID: 26706
		private Asset<Texture2D> _heartRight;

		// Token: 0x04006853 RID: 26707
		private Asset<Texture2D> _heartRightFancy;

		// Token: 0x04006854 RID: 26708
		private Asset<Texture2D> _heartFill;

		// Token: 0x04006855 RID: 26709
		private Asset<Texture2D> _heartFillHoney;

		// Token: 0x04006856 RID: 26710
		private Asset<Texture2D> _heartSingleFancy;

		// Token: 0x04006857 RID: 26711
		private Asset<Texture2D> _starTop;

		// Token: 0x04006858 RID: 26712
		private Asset<Texture2D> _starMiddle;

		// Token: 0x04006859 RID: 26713
		private Asset<Texture2D> _starBottom;

		// Token: 0x0400685A RID: 26714
		private Asset<Texture2D> _starSingle;

		// Token: 0x0400685B RID: 26715
		private Asset<Texture2D> _starFill;

		// Token: 0x0400685C RID: 26716
		private bool _hoverLife;

		// Token: 0x0400685D RID: 26717
		private bool _hoverMana;

		// Token: 0x0400685E RID: 26718
		private bool _drawText;
	}
}
