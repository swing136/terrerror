using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x0200063A RID: 1594
	public class UIVirtualKeyboard : UIState
	{
		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600388B RID: 14475 RVA: 0x00605C89 File Offset: 0x00603E89
		// (set) Token: 0x0600388C RID: 14476 RVA: 0x00605C96 File Offset: 0x00603E96
		public string Text
		{
			get
			{
				return this._textBox.Text;
			}
			set
			{
				this._textBox.SetText(value);
				this.ValidateText();
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x0600388D RID: 14477 RVA: 0x00605CAA File Offset: 0x00603EAA
		// (set) Token: 0x0600388E RID: 14478 RVA: 0x00605CB8 File Offset: 0x00603EB8
		public bool HideContents
		{
			get
			{
				return this._textBox.HideContents;
			}
			set
			{
				if (value)
				{
					this.SetupShowHideButtons();
					if (this._showButton != null)
					{
						this._showButton.SetText(Language.GetText("UI.Show"));
					}
					if (this._showButton2 != null)
					{
						this._showButton2.SetText(Language.GetText("UI.Show"));
					}
				}
				else
				{
					if (this._showButton != null)
					{
						this._showButton.SetText(Language.GetText("UI.Hide"));
					}
					if (this._showButton2 != null)
					{
						this._showButton2.SetText(Language.GetText("UI.Hide"));
					}
				}
				this._textBox.HideContents = value;
			}
		}

		// Token: 0x0600388F RID: 14479 RVA: 0x00605D50 File Offset: 0x00603F50
		public UIVirtualKeyboard(string labelText, string startingText, UIVirtualKeyboard.KeyboardSubmitEvent submitAction, Action cancelAction, int inputMode = 0, bool allowEmpty = false, int maxLength = 20)
		{
			this._keyboardContext = inputMode;
			this._allowEmpty = allowEmpty;
			UIVirtualKeyboard.OffsetDown = 0;
			UIVirtualKeyboard.ShouldHideText = false;
			this._lastOffsetDown = 0;
			this._editingSign = (this._keyboardContext == 1);
			this._editingChest = (this._keyboardContext == 2);
			UIVirtualKeyboard._currentInstance = this;
			this._submitAction = submitAction;
			this._cancelAction = cancelAction;
			this._textureShift = Main.Assets.Request<Texture2D>("Images/UI/VK_Shift", 1);
			this._textureBackspace = Main.Assets.Request<Texture2D>("Images/UI/VK_Backspace", 1);
			this.Top.Pixels = (float)this._lastOffsetDown;
			float num = (float)(-5000 * this._editingSign.ToInt());
			float num2 = 270f;
			float precent = 0f;
			float num3 = 516f;
			UIElement uielement = new UIElement();
			uielement.Width.Pixels = num3 + 8f + 16f;
			uielement.Top.Precent = precent;
			uielement.Top.Pixels = num2;
			uielement.Height.Pixels = 266f;
			uielement.HAlign = 0.5f;
			uielement.SetPadding(0f);
			this.outerLayer1 = uielement;
			UIElement uielement2 = new UIElement();
			uielement2.Width.Pixels = num3 + 8f + 16f;
			uielement2.Top.Precent = precent;
			uielement2.Top.Pixels = num2;
			uielement2.Height.Pixels = 266f;
			uielement2.HAlign = 0.5f;
			uielement2.SetPadding(0f);
			this.outerLayer2 = uielement2;
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Precent = 1f;
			uipanel.Height.Pixels = 225f;
			uipanel.BackgroundColor = new Color(23, 33, 69) * 0.7f;
			uielement.Append(uipanel);
			float num4 = -50f;
			this._textBox = new UITextBox("", 0.78f, true);
			this._textBox.BackgroundColor = Color.Transparent;
			this._textBox.BorderColor = Color.Transparent;
			this._textBox.HAlign = 0.5f;
			this._textBox.Width.Pixels = num3;
			this._textBox.Top.Pixels = num4 + num2 - 10f + num;
			this._textBox.Top.Precent = precent;
			this._textBox.Height.Pixels = 37f;
			base.Append(this._textBox);
			for (int i = 0; i < 10; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					int index = j * 10 + i;
					UITextPanel<object> uitextPanel = this.CreateKeyboardButton("1234567890qwertyuiopasdfghjkl'zxcvbnm,.?"[index].ToString(), i, j, 1, true);
					uitextPanel.OnLeftClick += this.TypeText;
					uipanel.Append(uitextPanel);
				}
			}
			this._shiftButton = this.CreateKeyboardButton("", 0, 4, 1, false);
			this._shiftButton.PaddingLeft = 0f;
			this._shiftButton.PaddingRight = 0f;
			this._shiftButton.PaddingBottom = (this._shiftButton.PaddingTop = 0f);
			this._shiftButton.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			this._shiftButton.BorderColor = this._internalBorderColor * 0.7f;
			this._shiftButton.OnMouseOver += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				this._shiftButton.BorderColor = this._internalBorderColorSelected;
				if (this._keyState != UIVirtualKeyboard.KeyState.Shift)
				{
					this._shiftButton.BackgroundColor = new Color(73, 94, 171);
				}
			};
			this._shiftButton.OnMouseOut += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				this._shiftButton.BorderColor = this._internalBorderColor * 0.7f;
				if (this._keyState != UIVirtualKeyboard.KeyState.Shift)
				{
					this._shiftButton.BackgroundColor = new Color(63, 82, 151) * 0.7f;
				}
			};
			this._shiftButton.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				this.SetKeyState((this._keyState == UIVirtualKeyboard.KeyState.Shift) ? UIVirtualKeyboard.KeyState.Default : UIVirtualKeyboard.KeyState.Shift);
			};
			UIImage uiimage = new UIImage(this._textureShift);
			uiimage.HAlign = 0.5f;
			uiimage.VAlign = 0.5f;
			uiimage.ImageScale = 0.85f;
			this._shiftButton.Append(uiimage);
			uipanel.Append(this._shiftButton);
			this._symbolButton = this.CreateKeyboardButton("@%", 1, 4, 1, false);
			this._symbolButton.PaddingLeft = 0f;
			this._symbolButton.PaddingRight = 0f;
			this._symbolButton.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			this._symbolButton.BorderColor = this._internalBorderColor * 0.7f;
			this._symbolButton.OnMouseOver += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				this._symbolButton.BorderColor = this._internalBorderColorSelected;
				if (this._keyState != UIVirtualKeyboard.KeyState.Symbol)
				{
					this._symbolButton.BackgroundColor = new Color(73, 94, 171);
				}
			};
			this._symbolButton.OnMouseOut += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				this._symbolButton.BorderColor = this._internalBorderColor * 0.7f;
				if (this._keyState != UIVirtualKeyboard.KeyState.Symbol)
				{
					this._symbolButton.BackgroundColor = new Color(63, 82, 151) * 0.7f;
				}
			};
			this._symbolButton.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				this.SetKeyState((this._keyState == UIVirtualKeyboard.KeyState.Symbol) ? UIVirtualKeyboard.KeyState.Default : UIVirtualKeyboard.KeyState.Symbol);
			};
			uipanel.Append(this._symbolButton);
			this.BuildSpaceBarArea(uipanel);
			this._submitButton = new UITextPanel<LocalizedText>((this._editingSign || this._editingChest) ? Language.GetText("UI.Save") : Language.GetText("UI.Submit"), 0.4f, true);
			this._submitButton.Height.Pixels = 37f;
			this._submitButton.Width.Precent = 0.4f;
			this._submitButton.HAlign = 1f;
			this._submitButton.VAlign = 1f;
			this._submitButton.PaddingLeft = 0f;
			this._submitButton.PaddingRight = 0f;
			this.ValidateText();
			this._submitButton.OnMouseOver += this.FadedMouseOver;
			this._submitButton.OnMouseOut += this.FadedMouseOut;
			this._submitButton.OnMouseOver += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				this.ValidateText();
			};
			this._submitButton.OnMouseOut += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				this.ValidateText();
			};
			this._submitButton.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				UIVirtualKeyboard.Submit();
			};
			uielement.Append(this._submitButton);
			this._cancelButton = new UITextPanel<LocalizedText>(Language.GetText("UI.Cancel"), 0.4f, true);
			this.StyleKey<LocalizedText>(this._cancelButton, true);
			this._cancelButton.Height.Pixels = 37f;
			this._cancelButton.Width.Precent = 0.4f;
			this._cancelButton.VAlign = 1f;
			this._cancelButton.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
				this._cancelAction();
			};
			this._cancelButton.OnMouseOver += this.FadedMouseOver;
			this._cancelButton.OnMouseOut += this.FadedMouseOut;
			uielement.Append(this._cancelButton);
			this._submitButton2 = new UITextPanel<LocalizedText>((this._editingSign || this._editingChest) ? Language.GetText("UI.Save") : Language.GetText("UI.Submit"), 0.72f, true);
			this._submitButton2.TextColor = Color.Silver;
			this._submitButton2.DrawPanel = false;
			this._submitButton2.Height.Pixels = 60f;
			this._submitButton2.Width.Precent = 0.4f;
			this._submitButton2.HAlign = 0.5f;
			this._submitButton2.VAlign = 0f;
			this._submitButton2.OnMouseOver += delegate(UIMouseEvent a, UIElement b)
			{
				((UITextPanel<LocalizedText>)b).TextScale = 0.85f;
				((UITextPanel<LocalizedText>)b).TextColor = Color.White;
			};
			this._submitButton2.OnMouseOut += delegate(UIMouseEvent a, UIElement b)
			{
				((UITextPanel<LocalizedText>)b).TextScale = 0.72f;
				((UITextPanel<LocalizedText>)b).TextColor = Color.Silver;
			};
			this._submitButton2.Top.Pixels = 50f;
			this._submitButton2.PaddingLeft = 0f;
			this._submitButton2.PaddingRight = 0f;
			this.ValidateText();
			this._submitButton2.OnMouseOver += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				this.ValidateText();
			};
			this._submitButton2.OnMouseOut += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				this.ValidateText();
			};
			this._submitButton2.OnMouseOver += this.FadedMouseOver;
			this._submitButton2.OnMouseOut += this.FadedMouseOut;
			this._submitButton2.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				if (this.TextIsValidForSubmit())
				{
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
					this._submitAction(this.Text.Trim());
				}
			};
			this.outerLayer2.Append(this._submitButton2);
			this._cancelButton2 = new UITextPanel<LocalizedText>(Language.GetText("UI.Cancel"), 0.72f, true);
			this._cancelButton2.TextColor = Color.Silver;
			this._cancelButton2.DrawPanel = false;
			this._cancelButton2.OnMouseOver += delegate(UIMouseEvent a, UIElement b)
			{
				((UITextPanel<LocalizedText>)b).TextScale = 0.85f;
				((UITextPanel<LocalizedText>)b).TextColor = Color.White;
			};
			this._cancelButton2.OnMouseOut += delegate(UIMouseEvent a, UIElement b)
			{
				((UITextPanel<LocalizedText>)b).TextScale = 0.72f;
				((UITextPanel<LocalizedText>)b).TextColor = Color.Silver;
			};
			this._cancelButton2.Height.Pixels = 60f;
			this._cancelButton2.Width.Precent = 0.4f;
			this._cancelButton2.Top.Pixels = 114f;
			this._cancelButton2.VAlign = 0f;
			this._cancelButton2.HAlign = 0.5f;
			this._cancelButton2.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
				this._cancelAction();
			};
			this.outerLayer2.Append(this._cancelButton2);
			UITextPanel<object> uitextPanel2 = this.CreateKeyboardButton("", 8, 4, 2, true);
			uitextPanel2.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				this._textBox.Backspace();
				this.ValidateText();
			};
			uitextPanel2.PaddingLeft = 0f;
			uitextPanel2.PaddingRight = 0f;
			uitextPanel2.PaddingBottom = (uitextPanel2.PaddingTop = 0f);
			uitextPanel2.Append(new UIImage(this._textureBackspace)
			{
				HAlign = 0.5f,
				VAlign = 0.5f,
				ImageScale = 0.92f
			});
			uipanel.Append(uitextPanel2);
			UIText uitext = new UIText(labelText, 0.75f, true);
			uitext.HAlign = 0.5f;
			uitext.Width.Pixels = num3;
			uitext.Top.Pixels = num4 - 37f - 4f + num2 + num;
			uitext.Top.Precent = precent;
			uitext.Height.Pixels = 37f;
			base.Append(uitext);
			this._label = uitext;
			base.Append(uielement);
			this._textBox.SetTextMaxLength(maxLength);
			this.Text = startingText;
			if (this.Text.Length == 0)
			{
				this.SetKeyState(UIVirtualKeyboard.KeyState.Shift);
			}
			UIVirtualKeyboard.ShouldHideText = true;
			UIVirtualKeyboard.OffsetDown = 9999;
			this.UpdateOffsetDown();
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x0060687E File Offset: 0x00604A7E
		public void SetMaxInputLength(int length)
		{
			this._textBox.SetTextMaxLength(length);
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x0060688C File Offset: 0x00604A8C
		private void BuildSpaceBarArea(UIPanel mainPanel)
		{
			UIElement.MouseEvent <>9__1;
			UIElement.MouseEvent <>9__2;
			Action createTheseTwo = delegate()
			{
				bool flag = this.CanRestore();
				int x = flag ? 4 : 5;
				bool editingSign = this._editingSign;
				int num = (flag && editingSign) ? 2 : 3;
				UITextPanel<object> uitextPanel = this.CreateKeyboardButton(Language.GetText("UI.SpaceButton"), 2, 4, (this._editingSign || (this._editingChest && flag)) ? num : 6, true);
				UIElement uielement = uitextPanel;
				UIElement.MouseEvent value;
				if ((value = <>9__1) == null)
				{
					value = (<>9__1 = delegate(UIMouseEvent evt, UIElement listeningElement)
					{
						this.PressSpace();
					});
				}
				uielement.OnLeftClick += value;
				mainPanel.Append(uitextPanel);
				this._spacebarButton = uitextPanel;
				if (editingSign)
				{
					UITextPanel<object> uitextPanel2 = this.CreateKeyboardButton(Language.GetText("UI.EnterButton"), x, 4, num, true);
					UIElement uielement2 = uitextPanel2;
					UIElement.MouseEvent value2;
					if ((value2 = <>9__2) == null)
					{
						value2 = (<>9__2 = delegate(UIMouseEvent evt, UIElement listeningElement)
						{
							SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
							this._textBox.Write("\n");
							this.ValidateText();
						});
					}
					uielement2.OnLeftClick += value2;
					mainPanel.Append(uitextPanel2);
					this._enterButton = uitextPanel2;
				}
			};
			createTheseTwo();
			if (this.CanRestore())
			{
				UITextPanel<object> restoreBar = this.CreateKeyboardButton(Language.GetText("UI.RestoreButton"), 6, 4, 2, true);
				restoreBar.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					this.RestoreCanceledInput(this._keyboardContext);
					this.ValidateText();
					restoreBar.Remove();
					this._enterButton.Remove();
					this._spacebarButton.Remove();
					createTheseTwo();
				};
				mainPanel.Append(restoreBar);
				this._restoreButton = restoreBar;
			}
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x00606934 File Offset: 0x00604B34
		private void PressSpace()
		{
			string text = " ";
			if (this.CustomTextValidationForUpdate != null && !this.CustomTextValidationForUpdate(this.Text + text))
			{
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
				return;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			this._textBox.Write(text);
			this.ValidateText();
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x006069A8 File Offset: 0x00604BA8
		private void SetupShowHideButtons()
		{
			if (this._showButton == null)
			{
				this._cancelButton.Width.Precent = 0.3f;
				this._submitButton.Width.Precent = 0.3f;
				this._showButton = new UITextPanel<LocalizedText>(Language.GetText("UI.Show"), 0.4f, true);
				this.StyleKey<LocalizedText>(this._showButton, true);
				this._showButton.Height.Pixels = 37f;
				this._showButton.Width.Precent = 0.3f;
				this._showButton.VAlign = 1f;
				this._showButton.HAlign = 0.5f;
				this._showButton.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
				{
					SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
					this.HideContents = !this.HideContents;
				};
				this._showButton.OnMouseOver += this.FadedMouseOver;
				this._showButton.OnMouseOut += this.FadedMouseOut;
				float num = this._cancelButton2.Top.Pixels - this._submitButton2.Top.Pixels;
				this._showButton2 = new UITextPanel<LocalizedText>(Language.GetText("UI.Show"), 0.72f, true);
				this._showButton2.TextColor = Color.Silver;
				this._showButton2.DrawPanel = false;
				this._showButton2.OnMouseOver += delegate(UIMouseEvent a, UIElement b)
				{
					((UITextPanel<LocalizedText>)b).TextScale = 0.85f;
					((UITextPanel<LocalizedText>)b).TextColor = Color.White;
				};
				this._showButton2.OnMouseOut += delegate(UIMouseEvent a, UIElement b)
				{
					((UITextPanel<LocalizedText>)b).TextScale = 0.72f;
					((UITextPanel<LocalizedText>)b).TextColor = Color.Silver;
				};
				this._showButton2.Height.Pixels = 60f;
				this._showButton2.Width.Precent = 0.4f;
				this._showButton2.Top.Pixels = this._cancelButton2.Top.Pixels;
				this._showButton2.VAlign = 0f;
				this._showButton2.HAlign = 0.5f;
				this._showButton2.OnLeftClick += delegate(UIMouseEvent evt, UIElement listeningElement)
				{
					SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
					this.HideContents = !this.HideContents;
				};
				UITextPanel<LocalizedText> cancelButton = this._cancelButton2;
				cancelButton.Top.Pixels = cancelButton.Top.Pixels + num;
				this.outerLayer1.Append(this._showButton);
				this.outerLayer2.Append(this._showButton2);
			}
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x00606C06 File Offset: 0x00604E06
		private bool CanRestore()
		{
			if (this._editingSign)
			{
				return UIVirtualKeyboard._cancelCacheSign.Length > 0;
			}
			return this._editingChest && UIVirtualKeyboard._cancelCacheChest.Length > 0;
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x00606C38 File Offset: 0x00604E38
		private void TypeText(UIMouseEvent evt, UIElement listeningElement)
		{
			string text = ((UITextPanel<object>)listeningElement).Text;
			if (this.CustomTextValidationForUpdate != null && !this.CustomTextValidationForUpdate(this.Text + text))
			{
				SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
				return;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			bool flag = this.Text.Length == 0;
			this._textBox.Write(text);
			this.ValidateText();
			if (flag && this.Text.Length > 0 && this._keyState == UIVirtualKeyboard.KeyState.Shift)
			{
				this.SetKeyState(UIVirtualKeyboard.KeyState.Default);
			}
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x00606CE0 File Offset: 0x00604EE0
		public void SetKeyState(UIVirtualKeyboard.KeyState keyState)
		{
			UITextPanel<object> uitextPanel = null;
			UIVirtualKeyboard.KeyState keyState2 = this._keyState;
			if (keyState2 != UIVirtualKeyboard.KeyState.Symbol)
			{
				if (keyState2 == UIVirtualKeyboard.KeyState.Shift)
				{
					uitextPanel = this._shiftButton;
				}
			}
			else
			{
				uitextPanel = this._symbolButton;
			}
			if (uitextPanel != null)
			{
				if (uitextPanel.IsMouseHovering)
				{
					uitextPanel.BackgroundColor = new Color(73, 94, 171);
				}
				else
				{
					uitextPanel.BackgroundColor = new Color(63, 82, 151) * 0.7f;
				}
			}
			string text = null;
			UITextPanel<object> uitextPanel2 = null;
			switch (keyState)
			{
			case UIVirtualKeyboard.KeyState.Default:
				text = "1234567890qwertyuiopasdfghjkl'zxcvbnm,.?";
				break;
			case UIVirtualKeyboard.KeyState.Symbol:
				text = "1234567890!@#$%^&*()-_+=/\\{}[]<>;:\"`|~£¥";
				uitextPanel2 = this._symbolButton;
				break;
			case UIVirtualKeyboard.KeyState.Shift:
				text = "1234567890QWERTYUIOPASDFGHJKL'ZXCVBNM,.?";
				uitextPanel2 = this._shiftButton;
				break;
			}
			for (int i = 0; i < text.Length; i++)
			{
				this._keyList[i].SetText(text[i].ToString());
			}
			this._keyState = keyState;
			if (uitextPanel2 != null)
			{
				uitextPanel2.BackgroundColor = new Color(93, 114, 191);
			}
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x00606DDC File Offset: 0x00604FDC
		private void ValidateText()
		{
			if (this.TextIsValidForSubmit())
			{
				this._canSubmit = true;
				this._submitButton.TextColor = Color.White;
				if (this._submitButton.IsMouseHovering)
				{
					this._submitButton.BackgroundColor = new Color(73, 94, 171);
					return;
				}
				this._submitButton.BackgroundColor = new Color(63, 82, 151) * 0.7f;
				return;
			}
			else
			{
				this._canSubmit = false;
				this._submitButton.TextColor = Color.Gray;
				if (this._submitButton.IsMouseHovering)
				{
					this._submitButton.BackgroundColor = new Color(180, 60, 60) * 0.85f;
					return;
				}
				this._submitButton.BackgroundColor = new Color(150, 40, 40) * 0.85f;
				return;
			}
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x00606EC0 File Offset: 0x006050C0
		private bool TextIsValidForSubmit()
		{
			if (this.CustomTextValidationForUpdate != null)
			{
				return this.CustomTextValidationForUpdate(this.Text);
			}
			return this.Text.Trim().Length > 0 || this._editingSign || this._editingChest || this._allowEmpty;
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x00606F14 File Offset: 0x00605114
		private void StyleKey<T>(UITextPanel<T> button, bool external = false)
		{
			button.PaddingLeft = 0f;
			button.PaddingRight = 0f;
			button.BackgroundColor = new Color(63, 82, 151) * 0.7f;
			if (!external)
			{
				button.BorderColor = this._internalBorderColor * 0.7f;
			}
			button.OnMouseOver += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				((UITextPanel<T>)listeningElement).BackgroundColor = new Color(73, 94, 171) * 0.85f;
				if (!external)
				{
					((UITextPanel<T>)listeningElement).BorderColor = this._internalBorderColorSelected * 0.85f;
				}
			};
			button.OnMouseOut += delegate(UIMouseEvent evt, UIElement listeningElement)
			{
				((UITextPanel<T>)listeningElement).BackgroundColor = new Color(63, 82, 151) * 0.7f;
				if (!external)
				{
					((UITextPanel<T>)listeningElement).BorderColor = this._internalBorderColor * 0.7f;
				}
			};
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x00606FAC File Offset: 0x006051AC
		private UITextPanel<object> CreateKeyboardButton(object text, int x, int y, int width = 1, bool style = true)
		{
			float num = 516f;
			UITextPanel<object> uitextPanel = new UITextPanel<object>(text, 0.4f, true);
			uitextPanel.Width.Pixels = 48f * (float)width + 4f * (float)(width - 1);
			uitextPanel.Height.Pixels = 37f;
			uitextPanel.Left.Precent = 0.5f;
			uitextPanel.Left.Pixels = 52f * (float)x - num * 0.5f;
			uitextPanel.Top.Pixels = 41f * (float)y;
			if (style)
			{
				this.StyleKey<object>(uitextPanel, false);
			}
			for (int i = 0; i < width; i++)
			{
				this._keyList[y * 10 + x + i] = uitextPanel;
			}
			return uitextPanel;
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x00607064 File Offset: 0x00605264
		private bool ShouldShowKeyboard()
		{
			return PlayerInput.SettingsForUI.ShowGamepadHints;
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x0060706C File Offset: 0x0060526C
		protected override void DrawSelf(SpriteBatch spriteBatch)
		{
			if (Main.gameMenu)
			{
				if (this.ShouldShowKeyboard())
				{
					this.outerLayer2.Remove();
					if (!this.Elements.Contains(this.outerLayer1))
					{
						base.Append(this.outerLayer1);
					}
					this.outerLayer1.Activate();
					this.outerLayer2.Deactivate();
					this.Recalculate();
					this.RecalculateChildren();
					if (this._labelHeight != 0f)
					{
						this._textBox.Top.Pixels = this._textBoxHeight;
						this._label.Top.Pixels = this._labelHeight;
						this._textBox.Recalculate();
						this._label.Recalculate();
						this._labelHeight = (this._textBoxHeight = 0f);
						UserInterface.ActiveInstance.ResetLasts();
					}
				}
				else
				{
					this.outerLayer1.Remove();
					if (!this.Elements.Contains(this.outerLayer2))
					{
						base.Append(this.outerLayer2);
					}
					this.outerLayer2.Activate();
					this.outerLayer1.Deactivate();
					this.Recalculate();
					this.RecalculateChildren();
					if (this._textBoxHeight == 0f)
					{
						this._textBoxHeight = this._textBox.Top.Pixels;
						this._labelHeight = this._label.Top.Pixels;
						UITextBox textBox = this._textBox;
						textBox.Top.Pixels = textBox.Top.Pixels + 50f;
						UIText label = this._label;
						label.Top.Pixels = label.Top.Pixels + 50f;
						this._textBox.Recalculate();
						this._label.Recalculate();
						UserInterface.ActiveInstance.ResetLasts();
					}
				}
			}
			if (!Main.editSign && this._editingSign)
			{
				IngameFancyUI.Close(false);
				return;
			}
			if (!Main.editChest && this._editingChest)
			{
				IngameFancyUI.Close(false);
				return;
			}
			bool flag = this._textBox.GetOuterDimensions().Width > this._textBox.Parent.GetInnerDimensions().Width;
			this._textBox.HAlign = (flag ? 1f : 0.5f);
			this._textBox.Recalculate();
			base.DrawSelf(spriteBatch);
			this.UpdateOffsetDown();
			UIVirtualKeyboard.OffsetDown = 0;
			UIVirtualKeyboard.ShouldHideText = false;
			this.SetupGamepadPoints(spriteBatch);
			PlayerInput.WritingText = true;
			Main.instance.HandleIME();
			Vector2 position = new Vector2((float)(Main.screenWidth / 2), (float)(this._textBox.GetDimensions().ToRectangle().Bottom + 32));
			Main.instance.SetIMEPanelAnchor(position, 0.5f);
			string text = Main.GetInputText(this.Text, this._editingSign);
			if (this._editingSign && Main.inputTextEnter)
			{
				text += "\n";
			}
			else
			{
				if (this._editingChest && Main.inputTextEnter)
				{
					ChestUI.RenameChestSubmit(Main.player[Main.myPlayer]);
					IngameFancyUI.Close(false);
					return;
				}
				if (Main.inputTextEnter && UIVirtualKeyboard.CanSubmit)
				{
					UIVirtualKeyboard.Submit();
				}
				else if (this._editingChest && Main.player[Main.myPlayer].chest < 0)
				{
					ChestUI.RenameChestCancel();
				}
				else if (Main.inputTextEscape && this.TryEscapingMenu())
				{
					return;
				}
			}
			if (IngameFancyUI.CanShowVirtualKeyboard(this._keyboardContext))
			{
				if (text != this.Text)
				{
					if (this.CustomTextValidationForUpdate == null || this.CustomTextValidationForUpdate(text))
					{
						this.Text = text;
					}
					else
					{
						SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
					}
				}
				if (this._editingSign)
				{
					this.CopyTextToSign();
				}
				if (this._editingChest)
				{
					this.CopyTextToChest();
				}
			}
			byte b = (byte.MaxValue + Main.tileColor.R * 2) / 3;
			Color value = new Color((int)b, (int)b, (int)b, 255);
			this._textBox.TextColor = Color.Lerp(Color.White, value, 0.2f);
			this._label.TextColor = Color.Lerp(Color.White, value, 0.2f);
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x00607475 File Offset: 0x00605675
		private bool TryEscapingMenu()
		{
			if (this._cancelAction != null)
			{
				UIVirtualKeyboard.Cancel();
				return true;
			}
			if (this._editingSign)
			{
				Main.InputTextSignCancel();
			}
			if (this._editingChest)
			{
				ChestUI.RenameChestCancel();
			}
			if (!Main.gameMenu)
			{
				IngameFancyUI.Close(false);
			}
			return true;
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x006074B0 File Offset: 0x006056B0
		private void UpdateOffsetDown()
		{
			this._textBox.HideSelf = UIVirtualKeyboard.ShouldHideText;
			int num = UIVirtualKeyboard.OffsetDown - this._lastOffsetDown;
			int num2 = num;
			if (Math.Abs(num) < 10)
			{
				num2 = num;
			}
			this._lastOffsetDown += num2;
			if (num2 == 0)
			{
				return;
			}
			this.Top.Pixels = this.Top.Pixels + (float)num2;
			this.Recalculate();
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x00607511 File Offset: 0x00605711
		public override void OnActivate()
		{
			this.SetupGamepadPoints(null);
			if (PlayerInput.UsingGamepadUI)
			{
				UILinkPointNavigator.ChangePoint(3002);
			}
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x0060752B File Offset: 0x0060572B
		public override void OnDeactivate()
		{
			base.OnDeactivate();
			PlayerInput.WritingText = false;
			Main.instance.HandleIME();
			UILinkPointNavigator.Shortcuts.FANCYUI_SPECIAL_INSTRUCTIONS = 0;
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x0060754C File Offset: 0x0060574C
		private void SetupGamepadPoints(SpriteBatch spriteBatch)
		{
			UILinkPointNavigator.Shortcuts.BackButtonCommand = 6;
			UILinkPointNavigator.Shortcuts.FANCYUI_SPECIAL_INSTRUCTIONS = 1;
			int num = 3003;
			int num2 = 5;
			int num3 = 10;
			int num4 = num3 * num2 - 1;
			int num5 = num3 * (num2 - 1);
			UILinkPointNavigator.SetPosition(3000, this._cancelButton.GetDimensions().Center());
			UILinkPoint uilinkPoint = UILinkPointNavigator.Points[3000];
			uilinkPoint.Unlink();
			if (this._showButton != null)
			{
				uilinkPoint.Right = 3002;
			}
			else
			{
				uilinkPoint.Right = 3001;
			}
			uilinkPoint.Up = num + num5;
			UILinkPointNavigator.SetPosition(3001, this._submitButton.GetDimensions().Center());
			uilinkPoint = UILinkPointNavigator.Points[3001];
			uilinkPoint.Unlink();
			if (this._showButton != null)
			{
				uilinkPoint.Left = 3002;
			}
			else
			{
				uilinkPoint.Left = 3000;
			}
			uilinkPoint.Up = num + num4;
			if (this._showButton != null)
			{
				UILinkPointNavigator.SetPosition(3002, this._showButton.GetDimensions().Center());
				uilinkPoint = UILinkPointNavigator.Points[3002];
				uilinkPoint.Unlink();
				uilinkPoint.Left = 3000;
				uilinkPoint.Right = 3001;
				uilinkPoint.Up = num + num4 - 2;
			}
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num3; j++)
				{
					int num6 = i * num3 + j;
					int num7 = num + num6;
					if (this._keyList[num6] != null)
					{
						UILinkPointNavigator.SetPosition(num7, this._keyList[num6].GetDimensions().Center());
						uilinkPoint = UILinkPointNavigator.Points[num7];
						uilinkPoint.Unlink();
						int num8 = j - 1;
						while (num8 >= 0 && this._keyList[i * num3 + num8] == this._keyList[num6])
						{
							num8--;
						}
						if (num8 != -1)
						{
							uilinkPoint.Left = i * num3 + num8 + num;
						}
						else
						{
							uilinkPoint.Left = i * num3 + (num3 - 1) + num;
						}
						int num9 = j + 1;
						while (num9 <= num3 - 1 && this._keyList[i * num3 + num9] == this._keyList[num6])
						{
							num9++;
						}
						if (num9 != num3 && this._keyList[num6] != this._keyList[num9])
						{
							uilinkPoint.Right = i * num3 + num9 + num;
						}
						else
						{
							uilinkPoint.Right = i * num3 + num;
						}
						if (i != 0)
						{
							uilinkPoint.Up = num7 - num3;
						}
						if (i != num2 - 1)
						{
							uilinkPoint.Down = num7 + num3;
						}
						else if (this._showButton != null && this._keyList[num6] == this._spacebarButton)
						{
							uilinkPoint.Down = 3002;
						}
						else
						{
							uilinkPoint.Down = ((j < num2) ? 3000 : 3001);
						}
					}
				}
			}
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x00607834 File Offset: 0x00605A34
		public static void CycleSymbols()
		{
			if (UIVirtualKeyboard._currentInstance == null)
			{
				return;
			}
			switch (UIVirtualKeyboard._currentInstance._keyState)
			{
			case UIVirtualKeyboard.KeyState.Default:
				UIVirtualKeyboard._currentInstance.SetKeyState(UIVirtualKeyboard.KeyState.Shift);
				return;
			case UIVirtualKeyboard.KeyState.Symbol:
				UIVirtualKeyboard._currentInstance.SetKeyState(UIVirtualKeyboard.KeyState.Default);
				return;
			case UIVirtualKeyboard.KeyState.Shift:
				UIVirtualKeyboard._currentInstance.SetKeyState(UIVirtualKeyboard.KeyState.Symbol);
				return;
			default:
				return;
			}
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x0060788A File Offset: 0x00605A8A
		public static void BackSpace()
		{
			if (UIVirtualKeyboard._currentInstance == null)
			{
				return;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			UIVirtualKeyboard._currentInstance._textBox.Backspace();
			UIVirtualKeyboard._currentInstance.ValidateText();
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x060038A4 RID: 14500 RVA: 0x006078C2 File Offset: 0x00605AC2
		public static bool CanSubmit
		{
			get
			{
				return UIVirtualKeyboard._currentInstance != null && UIVirtualKeyboard._currentInstance._canSubmit;
			}
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x006078D7 File Offset: 0x00605AD7
		public static void Submit()
		{
			if (UIVirtualKeyboard._currentInstance != null)
			{
				UIVirtualKeyboard._currentInstance.InternalSubmit();
			}
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x006078EC File Offset: 0x00605AEC
		private void InternalSubmit()
		{
			string text = this.Text.Trim();
			if (this.TextIsValidForSubmit())
			{
				SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				this._submitAction(text);
			}
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x0060792E File Offset: 0x00605B2E
		public static void Cancel()
		{
			if (UIVirtualKeyboard._currentInstance == null)
			{
				return;
			}
			SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
			UIVirtualKeyboard._currentInstance._cancelAction();
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x0060795C File Offset: 0x00605B5C
		public static void Write(string text)
		{
			if (UIVirtualKeyboard._currentInstance == null)
			{
				return;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			bool flag = UIVirtualKeyboard._currentInstance.Text.Length == 0;
			UIVirtualKeyboard._currentInstance._textBox.Write(text);
			UIVirtualKeyboard._currentInstance.ValidateText();
			if (flag && UIVirtualKeyboard._currentInstance.Text.Length > 0 && UIVirtualKeyboard._currentInstance._keyState == UIVirtualKeyboard.KeyState.Shift)
			{
				UIVirtualKeyboard._currentInstance.SetKeyState(UIVirtualKeyboard.KeyState.Default);
			}
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x006079DE File Offset: 0x00605BDE
		public static void CursorLeft()
		{
			if (UIVirtualKeyboard._currentInstance == null)
			{
				return;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			UIVirtualKeyboard._currentInstance._textBox.CursorLeft();
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x00607A0C File Offset: 0x00605C0C
		public static void CursorRight()
		{
			if (UIVirtualKeyboard._currentInstance == null)
			{
				return;
			}
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			UIVirtualKeyboard._currentInstance._textBox.CursorRight();
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x00607A3A File Offset: 0x00605C3A
		public static bool CanDisplay(int keyboardContext)
		{
			return keyboardContext != 1 || Main.screenHeight > 700;
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x060038AC RID: 14508 RVA: 0x00607A4E File Offset: 0x00605C4E
		public static int KeyboardContext
		{
			get
			{
				if (UIVirtualKeyboard._currentInstance == null)
				{
					return -1;
				}
				return UIVirtualKeyboard._currentInstance._keyboardContext;
			}
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x00607A63 File Offset: 0x00605C63
		public static void CacheCanceledInput(int cacheMode)
		{
			if (cacheMode == 1)
			{
				UIVirtualKeyboard._cancelCacheSign = Main.npcChatText;
			}
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x00607A73 File Offset: 0x00605C73
		private void RestoreCanceledInput(int cacheMode)
		{
			if (cacheMode == 1)
			{
				Main.npcChatText = UIVirtualKeyboard._cancelCacheSign;
				this.Text = Main.npcChatText;
				UIVirtualKeyboard._cancelCacheSign = "";
			}
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x00607A98 File Offset: 0x00605C98
		private void CopyTextToSign()
		{
			if (!this._editingSign)
			{
				return;
			}
			int sign = Main.player[Main.myPlayer].sign;
			if (sign < 0 || Main.sign[sign] == null)
			{
				return;
			}
			Main.npcChatText = this.Text;
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x00607AD8 File Offset: 0x00605CD8
		private void CopyTextToChest()
		{
			if (!this._editingChest)
			{
				return;
			}
			Main.npcChatText = this.Text;
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x00607AF0 File Offset: 0x00605CF0
		private void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x005E51E1 File Offset: 0x005E33E1
		private void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.7f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x040067CE RID: 26574
		private static UIVirtualKeyboard _currentInstance;

		// Token: 0x040067CF RID: 26575
		private static string _cancelCacheSign = "";

		// Token: 0x040067D0 RID: 26576
		private static string _cancelCacheChest = "";

		// Token: 0x040067D1 RID: 26577
		private const string DEFAULT_KEYS = "1234567890qwertyuiopasdfghjkl'zxcvbnm,.?";

		// Token: 0x040067D2 RID: 26578
		private const string SHIFT_KEYS = "1234567890QWERTYUIOPASDFGHJKL'ZXCVBNM,.?";

		// Token: 0x040067D3 RID: 26579
		private const string SYMBOL_KEYS = "1234567890!@#$%^&*()-_+=/\\{}[]<>;:\"`|~£¥";

		// Token: 0x040067D4 RID: 26580
		private const float KEY_SPACING = 4f;

		// Token: 0x040067D5 RID: 26581
		private const float KEY_WIDTH = 48f;

		// Token: 0x040067D6 RID: 26582
		private const float KEY_HEIGHT = 37f;

		// Token: 0x040067D7 RID: 26583
		private UITextPanel<object>[] _keyList = new UITextPanel<object>[50];

		// Token: 0x040067D8 RID: 26584
		private UITextPanel<object> _shiftButton;

		// Token: 0x040067D9 RID: 26585
		private UITextPanel<object> _symbolButton;

		// Token: 0x040067DA RID: 26586
		private UITextBox _textBox;

		// Token: 0x040067DB RID: 26587
		private UITextPanel<LocalizedText> _submitButton;

		// Token: 0x040067DC RID: 26588
		private UITextPanel<LocalizedText> _cancelButton;

		// Token: 0x040067DD RID: 26589
		private UITextPanel<LocalizedText> _showButton;

		// Token: 0x040067DE RID: 26590
		private UIText _label;

		// Token: 0x040067DF RID: 26591
		private UITextPanel<object> _enterButton;

		// Token: 0x040067E0 RID: 26592
		private UITextPanel<object> _spacebarButton;

		// Token: 0x040067E1 RID: 26593
		private UITextPanel<object> _restoreButton;

		// Token: 0x040067E2 RID: 26594
		private Asset<Texture2D> _textureShift;

		// Token: 0x040067E3 RID: 26595
		private Asset<Texture2D> _textureBackspace;

		// Token: 0x040067E4 RID: 26596
		private Color _internalBorderColor = new Color(89, 116, 213);

		// Token: 0x040067E5 RID: 26597
		private Color _internalBorderColorSelected = Main.OurFavoriteColor;

		// Token: 0x040067E6 RID: 26598
		private UITextPanel<LocalizedText> _submitButton2;

		// Token: 0x040067E7 RID: 26599
		private UITextPanel<LocalizedText> _cancelButton2;

		// Token: 0x040067E8 RID: 26600
		private UITextPanel<LocalizedText> _showButton2;

		// Token: 0x040067E9 RID: 26601
		private UIElement outerLayer1;

		// Token: 0x040067EA RID: 26602
		private UIElement outerLayer2;

		// Token: 0x040067EB RID: 26603
		private bool _allowEmpty;

		// Token: 0x040067EC RID: 26604
		private UIVirtualKeyboard.KeyState _keyState;

		// Token: 0x040067ED RID: 26605
		private UIVirtualKeyboard.KeyboardSubmitEvent _submitAction;

		// Token: 0x040067EE RID: 26606
		private Action _cancelAction;

		// Token: 0x040067EF RID: 26607
		private int _lastOffsetDown;

		// Token: 0x040067F0 RID: 26608
		public static int OffsetDown;

		// Token: 0x040067F1 RID: 26609
		public static bool ShouldHideText;

		// Token: 0x040067F2 RID: 26610
		private int _keyboardContext;

		// Token: 0x040067F3 RID: 26611
		private bool _editingSign;

		// Token: 0x040067F4 RID: 26612
		private bool _editingChest;

		// Token: 0x040067F5 RID: 26613
		private float _textBoxHeight;

		// Token: 0x040067F6 RID: 26614
		private float _labelHeight;

		// Token: 0x040067F7 RID: 26615
		public Func<string, bool> CustomTextValidationForUpdate;

		// Token: 0x040067F8 RID: 26616
		public Func<string, bool> CustomTextValidationForSubmit;

		// Token: 0x040067F9 RID: 26617
		private bool _canSubmit;

		// Token: 0x0200063B RID: 1595
		// (Invoke) Token: 0x060038C5 RID: 14533
		public delegate void KeyboardSubmitEvent(string text);

		// Token: 0x0200063C RID: 1596
		public enum KeyState
		{
			// Token: 0x040067FB RID: 26619
			Default,
			// Token: 0x040067FC RID: 26620
			Symbol,
			// Token: 0x040067FD RID: 26621
			Shift
		}
	}
}
