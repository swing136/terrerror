using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Terraria.GameContent.Creative
{
	// Token: 0x02000912 RID: 2322
	public class CreativePowersHelper
	{
		// Token: 0x060047F6 RID: 18422 RVA: 0x0069E40A File Offset: 0x0069C60A
		private static Asset<Texture2D> GetPowerIconAsset(string path)
		{
			return Main.Assets.Request<Texture2D>(path, 1);
		}

		// Token: 0x060047F7 RID: 18423 RVA: 0x0069E418 File Offset: 0x0069C618
		public static UIImageFramed GetIconImage(Point iconLocation)
		{
			Asset<Texture2D> powerIconAsset = CreativePowersHelper.GetPowerIconAsset("Images/UI/Creative/Infinite_Powers");
			return new UIImageFramed(powerIconAsset, powerIconAsset.Frame(21, 1, iconLocation.X, iconLocation.Y, 0, 0))
			{
				MarginLeft = 4f,
				MarginTop = 4f,
				VAlign = 0.5f,
				HAlign = 1f,
				IgnoresMouseInteraction = true
			};
		}

		// Token: 0x060047F8 RID: 18424 RVA: 0x0069E480 File Offset: 0x0069C680
		public static GroupOptionButton<bool> CreateToggleButton(CreativePowerUIElementRequestInfo info)
		{
			GroupOptionButton<bool> groupOptionButton = new GroupOptionButton<bool>(true, null, null, Color.White, null, 0.8f, 0.5f, 10f);
			groupOptionButton.Width = new StyleDimension((float)info.PreferredButtonWidth, 0f);
			groupOptionButton.Height = new StyleDimension((float)info.PreferredButtonHeight, 0f);
			groupOptionButton.ShowHighlightWhenSelected = false;
			groupOptionButton.SetCurrentOption(false);
			groupOptionButton.SetColorsBasedOnSelectionState(new Color(152, 175, 235), Colors.InventoryDefaultColor, 1f, 0.7f);
			groupOptionButton.SetColorsBasedOnSelectionState(Main.OurFavoriteColor, Colors.InventoryDefaultColor, 1f, 0.7f);
			return groupOptionButton;
		}

		// Token: 0x060047F9 RID: 18425 RVA: 0x0069E52C File Offset: 0x0069C72C
		public static GroupOptionButton<bool> CreateSimpleButton(CreativePowerUIElementRequestInfo info)
		{
			GroupOptionButton<bool> groupOptionButton = new GroupOptionButton<bool>(true, null, null, Color.White, null, 0.8f, 0.5f, 10f);
			groupOptionButton.Width = new StyleDimension((float)info.PreferredButtonWidth, 0f);
			groupOptionButton.Height = new StyleDimension((float)info.PreferredButtonHeight, 0f);
			groupOptionButton.ShowHighlightWhenSelected = false;
			groupOptionButton.SetCurrentOption(false);
			groupOptionButton.SetColorsBasedOnSelectionState(new Color(152, 175, 235), Colors.InventoryDefaultColor, 1f, 0.7f);
			return groupOptionButton;
		}

		// Token: 0x060047FA RID: 18426 RVA: 0x0069E5BC File Offset: 0x0069C7BC
		public static GroupOptionButton<T> CreateCategoryButton<T>(CreativePowerUIElementRequestInfo info, T option, T currentOption) where T : IConvertible, IEquatable<T>
		{
			GroupOptionButton<T> groupOptionButton = new GroupOptionButton<T>(option, null, null, Color.White, null, 0.8f, 0.5f, 10f);
			groupOptionButton.Width = new StyleDimension((float)info.PreferredButtonWidth, 0f);
			groupOptionButton.Height = new StyleDimension((float)info.PreferredButtonHeight, 0f);
			groupOptionButton.ShowHighlightWhenSelected = false;
			groupOptionButton.SetCurrentOption(currentOption);
			groupOptionButton.SetColorsBasedOnSelectionState(new Color(152, 175, 235), Colors.InventoryDefaultColor, 1f, 0.7f);
			return groupOptionButton;
		}

		// Token: 0x060047FB RID: 18427 RVA: 0x0069E64C File Offset: 0x0069C84C
		public static void AddPermissionTextIfNeeded(ICreativePower power, ref string originalText)
		{
			if (!CreativePowersHelper.IsAvailableForPlayer(power, Main.myPlayer))
			{
				string textValue = Language.GetTextValue("CreativePowers.CantUsePowerBecauseOfNoPermissionFromServer");
				originalText = originalText + "\n" + textValue;
			}
		}

		// Token: 0x060047FC RID: 18428 RVA: 0x0069E680 File Offset: 0x0069C880
		public static void AddDescriptionIfNeeded(ref string originalText, string descriptionKey)
		{
			if (!CreativePowerSettings.ShouldPowersBeElaborated)
			{
				return;
			}
			string textValue = Language.GetTextValue(descriptionKey);
			originalText = originalText + "\n" + textValue;
		}

		// Token: 0x060047FD RID: 18429 RVA: 0x0069E6AC File Offset: 0x0069C8AC
		public static void AddUnlockTextIfNeeded(ref string originalText, bool needed, string descriptionKey)
		{
			if (needed)
			{
				return;
			}
			string textValue = Language.GetTextValue(descriptionKey);
			originalText = originalText + "\n" + textValue;
		}

		// Token: 0x060047FE RID: 18430 RVA: 0x0069E6D4 File Offset: 0x0069C8D4
		public static UIVerticalSlider CreateSlider(Func<float> GetSliderValueMethod, Action<float> SetValueKeyboardMethod, Action SetValueGamepadMethod)
		{
			return new UIVerticalSlider(GetSliderValueMethod, SetValueKeyboardMethod, SetValueGamepadMethod, Color.Red)
			{
				Width = new StyleDimension(12f, 0f),
				Height = new StyleDimension(-10f, 1f),
				Left = new StyleDimension(6f, 0f),
				HAlign = 0f,
				VAlign = 0.5f,
				EmptyColor = Color.OrangeRed,
				FilledColor = Color.CornflowerBlue
			};
		}

		// Token: 0x060047FF RID: 18431 RVA: 0x0069E759 File Offset: 0x0069C959
		public static void UpdateUseMouseInterface(UIElement affectedElement)
		{
			if (affectedElement.IsMouseHovering)
			{
				Main.LocalPlayer.mouseInterface = true;
			}
		}

		// Token: 0x06004800 RID: 18432 RVA: 0x0069E770 File Offset: 0x0069C970
		public static void UpdateUnlockStateByPower(ICreativePower power, UIElement button, Color colorWhenSelected)
		{
			IGroupOptionButton asButton = button as IGroupOptionButton;
			if (asButton == null)
			{
				return;
			}
			button.OnUpdate += delegate(UIElement element)
			{
				CreativePowersHelper.UpdateUnlockStateByPowerInternal(power, colorWhenSelected, asButton);
			};
		}

		// Token: 0x06004801 RID: 18433 RVA: 0x0069E7B8 File Offset: 0x0069C9B8
		public static bool IsAvailableForPlayer(ICreativePower power, int playerIndex)
		{
			switch (power.CurrentPermissionLevel)
			{
			default:
				return false;
			case PowerPermissionLevel.CanBeChangedByHostAlone:
				return Main.netMode == 0 || Main.countsAsHostForGameplay[playerIndex];
			case PowerPermissionLevel.CanBeChangedByEveryone:
				return true;
			}
		}

		// Token: 0x06004802 RID: 18434 RVA: 0x0069E7F4 File Offset: 0x0069C9F4
		private static void UpdateUnlockStateByPowerInternal(ICreativePower power, Color colorWhenSelected, IGroupOptionButton asButton)
		{
			bool isUnlocked = power.GetIsUnlocked();
			bool flag = !CreativePowersHelper.IsAvailableForPlayer(power, Main.myPlayer);
			asButton.SetBorderColor(flag ? Color.DimGray : Color.White);
			if (flag)
			{
				asButton.SetColorsBasedOnSelectionState(new Color(60, 60, 60), new Color(60, 60, 60), 0.7f, 0.7f);
				return;
			}
			if (isUnlocked)
			{
				asButton.SetColorsBasedOnSelectionState(colorWhenSelected, Colors.InventoryDefaultColor, 1f, 0.7f);
				return;
			}
			asButton.SetColorsBasedOnSelectionState(Color.Crimson, Color.Red, 0.7f, 0.7f);
		}

		// Token: 0x0400722F RID: 29231
		public const int TextureIconColumns = 21;

		// Token: 0x04007230 RID: 29232
		public const int TextureIconRows = 1;

		// Token: 0x04007231 RID: 29233
		public static Color CommonSelectedColor = new Color(152, 175, 235);

		// Token: 0x02000913 RID: 2323
		public class CreativePowerIconLocations
		{
			// Token: 0x04007232 RID: 29234
			public static readonly Point Unassigned = new Point(0, 0);

			// Token: 0x04007233 RID: 29235
			public static readonly Point Deprecated = new Point(0, 0);

			// Token: 0x04007234 RID: 29236
			public static readonly Point ItemDuplication = new Point(0, 0);

			// Token: 0x04007235 RID: 29237
			public static readonly Point ItemResearch = new Point(1, 0);

			// Token: 0x04007236 RID: 29238
			public static readonly Point TimeCategory = new Point(2, 0);

			// Token: 0x04007237 RID: 29239
			public static readonly Point WeatherCategory = new Point(3, 0);

			// Token: 0x04007238 RID: 29240
			public static readonly Point EnemyStrengthSlider = new Point(4, 0);

			// Token: 0x04007239 RID: 29241
			public static readonly Point GameEvents = new Point(5, 0);

			// Token: 0x0400723A RID: 29242
			public static readonly Point Godmode = new Point(6, 0);

			// Token: 0x0400723B RID: 29243
			public static readonly Point BlockPlacementRange = new Point(7, 0);

			// Token: 0x0400723C RID: 29244
			public static readonly Point StopBiomeSpread = new Point(8, 0);

			// Token: 0x0400723D RID: 29245
			public static readonly Point EnemySpawnRate = new Point(9, 0);

			// Token: 0x0400723E RID: 29246
			public static readonly Point FreezeTime = new Point(10, 0);

			// Token: 0x0400723F RID: 29247
			public static readonly Point TimeDawn = new Point(11, 0);

			// Token: 0x04007240 RID: 29248
			public static readonly Point TimeNoon = new Point(12, 0);

			// Token: 0x04007241 RID: 29249
			public static readonly Point TimeDusk = new Point(13, 0);

			// Token: 0x04007242 RID: 29250
			public static readonly Point TimeMidnight = new Point(14, 0);

			// Token: 0x04007243 RID: 29251
			public static readonly Point WindDirection = new Point(15, 0);

			// Token: 0x04007244 RID: 29252
			public static readonly Point WindFreeze = new Point(16, 0);

			// Token: 0x04007245 RID: 29253
			public static readonly Point RainStrength = new Point(17, 0);

			// Token: 0x04007246 RID: 29254
			public static readonly Point RainFreeze = new Point(18, 0);

			// Token: 0x04007247 RID: 29255
			public static readonly Point ModifyTime = new Point(19, 0);

			// Token: 0x04007248 RID: 29256
			public static readonly Point PersonalCategory = new Point(20, 0);
		}
	}
}
