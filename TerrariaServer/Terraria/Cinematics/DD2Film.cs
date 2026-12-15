using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI;
using Terraria.ID;

namespace Terraria.Cinematics
{
	// Token: 0x02000AFC RID: 2812
	public class DD2Film : Film
	{
		// Token: 0x0600516B RID: 20843 RVA: 0x006F75F4 File Offset: 0x006F57F4
		public DD2Film()
		{
			base.AppendKeyFrames(new FrameEvent[]
			{
				new FrameEvent(this.CreateDryad),
				new FrameEvent(this.CreateCritters)
			});
			base.AppendSequences(120, new FrameEvent[]
			{
				new FrameEvent(this.DryadStand),
				new FrameEvent(this.DryadLookRight)
			});
			base.AppendSequences(100, new FrameEvent[]
			{
				new FrameEvent(this.DryadLookRight),
				new FrameEvent(this.DryadInteract)
			});
			base.AddKeyFrame(base.AppendPoint - 20, new FrameEvent(this.CreatePortal));
			base.AppendSequences(30, new FrameEvent[]
			{
				new FrameEvent(this.DryadLookLeft),
				new FrameEvent(this.DryadStand)
			});
			base.AppendSequences(40, new FrameEvent[]
			{
				new FrameEvent(this.DryadConfusedEmote),
				new FrameEvent(this.DryadStand),
				new FrameEvent(this.DryadLookLeft)
			});
			base.AppendKeyFrame(new FrameEvent(this.CreateOgre));
			base.AddKeyFrame(base.AppendPoint + 60, new FrameEvent(this.SpawnJavalinThrower));
			base.AddKeyFrame(base.AppendPoint + 120, new FrameEvent(this.SpawnGoblin));
			base.AddKeyFrame(base.AppendPoint + 180, new FrameEvent(this.SpawnGoblin));
			base.AddKeyFrame(base.AppendPoint + 240, new FrameEvent(this.SpawnWitherBeast));
			base.AppendSequences(30, new FrameEvent[]
			{
				new FrameEvent(this.DryadStand),
				new FrameEvent(this.DryadLookLeft)
			});
			base.AppendSequences(30, new FrameEvent[]
			{
				new FrameEvent(this.DryadLookRight),
				new FrameEvent(this.DryadWalk)
			});
			base.AppendSequences(300, new FrameEvent[]
			{
				new FrameEvent(this.DryadAttack),
				new FrameEvent(this.DryadLookLeft)
			});
			base.AppendKeyFrame(new FrameEvent(this.RemoveEnemyDamage));
			base.AppendSequences(60, new FrameEvent[]
			{
				new FrameEvent(this.DryadLookRight),
				new FrameEvent(this.DryadStand),
				new FrameEvent(this.DryadAlertEmote)
			});
			base.AddSequences(base.AppendPoint - 90, 60, new FrameEvent[]
			{
				new FrameEvent(this.OgreLookLeft),
				new FrameEvent(this.OgreStand)
			});
			base.AddKeyFrame(base.AppendPoint - 12, new FrameEvent(this.OgreSwingSound));
			base.AddSequences(base.AppendPoint - 30, 50, new FrameEvent[]
			{
				new FrameEvent(this.DryadPortalKnock),
				new FrameEvent(this.DryadStand)
			});
			base.AppendKeyFrame(new FrameEvent(this.RestoreEnemyDamage));
			base.AppendSequences(40, new FrameEvent[]
			{
				new FrameEvent(this.DryadPortalFade),
				new FrameEvent(this.DryadStand)
			});
			base.AppendSequence(180, new FrameEvent(this.DryadStand));
			base.AddSequence(0, base.AppendPoint, new FrameEvent(this.PerFrameSettings));
		}

		// Token: 0x0600516C RID: 20844 RVA: 0x006F796C File Offset: 0x006F5B6C
		private void PerFrameSettings(FrameEventData evt)
		{
			CombatText.clearAll();
		}

		// Token: 0x0600516D RID: 20845 RVA: 0x006F7974 File Offset: 0x006F5B74
		private void CreateDryad(FrameEventData evt)
		{
			this._dryad = this.PlaceNPCOnGround(20, this._startPoint);
			this._dryad.knockBackResist = 0f;
			this._dryad.immortal = true;
			this._dryad.dontTakeDamage = true;
			this._dryad.takenDamageMultiplier = 0f;
			this._dryad.immune[255] = 100000;
		}

		// Token: 0x0600516E RID: 20846 RVA: 0x006F79E4 File Offset: 0x006F5BE4
		private void DryadInteract(FrameEventData evt)
		{
			if (this._dryad != null)
			{
				this._dryad.ai[0] = 9f;
				if (evt.IsFirstFrame)
				{
					this._dryad.ai[1] = (float)evt.Duration;
				}
				this._dryad.localAI[0] = 0f;
			}
		}

		// Token: 0x0600516F RID: 20847 RVA: 0x006F7A3C File Offset: 0x006F5C3C
		private void SpawnWitherBeast(FrameEventData evt)
		{
			int num = NPC.NewNPC(new EntitySource_Film(), (int)this._portal.Center.X, (int)this._portal.Bottom.Y, 568, 0, 0f, 0f, 0f, 0f, 255);
			NPC npc = Main.npc[num];
			npc.knockBackResist = 0f;
			npc.immortal = true;
			npc.dontTakeDamage = true;
			npc.takenDamageMultiplier = 0f;
			npc.immune[255] = 100000;
			npc.friendly = this._ogre.friendly;
			this._army.Add(npc);
		}

		// Token: 0x06005170 RID: 20848 RVA: 0x006F7AF0 File Offset: 0x006F5CF0
		private void SpawnJavalinThrower(FrameEventData evt)
		{
			int num = NPC.NewNPC(new EntitySource_Film(), (int)this._portal.Center.X, (int)this._portal.Bottom.Y, 561, 0, 0f, 0f, 0f, 0f, 255);
			NPC npc = Main.npc[num];
			npc.knockBackResist = 0f;
			npc.immortal = true;
			npc.dontTakeDamage = true;
			npc.takenDamageMultiplier = 0f;
			npc.immune[255] = 100000;
			npc.friendly = this._ogre.friendly;
			this._army.Add(npc);
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x006F7BA4 File Offset: 0x006F5DA4
		private void SpawnGoblin(FrameEventData evt)
		{
			int num = NPC.NewNPC(new EntitySource_Film(), (int)this._portal.Center.X, (int)this._portal.Bottom.Y, 552, 0, 0f, 0f, 0f, 0f, 255);
			NPC npc = Main.npc[num];
			npc.knockBackResist = 0f;
			npc.immortal = true;
			npc.dontTakeDamage = true;
			npc.takenDamageMultiplier = 0f;
			npc.immune[255] = 100000;
			npc.friendly = this._ogre.friendly;
			this._army.Add(npc);
		}

		// Token: 0x06005172 RID: 20850 RVA: 0x006F7C58 File Offset: 0x006F5E58
		private void CreateCritters(FrameEventData evt)
		{
			for (int i = 0; i < 5; i++)
			{
				float num = (float)i / 5f;
				NPC npc = this.PlaceNPCOnGround((int)Utils.SelectRandom<short>(Main.rand, new short[]
				{
					46,
					46,
					299,
					538
				}), this._startPoint + new Vector2((num - 0.25f) * 400f + Main.rand.NextFloat() * 50f - 25f, 0f));
				npc.ai[0] = 0f;
				npc.ai[1] = 600f;
				this._critters.Add(npc);
			}
			if (this._dryad == null)
			{
				return;
			}
			for (int j = 0; j < 10; j++)
			{
				float num2 = (float)j / 10f;
				int num3 = NPC.NewNPC(new EntitySource_Film(), (int)this._dryad.position.X + Main.rand.Next(-1000, 800), (int)this._dryad.position.Y - Main.rand.Next(-50, 300), 356, 0, 0f, 0f, 0f, 0f, 255);
				NPC npc2 = Main.npc[num3];
				npc2.ai[0] = Main.rand.NextFloat() * 4f - 2f;
				npc2.ai[1] = Main.rand.NextFloat() * 4f - 2f;
				npc2.velocity.X = Main.rand.NextFloat() * 4f - 2f;
				this._critters.Add(npc2);
			}
		}

		// Token: 0x06005173 RID: 20851 RVA: 0x006F7E11 File Offset: 0x006F6011
		private void OgreSwingSound(FrameEventData evt)
		{
			SoundEngine.PlaySound(SoundID.DD2_OgreAttack, this._ogre.Center, 0f, 1f);
		}

		// Token: 0x06005174 RID: 20852 RVA: 0x006F7E34 File Offset: 0x006F6034
		private void DryadPortalKnock(FrameEventData evt)
		{
			if (this._dryad != null)
			{
				if (evt.Frame == 20)
				{
					NPC dryad = this._dryad;
					dryad.velocity.Y = dryad.velocity.Y - 7f;
					NPC dryad2 = this._dryad;
					dryad2.velocity.X = dryad2.velocity.X - 8f;
					SoundEngine.PlaySound(3, (int)this._dryad.Center.X, (int)this._dryad.Center.Y, 1, 1f, 0f);
				}
				if (evt.Frame >= 20)
				{
					this._dryad.ai[0] = 1f;
					this._dryad.ai[1] = (float)evt.Remaining;
					this._dryad.rotation += 0.05f;
				}
			}
			if (this._ogre != null)
			{
				if (evt.Frame > 40)
				{
					this._ogre.target = Main.myPlayer;
					this._ogre.direction = 1;
					return;
				}
				this._ogre.direction = -1;
				this._ogre.ai[1] = 0f;
				this._ogre.ai[0] = Math.Min(40f, this._ogre.ai[0]);
				this._ogre.target = 300 + this._dryad.whoAmI;
			}
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x006F7F98 File Offset: 0x006F6198
		private void RemoveEnemyDamage(FrameEventData evt)
		{
			this._ogre.friendly = true;
			foreach (NPC npc in this._army)
			{
				npc.friendly = true;
			}
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x006F7FF8 File Offset: 0x006F61F8
		private void RestoreEnemyDamage(FrameEventData evt)
		{
			this._ogre.friendly = false;
			foreach (NPC npc in this._army)
			{
				npc.friendly = false;
			}
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x006F8058 File Offset: 0x006F6258
		private void DryadPortalFade(FrameEventData evt)
		{
			if (this._dryad != null && this._portal != null)
			{
				if (evt.IsFirstFrame)
				{
					SoundEngine.PlaySound(SoundID.DD2_EtherianPortalDryadTouch, this._dryad.Center, 0f, 1f);
				}
				float num = (float)(evt.Frame - 7) / (float)(evt.Duration - 7);
				num = Math.Max(0f, num);
				this._dryad.color = new Color(Vector3.Lerp(Vector3.One, new Vector3(0.5f, 0f, 0.8f), num));
				this._dryad.Opacity = 1f - num;
				this._dryad.rotation += 0.05f * (num * 4f + 1f);
				this._dryad.scale = 1f - num;
				if (this._dryad.position.X < this._portal.Right.X)
				{
					NPC dryad = this._dryad;
					dryad.velocity.X = dryad.velocity.X * 0.95f;
					NPC dryad2 = this._dryad;
					dryad2.velocity.Y = dryad2.velocity.Y * 0.55f;
				}
				int num2 = (int)(6f * num);
				float num3 = this._dryad.Size.Length() / 2f;
				num3 /= 20f;
				for (int i = 0; i < num2; i++)
				{
					if (Main.rand.Next(5) == 0)
					{
						Dust dust = Dust.NewDustDirect(this._dryad.position, this._dryad.width, this._dryad.height, 27, this._dryad.velocity.X * 1f, 0f, 100, default(Color), 1f);
						dust.scale = 0.55f;
						dust.fadeIn = 0.7f;
						dust.velocity *= 0.1f * num3;
						dust.velocity += this._dryad.velocity;
					}
				}
			}
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x006F8280 File Offset: 0x006F6480
		private void CreatePortal(FrameEventData evt)
		{
			this._portal = this.PlaceNPCOnGround(549, this._startPoint + new Vector2(-240f, 0f));
			this._portal.immortal = true;
		}

		// Token: 0x06005179 RID: 20857 RVA: 0x006F82B9 File Offset: 0x006F64B9
		private void DryadStand(FrameEventData evt)
		{
			if (this._dryad != null)
			{
				this._dryad.ai[0] = 0f;
				this._dryad.ai[1] = (float)evt.Remaining;
			}
		}

		// Token: 0x0600517A RID: 20858 RVA: 0x006F82EA File Offset: 0x006F64EA
		private void DryadLookRight(FrameEventData evt)
		{
			if (this._dryad != null)
			{
				this._dryad.direction = 1;
				this._dryad.spriteDirection = 1;
			}
		}

		// Token: 0x0600517B RID: 20859 RVA: 0x006F830C File Offset: 0x006F650C
		private void DryadLookLeft(FrameEventData evt)
		{
			if (this._dryad != null)
			{
				this._dryad.direction = -1;
				this._dryad.spriteDirection = -1;
			}
		}

		// Token: 0x0600517C RID: 20860 RVA: 0x006F832E File Offset: 0x006F652E
		private void DryadWalk(FrameEventData evt)
		{
			this._dryad.ai[0] = 1f;
			this._dryad.ai[1] = 2f;
		}

		// Token: 0x0600517D RID: 20861 RVA: 0x006F8354 File Offset: 0x006F6554
		private void DryadConfusedEmote(FrameEventData evt)
		{
			if (this._dryad != null && evt.IsFirstFrame)
			{
				EmoteBubble.NewBubble(87, new WorldUIAnchor(this._dryad), evt.Duration);
			}
		}

		// Token: 0x0600517E RID: 20862 RVA: 0x006F8381 File Offset: 0x006F6581
		private void DryadAlertEmote(FrameEventData evt)
		{
			if (this._dryad != null && evt.IsFirstFrame)
			{
				EmoteBubble.NewBubble(3, new WorldUIAnchor(this._dryad), evt.Duration);
			}
		}

		// Token: 0x0600517F RID: 20863 RVA: 0x006F83B0 File Offset: 0x006F65B0
		private void CreateOgre(FrameEventData evt)
		{
			int num = NPC.NewNPC(new EntitySource_Film(), (int)this._portal.Center.X, (int)this._portal.Bottom.Y, 576, 0, 0f, 0f, 0f, 0f, 255);
			this._ogre = Main.npc[num];
			this._ogre.knockBackResist = 0f;
			this._ogre.immortal = true;
			this._ogre.dontTakeDamage = true;
			this._ogre.takenDamageMultiplier = 0f;
			this._ogre.immune[255] = 100000;
		}

		// Token: 0x06005180 RID: 20864 RVA: 0x006F8464 File Offset: 0x006F6664
		private void OgreStand(FrameEventData evt)
		{
			if (this._ogre != null)
			{
				this._ogre.ai[0] = 0f;
				this._ogre.ai[1] = 0f;
				this._ogre.velocity = Vector2.Zero;
			}
		}

		// Token: 0x06005181 RID: 20865 RVA: 0x006F84A2 File Offset: 0x006F66A2
		private void DryadAttack(FrameEventData evt)
		{
			if (this._dryad != null)
			{
				this._dryad.ai[0] = 14f;
				this._dryad.ai[1] = (float)evt.Remaining;
				this._dryad.dryadWard = false;
			}
		}

		// Token: 0x06005182 RID: 20866 RVA: 0x006F84DF File Offset: 0x006F66DF
		private void OgreLookRight(FrameEventData evt)
		{
			if (this._ogre != null)
			{
				this._ogre.direction = 1;
				this._ogre.spriteDirection = 1;
			}
		}

		// Token: 0x06005183 RID: 20867 RVA: 0x006F8501 File Offset: 0x006F6701
		private void OgreLookLeft(FrameEventData evt)
		{
			if (this._ogre != null)
			{
				this._ogre.direction = -1;
				this._ogre.spriteDirection = -1;
			}
		}

		// Token: 0x06005184 RID: 20868 RVA: 0x006F8524 File Offset: 0x006F6724
		public override void OnBegin()
		{
			Main.NewText("DD2Film: Begin", byte.MaxValue, byte.MaxValue, byte.MaxValue);
			Main.dayTime = true;
			Main.time = 27000.0;
			this._startPoint = Main.screenPosition + new Vector2((float)Main.mouseX, (float)Main.mouseY - 32f);
			base.OnBegin();
		}

		// Token: 0x06005185 RID: 20869 RVA: 0x006F858C File Offset: 0x006F678C
		private NPC PlaceNPCOnGround(int type, Vector2 position)
		{
			int num = (int)position.X;
			int num2 = (int)position.Y;
			int i = num / 16;
			int num3 = num2 / 16;
			while (!WorldGen.SolidTile(i, num3, false))
			{
				num3++;
			}
			num2 = num3 * 16;
			int start = 100;
			if (type == 20)
			{
				start = 1;
			}
			else if (type == 576)
			{
				start = 50;
			}
			int num4 = NPC.NewNPC(new EntitySource_Film(), num, num2, type, start, 0f, 0f, 0f, 0f, 255);
			return Main.npc[num4];
		}

		// Token: 0x06005186 RID: 20870 RVA: 0x006F8614 File Offset: 0x006F6814
		public override void OnEnd()
		{
			if (this._dryad != null)
			{
				this._dryad.active = false;
			}
			if (this._portal != null)
			{
				this._portal.active = false;
			}
			if (this._ogre != null)
			{
				this._ogre.active = false;
			}
			foreach (NPC npc in this._critters)
			{
				npc.active = false;
			}
			foreach (NPC npc2 in this._army)
			{
				npc2.active = false;
			}
			Main.NewText("DD2Film: End", byte.MaxValue, byte.MaxValue, byte.MaxValue);
			base.OnEnd();
		}

		// Token: 0x040078B3 RID: 30899
		private NPC _dryad;

		// Token: 0x040078B4 RID: 30900
		private NPC _ogre;

		// Token: 0x040078B5 RID: 30901
		private NPC _portal;

		// Token: 0x040078B6 RID: 30902
		private List<NPC> _army = new List<NPC>();

		// Token: 0x040078B7 RID: 30903
		private List<NPC> _critters = new List<NPC>();

		// Token: 0x040078B8 RID: 30904
		private Vector2 _startPoint;
	}
}
