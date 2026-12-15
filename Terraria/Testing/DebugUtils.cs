using System;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.Testing.ChatCommands;
using Terraria.UI.Chat;

namespace Terraria.Testing
{
	// Token: 0x020002D5 RID: 725
	public static class DebugUtils
	{
		// Token: 0x06002464 RID: 9316 RVA: 0x00550144 File Offset: 0x0054E344
		internal static string GetTileDescription(int x, int y)
		{
			Tile tile = Main.tile[x, y];
			if (tile == null)
			{
				return "";
			}
			Point point = (Main.LocalPlayer.Bottom + new Vector2(-8f, 8f)).ToTileCoordinates();
			string text;
			if (!TileID.Search.TryGetName((int)tile.type, out text))
			{
				text = "Unknown";
			}
			string text2;
			if (!WallID.Search.TryGetName((int)tile.wall, out text2))
			{
				text2 = "Unknown";
			}
			string text3 = "   ";
			return string.Concat(new object[]
			{
				text3,
				"Pos: ",
				x,
				", ",
				y,
				"\n",
				text3,
				"Type: ",
				tile.type,
				(tile.blockType() == 0) ? "" : (" " + DebugUtils._slopeIcons[tile.blockType() - 1].ToString()),
				" (",
				text,
				")\n",
				text3,
				"Frame: ",
				tile.frameX,
				", ",
				tile.frameY,
				"\n",
				text3,
				"FrameImportant: ",
				Main.tileFrameImportant[(int)tile.type].ToString(),
				"\n",
				text3,
				"Liquid: ",
				tile.liquid,
				" (",
				tile.liquidType(),
				")\n",
				text3,
				"Wall: ",
				tile.wall,
				" (",
				text2,
				")\n",
				text3,
				"Compare Spot: ",
				point.X,
				", ",
				point.Y,
				"\n",
				text3,
				"Chunk: ",
				x / 200,
				", ",
				y / 150,
				"\n",
				text3,
				"Paints: ",
				tile.color(),
				tile.fullbrightBlock() ? " fullbright" : "",
				tile.invisibleBlock() ? " echo" : "",
				", ",
				tile.wallColor(),
				tile.fullbrightWall() ? " fullbright" : "",
				tile.invisibleWall() ? " echo" : "",
				"\n",
				text3,
				"Light: ",
				Lighting.GetColor(x, y)
			});
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x00550489 File Offset: 0x0054E689
		public static void QuickSPMessage(string message)
		{
			ChatManager.DebugCommands.Process(new DebugMessage((byte)Main.myPlayer, message));
		}

		// Token: 0x04001E57 RID: 7767
		private static char[] _slopeIcons = new char[]
		{
			'⬓',
			'◣',
			'◢',
			'◤',
			'◥'
		};
	}
}
