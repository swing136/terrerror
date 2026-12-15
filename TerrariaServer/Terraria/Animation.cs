using System;
using System.Collections.Generic;
using Terraria.DataStructures;

namespace Terraria
{
	// Token: 0x0200001E RID: 30
	public class Animation
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00004DBD File Offset: 0x00002FBD
		public static void Initialize()
		{
			Animation._animations = new List<Animation>();
			Animation._temporaryAnimations = new Dictionary<Point16, Animation>();
			Animation._awaitingRemoval = new List<Point16>();
			Animation._awaitingAddition = new List<Animation>();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004DE8 File Offset: 0x00002FE8
		private void SetDefaults(int type)
		{
			this._tileType = 0;
			this._frame = 0;
			this._frameMax = 0;
			this._frameCounter = 0;
			this._frameCounterMax = 0;
			this._temporary = false;
			switch (type)
			{
			case 0:
				this._frameMax = 5;
				this._frameCounterMax = 12;
				this._frameData = new int[this._frameMax];
				for (int i = 0; i < this._frameMax; i++)
				{
					this._frameData[i] = i + 1;
				}
				return;
			case 1:
				this._frameMax = 5;
				this._frameCounterMax = 12;
				this._frameData = new int[this._frameMax];
				for (int j = 0; j < this._frameMax; j++)
				{
					this._frameData[j] = 5 - j;
				}
				return;
			case 2:
				this._frameCounterMax = 6;
				this._frameData = new int[]
				{
					1,
					2,
					2,
					2,
					1
				};
				this._frameMax = this._frameData.Length;
				return;
			case 3:
				this._frameMax = 5;
				this._frameCounterMax = 5;
				this._frameData = new int[this._frameMax];
				for (int k = 0; k < this._frameMax; k++)
				{
					this._frameData[k] = k;
				}
				return;
			case 4:
				this._frameMax = 3;
				this._frameCounterMax = 5;
				this._frameData = new int[this._frameMax];
				for (int l = 0; l < this._frameMax; l++)
				{
					this._frameData[l] = 9 + l;
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004F58 File Offset: 0x00003158
		public static void NewTemporaryAnimation(int type, ushort tileType, int x, int y)
		{
			Point16 coordinates = new Point16(x, y);
			if (x < 0 || x >= Main.maxTilesX || y < 0 || y >= Main.maxTilesY)
			{
				return;
			}
			Animation animation = new Animation();
			animation.SetDefaults(type);
			animation._tileType = tileType;
			animation._coordinates = coordinates;
			animation._temporary = true;
			Animation._awaitingAddition.Add(animation);
			if (Main.netMode == 2)
			{
				NetMessage.SendTemporaryAnimation(-1, type, (int)tileType, x, y);
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004FC8 File Offset: 0x000031C8
		private static void RemoveTemporaryAnimation(short x, short y)
		{
			Point16 point = new Point16(x, y);
			if (Animation._temporaryAnimations.ContainsKey(point))
			{
				Animation._awaitingRemoval.Add(point);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004FF8 File Offset: 0x000031F8
		public static void UpdateAll()
		{
			for (int i = 0; i < Animation._animations.Count; i++)
			{
				Animation._animations[i].Update();
			}
			if (Animation._awaitingAddition.Count > 0)
			{
				for (int j = 0; j < Animation._awaitingAddition.Count; j++)
				{
					Animation animation = Animation._awaitingAddition[j];
					Animation._temporaryAnimations[animation._coordinates] = animation;
				}
				Animation._awaitingAddition.Clear();
			}
			foreach (KeyValuePair<Point16, Animation> keyValuePair in Animation._temporaryAnimations)
			{
				keyValuePair.Value.Update();
			}
			if (Animation._awaitingRemoval.Count > 0)
			{
				for (int k = 0; k < Animation._awaitingRemoval.Count; k++)
				{
					Animation._temporaryAnimations.Remove(Animation._awaitingRemoval[k]);
				}
				Animation._awaitingRemoval.Clear();
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005108 File Offset: 0x00003308
		public void Update()
		{
			if (this._temporary)
			{
				Tile tile = Main.tile[(int)this._coordinates.X, (int)this._coordinates.Y];
				if (tile != null && tile.type != this._tileType)
				{
					Animation.RemoveTemporaryAnimation(this._coordinates.X, this._coordinates.Y);
					return;
				}
			}
			this._frameCounter++;
			if (this._frameCounter >= this._frameCounterMax)
			{
				this._frameCounter = 0;
				this._frame++;
				if (this._frame >= this._frameMax)
				{
					this._frame = 0;
					if (this._temporary)
					{
						Animation.RemoveTemporaryAnimation(this._coordinates.X, this._coordinates.Y);
					}
				}
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000051D4 File Offset: 0x000033D4
		public static bool GetTemporaryFrame(int x, int y, out int frameData)
		{
			Point16 key = new Point16(x, y);
			Animation animation;
			if (!Animation._temporaryAnimations.TryGetValue(key, out animation))
			{
				frameData = 0;
				return false;
			}
			frameData = animation._frameData[animation._frame];
			return true;
		}

		// Token: 0x04000083 RID: 131
		private static List<Animation> _animations;

		// Token: 0x04000084 RID: 132
		private static Dictionary<Point16, Animation> _temporaryAnimations;

		// Token: 0x04000085 RID: 133
		private static List<Point16> _awaitingRemoval;

		// Token: 0x04000086 RID: 134
		private static List<Animation> _awaitingAddition;

		// Token: 0x04000087 RID: 135
		private bool _temporary;

		// Token: 0x04000088 RID: 136
		private Point16 _coordinates;

		// Token: 0x04000089 RID: 137
		private ushort _tileType;

		// Token: 0x0400008A RID: 138
		private int _frame;

		// Token: 0x0400008B RID: 139
		private int _frameMax;

		// Token: 0x0400008C RID: 140
		private int _frameCounter;

		// Token: 0x0400008D RID: 141
		private int _frameCounterMax;

		// Token: 0x0400008E RID: 142
		private int[] _frameData;
	}
}
