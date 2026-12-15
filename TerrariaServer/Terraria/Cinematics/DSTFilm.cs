using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.Cinematics
{
	// Token: 0x02000AFD RID: 2813
	public class DSTFilm : Film
	{
		// Token: 0x06005187 RID: 20871 RVA: 0x006F8700 File Offset: 0x006F6900
		public DSTFilm()
		{
			this.BuildSequence();
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x006F870E File Offset: 0x006F690E
		public override void OnBegin()
		{
			this.PrepareScene();
			Main.hideUI = true;
			base.OnBegin();
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x006F8722 File Offset: 0x006F6922
		public override void OnEnd()
		{
			this.ClearScene();
			Main.hideUI = false;
			base.OnEnd();
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x006F8738 File Offset: 0x006F6938
		private void BuildSequence()
		{
			base.AppendKeyFrames(new FrameEvent[]
			{
				new FrameEvent(this.EquipDSTShaderItem)
			});
			base.AppendEmptySequence(60);
			base.AppendKeyFrames(new FrameEvent[]
			{
				new FrameEvent(this.CreateDeerclops),
				new FrameEvent(this.CreateChester),
				new FrameEvent(this.ControlPlayer)
			});
			base.AppendEmptySequence(60);
			base.AppendEmptySequence(187);
			base.AppendKeyFrames(new FrameEvent[]
			{
				new FrameEvent(this.StopBeforeCliff)
			});
			base.AppendEmptySequence(20);
			base.AppendKeyFrames(new FrameEvent[]
			{
				new FrameEvent(this.TurnPlayerToTheLeft)
			});
			base.AppendEmptySequence(20);
			base.AppendKeyFrames(new FrameEvent[]
			{
				new FrameEvent(this.DeerclopsAttack)
			});
			base.AppendEmptySequence(60);
			base.AppendKeyFrames(new FrameEvent[]
			{
				new FrameEvent(this.RemoveDSTShaderItem)
			});
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x006F8838 File Offset: 0x006F6A38
		private void PrepareScene()
		{
			Main.dayTime = true;
			Main.time = 13500.0;
			Main.time = 43638.0;
			Main.windSpeedCurrent = (Main.windSpeedTarget = 0.36799997f);
			Main.windCounter = 2011;
			Main.cloudAlpha = 0f;
			Main.raining = true;
			Main.rainTime = 3600;
			Main.maxRaining = (Main.oldMaxRaining = (Main.cloudAlpha = 0.9f));
			Main.raining = true;
			Main.maxRaining = (Main.oldMaxRaining = (Main.cloudAlpha = 0.6f));
			Main.raining = true;
			Main.maxRaining = (Main.oldMaxRaining = (Main.cloudAlpha = 0.6f));
			this._startPoint = new Point(4050, 488).ToWorldCoordinates(8f, 8f);
			this._startPoint -= new Vector2(1280f, 0f);
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x006F892D File Offset: 0x006F6B2D
		private void ClearScene()
		{
			if (this._deerclops != null)
			{
				this._deerclops.active = false;
			}
			if (this._chester != null)
			{
				this._chester.active = false;
			}
			Main.LocalPlayer.isControlledByFilm = false;
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x006F8964 File Offset: 0x006F6B64
		private void EquipDSTShaderItem(FrameEventData evt)
		{
			this._oldItem = Main.LocalPlayer.armor[3];
			Item item = new Item();
			item.SetDefaults(5113, null);
			Main.LocalPlayer.armor[3] = item;
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x006F89A2 File Offset: 0x006F6BA2
		private void RemoveDSTShaderItem(FrameEventData evt)
		{
			Main.LocalPlayer.armor[3] = this._oldItem;
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x006F89B8 File Offset: 0x006F6BB8
		private void CreateDeerclops(FrameEventData evt)
		{
			this._deerclops = this.PlaceNPCOnGround(668, this._startPoint);
			this._deerclops.immortal = true;
			this._deerclops.dontTakeDamage = true;
			this._deerclops.takenDamageMultiplier = 0f;
			this._deerclops.immune[255] = 100000;
			this._deerclops.immune[Main.myPlayer] = 100000;
			this._deerclops.ai[0] = -1f;
			this._deerclops.velocity.Y = 4f;
			this._deerclops.velocity.X = 6f;
			NPC deerclops = this._deerclops;
			deerclops.position.X = deerclops.position.X - 24f;
			this._deerclops.direction = (this._deerclops.spriteDirection = 1);
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x006F8AA0 File Offset: 0x006F6CA0
		private NPC PlaceNPCOnGround(int type, Vector2 position)
		{
			int x;
			int num;
			DSTFilm.FindFloorAt(position, out x, out num);
			if (type == 668)
			{
				num -= 240;
			}
			int start = 100;
			int num2 = NPC.NewNPC(new EntitySource_Film(), x, num, type, start, 0f, 0f, 0f, 0f, 255);
			return Main.npc[num2];
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x006F8AFC File Offset: 0x006F6CFC
		private void CreateChester(FrameEventData evt)
		{
			int num;
			int num2;
			DSTFilm.FindFloorAt(this._startPoint + new Vector2(110f, 0f), out num, out num2);
			num2 -= 240;
			int num3 = Projectile.NewProjectile(null, (float)num, (float)num2, 0f, 0f, 960, 0, 0f, Main.myPlayer, -1f, 0f, 0f, null);
			this._chester = Main.projectile[num3];
			this._chester.velocity.Y = 4f;
			this._chester.velocity.X = 6f;
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x006F8BA0 File Offset: 0x006F6DA0
		private void ControlPlayer(FrameEventData evt)
		{
			Player localPlayer = Main.LocalPlayer;
			localPlayer.isControlledByFilm = true;
			localPlayer.controlRight = true;
			int num;
			int num2;
			DSTFilm.FindFloorAt(this._startPoint + new Vector2(150f, 0f), out num, out num2);
			localPlayer.BottomLeft = new Vector2((float)num, (float)num2);
			localPlayer.velocity.X = 6f;
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x006F8C01 File Offset: 0x006F6E01
		private void StopBeforeCliff(FrameEventData evt)
		{
			Main.LocalPlayer.controlRight = false;
			this._chester.ai[0] = -2f;
		}

		// Token: 0x06005194 RID: 20884 RVA: 0x006F8C20 File Offset: 0x006F6E20
		private void TurnPlayerToTheLeft(FrameEventData evt)
		{
			Main.LocalPlayer.ChangeDir(-1);
			this._chester.velocity = new Vector2(-0.1f, 0f);
			this._chester.spriteDirection = (this._chester.direction = -1);
			this._deerclops.ai[0] = 1f;
			this._deerclops.ai[1] = 0f;
			this._deerclops.TargetClosest(true);
		}

		// Token: 0x06005195 RID: 20885 RVA: 0x006F8C9C File Offset: 0x006F6E9C
		private void DeerclopsAttack(FrameEventData evt)
		{
			Main.LocalPlayer.controlJump = true;
			this._chester.velocity.Y = -11.4f;
			this._deerclops.ai[0] = 1f;
			this._deerclops.ai[1] = 0f;
			this._deerclops.TargetClosest(true);
		}

		// Token: 0x06005196 RID: 20886 RVA: 0x006F8CFC File Offset: 0x006F6EFC
		private static void FindFloorAt(Vector2 position, out int x, out int y)
		{
			x = (int)position.X;
			y = (int)position.Y;
			int i = x / 16;
			int num = y / 16;
			while (!WorldGen.SolidTile(i, num, false))
			{
				num++;
			}
			y = num * 16;
		}

		// Token: 0x040078B9 RID: 30905
		private NPC _deerclops;

		// Token: 0x040078BA RID: 30906
		private Projectile _chester;

		// Token: 0x040078BB RID: 30907
		private Vector2 _startPoint;

		// Token: 0x040078BC RID: 30908
		private Item _oldItem;
	}
}
