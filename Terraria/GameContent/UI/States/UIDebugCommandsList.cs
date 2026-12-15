using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Testing.ChatCommands;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.States
{
	// Token: 0x0200080F RID: 2063
	public class UIDebugCommandsList : UIState
	{
		// Token: 0x0600402C RID: 16428 RVA: 0x0062E175 File Offset: 0x0062C375
		public UIDebugCommandsList()
		{
			this.BuildPage();
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void OnDeactivate()
		{
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x0062E19C File Offset: 0x0062C39C
		private void BuildPage()
		{
			base.RemoveAllChildren();
			UIElement uielement = new UIElement();
			uielement.Width.Set(0f, 0.8f);
			uielement.MaxWidth.Set(800f, 0f);
			uielement.MinWidth.Set(600f, 0f);
			uielement.Top.Set(220f, 0f);
			uielement.Height.Set(-220f, 1f);
			uielement.HAlign = 0.5f;
			base.Append(uielement);
			UIPanel uipanel = new UIPanel();
			uipanel.Width.Set(0f, 1f);
			uipanel.Height.Set(-110f, 1f);
			uipanel.BackgroundColor = new Color(33, 43, 79) * 0.95f;
			uielement.Append(uipanel);
			UIWrappedSearchBar uiwrappedSearchBar = new UIWrappedSearchBar(delegate()
			{
				UserInterface.ActiveInstance.SetState(this);
			}, null, UIWrappedSearchBar.ColorTheme.Blue)
			{
				Width = new StyleDimension(200f, 0f),
				Top = new StyleDimension(20f, 0f)
			};
			uiwrappedSearchBar.OnSearchContentsChanged += this.searchbar_OnSearchContentsChanged;
			uipanel.Append(uiwrappedSearchBar);
			this._commandsList.Width.Set(-25f, 1f);
			this._commandsList.Height.Set(-60f, 1f);
			this._commandsList.VAlign = 1f;
			this._commandsList.ListPadding = 5f;
			uipanel.Append(this._commandsList);
			UITextPanel<string> uitextPanel = new UITextPanel<string>("Debug Commands", 1f, true);
			uitextPanel.HAlign = 0.5f;
			uitextPanel.Top.Set(-33f, 0f);
			uitextPanel.SetPadding(13f);
			uitextPanel.BackgroundColor = new Color(73, 94, 171);
			uielement.Append(uitextPanel);
			UITextPanel<LocalizedText> uitextPanel2 = new UITextPanel<LocalizedText>(Language.GetText("UI.Back"), 0.7f, true);
			uitextPanel2.Width.Set(-10f, 0.5f);
			uitextPanel2.Height.Set(50f, 0f);
			uitextPanel2.VAlign = 1f;
			uitextPanel2.HAlign = 0.5f;
			uitextPanel2.Top.Set(-45f, 0f);
			uitextPanel2.OnMouseOver += UIDebugCommandsList.FadedMouseOver;
			uitextPanel2.OnMouseOut += UIDebugCommandsList.FadedMouseOut;
			uitextPanel2.OnLeftClick += this.GoBackClick;
			uielement.Append(uitextPanel2);
			UIScrollbar uiscrollbar = new UIScrollbar(UIScrollbar.ColorTheme.Blue);
			uiscrollbar.SetView(100f, 1000f);
			uiscrollbar.Height.Set(0f, 1f);
			uiscrollbar.HAlign = 1f;
			uipanel.Append(uiscrollbar);
			this._commandsList.SetScrollbar(uiscrollbar);
			this.PopulateCommandsList();
		}

		// Token: 0x0600402F RID: 16431 RVA: 0x0062E498 File Offset: 0x0062C698
		private void searchbar_OnSearchContentsChanged(string searchContents)
		{
			if (searchContents == null)
			{
				searchContents = string.Empty;
			}
			string text = searchContents.ToLowerInvariant().Trim();
			bool flag = string.IsNullOrWhiteSpace(text);
			this._commandsList.Clear();
			foreach (UIDebugCommandItem uidebugCommandItem in this._commands)
			{
				if (flag || UIDebugCommandsList.DoesCommandMatchSearch(text, uidebugCommandItem))
				{
					this._commandsList.Add(uidebugCommandItem);
				}
			}
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x0062E524 File Offset: 0x0062C724
		private static bool DoesCommandMatchSearch(string lowerContents, UIDebugCommandItem command)
		{
			IDebugCommand command2 = command.Command;
			return command2.Name.ToLowerInvariant().Contains(lowerContents) || (command2.Description != null && command2.Description.ToLowerInvariant().Contains(lowerContents)) || (command2.HelpText != null && command2.HelpText.ToLowerInvariant().Contains(lowerContents));
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x0060BF14 File Offset: 0x0060A114
		private void GoBackClick(UIMouseEvent evt, UIElement listeningElement)
		{
			IngameFancyUI.Close(false);
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x0062E588 File Offset: 0x0062C788
		private static void FadedMouseOver(UIMouseEvent evt, UIElement listeningElement)
		{
			SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
			((UIPanel)evt.Target).BackgroundColor = new Color(73, 94, 171);
			((UIPanel)evt.Target).BorderColor = Colors.FancyUIFatButtonMouseOver;
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x0060BF71 File Offset: 0x0060A171
		private static void FadedMouseOut(UIMouseEvent evt, UIElement listeningElement)
		{
			((UIPanel)evt.Target).BackgroundColor = new Color(63, 82, 151) * 0.8f;
			((UIPanel)evt.Target).BorderColor = Color.Black;
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x0062E5E0 File Offset: 0x0062C7E0
		private void PopulateCommandsList()
		{
			List<IDebugCommand> list = ChatManager.DebugCommands.Commands.ToList<IDebugCommand>();
			list.Sort((IDebugCommand x, IDebugCommand y) => StringComparer.OrdinalIgnoreCase.Compare(x.Name, y.Name));
			int num = 0;
			foreach (IDebugCommand command in list)
			{
				UIDebugCommandItem item = new UIDebugCommandItem(command, num++);
				this._commands.Add(item);
				this._commandsList.Add(item);
			}
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x0062E680 File Offset: 0x0062C880
		private static void DrawMouseOver()
		{
			Item item = new Item();
			item.SetDefaults(0, null);
			item.SetNameOverride("Dev Commands");
			item.type = 1;
			item.scale = 0f;
			item.rare = 10;
			Main.HoverItem = item;
			Main.instance.MouseText("", 0, 0, -1, -1, -1, -1, 0);
			Main.mouseText = true;
		}

		// Token: 0x04006BC9 RID: 27593
		private readonly UIList _commandsList = new UIList();

		// Token: 0x04006BCA RID: 27594
		private readonly List<UIDebugCommandItem> _commands = new List<UIDebugCommandItem>();
	}
}
