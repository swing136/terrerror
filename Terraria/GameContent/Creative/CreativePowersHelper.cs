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
	// Token: 0x020006CC RID: 1740
	public class CreativePowersHelper
	{
		// Token: 0x060037BD RID: 14269 RVA: 0x005ED18A File Offset: 0x005EB38A
		private static Asset<Texture2D> GetPowerIconAsset(string path)
		{
			return Main.Assets.Request<Texture2D>(path, 1);
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x005ED198 File Offset: 0x005EB398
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

		// Token: 0x060037BF RID: 14271 RVA: 0x005ED200 File Offset: 0x005EB400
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

		// Token: 0x060037C0 RID: 14272 RVA: 0x005ED2AC File Offset: 0x005EB4AC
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

		// Token: 0x060037C1 RID: 14273 RVA: 0x005ED33C File Offset: 0x005EB53C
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

		// Token: 0x060037C2 RID: 14274 RVA: 0x005ED3CC File Offset: 0x005EB5CC
		public static void AddPermissionTextIfNeeded(ICreativePower power, ref string originalText)
		{
			if (!CreativePowersHelper.IsAvailableForPlayer(power, Main.myPlayer))
			{
				string textValue = Language.GetTextValue("CreativePowers.CantUsePowerBecauseOfNoPermissionFromServer");
				originalText = originalText + "\n" + textValue;
			}
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x005ED400 File Offset: 0x005EB600
		public static void AddDescriptionIfNeeded(ref string originalText, string descriptionKey)
		{
			if (!CreativePowerSettings.ShouldPowersBeElaborated)
			{
				return;
			}
			string textValue = Language.GetTextValue(descriptionKey);
			originalText = originalText + "\n" + textValue;
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x005ED42C File Offset: 0x005EB62C
		public static void AddUnlockTextIfNeeded(ref string originalText, bool needed, string descriptionKey)
		{
			if (needed)
			{
				return;
			}
			string textValue = Language.GetTextValue(descriptionKey);
			originalText = originalText + "\n" + textValue;
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x005ED454 File Offset: 0x005EB654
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

		// Token: 0x060037C6 RID: 14278 RVA: 0x005ED4D9 File Offset: 0x005EB6D9
		public static void UpdateUseMouseInterface(UIElement affectedElement)
		{
			if (affectedElement.IsMouseHovering)
			{
				Main.LocalPlayer.mouseInterface = true;
			}
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x005ED4F0 File Offset: 0x005EB6F0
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

		// Token: 0x060037C8 RID: 14280 RVA: 0x005ED538 File Offset: 0x005EB738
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

		// Token: 0x060037C9 RID: 14281 RVA: 0x005ED574 File Offset: 0x005EB774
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

		// Token: 0x040065C3 RID: 26051
		public const int TextureIconColumns = 21;

		// Token: 0x040065C4 RID: 26052
		public const int TextureIconRows = 1;

		// Token: 0x040065C5 RID: 26053
		public static Color CommonSelectedColor = new Color(152, 175, 235);

		// Token: 0x020006CD RID: 1741
		public class CreativePowerIconLocations
		{
			// Token: 0x040065C6 RID: 26054
			public static readonly Point Unassigned = new Point(0, 0);

			// Token: 0x040065C7 RID: 26055
			public static readonly Point Deprecated = new Point(0, 0);

			// Token: 0x040065C8 RID: 26056
			public static readonly Point ItemDuplication = new Point(0, 0);

			// Token: 0x040065C9 RID: 26057
			public static readonly Point ItemResearch = new Point(1, 0);

			// Token: 0x040065CA RID: 26058
			public static readonly Point TimeCategory = new Point(2, 0);

			// Token: 0x040065CB RID: 26059
			public static readonly Point WeatherCategory = new Point(3, 0);

			// Token: 0x040065CC RID: 26060
			public static readonly Point EnemyStrengthSlider = new Point(4, 0);

			// Token: 0x040065CD RID: 26061
			public static readonly Point GameEvents = new Point(5, 0);

			// Token: 0x040065CE RID: 26062
			public static readonly Point Godmode = new Point(6, 0);

			// Token: 0x040065CF RID: 26063
			public static readonly Point BlockPlacementRange = new Point(7, 0);

			// Token: 0x040065D0 RID: 26064
			public static readonly Point StopBiomeSpread = new Point(8, 0);

			// Token: 0x040065D1 RID: 26065
			public static readonly Point EnemySpawnRate = new Point(9, 0);

			// Token: 0x040065D2 RID: 26066
			public static readonly Point FreezeTime = new Point(10, 0);

			// Token: 0x040065D3 RID: 26067
			public static readonly Point TimeDawn = new Point(11, 0);

			// Token: 0x040065D4 RID: 26068
			public static readonly Point TimeNoon = new Point(12, 0);

			// Token: 0x040065D5 RID: 26069
			public static readonly Point TimeDusk = new Point(13, 0);

			// Token: 0x040065D6 RID: 26070
			public static readonly Point TimeMidnight = new Point(14, 0);

			// Token: 0x040065D7 RID: 26071
			public static readonly Point WindDirection = new Point(15, 0);

			// Token: 0x040065D8 RID: 26072
			public static readonly Point WindFreeze = new Point(16, 0);

			// Token: 0x040065D9 RID: 26073
			public static readonly Point RainStrength = new Point(17, 0);

			// Token: 0x040065DA RID: 26074
			public static readonly Point RainFreeze = new Point(18, 0);

			// Token: 0x040065DB RID: 26075
			public static readonly Point ModifyTime = new Point(19, 0);

			// Token: 0x040065DC RID: 26076
			public static readonly Point PersonalCategory = new Point(20, 0);
		}
	}
}
