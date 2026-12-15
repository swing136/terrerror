using System;
using Microsoft.Xna.Framework;
using Terraria.Achievements;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x0200079F RID: 1951
	public class AchievementTagHandler : ITagHandler
	{
		// Token: 0x06003C11 RID: 15377 RVA: 0x00609AE0 File Offset: 0x00607CE0
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			Achievement achievement = Main.Achievements.GetAchievement(text);
			if (achievement == null)
			{
				return new TextSnippet(text);
			}
			return new AchievementTagHandler.AchievementSnippet(achievement);
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x00609B09 File Offset: 0x00607D09
		public static string GenerateTag(Achievement achievement)
		{
			return "[a:" + achievement.Name + "]";
		}

		// Token: 0x020007A0 RID: 1952
		private class AchievementSnippet : TextSnippet
		{
			// Token: 0x06003C14 RID: 15380 RVA: 0x00609B20 File Offset: 0x00607D20
			public AchievementSnippet(Achievement achievement) : base(achievement.FriendlyName.Value, Color.LightBlue)
			{
				this.CheckForHover = true;
				this._achievement = achievement;
			}

			// Token: 0x06003C15 RID: 15381 RVA: 0x00609B46 File Offset: 0x00607D46
			public override void OnClick()
			{
				IngameOptions.Close();
				IngameFancyUI.OpenAchievementsAndGoto(this._achievement);
			}

			// Token: 0x040068E5 RID: 26853
			private Achievement _achievement;
		}
	}
}
