using System;
using Microsoft.Xna.Framework;
using Terraria.Achievements;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020006C1 RID: 1729
	public class AchievementTagHandler : ITagHandler
	{
		// Token: 0x06003C64 RID: 15460 RVA: 0x00620B3C File Offset: 0x0061ED3C
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			Achievement achievement = Main.Achievements.GetAchievement(text);
			if (achievement == null)
			{
				return new TextSnippet(text);
			}
			return new AchievementTagHandler.AchievementSnippet(achievement);
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x00620B65 File Offset: 0x0061ED65
		public static string GenerateTag(Achievement achievement)
		{
			return "[a:" + achievement.Name + "]";
		}

		// Token: 0x020006C2 RID: 1730
		private class AchievementSnippet : TextSnippet
		{
			// Token: 0x06003C67 RID: 15463 RVA: 0x00620B7C File Offset: 0x0061ED7C
			public AchievementSnippet(Achievement achievement) : base(achievement.FriendlyName.Value, Color.LightBlue)
			{
				this.CheckForHover = true;
				this._achievement = achievement;
			}

			// Token: 0x06003C68 RID: 15464 RVA: 0x00620BA2 File Offset: 0x0061EDA2
			public override void OnClick()
			{
				IngameOptions.Close();
				IngameFancyUI.OpenAchievementsAndGoto(this._achievement);
			}

			// Token: 0x04006AE0 RID: 27360
			private Achievement _achievement;
		}
	}
}
