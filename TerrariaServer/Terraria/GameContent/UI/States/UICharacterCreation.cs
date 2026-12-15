using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using ReLogic.Content;
using ReLogic.OS;
using Terraria.Audio;
using Terraria.GameContent.Creative;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Initializers;
using Terraria.IO;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x0200062A RID: 1578
	public class UICharacterCreation : UIState, IHaveBackButtonCommand
	{
		// Token: 0x0600377A RID: 14202 RVA: 0x005FA5A8 File Offset: 0x005F87A8
		public UICharacterCreation(Player player)
		{
			this._player = player;
			this._player.difficulty = 0;
			this._tips = new GameTipsDisplay(new CharacterCreationTipsProvider());
			this.BuildPage();
			this.initialState = this.GetPlayerTemplateValues();
			UICharacterCreation.dirty = false;
		}

		// Token: 0x0600377B RID: 14203 RVA: 0x005FA6B1 File Offset: 0x005F88B1
		public override void Update(GameTime gameTime)
		{
			this._playedVoicePreviewThisFrame = false;
			base.Update(gameTime);
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x005FA6C4 File Offset: 0x005F88C4
		private void BuildPage()
		{
			base.RemoveAllChildren();
			int num = 4;
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.FromPixels(500f),
				Height = StyleDimension.FromPixels((float)(380 + num)),
				Top = StyleDimension.FromPixels(220f),
				HAlign = 0.5f,
				VAlign = 0f
			};
			uielement.SetPadding(0f);
			base.Append(uielement);
			UIPanel uipanel = new UIPanel
			{
				Width = StyleDimension.FromPercent(1f),
				Height = StyleDimension.FromPixels(uielement.Height.Pixels - 150f - (float)num),
				Top = StyleDimension.FromPixels(50f),
				BackgroundColor = new Color(33, 43, 79) * 0.8f
			};
			uipanel.SetPadding(0f);
			uielement.Append(uipanel);
			this.MakeBackAndCreatebuttons(uielement);
			this.MakeCharPreview(uipanel);
			UIElement uielement2 = new UIElement
			{
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(50f, 0f)
			};
			uielement2.SetPadding(0f);
			uielement2.PaddingTop = 4f;
			uielement2.PaddingBottom = 0f;
			uipanel.Append(uielement2);
			UIElement uielement3 = new UIElement
			{
				Top = StyleDimension.FromPixelsAndPercent(uielement2.Height.Pixels + 6f, 0f),
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(uipanel.Height.Pixels - 70f, 0f)
			};
			uielement3.SetPadding(0f);
			uielement3.PaddingTop = 3f;
			uielement3.PaddingBottom = 0f;
			uipanel.Append(uielement3);
			this._topContainer = uielement2;
			this._middleContainer = uielement3;
			this.MakeInfoMenu(uielement3);
			this.MakeHSLMenu(uielement3);
			this.MakeHairstylesMenu(uielement3);
			this.MakeClothStylesMenu(uielement3);
			this.MakeCategoriesBar(uielement2);
			this.Click_CharInfo(null, null);
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x005FA8DC File Offset: 0x005F8ADC
		private void MakeCharPreview(UIPanel container)
		{
			float num = 70f;
			for (float num2 = 0f; num2 < 1f; num2 += 1f)
			{
				UICharacter uicharacter = new UICharacter(this._player, true, false, 1.5f, false)
				{
					Width = StyleDimension.FromPixels(80f),
					Height = StyleDimension.FromPixelsAndPercent(80f, 0f),
					Top = StyleDimension.FromPixelsAndPercent(-num, 0f),
					VAlign = 0f,
					HAlign = 0.5f
				};
				uicharacter.PrepareAction = new Action(this.PreparePreview_Main);
				container.Append(uicharacter);
			}
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x005FA988 File Offset: 0x005F8B88
		private void MakeHairstylesMenu(UIElement middleInnerPanel)
		{
			Main.Hairstyles.UpdateUnlocks();
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.FromPixelsAndPercent(-10f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				HAlign = 0.5f,
				VAlign = 0.5f,
				Top = StyleDimension.FromPixels(6f)
			};
			middleInnerPanel.Append(uielement);
			uielement.SetPadding(0f);
			UIList uilist = new UIList
			{
				Width = StyleDimension.FromPixelsAndPercent(-18f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(-6f, 1f)
			};
			uilist.SetPadding(4f);
			uielement.Append(uilist);
			UIScrollbar uiscrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Blue)
			{
				HAlign = 1f,
				Height = StyleDimension.FromPixelsAndPercent(-30f, 1f),
				Top = StyleDimension.FromPixels(10f)
			};
			uiscrollbar.SetView(100f, 1000f);
			uilist.SetScrollbar(uiscrollbar);
			uielement.Append(uiscrollbar);
			int count = Main.Hairstyles.AvailableHairstyles.Count;
			UIElement uielement2 = new UIElement
			{
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent((float)(48 * (count / 10 + ((count % 10 == 0) ? 0 : 1))), 0f)
			};
			uilist.Add(uielement2);
			uielement2.SetPadding(0f);
			for (int i = 0; i < count; i++)
			{
				UIHairStyleButton uihairStyleButton = new UIHairStyleButton(this._player, Main.Hairstyles.AvailableHairstyles[i])
				{
					Left = StyleDimension.FromPixels((float)(i % 10) * 46f + 6f),
					Top = StyleDimension.FromPixels((float)(i / 10) * 48f + 1f)
				};
				uihairStyleButton.SetSnapPoint("Middle", i, null, null);
				uihairStyleButton.SkipRenderingContent(i);
				uihairStyleButton.OnLeftMouseDown += this.RecordThatHairWasSelected;
				uielement2.Append(uihairStyleButton);
			}
			this._hairstylesContainer = uielement;
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x005FABBD File Offset: 0x005F8DBD
		private void RecordThatHairWasSelected(UIMouseEvent evt, UIElement listeningElement)
		{
			this._lastSelectedHairstyle = new int?(this._player.hair);
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x005FABD8 File Offset: 0x005F8DD8
		private void MakeClothStylesMenu(UIElement middleInnerPanel)
		{
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				HAlign = 0.5f,
				VAlign = 0.5f
			};
			middleInnerPanel.Append(uielement);
			uielement.SetPadding(0f);
			int num = 0;
			for (int i = 0; i < this._validClothStyles.Length; i++)
			{
				int num2 = 19;
				if (i >= this._validClothStyles.Length / 2)
				{
					num2 += 10;
				}
				else
				{
					num2 -= 8;
				}
				UIClothStyleButton uiclothStyleButton = new UIClothStyleButton(this._player, this._validClothStyles[i], new Action(this.PreparePreview_ClothStyle))
				{
					Left = StyleDimension.FromPixels((float)i * 46f + (float)num2),
					Top = StyleDimension.FromPixels((float)num)
				};
				uiclothStyleButton.OnLeftMouseDown += this.Click_CharClothStyle;
				uiclothStyleButton.SetSnapPoint("Middle", i, null, null);
				uielement.Append(uiclothStyleButton);
			}
			int num3 = 15;
			int num4 = 60;
			UIElement uielement2 = new UIElement
			{
				Width = StyleDimension.FromPixels(170f),
				Height = StyleDimension.FromPixels(50f),
				HAlign = 0f,
				Left = new StyleDimension((float)num4 - 34f, 0.5f),
				VAlign = 1f,
				Top = StyleDimension.FromPixels((float)(-(float)num3 - 7))
			};
			uielement.Append(uielement2);
			UIColoredImageButton uicoloredImageButton = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Item_" + 271, 1), true)
			{
				VAlign = 0.5f,
				HAlign = 0f,
				Left = StyleDimension.FromPixelsAndPercent(0f, 0f)
			};
			uicoloredImageButton.SetColor(this._player.hairColor);
			uicoloredImageButton.OnLeftMouseDown += this.EquipArmorNone;
			uielement2.Append(uicoloredImageButton);
			UIColoredImageButton uicoloredImageButton2 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Item_" + 5660, 1), true)
			{
				VAlign = 0.5f,
				HAlign = 0.5f
			};
			uicoloredImageButton2.OnLeftMouseDown += this.EquipArmorHallowed;
			uielement2.Append(uicoloredImageButton2);
			UIColoredImageButton uicoloredImageButton3 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Item_" + 91, 1), true)
			{
				VAlign = 0.5f,
				HAlign = 0.25f
			};
			uicoloredImageButton3.OnLeftMouseDown += this.EquipArmorSilver;
			uielement2.Append(uicoloredImageButton3);
			UIColoredImageButton uicoloredImageButton4 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Item_" + 239, 1), true)
			{
				VAlign = 0.5f,
				HAlign = 0.75f
			};
			uicoloredImageButton4.OnLeftMouseDown += this.EquipArmorFormal;
			uielement2.Append(uicoloredImageButton4);
			UIColoredImageButton uicoloredImageButton5 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/Item_" + 237, 1), true)
			{
				VAlign = 0.5f,
				HAlign = 1f
			};
			uicoloredImageButton5.OnLeftMouseDown += this.EquipArmorSwimming;
			uielement2.Append(uicoloredImageButton5);
			this._previewArmorButton = new UIElement[5];
			this._previewArmorButton[0] = uicoloredImageButton;
			this._previewArmorButton[1] = uicoloredImageButton2;
			this._previewArmorButton[2] = uicoloredImageButton3;
			this._previewArmorButton[3] = uicoloredImageButton4;
			this._previewArmorButton[4] = uicoloredImageButton5;
			this._previewArmorButton[0].SetSnapPoint("Preview", 0, null, null);
			this._previewArmorButton[2].SetSnapPoint("Preview", 1, null, null);
			this._previewArmorButton[1].SetSnapPoint("Preview", 2, null, null);
			this._previewArmorButton[3].SetSnapPoint("Preview", 3, null, null);
			this._previewArmorButton[4].SetSnapPoint("Preview", 4, null, null);
			UIElement uielement3 = new UIElement
			{
				Width = StyleDimension.FromPixels(100f),
				Height = StyleDimension.FromPixels(50f),
				HAlign = 0f,
				Left = new StyleDimension((float)num4, 0.5f),
				VAlign = 1f,
				Top = StyleDimension.FromPixels((float)(-(float)num3 + 38 - 9))
			};
			uielement.Append(uielement3);
			UIColoredImageButton uicoloredImageButton6 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Copy", 1), true)
			{
				VAlign = 0.5f,
				HAlign = 0f,
				Left = StyleDimension.FromPixelsAndPercent(0f, 0f)
			};
			uicoloredImageButton6.OnLeftMouseDown += this.Click_CopyPlayerTemplate;
			uielement3.Append(uicoloredImageButton6);
			this._copyTemplateButton = uicoloredImageButton6;
			UIColoredImageButton uicoloredImageButton7 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Paste", 1), true)
			{
				VAlign = 0.5f,
				HAlign = 0.5f
			};
			uicoloredImageButton7.OnLeftMouseDown += this.Click_PastePlayerTemplate;
			uielement3.Append(uicoloredImageButton7);
			this._pasteTemplateButton = uicoloredImageButton7;
			UIColoredImageButton uicoloredImageButton8 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Randomize", 1), true)
			{
				VAlign = 0.5f,
				HAlign = 1f
			};
			uicoloredImageButton8.OnLeftMouseDown += this.Click_RandomizePlayer;
			uielement3.Append(uicoloredImageButton8);
			this._randomizePlayerButton = uicoloredImageButton8;
			UIElement uielement4 = new UIElement
			{
				Width = StyleDimension.FromPixels(90f),
				Height = StyleDimension.FromPixels(50f),
				HAlign = 1f,
				Left = new StyleDimension((float)(-(float)num4), -0.5f),
				VAlign = 1f,
				Top = StyleDimension.FromPixels((float)(-(float)num3))
			};
			uielement.Append(uielement4);
			UIHorizontalSeparator element = new UIHorizontalSeparator(2, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-38f, 1f),
				HAlign = 0.5f,
				VAlign = 1f,
				Top = StyleDimension.FromPixelsAndPercent((float)(-52 - num3), 0f),
				Left = new StyleDimension(-3f, 0f),
				Color = Color.Lerp(Color.White, new Color(63, 65, 151, 255), 0.85f) * 0.9f
			};
			uielement.Append(element);
			Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/TexturePackButtons", 1);
			Asset<Texture2D> asset2 = Main.Assets.Request<Texture2D>("Images/UI/TexturePackButtonsOutline", 1);
			UIImageButton uiimageButton = new UIImageButton(asset, new Rectangle?(asset.Frame(2, 2, 0, 1, 0, 0)))
			{
				VAlign = 0.5f,
				HAlign = 0f,
				Left = StyleDimension.FromPixelsAndPercent(0f, 0f),
				BorderColor = Main.OurFavoriteColor
			};
			uiimageButton.SetVisibility(1f, 1f);
			uiimageButton.SetHoverImage(asset2, new Rectangle?(asset2.Frame(2, 2, 0, 1, 0, 0)));
			uiimageButton.OnLeftMouseDown += this.Click_VoiceCycleBack;
			uielement4.Append(uiimageButton);
			UIImageButton uiimageButton2 = new UIImageButton(asset, new Rectangle?(asset.Frame(2, 2, 1, 1, 0, 0)))
			{
				VAlign = 0.5f,
				HAlign = 1f,
				Left = StyleDimension.FromPixelsAndPercent(0f, 0f),
				BorderColor = Main.OurFavoriteColor
			};
			uiimageButton2.SetVisibility(1f, 1f);
			uiimageButton2.SetHoverImage(asset2, new Rectangle?(asset2.Frame(2, 2, 1, 1, 0, 0)));
			uiimageButton2.OnLeftMouseDown += this.Click_VoiceCycleForward;
			uielement4.Append(uiimageButton2);
			UIColoredImageButton uicoloredImageButton9 = new UIColoredImageButton(null, false)
			{
				VAlign = 0.5f,
				HAlign = 0.5f,
				Left = StyleDimension.FromPixelsAndPercent(0f, 0f),
				Width = StyleDimension.FromPixels(52f),
				Height = StyleDimension.FromPixels(52f)
			};
			UIImage uiimage = new UIImage(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Voice", 1))
			{
				VAlign = 0.5f,
				HAlign = 0.5f,
				IgnoresMouseInteraction = true,
				Color = Main.OurFavoriteColor
			};
			uiimage.OnUpdate += this.voiceIcon_OnUpdate;
			uicoloredImageButton9.Append(uiimage);
			UIText uitext = new UIText("", 0.85f, false)
			{
				VAlign = 1f,
				HAlign = 1f,
				TextOriginX = 0.5f,
				TextOriginY = 1f,
				Top = StyleDimension.FromPixels(-6f),
				Left = StyleDimension.FromPixels(-12f),
				ShadowColor = Color.Black * 0.3f
			};
			uitext.OnUpdate += this.voiceNumber_OnUpdate;
			uicoloredImageButton9.Append(uitext);
			uicoloredImageButton9.OnLeftMouseDown += this.Click_VoicePlay;
			uielement4.Append(uicoloredImageButton9);
			UIColoredSlider uicoloredSlider = new UIColoredSlider(LocalizedText.Empty, new Func<float>(this.GetPitchSlider), new Action<float>(this.SetPitchSlider_Keyboard), new Action(this.SetPitchSlider_GamePad), new Func<float, Color>(this.GetVoicePitchColorAt), Color.Transparent)
			{
				VAlign = 1f,
				HAlign = 0.5f,
				Width = StyleDimension.FromPixelsAndPercent(187f, 0f),
				Top = StyleDimension.FromPixels(-10f),
				Left = StyleDimension.FromPixels(55f)
			};
			uicoloredSlider.OnLeftMouseDown += this.Click_VoicePitch;
			uicoloredSlider.OnUpdate += this.PitchSliderUpdate;
			uicoloredSlider.SetSnapPoint("pitch", 0, null, new Vector2?(new Vector2(-93f, 16f)));
			uielement4.Append(uicoloredSlider);
			this._pitchSlider = uicoloredSlider;
			uiimageButton.SetSnapPoint("Low", 1, null, null);
			uicoloredImageButton9.SetSnapPoint("Low", 2, null, null);
			uiimageButton2.SetSnapPoint("Low", 3, null, null);
			this._voicePrevious = uiimageButton;
			this._voiceNext = uiimageButton2;
			this._voicePlay = uicoloredImageButton9;
			uicoloredImageButton6.SetSnapPoint("Low", 4, null, null);
			uicoloredImageButton7.SetSnapPoint("Low", 5, null, null);
			uicoloredImageButton8.SetSnapPoint("Low", 6, null, null);
			this._clothStylesContainer = uielement;
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x005FB748 File Offset: 0x005F9948
		private void EquipArmorNone(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._femaleArmor = (this._maleArmor = default(UICharacterCreation.ArmorAssignments));
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x005FB784 File Offset: 0x005F9984
		private void EquipArmorGold(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._femaleArmor = (this._maleArmor = new UICharacterCreation.ArmorAssignments
			{
				HeadItem = 92,
				BodyItem = 83,
				LegItem = 79
			});
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x005FB7DC File Offset: 0x005F99DC
		private void EquipArmorSilver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._femaleArmor = (this._maleArmor = new UICharacterCreation.ArmorAssignments
			{
				HeadItem = 91,
				BodyItem = 82,
				LegItem = 78
			});
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x005FB834 File Offset: 0x005F9A34
		private void EquipArmorFuneral(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._femaleArmor = (this._maleArmor = new UICharacterCreation.ArmorAssignments
			{
				HeadItem = 4704,
				BodyItem = 4705,
				LegItem = 4706
			});
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x005FB894 File Offset: 0x005F9A94
		private void EquipArmorHallowed(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._femaleArmor = (this._maleArmor = new UICharacterCreation.ArmorAssignments
			{
				HeadItem = 5660,
				BodyItem = 551,
				LegItem = 552
			});
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x005FB8F4 File Offset: 0x005F9AF4
		private void EquipArmorFormal(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._maleArmor = new UICharacterCreation.ArmorAssignments
			{
				HeadItem = 239,
				BodyItem = 240,
				LegItem = 241
			};
			this._femaleArmor = new UICharacterCreation.ArmorAssignments
			{
				HeadItem = 3478,
				BodyItem = 3479,
				LegItem = 0
			};
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x005FB978 File Offset: 0x005F9B78
		private void EquipArmorSwimming(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._maleArmor = new UICharacterCreation.ArmorAssignments
			{
				HeadItem = 237,
				BodyItem = 3785,
				LegItem = 5649
			};
			this._femaleArmor = new UICharacterCreation.ArmorAssignments
			{
				HeadItem = 237,
				BodyItem = 5646,
				LegItem = 5647,
				Accessory1Item = 208
			};
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x005FBA0C File Offset: 0x005F9C0C
		private void PreparePreview_Main()
		{
			this._player.direction = 1;
			this.TryAutoAssigningHair();
			this.UpdatePreviewItems();
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x005FBA26 File Offset: 0x005F9C26
		private void PreparePreview_ClothStyle()
		{
			this._player.direction = (this._player.Male ? 1 : -1);
			this.TryAutoAssigningHair();
			this.UpdatePreviewItems();
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x005FBA50 File Offset: 0x005F9C50
		private void TryAutoAssigningHair()
		{
			if (this._lastSelectedHairstyle != null)
			{
				return;
			}
			int hair;
			if (this._defaultHairstylesForClothStyle.TryGetValue(this._player.skinVariant, out hair))
			{
				this._player.hair = hair;
			}
		}

		// Token: 0x0600378B RID: 14219 RVA: 0x005FBA94 File Offset: 0x005F9C94
		private void UpdatePreviewItems()
		{
			UICharacterCreation.ArmorAssignments armorAssignments = this._femaleArmor;
			if (this._player.Male)
			{
				armorAssignments = this._maleArmor;
			}
			this._player.armor[0].SetDefaults(armorAssignments.HeadItem, null);
			this._player.armor[1].SetDefaults(armorAssignments.BodyItem, null);
			this._player.armor[2].SetDefaults(armorAssignments.LegItem, null);
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x005FBB08 File Offset: 0x005F9D08
		private void PitchSliderUpdate(UIElement affectedElement)
		{
			if (!this._pitchChanged)
			{
				return;
			}
			int num = this._pitchChangedCooldown - 1;
			this._pitchChangedCooldown = num;
			if (num > 0)
			{
				return;
			}
			this._pitchChanged = false;
			this.PlayVoicePreview();
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x005FBB40 File Offset: 0x005F9D40
		private void PitchChanged()
		{
			this._pitchChanged = true;
			this._pitchChangedCooldown = 3;
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x005FBB50 File Offset: 0x005F9D50
		private void SetPitchSlider_GamePad()
		{
			if (!PlayerInput.UsingGamepad)
			{
				return;
			}
			float pitchAmount = this._pitchAmount;
			float num = UILinksInitializer.HandleSliderHorizontalInput(Utils.Remap(this._pitchAmount, -1f, 1f, 0f, 1f, true), 0f, 1f, PlayerInput.CurrentProfile.InterfaceDeadzoneX, 0.35f);
			this._pitchAmount = Utils.Remap(num, 0f, 1f, -1f, 1f, true);
			num = this.RemapPitchSliderKnob(num);
			this._player.voicePitchOffset = Utils.Remap(num, 0f, 1f, -1f, 1f, true);
			if (pitchAmount != this._pitchAmount)
			{
				this.PitchChanged();
			}
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x005FBC08 File Offset: 0x005F9E08
		private float RemapPitchSliderKnob(float pitchSliderValue)
		{
			int num = 20;
			return (float)Math.Round((double)(pitchSliderValue * (float)num)) / (float)num;
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x005FBC28 File Offset: 0x005F9E28
		private void SetPitchSlider_Keyboard(float amount)
		{
			amount = this.RemapPitchSliderKnob(amount);
			float voicePitchOffset = this._player.voicePitchOffset;
			this._pitchAmount = (this._player.voicePitchOffset = Utils.Remap(amount, 0f, 1f, -1f, 1f, true));
			this._pitchChangedCooldown = 3;
			if (voicePitchOffset != this._player.voicePitchOffset)
			{
				this.PitchChanged();
			}
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x005FBC92 File Offset: 0x005F9E92
		private float GetPitchSlider()
		{
			return Utils.Remap(this.RemapPitchSliderKnob(this._pitchAmount), -1f, 1f, 0f, 1f, true);
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x005FBCBC File Offset: 0x005F9EBC
		private Color GetVoicePitchColorAt(float x)
		{
			float fromValue = (x * 4f + 0.5f) % 1f;
			float num = Utils.Remap(fromValue, 0f, 0.5f, 0f, 1f, true) * Utils.Remap(fromValue, 0.5f, 1f, 1f, 0f, true);
			float amount = num * num * num * num * num;
			return Color.Lerp(new Color(90, 90, 120), Color.White, amount);
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x005FBD38 File Offset: 0x005F9F38
		private void voiceNumber_OnUpdate(UIElement affectedElement)
		{
			int num = 0;
			int[] variantOrder = PlayerVoiceID.VariantOrder;
			for (int i = 0; i < variantOrder.Length; i++)
			{
				if (variantOrder[i] == this._player.voiceVariant)
				{
					num = i;
					break;
				}
			}
			(affectedElement as UIText).SetText((num + 1).ToString());
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x005FBD85 File Offset: 0x005F9F85
		private void voiceIcon_OnUpdate(UIElement affectedElement)
		{
			(affectedElement as UIImage).Color = PlayerVoiceID.Sets.Colors[this._player.voiceVariant];
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x005FBDA8 File Offset: 0x005F9FA8
		private void MakeCategoriesBar(UIElement categoryContainer)
		{
			float xPositionStart = -240f;
			float xPositionPerId = 48f;
			this._colorPickers = new UIColoredImageButton[10];
			categoryContainer.Append(this.CreateColorPicker(UICharacterCreation.CategoryId.HairColor, "Images/UI/CharCreation/ColorHair", xPositionStart, xPositionPerId));
			categoryContainer.Append(this.CreateColorPicker(UICharacterCreation.CategoryId.Eye, "Images/UI/CharCreation/ColorEye", xPositionStart, xPositionPerId));
			categoryContainer.Append(this.CreateColorPicker(UICharacterCreation.CategoryId.Skin, "Images/UI/CharCreation/ColorSkin", xPositionStart, xPositionPerId));
			categoryContainer.Append(this.CreateColorPicker(UICharacterCreation.CategoryId.Shirt, "Images/UI/CharCreation/ColorShirt", xPositionStart, xPositionPerId));
			categoryContainer.Append(this.CreateColorPicker(UICharacterCreation.CategoryId.Undershirt, "Images/UI/CharCreation/ColorUndershirt", xPositionStart, xPositionPerId));
			categoryContainer.Append(this.CreateColorPicker(UICharacterCreation.CategoryId.Pants, "Images/UI/CharCreation/ColorPants", xPositionStart, xPositionPerId));
			categoryContainer.Append(this.CreateColorPicker(UICharacterCreation.CategoryId.Shoes, "Images/UI/CharCreation/ColorShoes", xPositionStart, xPositionPerId));
			this._colorPickers[4].SetMiddleTexture(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/ColorEyeBack", 1));
			this._clothingStylesCategoryButton = this.CreatePickerWithoutClick(UICharacterCreation.CategoryId.Clothing, "Images/UI/CharCreation/ClothStyleMale", xPositionStart, xPositionPerId);
			this._clothingStylesCategoryButton.OnLeftMouseDown += this.Click_ClothStyles;
			this._clothingStylesCategoryButton.SetSnapPoint("Top", 1, null, null);
			categoryContainer.Append(this._clothingStylesCategoryButton);
			Asset<Texture2D> asset = Main.Assets.Request<Texture2D>("Images/UI/CharCreation/ColorCharacter", 1);
			this._clothingStylesCategoryButton.SetColor(Color.Transparent);
			for (int i = 0; i < this._characterPreviewLayers.Length; i++)
			{
				UIImageFramed uiimageFramed = new UIImageFramed(asset, asset.Frame(1, 7, 0, i, 0, 0))
				{
					HAlign = 0.5f,
					VAlign = 0.5f
				};
				this._characterPreviewLayers[i] = uiimageFramed;
				this._clothingStylesCategoryButton.Append(uiimageFramed);
				this._clothingStylesCategoryButton.OnUpdate += this._clothingStylesCategoryButton_OnUpdate;
			}
			this._hairStylesCategoryButton = this.CreatePickerWithoutClick(UICharacterCreation.CategoryId.HairStyle, "Images/UI/CharCreation/HairStyle_Hair", xPositionStart, xPositionPerId);
			this._hairStylesCategoryButton.OnLeftMouseDown += this.Click_HairStyles;
			this._hairStylesCategoryButton.SetMiddleTexture(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/HairStyle_Arrow", 1));
			this._hairStylesCategoryButton.SetSnapPoint("Top", 2, null, null);
			categoryContainer.Append(this._hairStylesCategoryButton);
			this._charInfoCategoryButton = this.CreatePickerWithoutClick(UICharacterCreation.CategoryId.CharInfo, "Images/UI/CharCreation/CharInfo", xPositionStart, xPositionPerId);
			this._charInfoCategoryButton.OnLeftMouseDown += this.Click_CharInfo;
			this._charInfoCategoryButton.SetSnapPoint("Top", 0, null, null);
			categoryContainer.Append(this._charInfoCategoryButton);
			this.UpdateColorPickers();
			UIHorizontalSeparator element = new UIHorizontalSeparator(2, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-25f, 1f),
				Top = StyleDimension.FromPixels(6f),
				Left = new StyleDimension(-2.5f, 0f),
				VAlign = 1f,
				HAlign = 0.5f,
				Color = Color.Lerp(Color.White, new Color(63, 65, 151, 255), 0.85f) * 0.9f
			};
			categoryContainer.Append(element);
			int num = 21;
			UIText uitext = new UIText(PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "HotbarMinus"), 1f, false)
			{
				Left = new StyleDimension((float)(-(float)num), 0f),
				VAlign = 0.5f,
				Top = new StyleDimension(-4f, 0f)
			};
			categoryContainer.Append(uitext);
			UIText uitext2 = new UIText(PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "HotbarMinus"), 1f, false)
			{
				HAlign = 1f,
				Left = new StyleDimension((float)(12 + num), 0f),
				VAlign = 0.5f,
				Top = new StyleDimension(-4f, 0f)
			};
			categoryContainer.Append(uitext2);
			this._helpGlyphLeft = uitext;
			this._helpGlyphRight = uitext2;
			categoryContainer.OnUpdate += this.UpdateHelpGlyphs;
		}

		// Token: 0x06003796 RID: 14230 RVA: 0x005FC1AC File Offset: 0x005FA3AC
		private void _clothingStylesCategoryButton_OnUpdate(UIElement affectedElement)
		{
			this._characterPreviewLayers[0].Color = this._player.hairColor;
			this._characterPreviewLayers[1].Color = this._player.eyeColor;
			this._characterPreviewLayers[2].Color = this._player.skinColor;
			this._characterPreviewLayers[3].Color = this._player.shirtColor;
			this._characterPreviewLayers[4].Color = this._player.underShirtColor;
			this._characterPreviewLayers[5].Color = this._player.pantsColor;
			this._characterPreviewLayers[6].Color = this._player.shoeColor;
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x005FC264 File Offset: 0x005FA464
		private void UpdateHelpGlyphs(UIElement element)
		{
			string text = "";
			string text2 = "";
			if (PlayerInput.UsingGamepad)
			{
				text = PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "HotbarMinus");
				text2 = PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "HotbarPlus");
			}
			this._helpGlyphLeft.SetText(text);
			this._helpGlyphRight.SetText(text2);
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x005FC2B4 File Offset: 0x005FA4B4
		private UIColoredImageButton CreateColorPicker(UICharacterCreation.CategoryId id, string texturePath, float xPositionStart, float xPositionPerId)
		{
			UIColoredImageButton uicoloredImageButton = new UIColoredImageButton(Main.Assets.Request<Texture2D>(texturePath, 1), false);
			this._colorPickers[(int)id] = uicoloredImageButton;
			uicoloredImageButton.VAlign = 0f;
			uicoloredImageButton.HAlign = 0f;
			uicoloredImageButton.Left.Set(xPositionStart + (float)id * xPositionPerId, 0.5f);
			uicoloredImageButton.OnLeftMouseDown += this.Click_ColorPicker;
			uicoloredImageButton.SetSnapPoint("Top", (int)id, null, null);
			return uicoloredImageButton;
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x005FC33C File Offset: 0x005FA53C
		private UIColoredImageButton CreatePickerWithoutClick(UICharacterCreation.CategoryId id, string texturePath, float xPositionStart, float xPositionPerId)
		{
			UIColoredImageButton uicoloredImageButton = new UIColoredImageButton(Main.Assets.Request<Texture2D>(texturePath, 1), false);
			uicoloredImageButton.VAlign = 0f;
			uicoloredImageButton.HAlign = 0f;
			uicoloredImageButton.Left.Set(xPositionStart + (float)id * xPositionPerId, 0.5f);
			return uicoloredImageButton;
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x005FC388 File Offset: 0x005FA588
		private void MakeInfoMenu(UIElement parentContainer)
		{
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				HAlign = 0.5f,
				VAlign = 0f
			};
			uielement.SetPadding(10f);
			uielement.PaddingBottom = 0f;
			uielement.PaddingTop = 0f;
			parentContainer.Append(uielement);
			UICharacterNameButton uicharacterNameButton = new UICharacterNameButton(Language.GetText("UI.WorldCreationName"), Language.GetText("UI.PlayerEmptyName"), null);
			uicharacterNameButton.Width = StyleDimension.FromPixelsAndPercent(0f, 1f);
			uicharacterNameButton.HAlign = 0.5f;
			uielement.Append(uicharacterNameButton);
			this._charName = uicharacterNameButton;
			uicharacterNameButton.OnLeftMouseDown += this.Click_Naming;
			uicharacterNameButton.SetSnapPoint("Middle", 0, null, null);
			float num = 4f;
			float num2 = 0f;
			float num3 = 0.4f;
			UIElement uielement2 = new UIElement
			{
				HAlign = 0f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(-num, num3),
				Height = StyleDimension.FromPixelsAndPercent(-50f, 1f)
			};
			uielement2.SetPadding(0f);
			uielement.Append(uielement2);
			UISlicedImage uislicedImage = new UISlicedImage(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/CategoryPanelHighlight", 1))
			{
				HAlign = 1f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(-num * 2f, 1f - num3),
				Left = StyleDimension.FromPixels(-num),
				Height = StyleDimension.FromPixelsAndPercent(uielement2.Height.Pixels, uielement2.Height.Precent)
			};
			uislicedImage.SetSliceDepths(10);
			uislicedImage.Color = Color.LightGray * 0.7f;
			uielement.Append(uislicedImage);
			float num4 = 4f;
			UIDifficultyButton uidifficultyButton = new UIDifficultyButton(this._player, Lang.menu[26], Lang.menu[31], 0, Color.Cyan)
			{
				HAlign = 0f,
				VAlign = 1f / (num4 - 1f),
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(-num2, 1f / num4)
			};
			UIDifficultyButton uidifficultyButton2 = new UIDifficultyButton(this._player, Lang.menu[25], Lang.menu[30], 1, Main.mcColor)
			{
				HAlign = 0f,
				VAlign = 2f / (num4 - 1f),
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(-num2, 1f / num4)
			};
			UIDifficultyButton uidifficultyButton3 = new UIDifficultyButton(this._player, Lang.menu[24], Lang.menu[29], 2, Main.hcColor)
			{
				HAlign = 0f,
				VAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(-num2, 1f / num4)
			};
			UIDifficultyButton uidifficultyButton4 = new UIDifficultyButton(this._player, Language.GetText("UI.Creative"), Language.GetText("UI.CreativeDescriptionPlayer"), 3, Main.creativeModeColor)
			{
				HAlign = 0f,
				VAlign = 0f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(-num2, 1f / num4)
			};
			bool flag = !GameCulture.FromCultureName(GameCulture.CultureName.English).IsActive && !GameCulture.FromCultureName(GameCulture.CultureName.Chinese).IsActive && !GameCulture.FromCultureName(GameCulture.CultureName.Korean).IsActive && !GameCulture.FromCultureName(GameCulture.CultureName.ChineseTraditional).IsActive;
			float textScale = flag ? 0.9f : 1f;
			float num5 = (float)(flag ? 5 : 20);
			UIText uitext = new UIText(Lang.menu[26], textScale, false)
			{
				HAlign = 0f,
				VAlign = 0.5f,
				Width = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Height = StyleDimension.FromPixelsAndPercent(0f, 1f),
				Top = StyleDimension.FromPixelsAndPercent(15f, 0f),
				IsWrapped = true
			};
			uitext.PaddingLeft = num5;
			uitext.PaddingRight = num5;
			uislicedImage.Append(uitext);
			uielement2.Append(uidifficultyButton4);
			uielement2.Append(uidifficultyButton);
			uielement2.Append(uidifficultyButton2);
			uielement2.Append(uidifficultyButton3);
			this._infoContainer = uielement;
			this._difficultyDescriptionText = uitext;
			uidifficultyButton4.OnLeftMouseDown += this.UpdateDifficultyDescription;
			uidifficultyButton.OnLeftMouseDown += this.UpdateDifficultyDescription;
			uidifficultyButton2.OnLeftMouseDown += this.UpdateDifficultyDescription;
			uidifficultyButton3.OnLeftMouseDown += this.UpdateDifficultyDescription;
			this.UpdateDifficultyDescription(null, null);
			uidifficultyButton4.SetSnapPoint("Middle", 1, null, null);
			uidifficultyButton.SetSnapPoint("Middle", 2, null, null);
			uidifficultyButton2.SetSnapPoint("Middle", 3, null, null);
			uidifficultyButton3.SetSnapPoint("Middle", 4, null, null);
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x005FC918 File Offset: 0x005FAB18
		private void UpdateDifficultyDescription(UIMouseEvent evt, UIElement listeningElement)
		{
			LocalizedText text = Lang.menu[31];
			switch (this._player.difficulty)
			{
			case 0:
				text = Lang.menu[31];
				break;
			case 1:
				text = Lang.menu[30];
				break;
			case 2:
				text = Lang.menu[29];
				break;
			case 3:
				text = Language.GetText("UI.CreativeDescriptionPlayer");
				break;
			}
			this._difficultyDescriptionText.SetText(text);
			this.Recalculate();
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x005FC990 File Offset: 0x005FAB90
		private void MakeHSLMenu(UIElement parentContainer)
		{
			UIElement uielement = new UIElement
			{
				Width = StyleDimension.FromPixelsAndPercent(220f, 0f),
				Height = StyleDimension.FromPixelsAndPercent(158f, 0f),
				HAlign = 0.5f,
				VAlign = 0f
			};
			uielement.SetPadding(0f);
			parentContainer.Append(uielement);
			UIElement uielement2 = new UIPanel
			{
				Width = StyleDimension.FromPixelsAndPercent(220f, 0f),
				Height = StyleDimension.FromPixelsAndPercent(104f, 0f),
				HAlign = 0.5f,
				VAlign = 0f,
				Top = StyleDimension.FromPixelsAndPercent(10f, 0f)
			};
			uielement2.SetPadding(0f);
			uielement2.PaddingTop = 3f;
			uielement.Append(uielement2);
			uielement2.Append(this.CreateHSLSlider(UICharacterCreation.HSLSliderId.Hue));
			uielement2.Append(this.CreateHSLSlider(UICharacterCreation.HSLSliderId.Saturation));
			uielement2.Append(this.CreateHSLSlider(UICharacterCreation.HSLSliderId.Luminance));
			UIPanel uipanel = new UIPanel
			{
				VAlign = 1f,
				HAlign = 1f,
				Width = StyleDimension.FromPixelsAndPercent(100f, 0f),
				Height = StyleDimension.FromPixelsAndPercent(32f, 0f)
			};
			UIText uitext = new UIText("FFFFFF", 1f, false)
			{
				VAlign = 0.5f,
				HAlign = 0.5f
			};
			uipanel.Append(uitext);
			uielement.Append(uipanel);
			UIColoredImageButton uicoloredImageButton = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Copy", 1), true)
			{
				VAlign = 1f,
				HAlign = 0f,
				Left = StyleDimension.FromPixelsAndPercent(0f, 0f)
			};
			uicoloredImageButton.OnLeftMouseDown += this.Click_CopyHex;
			uielement.Append(uicoloredImageButton);
			this._copyHexButton = uicoloredImageButton;
			UIColoredImageButton uicoloredImageButton2 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Paste", 1), true)
			{
				VAlign = 1f,
				HAlign = 0f,
				Left = StyleDimension.FromPixelsAndPercent(40f, 0f)
			};
			uicoloredImageButton2.OnLeftMouseDown += this.Click_PasteHex;
			uielement.Append(uicoloredImageButton2);
			this._pasteHexButton = uicoloredImageButton2;
			UIColoredImageButton uicoloredImageButton3 = new UIColoredImageButton(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/Randomize", 1), true)
			{
				VAlign = 1f,
				HAlign = 0f,
				Left = StyleDimension.FromPixelsAndPercent(80f, 0f)
			};
			uicoloredImageButton3.OnLeftMouseDown += this.Click_RandomizeSingleColor;
			uielement.Append(uicoloredImageButton3);
			this._randomColorButton = uicoloredImageButton3;
			this._hslContainer = uielement;
			this._hslHexText = uitext;
			uicoloredImageButton.SetSnapPoint("Low", 0, null, null);
			uicoloredImageButton2.SetSnapPoint("Low", 1, null, null);
			uicoloredImageButton3.SetSnapPoint("Low", 2, null, null);
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x005FCCB2 File Offset: 0x005FAEB2
		private void Click_VoicePitch(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x005FCCCC File Offset: 0x005FAECC
		private UIColoredSlider CreateHSLSlider(UICharacterCreation.HSLSliderId id)
		{
			UIColoredSlider uicoloredSlider = this.CreateHSLSliderButtonBase(id);
			uicoloredSlider.VAlign = 0f;
			uicoloredSlider.HAlign = 0f;
			uicoloredSlider.Width = StyleDimension.FromPixelsAndPercent(-10f, 1f);
			uicoloredSlider.Top.Set((float)((UICharacterCreation.HSLSliderId)30 * id), 0f);
			uicoloredSlider.OnLeftMouseDown += this.Click_ColorPicker;
			uicoloredSlider.SetSnapPoint("Middle", (int)id, null, new Vector2?(new Vector2(0f, 20f)));
			return uicoloredSlider;
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x005FCD5C File Offset: 0x005FAF5C
		private UIColoredSlider CreateHSLSliderButtonBase(UICharacterCreation.HSLSliderId id)
		{
			UIColoredSlider result;
			if (id != UICharacterCreation.HSLSliderId.Saturation)
			{
				if (id != UICharacterCreation.HSLSliderId.Luminance)
				{
					result = new UIColoredSlider(LocalizedText.Empty, () => this.GetHSLSliderPosition(UICharacterCreation.HSLSliderId.Hue), delegate(float x)
					{
						this.UpdateHSLValue(UICharacterCreation.HSLSliderId.Hue, x);
					}, new Action(this.UpdateHSL_H), (float x) => this.GetHSLSliderColorAt(UICharacterCreation.HSLSliderId.Hue, x), Color.Transparent);
				}
				else
				{
					result = new UIColoredSlider(LocalizedText.Empty, () => this.GetHSLSliderPosition(UICharacterCreation.HSLSliderId.Luminance), delegate(float x)
					{
						this.UpdateHSLValue(UICharacterCreation.HSLSliderId.Luminance, x);
					}, new Action(this.UpdateHSL_L), (float x) => this.GetHSLSliderColorAt(UICharacterCreation.HSLSliderId.Luminance, x), Color.Transparent);
				}
			}
			else
			{
				result = new UIColoredSlider(LocalizedText.Empty, () => this.GetHSLSliderPosition(UICharacterCreation.HSLSliderId.Saturation), delegate(float x)
				{
					this.UpdateHSLValue(UICharacterCreation.HSLSliderId.Saturation, x);
				}, new Action(this.UpdateHSL_S), (float x) => this.GetHSLSliderColorAt(UICharacterCreation.HSLSliderId.Saturation, x), Color.Transparent);
			}
			return result;
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x005FCE40 File Offset: 0x005FB040
		private void UpdateHSL_H()
		{
			float value = UILinksInitializer.HandleSliderHorizontalInput(this._currentColorHSL.X, 0f, 1f, PlayerInput.CurrentProfile.InterfaceDeadzoneX, 0.35f);
			this.UpdateHSLValue(UICharacterCreation.HSLSliderId.Hue, value);
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x005FCE80 File Offset: 0x005FB080
		private void UpdateHSL_S()
		{
			float value = UILinksInitializer.HandleSliderHorizontalInput(this._currentColorHSL.Y, 0f, 1f, PlayerInput.CurrentProfile.InterfaceDeadzoneX, 0.35f);
			this.UpdateHSLValue(UICharacterCreation.HSLSliderId.Saturation, value);
		}

		// Token: 0x060037A2 RID: 14242 RVA: 0x005FCEC0 File Offset: 0x005FB0C0
		private void UpdateHSL_L()
		{
			float value = UILinksInitializer.HandleSliderHorizontalInput(this._currentColorHSL.Z, 0f, 1f, PlayerInput.CurrentProfile.InterfaceDeadzoneX, 0.35f);
			this.UpdateHSLValue(UICharacterCreation.HSLSliderId.Luminance, value);
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x005FCEFF File Offset: 0x005FB0FF
		private float GetHSLSliderPosition(UICharacterCreation.HSLSliderId id)
		{
			switch (id)
			{
			case UICharacterCreation.HSLSliderId.Hue:
				return this._currentColorHSL.X;
			case UICharacterCreation.HSLSliderId.Saturation:
				return this._currentColorHSL.Y;
			case UICharacterCreation.HSLSliderId.Luminance:
				return this._currentColorHSL.Z;
			default:
				return 1f;
			}
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x005FCF40 File Offset: 0x005FB140
		private void UpdateHSLValue(UICharacterCreation.HSLSliderId id, float value)
		{
			switch (id)
			{
			case UICharacterCreation.HSLSliderId.Hue:
				this._currentColorHSL.X = value;
				break;
			case UICharacterCreation.HSLSliderId.Saturation:
				this._currentColorHSL.Y = value;
				break;
			case UICharacterCreation.HSLSliderId.Luminance:
				this._currentColorHSL.Z = value;
				break;
			}
			Color color = UICharacterCreation.ScaledHslToRgb(this._currentColorHSL.X, this._currentColorHSL.Y, this._currentColorHSL.Z);
			this.ApplyPendingColor(color);
			UIColoredImageButton uicoloredImageButton = this._colorPickers[(int)this._selectedPicker];
			if (uicoloredImageButton != null)
			{
				uicoloredImageButton.SetColor(color);
			}
			if (this._selectedPicker == UICharacterCreation.CategoryId.HairColor)
			{
				this._hairStylesCategoryButton.SetColor(color);
			}
			this.UpdateHexText(color);
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x005FCFEC File Offset: 0x005FB1EC
		private Color GetHSLSliderColorAt(UICharacterCreation.HSLSliderId id, float pointAt)
		{
			switch (id)
			{
			case UICharacterCreation.HSLSliderId.Hue:
				return UICharacterCreation.ScaledHslToRgb(pointAt, 1f, 0.5f);
			case UICharacterCreation.HSLSliderId.Saturation:
				return UICharacterCreation.ScaledHslToRgb(this._currentColorHSL.X, pointAt, this._currentColorHSL.Z);
			case UICharacterCreation.HSLSliderId.Luminance:
				return UICharacterCreation.ScaledHslToRgb(this._currentColorHSL.X, this._currentColorHSL.Y, pointAt);
			default:
				return Color.White;
			}
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x005FD060 File Offset: 0x005FB260
		private void ApplyPendingColor(Color pendingColor)
		{
			switch (this._selectedPicker)
			{
			case UICharacterCreation.CategoryId.HairColor:
				this._player.hairColor = pendingColor;
				return;
			case UICharacterCreation.CategoryId.Eye:
				this._player.eyeColor = pendingColor;
				return;
			case UICharacterCreation.CategoryId.Skin:
				this._player.skinColor = pendingColor;
				return;
			case UICharacterCreation.CategoryId.Shirt:
				this._player.shirtColor = pendingColor;
				return;
			case UICharacterCreation.CategoryId.Undershirt:
				this._player.underShirtColor = pendingColor;
				return;
			case UICharacterCreation.CategoryId.Pants:
				this._player.pantsColor = pendingColor;
				return;
			case UICharacterCreation.CategoryId.Shoes:
				this._player.shoeColor = pendingColor;
				return;
			default:
				return;
			}
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x005FD0F3 File Offset: 0x005FB2F3
		private void UpdateHexText(Color pendingColor)
		{
			this._hslHexText.SetText(UICharacterCreation.GetHexText(pendingColor));
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x005FD106 File Offset: 0x005FB306
		private static string GetHexText(Color pendingColor)
		{
			return "#" + pendingColor.Hex3().ToUpper();
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x005FD120 File Offset: 0x005FB320
		private void MakeBackAndCreatebuttons(UIElement outerContainer)
		{
			UITextPanel<LocalizedText> uitextPanel = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-10f, 0.5f),
				Height = StyleDimension.FromPixels(50f),
				VAlign = 1f,
				HAlign = 0f,
				Top = StyleDimension.FromPixels(-45f)
			};
			uitextPanel.OnMouseOver += this.FadedMouseOver;
			uitextPanel.OnMouseOut += this.FadedMouseOut;
			uitextPanel.OnLeftMouseDown += this.Click_GoBack;
			uitextPanel.SetSnapPoint("Back", 0, null, null);
			outerContainer.Append(uitextPanel);
			UITextPanel<LocalizedText> uitextPanel2 = new UITextPanel<LocalizedText>(Language.GetText("UI.Create"), 0.7f, true)
			{
				Width = StyleDimension.FromPixelsAndPercent(-10f, 0.5f),
				Height = StyleDimension.FromPixels(50f),
				VAlign = 1f,
				HAlign = 1f,
				Top = StyleDimension.FromPixels(-45f)
			};
			uitextPanel2.OnMouseOver += this.FadedMouseOver;
			uitextPanel2.OnMouseOut += this.FadedMouseOut;
			uitextPanel2.OnLeftMouseDown += this.Click_NamingAndCreating;
			uitextPanel2.SetSnapPoint("Create", 0, null, null);
			outerContainer.Append(uitextPanel2);
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x005FD2A5 File Offset: 0x005FB4A5
		private void Click_GoBack(UIMouseEvent evt, UIElement listeningElement)
		{
			UICharacterCreation.GoBack();
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x005FD2AC File Offset: 0x005FB4AC
		private static void GoBack()
		{
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			if (UICharacterCreation.dirty)
			{
				UICharacterCreation.BackupConfirmationState = Main.MenuUI.CurrentState;
				Main.menuMode = 40;
				return;
			}
			Main.OpenCharacterSelectUI();
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x005FD2E8 File Offset: 0x005FB4E8
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x005DE715 File Offset: 0x005DC915
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x005FD340 File Offset: 0x005FB540
		private void Click_ColorPicker(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			for (int i = 0; i < this._colorPickers.Length; i++)
			{
				if (this._colorPickers[i] == evt.Target)
				{
					this.SelectColorPicker((UICharacterCreation.CategoryId)i);
					return;
				}
			}
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x005FD390 File Offset: 0x005FB590
		private void Click_ClothStyles(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this.UnselectAllCategories();
			this._selectedPicker = UICharacterCreation.CategoryId.Clothing;
			this._middleContainer.Append(this._clothStylesContainer);
			this._clothingStylesCategoryButton.SetSelected(true);
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x005FD3DC File Offset: 0x005FB5DC
		private void Click_HairStyles(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this.UnselectAllCategories();
			this._selectedPicker = UICharacterCreation.CategoryId.HairStyle;
			this._middleContainer.Append(this._hairstylesContainer);
			this._hairStylesCategoryButton.SetSelected(true);
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x005FD428 File Offset: 0x005FB628
		private void Click_CharInfo(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this.UnselectAllCategories();
			this._selectedPicker = UICharacterCreation.CategoryId.CharInfo;
			this._middleContainer.Append(this._infoContainer);
			this._charInfoCategoryButton.SetSelected(true);
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x005FD474 File Offset: 0x005FB674
		private void Click_CharClothStyle(UIMouseEvent evt, UIElement listeningElement)
		{
			if (this._maleArmor.HeadItem != 0 || this._maleArmor.BodyItem != 0 || this._maleArmor.LegItem != 0)
			{
				this.EquipArmorNone(evt, listeningElement);
				return;
			}
			UIClothStyleButton uiclothStyleButton = listeningElement as UIClothStyleButton;
			if (uiclothStyleButton != null)
			{
				int clothStyleId = uiclothStyleButton.ClothStyleId;
				this._player.skinVariant = clothStyleId;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._clothingStylesCategoryButton.SetImageWithoutSettingSize(Main.Assets.Request<Texture2D>("Images/UI/CharCreation/" + (this._player.Male ? "ClothStyleMale" : "ClothStyleFemale"), 1));
			this.UpdateSelectedGender();
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x005FD524 File Offset: 0x005FB724
		private void TryChangingVoice()
		{
			if (this._player.Male && this._player.voiceVariant == 2)
			{
				this._player.voiceVariant = 1;
			}
			if (!this._player.Male && this._player.voiceVariant == 1)
			{
				this._player.voiceVariant = 2;
			}
		}

		// Token: 0x060037B4 RID: 14260 RVA: 0x005FD580 File Offset: 0x005FB780
		private void UpdateSelectedGender()
		{
			if (this._oldMaleForVoiceAutoSwitch == this._player.Male)
			{
				this.PlayVoicePreview();
				return;
			}
			int voiceVariant = this._player.voiceVariant;
			if (voiceVariant != 1)
			{
				if (voiceVariant == 2)
				{
					if (!this._oldMaleForVoiceAutoSwitch)
					{
						this._player.voiceVariant = 1;
					}
				}
			}
			else if (this._oldMaleForVoiceAutoSwitch)
			{
				this._player.voiceVariant = 2;
			}
			this._oldMaleForVoiceAutoSwitch = this._player.Male;
			this.PlayVoicePreview();
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x005FD5FE File Offset: 0x005FB7FE
		private void Click_CopyHex(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			Platform.Get<IClipboard>().Value = this._hslHexText.Text;
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x005FD62C File Offset: 0x005FB82C
		private void Click_PasteHex(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			string value = Platform.Get<IClipboard>().Value;
			Vector3 vector;
			if (this.GetHexColor(value, out vector))
			{
				this.ApplyPendingColor(UICharacterCreation.ScaledHslToRgb(vector.X, vector.Y, vector.Z));
				this._currentColorHSL = vector;
				this.UpdateHexText(UICharacterCreation.ScaledHslToRgb(vector.X, vector.Y, vector.Z));
				this.UpdateColorPickers();
			}
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x005FD6AC File Offset: 0x005FB8AC
		private string GetPlayerTemplateValues()
		{
			string result = JsonConvert.SerializeObject(new Dictionary<string, object>
			{
				{
					"version",
					1
				},
				{
					"hairStyle",
					this._player.hair
				},
				{
					"clothingStyle",
					this._player.skinVariant
				},
				{
					"voiceStyle",
					this._player.voiceVariant
				},
				{
					"voicePitch",
					this._player.voicePitchOffset
				},
				{
					"hairColor",
					UICharacterCreation.GetHexText(this._player.hairColor)
				},
				{
					"eyeColor",
					UICharacterCreation.GetHexText(this._player.eyeColor)
				},
				{
					"skinColor",
					UICharacterCreation.GetHexText(this._player.skinColor)
				},
				{
					"shirtColor",
					UICharacterCreation.GetHexText(this._player.shirtColor)
				},
				{
					"underShirtColor",
					UICharacterCreation.GetHexText(this._player.underShirtColor)
				},
				{
					"pantsColor",
					UICharacterCreation.GetHexText(this._player.pantsColor)
				},
				{
					"shoeColor",
					UICharacterCreation.GetHexText(this._player.shoeColor)
				}
			}, new JsonSerializerSettings
			{
				TypeNameHandling = 4,
				MetadataPropertyHandling = 1,
				Formatting = 1
			});
			PlayerInput.PrettyPrintProfiles(ref result);
			return result;
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x005FD820 File Offset: 0x005FBA20
		private void Click_CopyPlayerTemplate(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			Platform.Get<IClipboard>().Value = this.GetPlayerTemplateValues();
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x005FD848 File Offset: 0x005FBA48
		private void Click_PastePlayerTemplate(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			try
			{
				string text = Platform.Get<IClipboard>().Value;
				int num = text.IndexOf("{");
				if (num != -1)
				{
					text = text.Substring(num);
					int num2 = text.LastIndexOf("}");
					if (num2 != -1)
					{
						text = text.Substring(0, num2 + 1);
						Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(text);
						if (dictionary != null)
						{
							Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
							foreach (KeyValuePair<string, object> keyValuePair in dictionary)
							{
								dictionary2[keyValuePair.Key.ToLower()] = keyValuePair.Value;
							}
							object obj;
							if (dictionary2.TryGetValue("version", out obj))
							{
								long num3 = (long)obj;
							}
							if (dictionary2.TryGetValue("hairstyle", out obj))
							{
								int num4 = (int)((long)obj);
								if (Main.Hairstyles.AvailableHairstyles.Contains(num4))
								{
									this._player.hair = num4;
									this._lastSelectedHairstyle = new int?(num4);
								}
							}
							if (dictionary2.TryGetValue("clothingstyle", out obj))
							{
								int num5 = (int)((long)obj);
								if (this._validClothStyles.Contains(num5))
								{
									this._player.skinVariant = num5;
								}
							}
							if (dictionary2.TryGetValue("voicestyle", out obj))
							{
								int num6 = (int)((long)obj);
								if (this._validVoiceStyles.Contains(num6))
								{
									this._player.voiceVariant = num6;
								}
							}
							if (dictionary2.TryGetValue("voicepitch", out obj))
							{
								float num7 = (float)((double)obj);
								this._player.voicePitchOffset = num7;
								this._pitchAmount = num7;
							}
							Vector3 hsl;
							if (dictionary2.TryGetValue("haircolor", out obj) && this.GetHexColor((string)obj, out hsl))
							{
								this._player.hairColor = UICharacterCreation.ScaledHslToRgb(hsl);
							}
							if (dictionary2.TryGetValue("eyecolor", out obj) && this.GetHexColor((string)obj, out hsl))
							{
								this._player.eyeColor = UICharacterCreation.ScaledHslToRgb(hsl);
							}
							if (dictionary2.TryGetValue("skincolor", out obj) && this.GetHexColor((string)obj, out hsl))
							{
								this._player.skinColor = UICharacterCreation.ScaledHslToRgb(hsl);
							}
							if (dictionary2.TryGetValue("shirtcolor", out obj) && this.GetHexColor((string)obj, out hsl))
							{
								this._player.shirtColor = UICharacterCreation.ScaledHslToRgb(hsl);
							}
							if (dictionary2.TryGetValue("undershirtcolor", out obj) && this.GetHexColor((string)obj, out hsl))
							{
								this._player.underShirtColor = UICharacterCreation.ScaledHslToRgb(hsl);
							}
							if (dictionary2.TryGetValue("pantscolor", out obj) && this.GetHexColor((string)obj, out hsl))
							{
								this._player.pantsColor = UICharacterCreation.ScaledHslToRgb(hsl);
							}
							if (dictionary2.TryGetValue("shoecolor", out obj) && this.GetHexColor((string)obj, out hsl))
							{
								this._player.shoeColor = UICharacterCreation.ScaledHslToRgb(hsl);
							}
							this.Click_CharClothStyle(null, null);
							this.UpdateColorPickers();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x005FDBB0 File Offset: 0x005FBDB0
		private void Click_VoicePlay(UIMouseEvent evt, UIElement listeningElement)
		{
			this.PlayVoicePreview();
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x005FDBB8 File Offset: 0x005FBDB8
		private void PlayVoicePreview()
		{
			if (this._playedVoicePreviewThisFrame)
			{
				return;
			}
			this._playedVoicePreviewThisFrame = true;
			Vector2 position = this._player.position;
			this._player.position = new Vector2(-1f, -1f);
			this._player.PlayHurtSound();
			this._player.position = position;
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x005FDC12 File Offset: 0x005FBE12
		private void Click_VoiceCycleBack(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.CycleVoiceStyle(this._player, -1);
			this.PlayVoicePreview();
		}

		// Token: 0x060037BD RID: 14269 RVA: 0x005FDC26 File Offset: 0x005FBE26
		private void Click_VoiceCycleForward(UIMouseEvent evt, UIElement listeningElement)
		{
			Main.CycleVoiceStyle(this._player, 1);
			this.PlayVoicePreview();
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x0001997E File Offset: 0x00017B7E
		private void Update_VoiceIconColor()
		{
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x005FDC3C File Offset: 0x005FBE3C
		private void Click_RandomizePlayer(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			Player player = this._player;
			int index = Main.rand.Next(Main.Hairstyles.AvailableHairstyles.Count);
			player.hair = Main.Hairstyles.AvailableHairstyles[index];
			this._lastSelectedHairstyle = new int?(player.hair);
			player.eyeColor = UICharacterCreation.ScaledHslToRgb(UICharacterCreation.GetRandomColorVector());
			while ((int)(player.eyeColor.R + player.eyeColor.G + player.eyeColor.B) > 300)
			{
				player.eyeColor = UICharacterCreation.ScaledHslToRgb(UICharacterCreation.GetRandomColorVector());
			}
			float num = (float)Main.rand.Next(60, 120) * 0.01f;
			if (num > 1f)
			{
				num = 1f;
			}
			player.skinColor.R = (byte)((float)Main.rand.Next(240, 255) * num);
			player.skinColor.G = (byte)((float)Main.rand.Next(110, 140) * num);
			player.skinColor.B = (byte)((float)Main.rand.Next(75, 110) * num);
			player.hairColor = UICharacterCreation.ScaledHslToRgb(UICharacterCreation.GetRandomColorVector());
			player.shirtColor = UICharacterCreation.ScaledHslToRgb(UICharacterCreation.GetRandomColorVector());
			player.underShirtColor = UICharacterCreation.ScaledHslToRgb(UICharacterCreation.GetRandomColorVector());
			player.pantsColor = UICharacterCreation.ScaledHslToRgb(UICharacterCreation.GetRandomColorVector());
			player.shoeColor = UICharacterCreation.ScaledHslToRgb(UICharacterCreation.GetRandomColorVector());
			player.skinVariant = this._validClothStyles[Main.rand.Next(this._validClothStyles.Length)];
			player.voiceVariant = (player.Male ? 1 : 2);
			if (Main.rand.Next(2) == 0)
			{
				player.voiceVariant = 3;
			}
			int num2 = player.hair + 1;
			if (num2 <= 135)
			{
				if (num2 <= 124)
				{
					switch (num2)
					{
					case 5:
					case 6:
					case 7:
					case 10:
					case 12:
					case 19:
					case 22:
					case 23:
					case 26:
					case 27:
					case 30:
					case 33:
					case 34:
					case 35:
					case 37:
					case 38:
					case 39:
					case 40:
					case 41:
					case 44:
					case 45:
					case 46:
					case 47:
					case 48:
					case 49:
					case 51:
					case 56:
					case 65:
					case 66:
					case 67:
					case 68:
					case 69:
					case 70:
					case 71:
					case 72:
					case 73:
					case 74:
					case 79:
					case 80:
					case 81:
					case 82:
					case 84:
					case 85:
					case 86:
					case 87:
					case 88:
					case 90:
					case 91:
					case 92:
					case 93:
					case 95:
					case 96:
					case 98:
					case 100:
					case 102:
					case 104:
					case 107:
					case 108:
					case 113:
						break;
					case 8:
					case 9:
					case 11:
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 20:
					case 21:
					case 24:
					case 25:
					case 28:
					case 29:
					case 31:
					case 32:
					case 36:
					case 42:
					case 43:
					case 50:
					case 52:
					case 53:
					case 54:
					case 55:
					case 57:
					case 58:
					case 59:
					case 60:
					case 61:
					case 62:
					case 63:
					case 64:
					case 75:
					case 76:
					case 77:
					case 78:
					case 83:
					case 89:
					case 94:
					case 97:
					case 99:
					case 101:
					case 103:
					case 105:
					case 106:
					case 109:
					case 110:
					case 111:
					case 112:
						goto IL_3E7;
					default:
						if (num2 != 124)
						{
							goto IL_3E7;
						}
						break;
					}
				}
				else if (num2 != 126 && num2 - 133 > 2)
				{
					goto IL_3E7;
				}
			}
			else if (num2 <= 147)
			{
				if (num2 != 144 && num2 - 146 > 1)
				{
					goto IL_3E7;
				}
			}
			else if (num2 != 163 && num2 != 165)
			{
				goto IL_3E7;
			}
			player.Male = false;
			goto IL_3EE;
			IL_3E7:
			player.Male = true;
			IL_3EE:
			this._femaleArmor = (this._maleArmor = default(UICharacterCreation.ArmorAssignments));
			this.Click_CharClothStyle(null, null);
			this.UpdateSelectedGender();
			this.UpdateColorPickers();
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x005FE068 File Offset: 0x005FC268
		private void Click_Naming(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.clrInput();
			UIVirtualKeyboard state = new UIVirtualKeyboard(Lang.menu[45].Value, "", new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedNaming), new Action(this.OnCanceledNaming), 0, true, 20);
			Main.MenuUI.SetState(state);
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x005FE0D0 File Offset: 0x005FC2D0
		private void Click_NamingAndCreating(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			if (string.IsNullOrEmpty(this._player.name))
			{
				this._player.name = "";
				Main.clrInput();
				UIVirtualKeyboard state = new UIVirtualKeyboard(Lang.menu[45].Value, "", new UIVirtualKeyboard.KeyboardSubmitEvent(this.OnFinishedNamingAndCreating), new Action(this.OnCanceledNaming), 0, false, 20);
				Main.MenuUI.SetState(state);
				return;
			}
			this.FinishCreatingCharacter();
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x005FE15F File Offset: 0x005FC35F
		private void OnFinishedNaming(string name)
		{
			this._player.name = name.Trim();
			Main.MenuUI.SetState(this);
			this._charName.SetContents(this._player.name);
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x005E7E3A File Offset: 0x005E603A
		private void OnCanceledNaming()
		{
			Main.MenuUI.SetState(this);
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x005FE193 File Offset: 0x005FC393
		private void OnFinishedNamingAndCreating(string name)
		{
			this._player.name = name.Trim();
			Main.MenuUI.SetState(this);
			this._charName.SetContents(this._player.name);
			this.FinishCreatingCharacter();
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x005FE1CD File Offset: 0x005FC3CD
		private void FinishCreatingCharacter()
		{
			this.TryAutoAssigningHair();
			this.SetupPlayerStatsAndInventoryBasedOnDifficulty();
			PlayerFileData.CreateAndSave(this._player);
			Main.LoadPlayers();
			Main.menuMode = 1;
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x005FE1F4 File Offset: 0x005FC3F4
		private void SetupPlayerStatsAndInventoryBasedOnDifficulty()
		{
			this._femaleArmor = (this._maleArmor = default(UICharacterCreation.ArmorAssignments));
			this.UpdatePreviewItems();
			int num = 0;
			byte difficulty = this._player.difficulty;
			if (difficulty == 3)
			{
				this._player.statLife = (this._player.statLifeMax = 100);
				this._player.statMana = (this._player.statManaMax = 20);
				this._player.inventory[num].SetDefaults(6, null);
				this._player.inventory[num++].Prefix(-1);
				this._player.inventory[num].SetDefaults(1, null);
				this._player.inventory[num++].Prefix(-1);
				this._player.inventory[num].SetDefaults(10, null);
				this._player.inventory[num++].Prefix(-1);
				this._player.inventory[num].SetDefaults(7, null);
				this._player.inventory[num++].Prefix(-1);
				this._player.inventory[num].SetDefaults(4281, null);
				this._player.inventory[num++].Prefix(-1);
				this._player.inventory[num].SetDefaults(8, null);
				this._player.inventory[num++].stack = 100;
				this._player.inventory[num].SetDefaults(965, null);
				this._player.inventory[num++].stack = 100;
				this._player.inventory[num++].SetDefaults(50, null);
				this._player.inventory[num++].SetDefaults(84, null);
				this._player.armor[3].SetDefaults(4978, null);
				this._player.armor[3].Prefix(-1);
				string a = this._player.name.ToLower();
				if (a == "wolf pet" || a == "wolfpet")
				{
					this._player.miscEquips[3].SetDefaults(5130, null);
				}
				this._player.AddBuff(216, 3600, false);
			}
			else
			{
				this._player.inventory[num].SetDefaults(3507, null);
				this._player.inventory[num++].Prefix(-1);
				this._player.inventory[num].SetDefaults(3509, null);
				this._player.inventory[num++].Prefix(-1);
				this._player.inventory[num].SetDefaults(3506, null);
				this._player.inventory[num++].Prefix(-1);
			}
			if (Main.runningCollectorsEdition)
			{
				this._player.inventory[num++].SetDefaults(603, null);
			}
			this._player.savedPerPlayerFieldsThatArentInThePlayerClass = new Player.SavedPlayerDataWithAnnoyingRules();
			CreativePowerManager.Instance.ResetDataForNewPlayer(this._player);
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x005FE53C File Offset: 0x005FC73C
		private bool GetHexColor(string hexString, out Vector3 hsl)
		{
			if (hexString.StartsWith("#"))
			{
				hexString = hexString.Substring(1);
			}
			uint num;
			if (hexString.Length <= 6 && uint.TryParse(hexString, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out num))
			{
				uint b = num & 255U;
				uint g = num >> 8 & 255U;
				uint r = num >> 16 & 255U;
				hsl = UICharacterCreation.RgbToScaledHsl(new Color((int)r, (int)g, (int)b));
				return true;
			}
			hsl = Vector3.Zero;
			return false;
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x005FE5BC File Offset: 0x005FC7BC
		private void Click_RandomizeSingleColor(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			Vector3 randomColorVector = UICharacterCreation.GetRandomColorVector();
			this.ApplyPendingColor(UICharacterCreation.ScaledHslToRgb(randomColorVector.X, randomColorVector.Y, randomColorVector.Z));
			this._currentColorHSL = randomColorVector;
			this.UpdateHexText(UICharacterCreation.ScaledHslToRgb(randomColorVector.X, randomColorVector.Y, randomColorVector.Z));
			this.UpdateColorPickers();
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x005FE62B File Offset: 0x005FC82B
		private static Vector3 GetRandomColorVector()
		{
			return new Vector3(Main.rand.NextFloat(), Main.rand.NextFloat(), Main.rand.NextFloat());
		}

		// Token: 0x060037CA RID: 14282 RVA: 0x005FE650 File Offset: 0x005FC850
		private void UnselectAllCategories()
		{
			foreach (UIColoredImageButton uicoloredImageButton in this._colorPickers)
			{
				if (uicoloredImageButton != null)
				{
					uicoloredImageButton.SetSelected(false);
				}
			}
			this._clothingStylesCategoryButton.SetSelected(false);
			this._hairStylesCategoryButton.SetSelected(false);
			this._charInfoCategoryButton.SetSelected(false);
			this._hslContainer.Remove();
			this._hairstylesContainer.Remove();
			this._clothStylesContainer.Remove();
			this._infoContainer.Remove();
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x005FE6D0 File Offset: 0x005FC8D0
		private void SelectColorPicker(UICharacterCreation.CategoryId selection)
		{
			this._selectedPicker = selection;
			if (selection == UICharacterCreation.CategoryId.CharInfo)
			{
				this.Click_CharInfo(null, null);
				return;
			}
			if (selection == UICharacterCreation.CategoryId.Clothing)
			{
				this.Click_ClothStyles(null, null);
				return;
			}
			if (selection == UICharacterCreation.CategoryId.HairStyle)
			{
				this.Click_HairStyles(null, null);
				return;
			}
			this.UnselectAllCategories();
			this._middleContainer.Append(this._hslContainer);
			for (int i = 0; i < this._colorPickers.Length; i++)
			{
				if (this._colorPickers[i] != null)
				{
					this._colorPickers[i].SetSelected(i == (int)selection);
				}
			}
			Vector3 vector = Vector3.One;
			switch (this._selectedPicker)
			{
			case UICharacterCreation.CategoryId.HairColor:
				vector = UICharacterCreation.RgbToScaledHsl(this._player.hairColor);
				break;
			case UICharacterCreation.CategoryId.Eye:
				vector = UICharacterCreation.RgbToScaledHsl(this._player.eyeColor);
				break;
			case UICharacterCreation.CategoryId.Skin:
				vector = UICharacterCreation.RgbToScaledHsl(this._player.skinColor);
				break;
			case UICharacterCreation.CategoryId.Shirt:
				vector = UICharacterCreation.RgbToScaledHsl(this._player.shirtColor);
				break;
			case UICharacterCreation.CategoryId.Undershirt:
				vector = UICharacterCreation.RgbToScaledHsl(this._player.underShirtColor);
				break;
			case UICharacterCreation.CategoryId.Pants:
				vector = UICharacterCreation.RgbToScaledHsl(this._player.pantsColor);
				break;
			case UICharacterCreation.CategoryId.Shoes:
				vector = UICharacterCreation.RgbToScaledHsl(this._player.shoeColor);
				break;
			}
			this._currentColorHSL = vector;
			this.UpdateHexText(UICharacterCreation.ScaledHslToRgb(vector.X, vector.Y, vector.Z));
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x005FE82C File Offset: 0x005FCA2C
		private void UpdateColorPickers()
		{
			UICharacterCreation.CategoryId selectedPicker = this._selectedPicker;
			this._colorPickers[3].SetColor(this._player.hairColor);
			this._hairStylesCategoryButton.SetColor(this._player.hairColor);
			this._colorPickers[4].SetColor(this._player.eyeColor);
			this._colorPickers[5].SetColor(this._player.skinColor);
			this._colorPickers[6].SetColor(this._player.shirtColor);
			this._colorPickers[7].SetColor(this._player.underShirtColor);
			this._colorPickers[8].SetColor(this._player.pantsColor);
			this._colorPickers[9].SetColor(this._player.shoeColor);
		}

		// Token: 0x060037CD RID: 14285 RVA: 0x005FE900 File Offset: 0x005FCB00
		public override void Draw(SpriteBatch spriteBatch)
		{
			base.Draw(spriteBatch);
			string text = null;
			if (this._copyHexButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.CopyColorToClipboard");
			}
			if (this._pasteHexButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PasteColorFromClipboard");
			}
			if (this._randomColorButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.RandomizeColor");
			}
			if (this._copyTemplateButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.CopyPlayerToClipboard");
			}
			if (this._pasteTemplateButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PastePlayerFromClipboard");
			}
			if (this._randomizePlayerButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.RandomizePlayer");
			}
			if (this._previewArmorButton[0].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PreviewArmorNone");
			}
			if (this._previewArmorButton[1].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PreviewArmorHallowed");
			}
			if (this._previewArmorButton[2].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PreviewArmorSilver");
			}
			if (this._previewArmorButton[3].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PreviewArmorFormal");
			}
			if (this._previewArmorButton[4].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PreviewArmorSwimming");
			}
			if (UISliderBase.CurrentAimedSlider == this._pitchSlider)
			{
				text = Language.GetTextValue("UI.PlayerCreateVoicePitch");
			}
			if (this._voicePrevious.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateVoicePrev");
			}
			if (this._voiceNext.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateVoiceNext");
			}
			if (this._voicePlay.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateVoicePlay");
			}
			if (this._charInfoCategoryButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryInfo");
			}
			if (this._clothingStylesCategoryButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryBodyStyle");
			}
			if (this._hairStylesCategoryButton.IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryHairStyle");
			}
			if (this._colorPickers[3].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryHairColor");
			}
			if (this._colorPickers[4].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryEyeColor");
			}
			if (this._colorPickers[5].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategorySkinColor");
			}
			if (this._colorPickers[6].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryShirtColor");
			}
			if (this._colorPickers[7].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryUndershirtColor");
			}
			if (this._colorPickers[8].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryPantsColor");
			}
			if (this._colorPickers[9].IsMouseHovering)
			{
				text = Language.GetTextValue("UI.PlayerCreateCategoryShoesColor");
			}
			if (text != null)
			{
				float x = FontAssets.MouseText.Value.MeasureString(text).X;
				Vector2 vector = new Vector2((float)Main.mouseX, (float)Main.mouseY) + new Vector2(16f);
				if (vector.Y > (float)(Main.screenHeight - 30))
				{
					vector.Y = (float)(Main.screenHeight - 30);
				}
				if (vector.X > (float)Main.screenWidth - x)
				{
					vector.X = (float)(Main.screenWidth - 460);
				}
				Utils.DrawBorderStringFourWay(spriteBatch, FontAssets.MouseText.Value, text, vector.X, vector.Y, new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor), Color.Black, Vector2.Zero, 1f);
			}
			this.SetupGamepadPoints(spriteBatch);
			this._tips.Update();
			int num = Main.screenHeight - 560;
			if (num < 0)
			{
				num = 0;
			}
			int num2 = 150;
			if (num < 300)
			{
				num2 = num / 2;
			}
			if (num > 30)
			{
				this._tips.TipOffsetY = (float)(-(float)num2);
				this._tips.Draw();
			}
			if (!UICharacterCreation.dirty)
			{
				if (!string.IsNullOrEmpty(this._player.name))
				{
					UICharacterCreation.dirty = true;
				}
				if (this.GetPlayerTemplateValues() != this.initialState)
				{
					UICharacterCreation.dirty = true;
				}
			}
		}

		// Token: 0x060037CE RID: 14286 RVA: 0x005FECE0 File Offset: 0x005FCEE0
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 7;
			int num = 3000;
			int num2 = num + 20;
			int num3 = num;
			List<SnapPoint> snapPoints = this.GetSnapPoints();
			SnapPoint snapPoint = snapPoints.First((SnapPoint a) => a.Name == "Back");
			SnapPoint snapPoint2 = snapPoints.First((SnapPoint a) => a.Name == "Create");
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[num3];
			uilinkPoint.Unlink();
			UILinkPointNavigator.SetPosition(num3, snapPoint.Position);
			num3++;
			UILinkPoint uilinkPoint2 = UILinkPointNavigator.Points[num3];
			uilinkPoint2.Unlink();
			UILinkPointNavigator.SetPosition(num3, snapPoint2.Position);
			num3++;
			uilinkPoint.Right = uilinkPoint2.ID;
			uilinkPoint2.Left = uilinkPoint.ID;
			this._foundPoints.Clear();
			this._foundPoints.Add(uilinkPoint.ID);
			this._foundPoints.Add(uilinkPoint2.ID);
			List<SnapPoint> list = (from a in snapPoints
			where a.Name == "Top"
			select a).ToList<SnapPoint>();
			list.Sort(new Comparison<SnapPoint>(this.SortPoints));
			for (int i = 0; i < list.Count; i++)
			{
				UILinkPoint uilinkPoint3 = UILinkPointNavigator.Points[num3];
				uilinkPoint3.Unlink();
				UILinkPointNavigator.SetPosition(num3, list[i].Position);
				uilinkPoint3.Left = num3 - 1;
				uilinkPoint3.Right = num3 + 1;
				uilinkPoint3.Down = num2;
				if (i == 0)
				{
					uilinkPoint3.Left = -3;
				}
				if (i == list.Count - 1)
				{
					uilinkPoint3.Right = -4;
				}
				if (this._selectedPicker == UICharacterCreation.CategoryId.HairStyle || this._selectedPicker == UICharacterCreation.CategoryId.Clothing)
				{
					uilinkPoint3.Down = num2 + i;
				}
				this._foundPoints.Add(num3);
				num3++;
			}
			List<SnapPoint> list2 = (from a in snapPoints
			where a.Name == "Middle"
			select a).ToList<SnapPoint>();
			list2.Sort(new Comparison<SnapPoint>(this.SortPoints));
			num3 = num2;
			switch (this._selectedPicker)
			{
			case UICharacterCreation.CategoryId.CharInfo:
				for (int j = 0; j < list2.Count; j++)
				{
					UILinkPoint andSet = this.GetAndSet(num3, list2[j]);
					andSet.Up = andSet.ID - 1;
					andSet.Down = andSet.ID + 1;
					if (j == 0)
					{
						andSet.Up = num + 2;
					}
					if (j == list2.Count - 1)
					{
						andSet.Down = uilinkPoint.ID;
						uilinkPoint.Up = andSet.ID;
						uilinkPoint2.Up = andSet.ID;
					}
					this._foundPoints.Add(num3);
					num3++;
				}
				break;
			case UICharacterCreation.CategoryId.Clothing:
			{
				List<SnapPoint> list3 = (from a in snapPoints
				where a.Name == "Preview"
				select a).ToList<SnapPoint>();
				list3.Sort(new Comparison<SnapPoint>(this.SortPoints));
				List<SnapPoint> list4 = (from a in snapPoints
				where a.Name == "Low"
				select a).ToList<SnapPoint>();
				list4.Sort(new Comparison<SnapPoint>(this.SortPoints));
				int down = -2;
				SnapPoint snap = null;
				UILinkPoint uilinkPoint4 = null;
				if (this._pitchSlider.GetSnapPoint(out snap))
				{
					uilinkPoint4 = this.GetAndSet(num2 + 40, snap);
					this._foundPoints.Add(uilinkPoint4.ID);
				}
				uilinkPoint4.Down = uilinkPoint.ID;
				int num4 = num2 + 20;
				num3 = num2 + 20;
				int num5 = num3 + list4.Count;
				UILinkPoint uilinkPoint5 = null;
				for (int k = 0; k < list4.Count; k++)
				{
					UILinkPoint andSet2 = this.GetAndSet(num3, list4[k]);
					andSet2.Up = num2 + k + 2;
					andSet2.Down = uilinkPoint4.ID;
					if (k >= 3)
					{
						andSet2.Up = num5 + (k - 3) + 1;
						andSet2.Down = uilinkPoint2.ID;
					}
					andSet2.Left = andSet2.ID - 1;
					andSet2.Right = andSet2.ID + 1;
					if (k == 0)
					{
						down = andSet2.ID;
						andSet2.Left = andSet2.ID + 5;
						uilinkPoint.Up = andSet2.ID;
					}
					if (k == list4.Count - 1)
					{
						int id = andSet2.ID;
						andSet2.Right = andSet2.ID - 5;
						uilinkPoint2.Up = andSet2.ID;
					}
					if (k == 1)
					{
						uilinkPoint5 = andSet2;
					}
					this._foundPoints.Add(num3);
					num3++;
				}
				for (int l = 0; l < list3.Count; l++)
				{
					UILinkPoint andSet3 = this.GetAndSet(num3, list3[l]);
					andSet3.Up = num2 + l + 5;
					andSet3.Down = num4 + ((int)MathHelper.Clamp((float)l, 1f, 4f) - 1) + 3;
					andSet3.Left = andSet3.ID - 1;
					andSet3.Right = andSet3.ID + 1;
					if (l == 0)
					{
						andSet3.Left = num4 + 2;
					}
					if (l == list3.Count - 1)
					{
						andSet3.Right = num4;
					}
					this._foundPoints.Add(num3);
					num3++;
				}
				if (list4.Count > 1)
				{
					uilinkPoint4.Up = uilinkPoint5.ID;
				}
				uilinkPoint.Up = uilinkPoint4.ID;
				num3 = num2;
				for (int m = 0; m < list2.Count; m++)
				{
					UILinkPoint andSet4 = this.GetAndSet(num3, list2[m]);
					andSet4.Up = num + 2 + m;
					andSet4.Left = andSet4.ID - 1;
					andSet4.Right = andSet4.ID + 1;
					if (m == 0)
					{
						andSet4.Left = andSet4.ID + 9;
					}
					if (m == list2.Count - 1)
					{
						andSet4.Right = andSet4.ID - 9;
					}
					andSet4.Down = down;
					if (m >= 5)
					{
						andSet4.Down = num5 + m - 5;
					}
					this._foundPoints.Add(num3);
					num3++;
				}
				break;
			}
			case UICharacterCreation.CategoryId.HairStyle:
				if (list2.Count != 0)
				{
					this._helper.CullPointsOutOfElementArea(spriteBatch, list2, this._hairstylesContainer);
					SnapPoint snapPoint3 = list2[list2.Count - 1];
					int num6 = snapPoint3.Id / 10;
					int num7 = snapPoint3.Id % 10;
					int count = Main.Hairstyles.AvailableHairstyles.Count;
					for (int n = 0; n < list2.Count; n++)
					{
						SnapPoint snapPoint4 = list2[n];
						UILinkPoint andSet5 = this.GetAndSet(num3, snapPoint4);
						andSet5.Left = andSet5.ID - 1;
						if (snapPoint4.Id == 0)
						{
							andSet5.Left = -3;
						}
						andSet5.Right = andSet5.ID + 1;
						if (snapPoint4.Id == count - 1)
						{
							andSet5.Right = -4;
						}
						andSet5.Up = andSet5.ID - 10;
						if (n < 10)
						{
							andSet5.Up = num + 2 + n;
						}
						andSet5.Down = andSet5.ID + 10;
						if (snapPoint4.Id + 10 > snapPoint3.Id)
						{
							if (snapPoint4.Id % 10 < 5)
							{
								andSet5.Down = uilinkPoint.ID;
							}
							else
							{
								andSet5.Down = uilinkPoint2.ID;
							}
						}
						if (n == list2.Count - 1)
						{
							uilinkPoint.Up = andSet5.ID;
							uilinkPoint2.Up = andSet5.ID;
						}
						this._foundPoints.Add(num3);
						num3++;
					}
				}
				break;
			default:
			{
				List<SnapPoint> list5 = (from a in snapPoints
				where a.Name == "Low"
				select a).ToList<SnapPoint>();
				list5.Sort(new Comparison<SnapPoint>(this.SortPoints));
				num3 = num2 + 20;
				for (int num8 = 0; num8 < list5.Count; num8++)
				{
					UILinkPoint andSet6 = this.GetAndSet(num3, list5[num8]);
					andSet6.Up = num2 + 2;
					andSet6.Down = uilinkPoint.ID;
					andSet6.Left = andSet6.ID - 1;
					andSet6.Right = andSet6.ID + 1;
					if (num8 == 0)
					{
						andSet6.Left = andSet6.ID + 2;
						uilinkPoint.Up = andSet6.ID;
					}
					if (num8 == list5.Count - 1)
					{
						andSet6.Right = andSet6.ID - 2;
						uilinkPoint2.Up = andSet6.ID;
					}
					this._foundPoints.Add(num3);
					num3++;
				}
				num3 = num2;
				for (int num9 = 0; num9 < list2.Count; num9++)
				{
					UILinkPoint andSet7 = this.GetAndSet(num3, list2[num9]);
					andSet7.Up = andSet7.ID - 1;
					andSet7.Down = andSet7.ID + 1;
					if (num9 == 0)
					{
						andSet7.Up = num + 2 + 5;
					}
					if (num9 == list2.Count - 1)
					{
						andSet7.Down = num2 + 20 + 2;
					}
					this._foundPoints.Add(num3);
					num3++;
				}
				break;
			}
			}
			if (PlayerInput.UsingGamepadUI && !this._foundPoints.Contains(UILinkPointNavigator.CurrentPoint))
			{
				this.MoveToVisuallyClosestPoint();
			}
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x005FF68C File Offset: 0x005FD88C
		private void MoveToVisuallyClosestPoint()
		{
			Dictionary<int, UILinkPoint> points = UILinkPointNavigator.Points;
			Vector2 mouseScreen = Main.MouseScreen;
			UILinkPoint uilinkPoint = null;
			foreach (int key in this._foundPoints)
			{
				UILinkPoint uilinkPoint2;
				if (!points.TryGetValue(key, out uilinkPoint2))
				{
					return;
				}
				if (uilinkPoint == null || Vector2.Distance(mouseScreen, uilinkPoint.Position) > Vector2.Distance(mouseScreen, uilinkPoint2.Position))
				{
					uilinkPoint = uilinkPoint2;
				}
			}
			if (uilinkPoint != null)
			{
				UILinkPointNavigator.ChangePoint(uilinkPoint.ID);
			}
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x005FF724 File Offset: 0x005FD924
		public void TryMovingCategory(int direction)
		{
			int num = (int)((this._selectedPicker + direction) % UICharacterCreation.CategoryId.Count);
			if (num < 0)
			{
				num += 10;
			}
			this.SelectColorPicker((UICharacterCreation.CategoryId)num);
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x005FF74D File Offset: 0x005FD94D
		private UILinkPoint GetAndSet(int ptid, SnapPoint snap)
		{
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[ptid];
			uilinkPoint.Unlink();
			UILinkPointNavigator.SetPosition(uilinkPoint.ID, snap.Position);
			return uilinkPoint;
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x005FF771 File Offset: 0x005FD971
		private bool PointWithName(SnapPoint a, string comp)
		{
			return a.Name == comp;
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x005FF780 File Offset: 0x005FD980
		private int SortPoints(SnapPoint a, SnapPoint b)
		{
			return a.Id.CompareTo(b.Id);
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x005FF7A1 File Offset: 0x005FD9A1
		private static Color ScaledHslToRgb(Vector3 hsl)
		{
			return UICharacterCreation.ScaledHslToRgb(hsl.X, hsl.Y, hsl.Z);
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x005FF7BA File Offset: 0x005FD9BA
		private static Color ScaledHslToRgb(float hue, float saturation, float luminosity)
		{
			return Main.hslToRgb(hue, saturation, luminosity * 0.85f + 0.15f, byte.MaxValue);
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x005FF7D8 File Offset: 0x005FD9D8
		private static Vector3 RgbToScaledHsl(Color color)
		{
			Vector3 vector = Main.rgbToHsl(color);
			vector.Z = (vector.Z - 0.15f) / 0.85f;
			vector = Vector3.Clamp(vector, Vector3.Zero, Vector3.One);
			return vector;
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x005FF818 File Offset: 0x005FDA18
		public void HandleBackButtonUsage()
		{
			if (this._selectedPicker != UICharacterCreation.CategoryId.CharInfo)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				this.UnselectAllCategories();
				this._selectedPicker = UICharacterCreation.CategoryId.CharInfo;
				this._middleContainer.Append(this._infoContainer);
				this._charInfoCategoryButton.SetSelected(true);
				return;
			}
			UICharacterCreation.GoBack();
		}

		// Token: 0x040066ED RID: 26349
		private int[] _validClothStyles = new int[]
		{
			0,
			2,
			1,
			3,
			8,
			9,
			7,
			5,
			6,
			4
		};

		// Token: 0x040066EE RID: 26350
		private Dictionary<int, int> _defaultHairstylesForClothStyle = new Dictionary<int, int>
		{
			{
				0,
				0
			},
			{
				2,
				1
			},
			{
				1,
				12
			},
			{
				3,
				2
			},
			{
				8,
				28
			},
			{
				9,
				68
			},
			{
				7,
				18
			},
			{
				5,
				22
			},
			{
				6,
				81
			},
			{
				4,
				5
			}
		};

		// Token: 0x040066EF RID: 26351
		private int[] _validVoiceStyles = new int[]
		{
			1,
			2,
			3
		};

		// Token: 0x040066F0 RID: 26352
		private readonly Player _player;

		// Token: 0x040066F1 RID: 26353
		private UIColoredImageButton[] _colorPickers;

		// Token: 0x040066F2 RID: 26354
		private UICharacterCreation.CategoryId _selectedPicker;

		// Token: 0x040066F3 RID: 26355
		private Vector3 _currentColorHSL;

		// Token: 0x040066F4 RID: 26356
		private UIColoredImageButton _clothingStylesCategoryButton;

		// Token: 0x040066F5 RID: 26357
		private UIColoredImageButton _hairStylesCategoryButton;

		// Token: 0x040066F6 RID: 26358
		private UIColoredImageButton _charInfoCategoryButton;

		// Token: 0x040066F7 RID: 26359
		private UIElement _topContainer;

		// Token: 0x040066F8 RID: 26360
		private UIElement _middleContainer;

		// Token: 0x040066F9 RID: 26361
		private UIElement _hslContainer;

		// Token: 0x040066FA RID: 26362
		private UIElement _hairstylesContainer;

		// Token: 0x040066FB RID: 26363
		private UIElement _clothStylesContainer;

		// Token: 0x040066FC RID: 26364
		private UIElement _infoContainer;

		// Token: 0x040066FD RID: 26365
		private UIText _hslHexText;

		// Token: 0x040066FE RID: 26366
		private UIText _difficultyDescriptionText;

		// Token: 0x040066FF RID: 26367
		private UIElement _copyHexButton;

		// Token: 0x04006700 RID: 26368
		private UIElement _pasteHexButton;

		// Token: 0x04006701 RID: 26369
		private UIElement _randomColorButton;

		// Token: 0x04006702 RID: 26370
		private UIElement _copyTemplateButton;

		// Token: 0x04006703 RID: 26371
		private UIElement _pasteTemplateButton;

		// Token: 0x04006704 RID: 26372
		private UIElement _randomizePlayerButton;

		// Token: 0x04006705 RID: 26373
		private UIElement _pitchSlider;

		// Token: 0x04006706 RID: 26374
		private UIElement _voiceNext;

		// Token: 0x04006707 RID: 26375
		private UIElement _voicePrevious;

		// Token: 0x04006708 RID: 26376
		private UIElement _voicePlay;

		// Token: 0x04006709 RID: 26377
		private float _pitchAmount;

		// Token: 0x0400670A RID: 26378
		private UIElement[] _previewArmorButton = new UIElement[0];

		// Token: 0x0400670B RID: 26379
		private UICharacterNameButton _charName;

		// Token: 0x0400670C RID: 26380
		private UIText _helpGlyphLeft;

		// Token: 0x0400670D RID: 26381
		private UIText _helpGlyphRight;

		// Token: 0x0400670E RID: 26382
		private bool _oldMaleForVoiceAutoSwitch = true;

		// Token: 0x0400670F RID: 26383
		private int? _lastSelectedHairstyle;

		// Token: 0x04006710 RID: 26384
		private UIImageFramed[] _characterPreviewLayers = new UIImageFramed[7];

		// Token: 0x04006711 RID: 26385
		public const int MAX_NAME_LENGTH = 20;

		// Token: 0x04006712 RID: 26386
		private bool _playedVoicePreviewThisFrame;

		// Token: 0x04006713 RID: 26387
		private UICharacterCreation.ArmorAssignments _maleArmor;

		// Token: 0x04006714 RID: 26388
		private UICharacterCreation.ArmorAssignments _femaleArmor;

		// Token: 0x04006715 RID: 26389
		private GameTipsDisplay _tips;

		// Token: 0x04006716 RID: 26390
		public static UIState BackupConfirmationState;

		// Token: 0x04006717 RID: 26391
		private static bool dirty;

		// Token: 0x04006718 RID: 26392
		private string initialState;

		// Token: 0x04006719 RID: 26393
		private bool _pitchChanged;

		// Token: 0x0400671A RID: 26394
		private int _pitchChangedCooldown;

		// Token: 0x0400671B RID: 26395
		private UIGamepadHelper _helper;

		// Token: 0x0400671C RID: 26396
		private List<int> _foundPoints = new List<int>();

		// Token: 0x0200062B RID: 1579
		private enum CategoryId
		{
			// Token: 0x0400671E RID: 26398
			CharInfo,
			// Token: 0x0400671F RID: 26399
			Clothing,
			// Token: 0x04006720 RID: 26400
			HairStyle,
			// Token: 0x04006721 RID: 26401
			HairColor,
			// Token: 0x04006722 RID: 26402
			Eye,
			// Token: 0x04006723 RID: 26403
			Skin,
			// Token: 0x04006724 RID: 26404
			Shirt,
			// Token: 0x04006725 RID: 26405
			Undershirt,
			// Token: 0x04006726 RID: 26406
			Pants,
			// Token: 0x04006727 RID: 26407
			Shoes,
			// Token: 0x04006728 RID: 26408
			Count
		}

		// Token: 0x0200062C RID: 1580
		private enum HSLSliderId
		{
			// Token: 0x0400672A RID: 26410
			Hue,
			// Token: 0x0400672B RID: 26411
			Saturation,
			// Token: 0x0400672C RID: 26412
			Luminance
		}

		// Token: 0x0200062D RID: 1581
		private struct ArmorAssignments
		{
			// Token: 0x0400672D RID: 26413
			public int HeadItem;

			// Token: 0x0400672E RID: 26414
			public int BodyItem;

			// Token: 0x0400672F RID: 26415
			public int LegItem;

			// Token: 0x04006730 RID: 26416
			public int Accessory1Item;
		}
	}
}
