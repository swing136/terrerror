using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Utilities;
using Terraria.DataStructures;
using Terraria.GameContent.Ambience;
using Terraria.Graphics;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.Utilities;

namespace Terraria.GameContent.Skies
{
	// Token: 0x020008E6 RID: 2278
	public class AmbientSky : CustomSky
	{
		// Token: 0x060046FE RID: 18174 RVA: 0x006803AC File Offset: 0x0067E5AC
		public override void Activate(Vector2 position, params object[] args)
		{
			this._isActive = true;
		}

		// Token: 0x060046FF RID: 18175 RVA: 0x006803B5 File Offset: 0x0067E5B5
		public override void Deactivate(params object[] args)
		{
			this._isActive = false;
		}

		// Token: 0x06004700 RID: 18176 RVA: 0x006803BE File Offset: 0x0067E5BE
		private bool AnActiveSkyConflictsWithAmbience()
		{
			return SkyManager.Instance["MonolithMoonLord"].IsActive() || SkyManager.Instance["MoonLord"].IsActive();
		}

		// Token: 0x06004701 RID: 18177 RVA: 0x006803EC File Offset: 0x0067E5EC
		public override void Update(GameTime gameTime)
		{
			if (Main.gamePaused)
			{
				return;
			}
			this._frameCounter++;
			if (Main.netMode != 2 && this.AnActiveSkyConflictsWithAmbience() && SkyManager.Instance["Ambience"].IsActive())
			{
				SkyManager.Instance.Deactivate("Ambience", new object[0]);
			}
			foreach (SlotVector<AmbientSky.SkyEntity>.ItemPair itemPair in ((IEnumerable<SlotVector<AmbientSky.SkyEntity>.ItemPair>)this._entities))
			{
				AmbientSky.SkyEntity value = itemPair.Value;
				value.Update(this._frameCounter);
				if (!value.IsActive)
				{
					this._entities.Remove(itemPair.Id);
					if (Main.netMode != 2 && this._entities.Count == 0 && SkyManager.Instance["Ambience"].IsActive())
					{
						SkyManager.Instance.Deactivate("Ambience", new object[0]);
					}
				}
			}
		}

		// Token: 0x06004702 RID: 18178 RVA: 0x006804F0 File Offset: 0x0067E6F0
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			if (Main.gameMenu && Main.netMode == 0 && SkyManager.Instance["Ambience"].IsActive())
			{
				this._entities.Clear();
				SkyManager.Instance.Deactivate("Ambience", new object[0]);
			}
			foreach (SlotVector<AmbientSky.SkyEntity>.ItemPair itemPair in ((IEnumerable<SlotVector<AmbientSky.SkyEntity>.ItemPair>)this._entities))
			{
				itemPair.Value.Draw(spriteBatch, 3f, minDepth, maxDepth);
			}
		}

		// Token: 0x06004703 RID: 18179 RVA: 0x0068058C File Offset: 0x0067E78C
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x06004704 RID: 18180 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Reset()
		{
		}

		// Token: 0x06004705 RID: 18181 RVA: 0x00680594 File Offset: 0x0067E794
		public void Spawn(Player player, SkyEntityType type, int seed)
		{
			FastRandom random = new FastRandom(seed);
			switch (type)
			{
			case SkyEntityType.BirdsV:
				this._entities.Add(new AmbientSky.BirdsPackSkyEntity(player, random));
				break;
			case SkyEntityType.Wyvern:
				this._entities.Add(new AmbientSky.WyvernSkyEntity(player, random));
				break;
			case SkyEntityType.Airship:
				this._entities.Add(new AmbientSky.AirshipSkyEntity(player, random));
				break;
			case SkyEntityType.AirBalloon:
				this._entities.Add(new AmbientSky.AirBalloonSkyEntity(player, random));
				break;
			case SkyEntityType.Eyeball:
				this._entities.Add(new AmbientSky.EOCSkyEntity(player, random));
				break;
			case SkyEntityType.Meteor:
				this._entities.Add(new AmbientSky.MeteorSkyEntity(player, random));
				break;
			case SkyEntityType.Bats:
			{
				List<AmbientSky.BatsGroupSkyEntity> list = AmbientSky.BatsGroupSkyEntity.CreateGroup(player, random);
				for (int i = 0; i < list.Count; i++)
				{
					this._entities.Add(list[i]);
				}
				break;
			}
			case SkyEntityType.Butterflies:
				this._entities.Add(new AmbientSky.ButterfliesSkyEntity(player, random));
				break;
			case SkyEntityType.LostKite:
				this._entities.Add(new AmbientSky.LostKiteSkyEntity(player, random));
				break;
			case SkyEntityType.Vulture:
				this._entities.Add(new AmbientSky.VultureSkyEntity(player, random));
				break;
			case SkyEntityType.PixiePosse:
				this._entities.Add(new AmbientSky.PixiePosseSkyEntity(player, random));
				break;
			case SkyEntityType.Seagulls:
			{
				List<AmbientSky.SeagullsGroupSkyEntity> list2 = AmbientSky.SeagullsGroupSkyEntity.CreateGroup(player, random);
				for (int j = 0; j < list2.Count; j++)
				{
					this._entities.Add(list2[j]);
				}
				break;
			}
			case SkyEntityType.SlimeBalloons:
			{
				List<AmbientSky.SlimeBalloonGroupSkyEntity> list3 = AmbientSky.SlimeBalloonGroupSkyEntity.CreateGroup(player, random);
				for (int k = 0; k < list3.Count; k++)
				{
					this._entities.Add(list3[k]);
				}
				break;
			}
			case SkyEntityType.Gastropods:
			{
				List<AmbientSky.GastropodGroupSkyEntity> list4 = AmbientSky.GastropodGroupSkyEntity.CreateGroup(player, random);
				for (int l = 0; l < list4.Count; l++)
				{
					this._entities.Add(list4[l]);
				}
				break;
			}
			case SkyEntityType.Pegasus:
				this._entities.Add(new AmbientSky.PegasusSkyEntity(player, random));
				break;
			case SkyEntityType.EaterOfSouls:
				this._entities.Add(new AmbientSky.EOSSkyEntity(player, random));
				break;
			case SkyEntityType.Crimera:
				this._entities.Add(new AmbientSky.CrimeraSkyEntity(player, random));
				break;
			case SkyEntityType.Hellbats:
			{
				List<AmbientSky.HellBatsGoupSkyEntity> list5 = AmbientSky.HellBatsGoupSkyEntity.CreateGroup(player, random);
				for (int m = 0; m < list5.Count; m++)
				{
					this._entities.Add(list5[m]);
				}
				break;
			}
			}
			if (Main.netMode != 2 && !this.AnActiveSkyConflictsWithAmbience() && !SkyManager.Instance["Ambience"].IsActive())
			{
				SkyManager.Instance.Activate("Ambience", default(Vector2), new object[0]);
			}
		}

		// Token: 0x040070E6 RID: 28902
		private bool _isActive;

		// Token: 0x040070E7 RID: 28903
		private readonly SlotVector<AmbientSky.SkyEntity> _entities = new SlotVector<AmbientSky.SkyEntity>(500);

		// Token: 0x040070E8 RID: 28904
		private int _frameCounter;

		// Token: 0x020008E7 RID: 2279
		private abstract class SkyEntity
		{
			// Token: 0x1700052B RID: 1323
			// (get) Token: 0x06004707 RID: 18183 RVA: 0x00680899 File Offset: 0x0067EA99
			public Rectangle SourceRectangle
			{
				get
				{
					return this.Frame.GetSourceRectangle(this.Texture.Value);
				}
			}

			// Token: 0x06004708 RID: 18184 RVA: 0x006808B1 File Offset: 0x0067EAB1
			protected void NextFrame()
			{
				this.Frame.CurrentRow = (this.Frame.CurrentRow + 1) % this.Frame.RowCount;
			}

			// Token: 0x06004709 RID: 18185
			public abstract Color GetColor(Color backgroundColor);

			// Token: 0x0600470A RID: 18186
			public abstract void Update(int frameCount);

			// Token: 0x0600470B RID: 18187 RVA: 0x006808D8 File Offset: 0x0067EAD8
			protected void SetPositionInWorldBasedOnScreenSpace(Vector2 actualWorldSpace)
			{
				Vector2 value = actualWorldSpace - Main.Camera.Center;
				Vector2 position = Main.Camera.Center + value * (this.Depth / 3f);
				this.Position = position;
			}

			// Token: 0x0600470C RID: 18188
			public abstract Vector2 GetDrawPosition();

			// Token: 0x0600470D RID: 18189 RVA: 0x0068091F File Offset: 0x0067EB1F
			public virtual void Draw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				this.CommonDraw(spriteBatch, depthScale, minDepth, maxDepth);
			}

			// Token: 0x0600470E RID: 18190 RVA: 0x0068092C File Offset: 0x0067EB2C
			public void CommonDraw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				if (this.Depth <= minDepth || this.Depth > maxDepth)
				{
					return;
				}
				Vector2 drawPositionByDepth = this.GetDrawPositionByDepth();
				Color color = this.GetColor(Main.ColorOfTheSkies) * Main.atmo;
				Vector2 origin = this.SourceRectangle.Size() / 2f;
				float scale = depthScale / this.Depth;
				spriteBatch.Draw(this.Texture.Value, drawPositionByDepth - Main.Camera.UnscaledPosition, new Rectangle?(this.SourceRectangle), color, this.Rotation, origin, scale, this.Effects, 0f);
			}

			// Token: 0x0600470F RID: 18191 RVA: 0x006809CC File Offset: 0x0067EBCC
			internal Vector2 GetDrawPositionByDepth()
			{
				return (this.GetDrawPosition() - Main.Camera.Center) * new Vector2(1f / this.Depth, 0.9f / this.Depth) + Main.Camera.Center;
			}

			// Token: 0x06004710 RID: 18192 RVA: 0x00680A20 File Offset: 0x0067EC20
			internal float Helper_GetOpacityWithAccountingForOceanWaterLine()
			{
				ref Vector2 ptr = this.GetDrawPositionByDepth() - Main.Camera.UnscaledPosition;
				int num = this.SourceRectangle.Height / 2;
				float t = ptr.Y + (float)num;
				float yscreenPosition = AmbientSkyDrawCache.Instance.OceanLineInfo.YScreenPosition;
				float num2 = Utils.GetLerpValue(yscreenPosition - 10f, yscreenPosition - 2f, t, true);
				num2 *= AmbientSkyDrawCache.Instance.OceanLineInfo.OceanOpacity;
				return 1f - num2;
			}

			// Token: 0x040070E9 RID: 28905
			public Vector2 Position;

			// Token: 0x040070EA RID: 28906
			public Asset<Texture2D> Texture;

			// Token: 0x040070EB RID: 28907
			public SpriteFrame Frame;

			// Token: 0x040070EC RID: 28908
			public float Depth;

			// Token: 0x040070ED RID: 28909
			public SpriteEffects Effects;

			// Token: 0x040070EE RID: 28910
			public bool IsActive = true;

			// Token: 0x040070EF RID: 28911
			public float Rotation;
		}

		// Token: 0x020008E8 RID: 2280
		private class FadingSkyEntity : AmbientSky.SkyEntity
		{
			// Token: 0x06004712 RID: 18194 RVA: 0x00680AA8 File Offset: 0x0067ECA8
			public FadingSkyEntity()
			{
				this.Opacity = 0f;
				this.TimeEntitySpawnedIn = -1;
				this.BrightnessLerper = 0f;
				this.FinalOpacityMultiplier = 1f;
				this.OpacityNormalizedTimeToFadeIn = 0.1f;
				this.OpacityNormalizedTimeToFadeOut = 0.9f;
			}

			// Token: 0x06004713 RID: 18195 RVA: 0x00680AFC File Offset: 0x0067ECFC
			public override void Update(int frameCount)
			{
				if (this.IsMovementDone(frameCount))
				{
					return;
				}
				this.UpdateOpacity(frameCount);
				if ((frameCount + this.FrameOffset) % this.FramingSpeed == 0)
				{
					base.NextFrame();
				}
				this.UpdateVelocity(frameCount);
				this.Position += this.Velocity;
			}

			// Token: 0x06004714 RID: 18196 RVA: 0x0000B7AA File Offset: 0x000099AA
			public virtual void UpdateVelocity(int frameCount)
			{
			}

			// Token: 0x06004715 RID: 18197 RVA: 0x00680B50 File Offset: 0x0067ED50
			private void UpdateOpacity(int frameCount)
			{
				int num = frameCount - this.TimeEntitySpawnedIn;
				if ((float)num >= (float)this.LifeTime * this.OpacityNormalizedTimeToFadeOut)
				{
					this.Opacity = Utils.GetLerpValue((float)this.LifeTime, (float)this.LifeTime * this.OpacityNormalizedTimeToFadeOut, (float)num, true);
					return;
				}
				this.Opacity = Utils.GetLerpValue(0f, (float)this.LifeTime * this.OpacityNormalizedTimeToFadeIn, (float)num, true);
			}

			// Token: 0x06004716 RID: 18198 RVA: 0x00680BBD File Offset: 0x0067EDBD
			private bool IsMovementDone(int frameCount)
			{
				if (this.TimeEntitySpawnedIn == -1)
				{
					this.TimeEntitySpawnedIn = frameCount;
				}
				if (frameCount - this.TimeEntitySpawnedIn >= this.LifeTime)
				{
					this.IsActive = false;
					return true;
				}
				return false;
			}

			// Token: 0x06004717 RID: 18199 RVA: 0x00680BE9 File Offset: 0x0067EDE9
			public override Color GetColor(Color backgroundColor)
			{
				return Color.Lerp(backgroundColor, Color.White, this.BrightnessLerper) * this.Opacity * this.FinalOpacityMultiplier * base.Helper_GetOpacityWithAccountingForOceanWaterLine();
			}

			// Token: 0x06004718 RID: 18200 RVA: 0x00680C20 File Offset: 0x0067EE20
			public void StartFadingOut(int currentFrameCount)
			{
				int num = (int)((float)this.LifeTime * this.OpacityNormalizedTimeToFadeOut);
				int num2 = currentFrameCount - num;
				if (num2 < this.TimeEntitySpawnedIn)
				{
					this.TimeEntitySpawnedIn = num2;
				}
			}

			// Token: 0x06004719 RID: 18201 RVA: 0x00680C51 File Offset: 0x0067EE51
			public override Vector2 GetDrawPosition()
			{
				return this.Position;
			}

			// Token: 0x040070F0 RID: 28912
			protected int LifeTime;

			// Token: 0x040070F1 RID: 28913
			protected Vector2 Velocity;

			// Token: 0x040070F2 RID: 28914
			protected int FramingSpeed;

			// Token: 0x040070F3 RID: 28915
			protected int TimeEntitySpawnedIn;

			// Token: 0x040070F4 RID: 28916
			protected float Opacity;

			// Token: 0x040070F5 RID: 28917
			protected float BrightnessLerper;

			// Token: 0x040070F6 RID: 28918
			protected float FinalOpacityMultiplier;

			// Token: 0x040070F7 RID: 28919
			protected float OpacityNormalizedTimeToFadeIn;

			// Token: 0x040070F8 RID: 28920
			protected float OpacityNormalizedTimeToFadeOut;

			// Token: 0x040070F9 RID: 28921
			protected int FrameOffset;
		}

		// Token: 0x020008E9 RID: 2281
		private class ButterfliesSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x0600471A RID: 18202 RVA: 0x00680C5C File Offset: 0x0067EE5C
			public ButterfliesSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 4000f) + 4000f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				int num2 = random.Next(2) + 1;
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/ButterflySwarm" + num2, 1);
				this.Frame = new SpriteFrame(1, (num2 == 2) ? 19 : 17);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.15f;
				this.OpacityNormalizedTimeToFadeOut = 0.85f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 5;
			}

			// Token: 0x0600471B RID: 18203 RVA: 0x00680DB8 File Offset: 0x0067EFB8
			public override void UpdateVelocity(int frameCount)
			{
				float num = 0.1f + Math.Abs(Main.WindForVisuals) * 0.05f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x0600471C RID: 18204 RVA: 0x00680DFC File Offset: 0x0067EFFC
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}
		}

		// Token: 0x020008EA RID: 2282
		private class LostKiteSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x0600471D RID: 18205 RVA: 0x00680E24 File Offset: 0x0067F024
			public LostKiteSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/LostKite", 1);
				this.Frame = new SpriteFrame(1, 42);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.15f;
				this.OpacityNormalizedTimeToFadeOut = 0.85f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 6;
				int num2 = random.Next((int)this.Frame.RowCount);
				for (int i = 0; i < num2; i++)
				{
					base.NextFrame();
				}
			}

			// Token: 0x0600471E RID: 18206 RVA: 0x00680F8C File Offset: 0x0067F18C
			public override void UpdateVelocity(int frameCount)
			{
				float num = 1.2f + Math.Abs(Main.WindForVisuals) * 3f;
				if (Main.IsItStorming)
				{
					num *= 1.5f;
				}
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x0600471F RID: 18207 RVA: 0x00680FE0 File Offset: 0x0067F1E0
			public override void Update(int frameCount)
			{
				if (Main.IsItStorming)
				{
					this.FramingSpeed = 4;
				}
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				base.Update(frameCount);
				if (!Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}
		}

		// Token: 0x020008EB RID: 2283
		private class PegasusSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004720 RID: 18208 RVA: 0x00681030 File Offset: 0x0067F230
			public PegasusSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/Pegasus", 1);
				this.Frame = new SpriteFrame(1, 11);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.15f;
				this.OpacityNormalizedTimeToFadeOut = 0.85f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 5;
			}

			// Token: 0x06004721 RID: 18209 RVA: 0x00681174 File Offset: 0x0067F374
			public override void UpdateVelocity(int frameCount)
			{
				float num = 1.5f + Math.Abs(Main.WindForVisuals) * 0.6f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004722 RID: 18210 RVA: 0x00680DFC File Offset: 0x0067EFFC
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004723 RID: 18211 RVA: 0x006811B8 File Offset: 0x0067F3B8
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Main.bgAlphaFrontLayer[6];
			}
		}

		// Token: 0x020008EC RID: 2284
		private class VultureSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004724 RID: 18212 RVA: 0x006811D0 File Offset: 0x0067F3D0
			public VultureSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/Vulture", 1);
				this.Frame = new SpriteFrame(1, 10);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.15f;
				this.OpacityNormalizedTimeToFadeOut = 0.85f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 5;
			}

			// Token: 0x06004725 RID: 18213 RVA: 0x00681314 File Offset: 0x0067F514
			public override void UpdateVelocity(int frameCount)
			{
				float num = 3f + Math.Abs(Main.WindForVisuals) * 0.8f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004726 RID: 18214 RVA: 0x00680DFC File Offset: 0x0067EFFC
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004727 RID: 18215 RVA: 0x00681358 File Offset: 0x0067F558
			public override Color GetColor(Color backgroundColor)
			{
				float num = Math.Max(Main.bgAlphaFrontLayer[5], Main.bgAlphaFrontLayer[14]);
				num = Math.Max(num, Main.bgAlphaFrontLayer[13]);
				return base.GetColor(backgroundColor) * Math.Max(Main.bgAlphaFrontLayer[2], num);
			}
		}

		// Token: 0x020008ED RID: 2285
		private class PixiePosseSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004728 RID: 18216 RVA: 0x006813A4 File Offset: 0x0067F5A4
			public PixiePosseSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 4000f) + 4000f;
				this.Depth = random.NextFloat() * 3f + 2f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				if (!Main.dayTime)
				{
					this.pixieType = 2;
				}
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/PixiePosse" + this.pixieType, 1);
				this.Frame = new SpriteFrame(1, 25);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.15f;
				this.OpacityNormalizedTimeToFadeOut = 0.85f;
				this.BrightnessLerper = 0.6f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 5;
			}

			// Token: 0x06004729 RID: 18217 RVA: 0x00681504 File Offset: 0x0067F704
			public override void UpdateVelocity(int frameCount)
			{
				float num = 0.12f + Math.Abs(Main.WindForVisuals) * 0.08f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x0600472A RID: 18218 RVA: 0x00681548 File Offset: 0x0067F748
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if ((this.pixieType == 1 && !Main.dayTime) || (this.pixieType == 2 && Main.dayTime) || Main.IsItRaining || Main.eclipse || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x0600472B RID: 18219 RVA: 0x006815A6 File Offset: 0x0067F7A6
			public override void Draw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				base.CommonDraw(spriteBatch, depthScale - 0.1f, minDepth, maxDepth);
			}

			// Token: 0x040070FA RID: 28922
			private int pixieType = 1;
		}

		// Token: 0x020008EE RID: 2286
		private class BirdsPackSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x0600472C RID: 18220 RVA: 0x006815BC File Offset: 0x0067F7BC
			public BirdsPackSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/BirdsVShape", 1);
				this.Frame = new SpriteFrame(1, 4);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.15f;
				this.OpacityNormalizedTimeToFadeOut = 0.85f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 5;
			}

			// Token: 0x0600472D RID: 18221 RVA: 0x006816FC File Offset: 0x0067F8FC
			public override void UpdateVelocity(int frameCount)
			{
				float num = 3f + Math.Abs(Main.WindForVisuals) * 0.8f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x0600472E RID: 18222 RVA: 0x00680DFC File Offset: 0x0067EFFC
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}
		}

		// Token: 0x020008EF RID: 2287
		private class SeagullsGroupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x0600472F RID: 18223 RVA: 0x00681740 File Offset: 0x0067F940
			public SeagullsGroupSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/Seagull", 1);
				this.Frame = new SpriteFrame(1, 9);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.1f;
				this.OpacityNormalizedTimeToFadeOut = 0.9f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 4;
				this.FrameOffset = random.Next(0, (int)this.Frame.RowCount);
				int num2 = random.Next((int)this.Frame.RowCount);
				for (int i = 0; i < num2; i++)
				{
					base.NextFrame();
				}
			}

			// Token: 0x06004730 RID: 18224 RVA: 0x006818C0 File Offset: 0x0067FAC0
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = 4f * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, 0f) + this._velocityVsMagnet;
			}

			// Token: 0x06004731 RID: 18225 RVA: 0x00680DFC File Offset: 0x0067EFFC
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004732 RID: 18226 RVA: 0x00681972 File Offset: 0x0067FB72
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x06004733 RID: 18227 RVA: 0x00681982 File Offset: 0x0067FB82
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Main.bgAlphaFrontLayer[4];
			}

			// Token: 0x06004734 RID: 18228 RVA: 0x00681997 File Offset: 0x0067FB97
			public override void Draw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				base.CommonDraw(spriteBatch, depthScale - 1.5f, minDepth, maxDepth);
			}

			// Token: 0x06004735 RID: 18229 RVA: 0x006819AC File Offset: 0x0067FBAC
			public static List<AmbientSky.SeagullsGroupSkyEntity> CreateGroup(Player player, FastRandom random)
			{
				List<AmbientSky.SeagullsGroupSkyEntity> list = new List<AmbientSky.SeagullsGroupSkyEntity>();
				int num = 100;
				int num2 = random.Next(5, 9);
				float scaleFactor = 100f;
				VirtualCamera virtualCamera = new VirtualCamera(player);
				SpriteEffects spriteEffects = (Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
				Vector2 value = default(Vector2);
				if (spriteEffects == SpriteEffects.FlipHorizontally)
				{
					value.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					value.X = virtualCamera.Position.X - (float)num;
				}
				value.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				float num3 = random.NextFloat() * 2f + 1f;
				int num4 = random.Next(30, 61) * 60;
				Vector2 value2 = new Vector2(random.NextFloat() * 0.5f + 0.5f, random.NextFloat() * 0.5f + 0.5f);
				Vector2 targetOffset = new Vector2(random.NextFloat() * 2f - 1f, random.NextFloat() * 2f - 1f) * scaleFactor;
				for (int i = 0; i < num2; i++)
				{
					AmbientSky.SeagullsGroupSkyEntity seagullsGroupSkyEntity = new AmbientSky.SeagullsGroupSkyEntity(player, random);
					seagullsGroupSkyEntity.Depth = num3 + random.NextFloat() * 0.5f;
					seagullsGroupSkyEntity.Position = value + new Vector2(random.NextFloat() * 20f - 10f, random.NextFloat() * 3f) * 50f;
					seagullsGroupSkyEntity.Effects = spriteEffects;
					seagullsGroupSkyEntity.SetPositionInWorldBasedOnScreenSpace(seagullsGroupSkyEntity.Position);
					seagullsGroupSkyEntity.LifeTime = num4 + random.Next(301);
					seagullsGroupSkyEntity.SetMagnetization(value2 * (random.NextFloat() * 0.3f + 0.85f) * 0.05f, targetOffset);
					list.Add(seagullsGroupSkyEntity);
				}
				return list;
			}

			// Token: 0x040070FB RID: 28923
			private Vector2 _magnetAccelerations;

			// Token: 0x040070FC RID: 28924
			private Vector2 _magnetPointTarget;

			// Token: 0x040070FD RID: 28925
			private Vector2 _positionVsMagnet;

			// Token: 0x040070FE RID: 28926
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x020008F0 RID: 2288
		private class GastropodGroupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004736 RID: 18230 RVA: 0x00681BC0 File Offset: 0x0067FDC0
			public GastropodGroupSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 3200f) + 3200f;
				this.Depth = random.NextFloat() * 3f + 2f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/Gastropod", 1);
				this.Frame = new SpriteFrame(1, 1);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.1f;
				this.OpacityNormalizedTimeToFadeOut = 0.9f;
				this.BrightnessLerper = 0.75f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = int.MaxValue;
			}

			// Token: 0x06004737 RID: 18231 RVA: 0x00681D04 File Offset: 0x0067FF04
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = (1.5f + Math.Abs(Main.WindForVisuals) * 0.2f) * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, 0f) + this._velocityVsMagnet;
				this.Rotation = this.Velocity.X * 0.1f;
			}

			// Token: 0x06004738 RID: 18232 RVA: 0x00681DDE File Offset: 0x0067FFDE
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || Main.dayTime || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004739 RID: 18233 RVA: 0x00681E11 File Offset: 0x00680011
			public override Color GetColor(Color backgroundColor)
			{
				return Color.Lerp(backgroundColor, Colors.AmbientNPCGastropodLight, this.BrightnessLerper) * this.Opacity * this.FinalOpacityMultiplier;
			}

			// Token: 0x0600473A RID: 18234 RVA: 0x006815A6 File Offset: 0x0067F7A6
			public override void Draw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				base.CommonDraw(spriteBatch, depthScale - 0.1f, minDepth, maxDepth);
			}

			// Token: 0x0600473B RID: 18235 RVA: 0x00681E3A File Offset: 0x0068003A
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x0600473C RID: 18236 RVA: 0x00681E4C File Offset: 0x0068004C
			public static List<AmbientSky.GastropodGroupSkyEntity> CreateGroup(Player player, FastRandom random)
			{
				List<AmbientSky.GastropodGroupSkyEntity> list = new List<AmbientSky.GastropodGroupSkyEntity>();
				int num = 100;
				int num2 = random.Next(3, 8);
				VirtualCamera virtualCamera = new VirtualCamera(player);
				SpriteEffects spriteEffects = (Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
				Vector2 value = default(Vector2);
				if (spriteEffects == SpriteEffects.FlipHorizontally)
				{
					value.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					value.X = virtualCamera.Position.X - (float)num;
				}
				value.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 3200f) + 3200f;
				float num3 = random.NextFloat() * 3f + 2f;
				int num4 = random.Next(30, 61) * 60;
				Vector2 value2 = new Vector2(random.NextFloat() * 0.1f + 0.1f, random.NextFloat() * 0.3f + 0.3f);
				Vector2 targetOffset = new Vector2(random.NextFloat() * 2f - 1f, random.NextFloat() * 2f - 1f) * 120f;
				for (int i = 0; i < num2; i++)
				{
					AmbientSky.GastropodGroupSkyEntity gastropodGroupSkyEntity = new AmbientSky.GastropodGroupSkyEntity(player, random);
					gastropodGroupSkyEntity.Depth = num3 + random.NextFloat() * 0.5f;
					gastropodGroupSkyEntity.Position = value + new Vector2(random.NextFloat() * 20f - 10f, random.NextFloat() * 3f) * 60f;
					gastropodGroupSkyEntity.Effects = spriteEffects;
					gastropodGroupSkyEntity.SetPositionInWorldBasedOnScreenSpace(gastropodGroupSkyEntity.Position);
					gastropodGroupSkyEntity.LifeTime = num4 + random.Next(301);
					gastropodGroupSkyEntity.SetMagnetization(value2 * (random.NextFloat() * 0.5f) * 0.05f, targetOffset);
					list.Add(gastropodGroupSkyEntity);
				}
				return list;
			}

			// Token: 0x040070FF RID: 28927
			private Vector2 _magnetAccelerations;

			// Token: 0x04007100 RID: 28928
			private Vector2 _magnetPointTarget;

			// Token: 0x04007101 RID: 28929
			private Vector2 _positionVsMagnet;

			// Token: 0x04007102 RID: 28930
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x020008F1 RID: 2289
		private class SlimeBalloonGroupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x0600473D RID: 18237 RVA: 0x00682054 File Offset: 0x00680254
			public SlimeBalloonGroupSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 4000f) + 4000f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/SlimeBalloons", 1);
				this.Frame = new SpriteFrame(1, 7);
				this.Frame.CurrentRow = (byte)random.Next(7);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.025f;
				this.OpacityNormalizedTimeToFadeOut = 0.975f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = int.MaxValue;
			}

			// Token: 0x0600473E RID: 18238 RVA: 0x006821AC File Offset: 0x006803AC
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = (1f + Math.Abs(Main.WindForVisuals) * 1f) * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, -0.01f) + this._velocityVsMagnet;
				this.Rotation = this.Velocity.X * 0.1f;
			}

			// Token: 0x0600473F RID: 18239 RVA: 0x00682288 File Offset: 0x00680488
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				if (!Main.IsItAHappyWindyDay || Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004740 RID: 18240 RVA: 0x006822D5 File Offset: 0x006804D5
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x06004741 RID: 18241 RVA: 0x006822E8 File Offset: 0x006804E8
			public static List<AmbientSky.SlimeBalloonGroupSkyEntity> CreateGroup(Player player, FastRandom random)
			{
				List<AmbientSky.SlimeBalloonGroupSkyEntity> list = new List<AmbientSky.SlimeBalloonGroupSkyEntity>();
				int num = 100;
				int num2 = random.Next(5, 10);
				VirtualCamera virtualCamera = new VirtualCamera(player);
				SpriteEffects spriteEffects = (Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
				Vector2 value = default(Vector2);
				if (spriteEffects == SpriteEffects.FlipHorizontally)
				{
					value.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					value.X = virtualCamera.Position.X - (float)num;
				}
				value.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				float num3 = random.NextFloat() * 3f + 3f;
				int num4 = random.Next(80, 121) * 60;
				Vector2 value2 = new Vector2(random.NextFloat() * 0.1f + 0.1f, random.NextFloat() * 0.1f + 0.1f);
				Vector2 targetOffset = new Vector2(random.NextFloat() * 2f - 1f, random.NextFloat() * 2f - 1f) * 150f;
				for (int i = 0; i < num2; i++)
				{
					AmbientSky.SlimeBalloonGroupSkyEntity slimeBalloonGroupSkyEntity = new AmbientSky.SlimeBalloonGroupSkyEntity(player, random);
					slimeBalloonGroupSkyEntity.Depth = num3 + random.NextFloat() * 0.5f;
					slimeBalloonGroupSkyEntity.Position = value + new Vector2(random.NextFloat() * 20f - 10f, random.NextFloat() * 3f) * 80f;
					slimeBalloonGroupSkyEntity.Effects = spriteEffects;
					slimeBalloonGroupSkyEntity.SetPositionInWorldBasedOnScreenSpace(slimeBalloonGroupSkyEntity.Position);
					slimeBalloonGroupSkyEntity.LifeTime = num4 + random.Next(301);
					slimeBalloonGroupSkyEntity.SetMagnetization(value2 * (random.NextFloat() * 0.2f) * 0.05f, targetOffset);
					list.Add(slimeBalloonGroupSkyEntity);
				}
				return list;
			}

			// Token: 0x04007103 RID: 28931
			private Vector2 _magnetAccelerations;

			// Token: 0x04007104 RID: 28932
			private Vector2 _magnetPointTarget;

			// Token: 0x04007105 RID: 28933
			private Vector2 _positionVsMagnet;

			// Token: 0x04007106 RID: 28934
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x020008F2 RID: 2290
		private class HellBatsGoupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004742 RID: 18242 RVA: 0x006824F4 File Offset: 0x006806F4
			public HellBatsGoupSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * 400f + (float)(Main.UnderworldLayer * 16);
				this.Depth = random.NextFloat() * 5f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/HellBat" + random.Next(1, 3), 1);
				this.Frame = new SpriteFrame(1, 10);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.1f;
				this.OpacityNormalizedTimeToFadeOut = 0.9f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 4;
				this.FrameOffset = random.Next(0, (int)this.Frame.RowCount);
				int num2 = random.Next((int)this.Frame.RowCount);
				for (int i = 0; i < num2; i++)
				{
					base.NextFrame();
				}
			}

			// Token: 0x06004743 RID: 18243 RVA: 0x00682678 File Offset: 0x00680878
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = (3f + Math.Abs(Main.WindForVisuals) * 0.8f) * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, 0f) + this._velocityVsMagnet;
			}

			// Token: 0x06004744 RID: 18244 RVA: 0x0068273B File Offset: 0x0068093B
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
			}

			// Token: 0x06004745 RID: 18245 RVA: 0x00682744 File Offset: 0x00680944
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x06004746 RID: 18246 RVA: 0x00682754 File Offset: 0x00680954
			public override Color GetColor(Color backgroundColor)
			{
				return Color.Lerp(Color.White, Color.Gray, this.Depth / 15f) * this.Opacity * this.FinalOpacityMultiplier * this.Helper_GetOpacityWithAccountingForBackgroundsOff();
			}

			// Token: 0x06004747 RID: 18247 RVA: 0x00682794 File Offset: 0x00680994
			public static List<AmbientSky.HellBatsGoupSkyEntity> CreateGroup(Player player, FastRandom random)
			{
				List<AmbientSky.HellBatsGoupSkyEntity> list = new List<AmbientSky.HellBatsGoupSkyEntity>();
				int num = 100;
				int num2 = random.Next(20, 40);
				VirtualCamera virtualCamera = new VirtualCamera(player);
				SpriteEffects spriteEffects = (Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
				Vector2 value = default(Vector2);
				if (spriteEffects == SpriteEffects.FlipHorizontally)
				{
					value.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					value.X = virtualCamera.Position.X - (float)num;
				}
				value.Y = random.NextFloat() * 800f + (float)(Main.UnderworldLayer * 16);
				float num3 = random.NextFloat() * 5f + 3f;
				int num4 = random.Next(30, 61) * 60;
				Vector2 value2 = new Vector2(random.NextFloat() * 0.5f + 0.5f, random.NextFloat() * 0.5f + 0.5f);
				Vector2 targetOffset = new Vector2(random.NextFloat() * 2f - 1f, random.NextFloat() * 2f - 1f) * 100f;
				for (int i = 0; i < num2; i++)
				{
					AmbientSky.HellBatsGoupSkyEntity hellBatsGoupSkyEntity = new AmbientSky.HellBatsGoupSkyEntity(player, random);
					hellBatsGoupSkyEntity.Depth = num3 + random.NextFloat() * 0.5f;
					hellBatsGoupSkyEntity.Position = value + new Vector2(random.NextFloat() * 20f - 10f, random.NextFloat() * 3f) * 50f;
					hellBatsGoupSkyEntity.Effects = spriteEffects;
					hellBatsGoupSkyEntity.SetPositionInWorldBasedOnScreenSpace(hellBatsGoupSkyEntity.Position);
					hellBatsGoupSkyEntity.LifeTime = num4 + random.Next(301);
					hellBatsGoupSkyEntity.SetMagnetization(value2 * (random.NextFloat() * 0.3f + 0.85f) * 0.05f, targetOffset);
					list.Add(hellBatsGoupSkyEntity);
				}
				return list;
			}

			// Token: 0x06004748 RID: 18248 RVA: 0x00682995 File Offset: 0x00680B95
			internal float Helper_GetOpacityWithAccountingForBackgroundsOff()
			{
				if (Main.netMode == 2 || Main.BackgroundEnabled)
				{
					return 1f;
				}
				return 0f;
			}

			// Token: 0x04007107 RID: 28935
			private Vector2 _magnetAccelerations;

			// Token: 0x04007108 RID: 28936
			private Vector2 _magnetPointTarget;

			// Token: 0x04007109 RID: 28937
			private Vector2 _positionVsMagnet;

			// Token: 0x0400710A RID: 28938
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x020008F3 RID: 2291
		private class BatsGroupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004749 RID: 18249 RVA: 0x006829B4 File Offset: 0x00680BB4
			public BatsGroupSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/Bat" + random.Next(1, 4), 1);
				this.Frame = new SpriteFrame(1, 10);
				this.LifeTime = random.Next(60, 121) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.1f;
				this.OpacityNormalizedTimeToFadeOut = 0.9f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 4;
				this.FrameOffset = random.Next(0, (int)this.Frame.RowCount);
				int num2 = random.Next((int)this.Frame.RowCount);
				for (int i = 0; i < num2; i++)
				{
					base.NextFrame();
				}
			}

			// Token: 0x0600474A RID: 18250 RVA: 0x00682B48 File Offset: 0x00680D48
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = (3f + Math.Abs(Main.WindForVisuals) * 0.8f) * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, 0f) + this._velocityVsMagnet;
			}

			// Token: 0x0600474B RID: 18251 RVA: 0x00680DFC File Offset: 0x0067EFFC
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x0600474C RID: 18252 RVA: 0x00682C0B File Offset: 0x00680E0B
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x0600474D RID: 18253 RVA: 0x00682C1C File Offset: 0x00680E1C
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Utils.Max<float>(new float[]
				{
					Main.bgAlphaFrontLayer[3],
					Main.bgAlphaFrontLayer[0],
					Main.bgAlphaFrontLayer[10],
					Main.bgAlphaFrontLayer[11],
					Main.bgAlphaFrontLayer[12]
				});
			}

			// Token: 0x0600474E RID: 18254 RVA: 0x00682C78 File Offset: 0x00680E78
			public static List<AmbientSky.BatsGroupSkyEntity> CreateGroup(Player player, FastRandom random)
			{
				List<AmbientSky.BatsGroupSkyEntity> list = new List<AmbientSky.BatsGroupSkyEntity>();
				int num = 100;
				int num2 = random.Next(20, 40);
				VirtualCamera virtualCamera = new VirtualCamera(player);
				SpriteEffects spriteEffects = (Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
				Vector2 value = default(Vector2);
				if (spriteEffects == SpriteEffects.FlipHorizontally)
				{
					value.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					value.X = virtualCamera.Position.X - (float)num;
				}
				value.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				float num3 = random.NextFloat() * 3f + 3f;
				int num4 = random.Next(30, 61) * 60;
				Vector2 value2 = new Vector2(random.NextFloat() * 0.5f + 0.5f, random.NextFloat() * 0.5f + 0.5f);
				Vector2 targetOffset = new Vector2(random.NextFloat() * 2f - 1f, random.NextFloat() * 2f - 1f) * 100f;
				for (int i = 0; i < num2; i++)
				{
					AmbientSky.BatsGroupSkyEntity batsGroupSkyEntity = new AmbientSky.BatsGroupSkyEntity(player, random);
					batsGroupSkyEntity.Depth = num3 + random.NextFloat() * 0.5f;
					batsGroupSkyEntity.Position = value + new Vector2(random.NextFloat() * 20f - 10f, random.NextFloat() * 3f) * 50f;
					batsGroupSkyEntity.Effects = spriteEffects;
					batsGroupSkyEntity.SetPositionInWorldBasedOnScreenSpace(batsGroupSkyEntity.Position);
					batsGroupSkyEntity.LifeTime = num4 + random.Next(301);
					batsGroupSkyEntity.SetMagnetization(value2 * (random.NextFloat() * 0.3f + 0.85f) * 0.05f, targetOffset);
					list.Add(batsGroupSkyEntity);
				}
				return list;
			}

			// Token: 0x0400710B RID: 28939
			private Vector2 _magnetAccelerations;

			// Token: 0x0400710C RID: 28940
			private Vector2 _magnetPointTarget;

			// Token: 0x0400710D RID: 28941
			private Vector2 _positionVsMagnet;

			// Token: 0x0400710E RID: 28942
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x020008F4 RID: 2292
		private class WyvernSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x0600474F RID: 18255 RVA: 0x00682E88 File Offset: 0x00681088
			public WyvernSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/Wyvern", 1);
				this.Frame = new SpriteFrame(1, 5);
				this.LifeTime = random.Next(40, 71) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.15f;
				this.OpacityNormalizedTimeToFadeOut = 0.85f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 4;
			}

			// Token: 0x06004750 RID: 18256 RVA: 0x00682FC8 File Offset: 0x006811C8
			public override void UpdateVelocity(int frameCount)
			{
				float num = 3f + Math.Abs(Main.WindForVisuals) * 0.8f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}
		}

		// Token: 0x020008F5 RID: 2293
		private class NormalizedBackgroundLayerSpaceSkyEntity : AmbientSky.SkyEntity
		{
			// Token: 0x06004751 RID: 18257 RVA: 0x0068300C File Offset: 0x0068120C
			public override Color GetColor(Color backgroundColor)
			{
				return Color.Lerp(backgroundColor, Color.White, 0.3f);
			}

			// Token: 0x06004752 RID: 18258 RVA: 0x00680C51 File Offset: 0x0067EE51
			public override Vector2 GetDrawPosition()
			{
				return this.Position;
			}

			// Token: 0x06004753 RID: 18259 RVA: 0x0000B7AA File Offset: 0x000099AA
			public override void Update(int frameCount)
			{
			}
		}

		// Token: 0x020008F6 RID: 2294
		private class BoneSerpentSkyEntity : AmbientSky.NormalizedBackgroundLayerSpaceSkyEntity
		{
		}

		// Token: 0x020008F7 RID: 2295
		private class AirshipSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004756 RID: 18262 RVA: 0x00683030 File Offset: 0x00681230
			public AirshipSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera virtualCamera = new VirtualCamera(player);
				this.Effects = ((random.Next(2) == 0) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				int num = 100;
				if (this.Effects == SpriteEffects.FlipHorizontally)
				{
					this.Position.X = virtualCamera.Position.X + virtualCamera.Size.X + (float)num;
				}
				else
				{
					this.Position.X = virtualCamera.Position.X - (float)num;
				}
				this.Position.Y = random.NextFloat() * ((float)Main.worldSurface * 16f - 1600f - 2400f) + 2400f;
				this.Depth = random.NextFloat() * 3f + 3f;
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/FlyingShip", 1);
				this.Frame = new SpriteFrame(1, 4);
				this.LifeTime = random.Next(40, 71) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.05f;
				this.OpacityNormalizedTimeToFadeOut = 0.95f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 4;
			}

			// Token: 0x06004757 RID: 18263 RVA: 0x00683170 File Offset: 0x00681370
			public override void UpdateVelocity(int frameCount)
			{
				float num = 6f + Math.Abs(Main.WindForVisuals) * 1.6f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004758 RID: 18264 RVA: 0x00680DFC File Offset: 0x0067EFFC
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}
		}

		// Token: 0x020008F8 RID: 2296
		private class AirBalloonSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004759 RID: 18265 RVA: 0x006831B4 File Offset: 0x006813B4
			public AirBalloonSkyEntity(Player player, FastRandom random)
			{
				new VirtualCamera(player);
				int x = player.Center.ToTileCoordinates().X;
				this.Effects = ((random.Next(2) == 0) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				this.Position.X = ((float)x + 100f * (random.NextFloat() * 2f - 1f)) * 16f;
				this.Position.Y = (float)Main.worldSurface * 16f - (float)random.Next(50, 81) * 16f;
				this.Depth = random.NextFloat() * 3f + 3f;
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/AirBalloons_" + ((random.Next(2) == 0) ? "Large" : "Small"), 1);
				this.Frame = new SpriteFrame(1, 5);
				this.Frame.CurrentRow = (byte)random.Next(5);
				this.LifeTime = random.Next(20, 51) * 60;
				this.OpacityNormalizedTimeToFadeIn = 0.05f;
				this.OpacityNormalizedTimeToFadeOut = 0.95f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = int.MaxValue;
			}

			// Token: 0x0600475A RID: 18266 RVA: 0x00683300 File Offset: 0x00681500
			public override void UpdateVelocity(int frameCount)
			{
				float x = Main.WindForVisuals * 4f;
				float num = 3f + Math.Abs(Main.WindForVisuals) * 1f;
				if ((double)this.Position.Y < Main.worldSurface * 12.0)
				{
					num *= 0.5f;
				}
				if ((double)this.Position.Y < Main.worldSurface * 8.0)
				{
					num *= 0.5f;
				}
				if ((double)this.Position.Y < Main.worldSurface * 4.0)
				{
					num *= 0.5f;
				}
				this.Velocity = new Vector2(x, -num);
			}

			// Token: 0x0600475B RID: 18267 RVA: 0x00680DFC File Offset: 0x0067EFFC
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x0400710F RID: 28943
			private const int RANDOM_TILE_SPAWN_RANGE = 100;
		}

		// Token: 0x020008F9 RID: 2297
		private class CrimeraSkyEntity : AmbientSky.EOCSkyEntity
		{
			// Token: 0x0600475C RID: 18268 RVA: 0x006833B0 File Offset: 0x006815B0
			public CrimeraSkyEntity(Player player, FastRandom random) : base(player, random)
			{
				int num = 3;
				if (this.Depth <= 6f)
				{
					num = 2;
				}
				if (this.Depth <= 5f)
				{
					num = 1;
				}
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/Crimera" + num, 1);
				this.Frame = new SpriteFrame(1, 3);
			}

			// Token: 0x0600475D RID: 18269 RVA: 0x00683413 File Offset: 0x00681613
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Main.bgAlphaFrontLayer[8];
			}
		}

		// Token: 0x020008FA RID: 2298
		private class EOSSkyEntity : AmbientSky.EOCSkyEntity
		{
			// Token: 0x0600475E RID: 18270 RVA: 0x00683428 File Offset: 0x00681628
			public EOSSkyEntity(Player player, FastRandom random) : base(player, random)
			{
				int num = 3;
				if (this.Depth <= 6f)
				{
					num = 2;
				}
				if (this.Depth <= 5f)
				{
					num = 1;
				}
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/EOS" + num, 1);
				this.Frame = new SpriteFrame(1, 4);
			}

			// Token: 0x0600475F RID: 18271 RVA: 0x0068348B File Offset: 0x0068168B
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Main.bgAlphaFrontLayer[1];
			}
		}

		// Token: 0x020008FB RID: 2299
		private class EOCSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004760 RID: 18272 RVA: 0x006834A0 File Offset: 0x006816A0
			public EOCSkyEntity(Player player, FastRandom random)
			{
				VirtualCamera camera = new VirtualCamera(player);
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/EOC", 1);
				this.Frame = new SpriteFrame(1, 3);
				this.Depth = random.NextFloat() * 3f + 4.5f;
				if (random.Next(4) != 0)
				{
					this.BeginZigZag(ref random, camera, (random.Next(2) == 1) ? 1 : -1);
				}
				else
				{
					this.BeginChasingPlayer(ref random, camera);
				}
				base.SetPositionInWorldBasedOnScreenSpace(this.Position);
				this.OpacityNormalizedTimeToFadeIn = 0.1f;
				this.OpacityNormalizedTimeToFadeOut = 0.9f;
				this.BrightnessLerper = 0.2f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 5;
			}

			// Token: 0x06004761 RID: 18273 RVA: 0x00683564 File Offset: 0x00681764
			private void BeginZigZag(ref FastRandom random, VirtualCamera camera, int direction)
			{
				this._state = 1;
				this.LifeTime = random.Next(18, 31) * 60;
				this._direction = direction;
				this._waviness = random.NextFloat() * 1f + 1f;
				this.Position.Y = camera.Position.Y;
				int num = 100;
				if (this._direction == 1)
				{
					this.Position.X = camera.Position.X - (float)num;
					return;
				}
				this.Position.X = camera.Position.X + camera.Size.X + (float)num;
			}

			// Token: 0x06004762 RID: 18274 RVA: 0x00683610 File Offset: 0x00681810
			private void BeginChasingPlayer(ref FastRandom random, VirtualCamera camera)
			{
				this._state = 2;
				this.LifeTime = random.Next(18, 31) * 60;
				this.Position = camera.Position + camera.Size * new Vector2(random.NextFloat(), random.NextFloat());
			}

			// Token: 0x06004763 RID: 18275 RVA: 0x00683668 File Offset: 0x00681868
			public override void UpdateVelocity(int frameCount)
			{
				int state = this._state;
				if (state != 1)
				{
					if (state == 2)
					{
						this.ChasePlayerTop(frameCount);
					}
				}
				else
				{
					this.ZigzagMove(frameCount);
				}
				this.Rotation = this.Velocity.ToRotation();
			}

			// Token: 0x06004764 RID: 18276 RVA: 0x006836A7 File Offset: 0x006818A7
			private void ZigzagMove(int frameCount)
			{
				this.Velocity = new Vector2((float)(this._direction * 3), (float)Math.Cos((double)((float)frameCount / 1200f * 6.2831855f)) * this._waviness);
			}

			// Token: 0x06004765 RID: 18277 RVA: 0x006836DC File Offset: 0x006818DC
			private void ChasePlayerTop(int frameCount)
			{
				Vector2 vector = Main.LocalPlayer.Center + new Vector2(0f, -500f) - this.Position;
				if (vector.Length() >= 100f)
				{
					this.Velocity.X = this.Velocity.X + 0.1f * (float)Math.Sign(vector.X);
					this.Velocity.Y = this.Velocity.Y + 0.1f * (float)Math.Sign(vector.Y);
					this.Velocity = Vector2.Clamp(this.Velocity, new Vector2(-18f), new Vector2(18f));
				}
			}

			// Token: 0x04007110 RID: 28944
			private const int STATE_ZIGZAG = 1;

			// Token: 0x04007111 RID: 28945
			private const int STATE_GOOVERPLAYER = 2;

			// Token: 0x04007112 RID: 28946
			private int _state;

			// Token: 0x04007113 RID: 28947
			private int _direction;

			// Token: 0x04007114 RID: 28948
			private float _waviness;
		}

		// Token: 0x020008FC RID: 2300
		private class MeteorSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004766 RID: 18278 RVA: 0x00683788 File Offset: 0x00681988
			public MeteorSkyEntity(Player player, FastRandom random)
			{
				new VirtualCamera(player);
				this.Effects = ((random.Next(2) == 0) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				this.Depth = random.NextFloat() * 3f + 3f;
				this.Texture = Main.Assets.Request<Texture2D>("Images/Backgrounds/Ambience/Meteor", 1);
				this.Frame = new SpriteFrame(1, 4);
				Vector2 vector = (0.7853982f + random.NextFloat() * 1.5707964f).ToRotationVector2();
				float num = (float)(Main.worldSurface * 16.0 - 0.0) / vector.Y;
				float num2 = 1200f;
				float scaleFactor = num / num2;
				Vector2 velocity = vector * scaleFactor;
				this.Velocity = velocity;
				int num3 = 100;
				Vector2 position = player.Center + new Vector2((float)random.Next(-num3, num3 + 1), (float)random.Next(-num3, num3 + 1)) - this.Velocity * num2 * 0.5f;
				this.Position = position;
				this.LifeTime = (int)num2;
				this.OpacityNormalizedTimeToFadeIn = 0.05f;
				this.OpacityNormalizedTimeToFadeOut = 0.95f;
				this.BrightnessLerper = 0.5f;
				this.FinalOpacityMultiplier = 1f;
				this.FramingSpeed = 5;
				this.Rotation = this.Velocity.ToRotation() + 1.5707964f;
			}
		}

		// Token: 0x020008FD RID: 2301
		// (Invoke) Token: 0x06004768 RID: 18280
		private delegate AmbientSky.SkyEntity EntityFactoryMethod(Player player, int seed);
	}
}
