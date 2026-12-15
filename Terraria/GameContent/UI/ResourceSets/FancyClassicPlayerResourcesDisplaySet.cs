using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x0200082A RID: 2090
	public class FancyClassicPlayerResourcesDisplaySet : IPlayerResourcesDisplaySet, IConfigKeyHolder
	{
		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x0600416F RID: 16751 RVA: 0x006399F5 File Offset: 0x00637BF5
		// (set) Token: 0x06004170 RID: 16752 RVA: 0x006399FD File Offset: 0x00637BFD
		public string NameKey { get; private set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06004171 RID: 16753 RVA: 0x00639A06 File Offset: 0x00637C06
		// (set) Token: 0x06004172 RID: 16754 RVA: 0x00639A0E File Offset: 0x00637C0E
		public string ConfigKey { get; private set; }

		// Token: 0x06004173 RID: 16755 RVA: 0x00639A18 File Offset: 0x00637C18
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

		// Token: 0x06004174 RID: 16756 RVA: 0x00639BC0 File Offset: 0x00637DC0
		public void Draw()
		{
			Player localPlayer = Main.LocalPlayer;
			SpriteBatch spriteBatch = Main.spriteBatch;
			this.PrepareFields(localPlayer);
			this.DrawLifeBar(spriteBatch);
			this.DrawManaBar(spriteBatch);
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x00639BF0 File Offset: 0x00637DF0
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

		// Token: 0x06004176 RID: 16758 RVA: 0x00639E98 File Offset: 0x00638098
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

		// Token: 0x06004177 RID: 16759 RVA: 0x0063A02C File Offset: 0x0063822C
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

		// Token: 0x06004178 RID: 16760 RVA: 0x0063A16C File Offset: 0x0063836C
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

		// Token: 0x06004179 RID: 16761 RVA: 0x0063A214 File Offset: 0x00638414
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

		// Token: 0x0600417A RID: 16762 RVA: 0x0063A2B8 File Offset: 0x006384B8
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

		// Token: 0x0600417B RID: 16763 RVA: 0x0063A348 File Offset: 0x00638548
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

		// Token: 0x0600417C RID: 16764 RVA: 0x0063A3C0 File Offset: 0x006385C0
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

		// Token: 0x0600417D RID: 16765 RVA: 0x0063A434 File Offset: 0x00638634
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

		// Token: 0x0600417E RID: 16766 RVA: 0x0063A51C File Offset: 0x0063871C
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

		// Token: 0x04006CD5 RID: 27861
		private float _currentPlayerLife;

		// Token: 0x04006CD6 RID: 27862
		private float _lifePerHeart;

		// Token: 0x04006CD7 RID: 27863
		private int _playerLifeFruitCount;

		// Token: 0x04006CD8 RID: 27864
		private int _lastHeartFillingIndex;

		// Token: 0x04006CD9 RID: 27865
		private int _lastHeartPanelIndex;

		// Token: 0x04006CDA RID: 27866
		private int _heartCountRow1;

		// Token: 0x04006CDB RID: 27867
		private int _heartCountRow2;

		// Token: 0x04006CDC RID: 27868
		private int _starCount;

		// Token: 0x04006CDD RID: 27869
		private int _lastStarFillingIndex;

		// Token: 0x04006CDE RID: 27870
		private float _manaPerStar;

		// Token: 0x04006CDF RID: 27871
		private float _currentPlayerMana;

		// Token: 0x04006CE0 RID: 27872
		private Asset<Texture2D> _heartLeft;

		// Token: 0x04006CE1 RID: 27873
		private Asset<Texture2D> _heartMiddle;

		// Token: 0x04006CE2 RID: 27874
		private Asset<Texture2D> _heartRight;

		// Token: 0x04006CE3 RID: 27875
		private Asset<Texture2D> _heartRightFancy;

		// Token: 0x04006CE4 RID: 27876
		private Asset<Texture2D> _heartFill;

		// Token: 0x04006CE5 RID: 27877
		private Asset<Texture2D> _heartFillHoney;

		// Token: 0x04006CE6 RID: 27878
		private Asset<Texture2D> _heartSingleFancy;

		// Token: 0x04006CE7 RID: 27879
		private Asset<Texture2D> _starTop;

		// Token: 0x04006CE8 RID: 27880
		private Asset<Texture2D> _starMiddle;

		// Token: 0x04006CE9 RID: 27881
		private Asset<Texture2D> _starBottom;

		// Token: 0x04006CEA RID: 27882
		private Asset<Texture2D> _starSingle;

		// Token: 0x04006CEB RID: 27883
		private Asset<Texture2D> _starFill;

		// Token: 0x04006CEC RID: 27884
		private bool _hoverLife;

		// Token: 0x04006CED RID: 27885
		private bool _hoverMana;

		// Token: 0x04006CEE RID: 27886
		private bool _drawText;
	}
}
