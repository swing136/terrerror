using System;
using Terraria.Chat.Commands;
using Terraria.GameContent.UI.Chat;
using Terraria.UI.Chat;

namespace Terraria.Initializers
{
	// Token: 0x020003A4 RID: 932
	public static class ChatInitializer
	{
		// Token: 0x06002899 RID: 10393 RVA: 0x0055E584 File Offset: 0x0055C784
		public static void Load()
		{
			ChatManager.Register<ColorTagHandler>(new string[]
			{
				"c",
				"color"
			});
			ChatManager.Register<ItemTagHandler>(new string[]
			{
				"i",
				"item"
			});
			ChatManager.Register<NameTagHandler>(new string[]
			{
				"n",
				"name"
			});
			ChatManager.Register<AchievementTagHandler>(new string[]
			{
				"a",
				"achievement"
			});
			ChatManager.Register<GlyphTagHandler>(new string[]
			{
				"g",
				"glyph"
			});
			ChatManager.Register<GlyphTagHandler.GlyphXboxTagHandler>(new string[]
			{
				"gx"
			});
			ChatManager.Register<GlyphTagHandler.GlyphPSTagHandler>(new string[]
			{
				"gp"
			});
			ChatManager.Register<GlyphTagHandler.GlyphSwitchTagHandler>(new string[]
			{
				"gn"
			});
			ChatManager.Commands.AddCommand<PartyChatCommand>().AddCommand<RollCommand>().AddCommand<EmoteCommand>().AddCommand<ListPlayersCommand>().AddCommand<RockPaperScissorsCommand>().AddCommand<EmojiCommand>().AddCommand<HelpCommand>().AddCommand<DeathCommand>().AddCommand<PVPDeathCommand>().AddCommand<AllDeathCommand>().AddCommand<AllPVPDeathCommand>().AddCommand<BossDamageCommand>().AddDefaultCommand<SayChatCommand>();
			ChatManager.Commands.PrepareAliases();
		}
	}
}
