using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Terraria.Cinematics
{
	// Token: 0x02000AFE RID: 2814
	public class DSTFilm : Film
	{
		// Token: 0x06005190 RID: 20880 RVA: 0x006FA430 File Offset: 0x006F8630
		public DSTFilm()
		{
			this.BuildSequence();
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x006FA43E File Offset: 0x006F863E
		public override void OnBegin()
		{
			this.PrepareScene();
			Main.hideUI = true;
			base.OnBegin();
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x006FA452 File Offset: 0x006F8652
		public override void OnEnd()
		{
			this.ClearScene();
			Main.hideUI = false;
			base.OnEnd();
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x006FA468 File Offset: 0x006F8668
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

		// Token: 0x06005194 RID: 20884 RVA: 0x006FA568 File Offset: 0x006F8768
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

		// Token: 0x06005195 RID: 20885 RVA: 0x006FA65D File Offset: 0x006F885D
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

		// Token: 0x06005196 RID: 20886 RVA: 0x006FA694 File Offset: 0x006F8894
		private void EquipDSTShaderItem(FrameEventData evt)
		{
			this._oldItem = Main.LocalPlayer.armor[3];
			Item item = new Item();
			item.SetDefaults(5113, null);
			Main.LocalPlayer.armor[3] = item;
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x006FA6D2 File Offset: 0x006F88D2
		private void RemoveDSTShaderItem(FrameEventData evt)
		{
			Main.LocalPlayer.armor[3] = this._oldItem;
		}

		// Token: 0x06005198 RID: 20888 RVA: 0x006FA6E8 File Offset: 0x006F88E8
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

		// Token: 0x06005199 RID: 20889 RVA: 0x006FA7D0 File Offset: 0x006F89D0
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

		// Token: 0x0600519A RID: 20890 RVA: 0x006FA82C File Offset: 0x006F8A2C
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

		// Token: 0x0600519B RID: 20891 RVA: 0x006FA8D0 File Offset: 0x006F8AD0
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

		// Token: 0x0600519C RID: 20892 RVA: 0x006FA931 File Offset: 0x006F8B31
		private void StopBeforeCliff(FrameEventData evt)
		{
			Main.LocalPlayer.controlRight = false;
			this._chester.ai[0] = -2f;
		}

		// Token: 0x0600519D RID: 20893 RVA: 0x006FA950 File Offset: 0x006F8B50
		private void TurnPlayerToTheLeft(FrameEventData evt)
		{
			Main.LocalPlayer.ChangeDir(-1);
			this._chester.velocity = new Vector2(-0.1f, 0f);
			this._chester.spriteDirection = (this._chester.direction = -1);
			this._deerclops.ai[0] = 1f;
			this._deerclops.ai[1] = 0f;
			this._deerclops.TargetClosest(true);
		}

		// Token: 0x0600519E RID: 20894 RVA: 0x006FA9CC File Offset: 0x006F8BCC
		private void DeerclopsAttack(FrameEventData evt)
		{
			Main.LocalPlayer.controlJump = true;
			this._chester.velocity.Y = -11.4f;
			this._deerclops.ai[0] = 1f;
			this._deerclops.ai[1] = 0f;
			this._deerclops.TargetClosest(true);
		}

		// Token: 0x0600519F RID: 20895 RVA: 0x006FAA2C File Offset: 0x006F8C2C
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

		// Token: 0x040078C0 RID: 30912
		private NPC _deerclops;

		// Token: 0x040078C1 RID: 30913
		private Projectile _chester;

		// Token: 0x040078C2 RID: 30914
		private Vector2 _startPoint;

		// Token: 0x040078C3 RID: 30915
		private Item _oldItem;
	}
}
