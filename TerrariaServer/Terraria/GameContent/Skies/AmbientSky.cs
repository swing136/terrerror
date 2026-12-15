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
	// Token: 0x02000A19 RID: 2585
	public class AmbientSky : CustomSky
	{
		// Token: 0x06004D00 RID: 19712 RVA: 0x006BFED8 File Offset: 0x006BE0D8
		public override void Activate(Vector2 position, params object[] args)
		{
			this._isActive = true;
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x006BFEE1 File Offset: 0x006BE0E1
		public override void Deactivate(params object[] args)
		{
			this._isActive = false;
		}

		// Token: 0x06004D02 RID: 19714 RVA: 0x006BFEEA File Offset: 0x006BE0EA
		private bool AnActiveSkyConflictsWithAmbience()
		{
			return SkyManager.Instance["MonolithMoonLord"].IsActive() || SkyManager.Instance["MoonLord"].IsActive();
		}

		// Token: 0x06004D03 RID: 19715 RVA: 0x006BFF18 File Offset: 0x006BE118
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

		// Token: 0x06004D04 RID: 19716 RVA: 0x006C001C File Offset: 0x006BE21C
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

		// Token: 0x06004D05 RID: 19717 RVA: 0x006C00B8 File Offset: 0x006BE2B8
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x06004D06 RID: 19718 RVA: 0x0001997E File Offset: 0x00017B7E
		public override void Reset()
		{
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x006C00C0 File Offset: 0x006BE2C0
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

		// Token: 0x040074B6 RID: 29878
		private bool _isActive;

		// Token: 0x040074B7 RID: 29879
		private readonly SlotVector<AmbientSky.SkyEntity> _entities = new SlotVector<AmbientSky.SkyEntity>(500);

		// Token: 0x040074B8 RID: 29880
		private int _frameCounter;

		// Token: 0x02000A1A RID: 2586
		private abstract class SkyEntity
		{
			// Token: 0x170005A3 RID: 1443
			// (get) Token: 0x06004D09 RID: 19721 RVA: 0x006C03C5 File Offset: 0x006BE5C5
			public Rectangle SourceRectangle
			{
				get
				{
					return this.Frame.GetSourceRectangle(this.Texture.Value);
				}
			}

			// Token: 0x06004D0A RID: 19722 RVA: 0x006C03DD File Offset: 0x006BE5DD
			protected void NextFrame()
			{
				this.Frame.CurrentRow = (this.Frame.CurrentRow + 1) % this.Frame.RowCount;
			}

			// Token: 0x06004D0B RID: 19723
			public abstract Color GetColor(Color backgroundColor);

			// Token: 0x06004D0C RID: 19724
			public abstract void Update(int frameCount);

			// Token: 0x06004D0D RID: 19725 RVA: 0x006C0404 File Offset: 0x006BE604
			protected void SetPositionInWorldBasedOnScreenSpace(Vector2 actualWorldSpace)
			{
				Vector2 value = actualWorldSpace - Main.Camera.Center;
				Vector2 position = Main.Camera.Center + value * (this.Depth / 3f);
				this.Position = position;
			}

			// Token: 0x06004D0E RID: 19726
			public abstract Vector2 GetDrawPosition();

			// Token: 0x06004D0F RID: 19727 RVA: 0x006C044B File Offset: 0x006BE64B
			public virtual void Draw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				this.CommonDraw(spriteBatch, depthScale, minDepth, maxDepth);
			}

			// Token: 0x06004D10 RID: 19728 RVA: 0x006C0458 File Offset: 0x006BE658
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

			// Token: 0x06004D11 RID: 19729 RVA: 0x006C04F8 File Offset: 0x006BE6F8
			internal Vector2 GetDrawPositionByDepth()
			{
				return (this.GetDrawPosition() - Main.Camera.Center) * new Vector2(1f / this.Depth, 0.9f / this.Depth) + Main.Camera.Center;
			}

			// Token: 0x06004D12 RID: 19730 RVA: 0x006C054C File Offset: 0x006BE74C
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

			// Token: 0x040074B9 RID: 29881
			public Vector2 Position;

			// Token: 0x040074BA RID: 29882
			public Asset<Texture2D> Texture;

			// Token: 0x040074BB RID: 29883
			public SpriteFrame Frame;

			// Token: 0x040074BC RID: 29884
			public float Depth;

			// Token: 0x040074BD RID: 29885
			public SpriteEffects Effects;

			// Token: 0x040074BE RID: 29886
			public bool IsActive = true;

			// Token: 0x040074BF RID: 29887
			public float Rotation;
		}

		// Token: 0x02000A1B RID: 2587
		private class FadingSkyEntity : AmbientSky.SkyEntity
		{
			// Token: 0x06004D14 RID: 19732 RVA: 0x006C05D4 File Offset: 0x006BE7D4
			public FadingSkyEntity()
			{
				this.Opacity = 0f;
				this.TimeEntitySpawnedIn = -1;
				this.BrightnessLerper = 0f;
				this.FinalOpacityMultiplier = 1f;
				this.OpacityNormalizedTimeToFadeIn = 0.1f;
				this.OpacityNormalizedTimeToFadeOut = 0.9f;
			}

			// Token: 0x06004D15 RID: 19733 RVA: 0x006C0628 File Offset: 0x006BE828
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

			// Token: 0x06004D16 RID: 19734 RVA: 0x0001997E File Offset: 0x00017B7E
			public virtual void UpdateVelocity(int frameCount)
			{
			}

			// Token: 0x06004D17 RID: 19735 RVA: 0x006C067C File Offset: 0x006BE87C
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

			// Token: 0x06004D18 RID: 19736 RVA: 0x006C06E9 File Offset: 0x006BE8E9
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

			// Token: 0x06004D19 RID: 19737 RVA: 0x006C0715 File Offset: 0x006BE915
			public override Color GetColor(Color backgroundColor)
			{
				return Color.Lerp(backgroundColor, Color.White, this.BrightnessLerper) * this.Opacity * this.FinalOpacityMultiplier * base.Helper_GetOpacityWithAccountingForOceanWaterLine();
			}

			// Token: 0x06004D1A RID: 19738 RVA: 0x006C074C File Offset: 0x006BE94C
			public void StartFadingOut(int currentFrameCount)
			{
				int num = (int)((float)this.LifeTime * this.OpacityNormalizedTimeToFadeOut);
				int num2 = currentFrameCount - num;
				if (num2 < this.TimeEntitySpawnedIn)
				{
					this.TimeEntitySpawnedIn = num2;
				}
			}

			// Token: 0x06004D1B RID: 19739 RVA: 0x006C077D File Offset: 0x006BE97D
			public override Vector2 GetDrawPosition()
			{
				return this.Position;
			}

			// Token: 0x040074C0 RID: 29888
			protected int LifeTime;

			// Token: 0x040074C1 RID: 29889
			protected Vector2 Velocity;

			// Token: 0x040074C2 RID: 29890
			protected int FramingSpeed;

			// Token: 0x040074C3 RID: 29891
			protected int TimeEntitySpawnedIn;

			// Token: 0x040074C4 RID: 29892
			protected float Opacity;

			// Token: 0x040074C5 RID: 29893
			protected float BrightnessLerper;

			// Token: 0x040074C6 RID: 29894
			protected float FinalOpacityMultiplier;

			// Token: 0x040074C7 RID: 29895
			protected float OpacityNormalizedTimeToFadeIn;

			// Token: 0x040074C8 RID: 29896
			protected float OpacityNormalizedTimeToFadeOut;

			// Token: 0x040074C9 RID: 29897
			protected int FrameOffset;
		}

		// Token: 0x02000A1C RID: 2588
		private class ButterfliesSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D1C RID: 19740 RVA: 0x006C0788 File Offset: 0x006BE988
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

			// Token: 0x06004D1D RID: 19741 RVA: 0x006C08E4 File Offset: 0x006BEAE4
			public override void UpdateVelocity(int frameCount)
			{
				float num = 0.1f + Math.Abs(Main.WindForVisuals) * 0.05f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004D1E RID: 19742 RVA: 0x006C0928 File Offset: 0x006BEB28
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}
		}

		// Token: 0x02000A1D RID: 2589
		private class LostKiteSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D1F RID: 19743 RVA: 0x006C0950 File Offset: 0x006BEB50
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

			// Token: 0x06004D20 RID: 19744 RVA: 0x006C0AB8 File Offset: 0x006BECB8
			public override void UpdateVelocity(int frameCount)
			{
				float num = 1.2f + Math.Abs(Main.WindForVisuals) * 3f;
				if (Main.IsItStorming)
				{
					num *= 1.5f;
				}
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004D21 RID: 19745 RVA: 0x006C0B0C File Offset: 0x006BED0C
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

		// Token: 0x02000A1E RID: 2590
		private class PegasusSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D22 RID: 19746 RVA: 0x006C0B5C File Offset: 0x006BED5C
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

			// Token: 0x06004D23 RID: 19747 RVA: 0x006C0CA0 File Offset: 0x006BEEA0
			public override void UpdateVelocity(int frameCount)
			{
				float num = 1.5f + Math.Abs(Main.WindForVisuals) * 0.6f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004D24 RID: 19748 RVA: 0x006C0928 File Offset: 0x006BEB28
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004D25 RID: 19749 RVA: 0x006C0CE4 File Offset: 0x006BEEE4
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Main.bgAlphaFrontLayer[6];
			}
		}

		// Token: 0x02000A1F RID: 2591
		private class VultureSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D26 RID: 19750 RVA: 0x006C0CFC File Offset: 0x006BEEFC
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

			// Token: 0x06004D27 RID: 19751 RVA: 0x006C0E40 File Offset: 0x006BF040
			public override void UpdateVelocity(int frameCount)
			{
				float num = 3f + Math.Abs(Main.WindForVisuals) * 0.8f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004D28 RID: 19752 RVA: 0x006C0928 File Offset: 0x006BEB28
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004D29 RID: 19753 RVA: 0x006C0E84 File Offset: 0x006BF084
			public override Color GetColor(Color backgroundColor)
			{
				float num = Math.Max(Main.bgAlphaFrontLayer[5], Main.bgAlphaFrontLayer[14]);
				num = Math.Max(num, Main.bgAlphaFrontLayer[13]);
				return base.GetColor(backgroundColor) * Math.Max(Main.bgAlphaFrontLayer[2], num);
			}
		}

		// Token: 0x02000A20 RID: 2592
		private class PixiePosseSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D2A RID: 19754 RVA: 0x006C0ED0 File Offset: 0x006BF0D0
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

			// Token: 0x06004D2B RID: 19755 RVA: 0x006C1030 File Offset: 0x006BF230
			public override void UpdateVelocity(int frameCount)
			{
				float num = 0.12f + Math.Abs(Main.WindForVisuals) * 0.08f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004D2C RID: 19756 RVA: 0x006C1074 File Offset: 0x006BF274
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if ((this.pixieType == 1 && !Main.dayTime) || (this.pixieType == 2 && Main.dayTime) || Main.IsItRaining || Main.eclipse || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004D2D RID: 19757 RVA: 0x006C10D2 File Offset: 0x006BF2D2
			public override void Draw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				base.CommonDraw(spriteBatch, depthScale - 0.1f, minDepth, maxDepth);
			}

			// Token: 0x040074CA RID: 29898
			private int pixieType = 1;
		}

		// Token: 0x02000A21 RID: 2593
		private class BirdsPackSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D2E RID: 19758 RVA: 0x006C10E8 File Offset: 0x006BF2E8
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

			// Token: 0x06004D2F RID: 19759 RVA: 0x006C1228 File Offset: 0x006BF428
			public override void UpdateVelocity(int frameCount)
			{
				float num = 3f + Math.Abs(Main.WindForVisuals) * 0.8f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004D30 RID: 19760 RVA: 0x006C0928 File Offset: 0x006BEB28
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}
		}

		// Token: 0x02000A22 RID: 2594
		private class SeagullsGroupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D31 RID: 19761 RVA: 0x006C126C File Offset: 0x006BF46C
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

			// Token: 0x06004D32 RID: 19762 RVA: 0x006C13EC File Offset: 0x006BF5EC
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = 4f * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, 0f) + this._velocityVsMagnet;
			}

			// Token: 0x06004D33 RID: 19763 RVA: 0x006C0928 File Offset: 0x006BEB28
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004D34 RID: 19764 RVA: 0x006C149E File Offset: 0x006BF69E
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x06004D35 RID: 19765 RVA: 0x006C14AE File Offset: 0x006BF6AE
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Main.bgAlphaFrontLayer[4];
			}

			// Token: 0x06004D36 RID: 19766 RVA: 0x006C14C3 File Offset: 0x006BF6C3
			public override void Draw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				base.CommonDraw(spriteBatch, depthScale - 1.5f, minDepth, maxDepth);
			}

			// Token: 0x06004D37 RID: 19767 RVA: 0x006C14D8 File Offset: 0x006BF6D8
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

			// Token: 0x040074CB RID: 29899
			private Vector2 _magnetAccelerations;

			// Token: 0x040074CC RID: 29900
			private Vector2 _magnetPointTarget;

			// Token: 0x040074CD RID: 29901
			private Vector2 _positionVsMagnet;

			// Token: 0x040074CE RID: 29902
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x02000A23 RID: 2595
		private class GastropodGroupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D38 RID: 19768 RVA: 0x006C16EC File Offset: 0x006BF8EC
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

			// Token: 0x06004D39 RID: 19769 RVA: 0x006C1830 File Offset: 0x006BFA30
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = (1.5f + Math.Abs(Main.WindForVisuals) * 0.2f) * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, 0f) + this._velocityVsMagnet;
				this.Rotation = this.Velocity.X * 0.1f;
			}

			// Token: 0x06004D3A RID: 19770 RVA: 0x006C190A File Offset: 0x006BFB0A
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || Main.dayTime || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004D3B RID: 19771 RVA: 0x006C193D File Offset: 0x006BFB3D
			public override Color GetColor(Color backgroundColor)
			{
				return Color.Lerp(backgroundColor, Colors.AmbientNPCGastropodLight, this.BrightnessLerper) * this.Opacity * this.FinalOpacityMultiplier;
			}

			// Token: 0x06004D3C RID: 19772 RVA: 0x006C10D2 File Offset: 0x006BF2D2
			public override void Draw(SpriteBatch spriteBatch, float depthScale, float minDepth, float maxDepth)
			{
				base.CommonDraw(spriteBatch, depthScale - 0.1f, minDepth, maxDepth);
			}

			// Token: 0x06004D3D RID: 19773 RVA: 0x006C1966 File Offset: 0x006BFB66
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x06004D3E RID: 19774 RVA: 0x006C1978 File Offset: 0x006BFB78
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

			// Token: 0x040074CF RID: 29903
			private Vector2 _magnetAccelerations;

			// Token: 0x040074D0 RID: 29904
			private Vector2 _magnetPointTarget;

			// Token: 0x040074D1 RID: 29905
			private Vector2 _positionVsMagnet;

			// Token: 0x040074D2 RID: 29906
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x02000A24 RID: 2596
		private class SlimeBalloonGroupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D3F RID: 19775 RVA: 0x006C1B80 File Offset: 0x006BFD80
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

			// Token: 0x06004D40 RID: 19776 RVA: 0x006C1CD8 File Offset: 0x006BFED8
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = (1f + Math.Abs(Main.WindForVisuals) * 1f) * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, -0.01f) + this._velocityVsMagnet;
				this.Rotation = this.Velocity.X * 0.1f;
			}

			// Token: 0x06004D41 RID: 19777 RVA: 0x006C1DB4 File Offset: 0x006BFFB4
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				this.Effects = ((Main.WindForVisuals > 0f) ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
				if (!Main.IsItAHappyWindyDay || Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004D42 RID: 19778 RVA: 0x006C1E01 File Offset: 0x006C0001
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x06004D43 RID: 19779 RVA: 0x006C1E14 File Offset: 0x006C0014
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

			// Token: 0x040074D3 RID: 29907
			private Vector2 _magnetAccelerations;

			// Token: 0x040074D4 RID: 29908
			private Vector2 _magnetPointTarget;

			// Token: 0x040074D5 RID: 29909
			private Vector2 _positionVsMagnet;

			// Token: 0x040074D6 RID: 29910
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x02000A25 RID: 2597
		private class HellBatsGoupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D44 RID: 19780 RVA: 0x006C2020 File Offset: 0x006C0220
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

			// Token: 0x06004D45 RID: 19781 RVA: 0x006C21A4 File Offset: 0x006C03A4
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = (3f + Math.Abs(Main.WindForVisuals) * 0.8f) * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, 0f) + this._velocityVsMagnet;
			}

			// Token: 0x06004D46 RID: 19782 RVA: 0x006C2267 File Offset: 0x006C0467
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
			}

			// Token: 0x06004D47 RID: 19783 RVA: 0x006C2270 File Offset: 0x006C0470
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x06004D48 RID: 19784 RVA: 0x006C2280 File Offset: 0x006C0480
			public override Color GetColor(Color backgroundColor)
			{
				return Color.Lerp(Color.White, Color.Gray, this.Depth / 15f) * this.Opacity * this.FinalOpacityMultiplier * this.Helper_GetOpacityWithAccountingForBackgroundsOff();
			}

			// Token: 0x06004D49 RID: 19785 RVA: 0x006C22C0 File Offset: 0x006C04C0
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

			// Token: 0x06004D4A RID: 19786 RVA: 0x006C24C1 File Offset: 0x006C06C1
			internal float Helper_GetOpacityWithAccountingForBackgroundsOff()
			{
				if (Main.netMode == 2 || Main.BackgroundEnabled)
				{
					return 1f;
				}
				return 0f;
			}

			// Token: 0x040074D7 RID: 29911
			private Vector2 _magnetAccelerations;

			// Token: 0x040074D8 RID: 29912
			private Vector2 _magnetPointTarget;

			// Token: 0x040074D9 RID: 29913
			private Vector2 _positionVsMagnet;

			// Token: 0x040074DA RID: 29914
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x02000A26 RID: 2598
		private class BatsGroupSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D4B RID: 19787 RVA: 0x006C24E0 File Offset: 0x006C06E0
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

			// Token: 0x06004D4C RID: 19788 RVA: 0x006C2674 File Offset: 0x006C0874
			public override void UpdateVelocity(int frameCount)
			{
				Vector2 value = this._magnetAccelerations * new Vector2((float)Math.Sign(this._magnetPointTarget.X - this._positionVsMagnet.X), (float)Math.Sign(this._magnetPointTarget.Y - this._positionVsMagnet.Y));
				this._velocityVsMagnet += value;
				this._positionVsMagnet += this._velocityVsMagnet;
				float x = (3f + Math.Abs(Main.WindForVisuals) * 0.8f) * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1);
				this.Velocity = new Vector2(x, 0f) + this._velocityVsMagnet;
			}

			// Token: 0x06004D4D RID: 19789 RVA: 0x006C0928 File Offset: 0x006BEB28
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x06004D4E RID: 19790 RVA: 0x006C2737 File Offset: 0x006C0937
			public void SetMagnetization(Vector2 accelerations, Vector2 targetOffset)
			{
				this._magnetAccelerations = accelerations;
				this._magnetPointTarget = targetOffset;
			}

			// Token: 0x06004D4F RID: 19791 RVA: 0x006C2748 File Offset: 0x006C0948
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

			// Token: 0x06004D50 RID: 19792 RVA: 0x006C27A4 File Offset: 0x006C09A4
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

			// Token: 0x040074DB RID: 29915
			private Vector2 _magnetAccelerations;

			// Token: 0x040074DC RID: 29916
			private Vector2 _magnetPointTarget;

			// Token: 0x040074DD RID: 29917
			private Vector2 _positionVsMagnet;

			// Token: 0x040074DE RID: 29918
			private Vector2 _velocityVsMagnet;
		}

		// Token: 0x02000A27 RID: 2599
		private class WyvernSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D51 RID: 19793 RVA: 0x006C29B4 File Offset: 0x006C0BB4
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

			// Token: 0x06004D52 RID: 19794 RVA: 0x006C2AF4 File Offset: 0x006C0CF4
			public override void UpdateVelocity(int frameCount)
			{
				float num = 3f + Math.Abs(Main.WindForVisuals) * 0.8f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}
		}

		// Token: 0x02000A28 RID: 2600
		private class NormalizedBackgroundLayerSpaceSkyEntity : AmbientSky.SkyEntity
		{
			// Token: 0x06004D53 RID: 19795 RVA: 0x006C2B38 File Offset: 0x006C0D38
			public override Color GetColor(Color backgroundColor)
			{
				return Color.Lerp(backgroundColor, Color.White, 0.3f);
			}

			// Token: 0x06004D54 RID: 19796 RVA: 0x006C077D File Offset: 0x006BE97D
			public override Vector2 GetDrawPosition()
			{
				return this.Position;
			}

			// Token: 0x06004D55 RID: 19797 RVA: 0x0001997E File Offset: 0x00017B7E
			public override void Update(int frameCount)
			{
			}
		}

		// Token: 0x02000A29 RID: 2601
		private class BoneSerpentSkyEntity : AmbientSky.NormalizedBackgroundLayerSpaceSkyEntity
		{
		}

		// Token: 0x02000A2A RID: 2602
		private class AirshipSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D58 RID: 19800 RVA: 0x006C2B5C File Offset: 0x006C0D5C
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

			// Token: 0x06004D59 RID: 19801 RVA: 0x006C2C9C File Offset: 0x006C0E9C
			public override void UpdateVelocity(int frameCount)
			{
				float num = 6f + Math.Abs(Main.WindForVisuals) * 1.6f;
				this.Velocity = new Vector2(num * (float)((this.Effects == SpriteEffects.FlipHorizontally) ? -1 : 1), 0f);
			}

			// Token: 0x06004D5A RID: 19802 RVA: 0x006C0928 File Offset: 0x006BEB28
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}
		}

		// Token: 0x02000A2B RID: 2603
		private class AirBalloonSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D5B RID: 19803 RVA: 0x006C2CE0 File Offset: 0x006C0EE0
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

			// Token: 0x06004D5C RID: 19804 RVA: 0x006C2E2C File Offset: 0x006C102C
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

			// Token: 0x06004D5D RID: 19805 RVA: 0x006C0928 File Offset: 0x006BEB28
			public override void Update(int frameCount)
			{
				base.Update(frameCount);
				if (Main.IsItRaining || !Main.dayTime || Main.eclipse)
				{
					base.StartFadingOut(frameCount);
				}
			}

			// Token: 0x040074DF RID: 29919
			private const int RANDOM_TILE_SPAWN_RANGE = 100;
		}

		// Token: 0x02000A2C RID: 2604
		private class CrimeraSkyEntity : AmbientSky.EOCSkyEntity
		{
			// Token: 0x06004D5E RID: 19806 RVA: 0x006C2EDC File Offset: 0x006C10DC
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

			// Token: 0x06004D5F RID: 19807 RVA: 0x006C2F3F File Offset: 0x006C113F
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Main.bgAlphaFrontLayer[8];
			}
		}

		// Token: 0x02000A2D RID: 2605
		private class EOSSkyEntity : AmbientSky.EOCSkyEntity
		{
			// Token: 0x06004D60 RID: 19808 RVA: 0x006C2F54 File Offset: 0x006C1154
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

			// Token: 0x06004D61 RID: 19809 RVA: 0x006C2FB7 File Offset: 0x006C11B7
			public override Color GetColor(Color backgroundColor)
			{
				return base.GetColor(backgroundColor) * Main.bgAlphaFrontLayer[1];
			}
		}

		// Token: 0x02000A2E RID: 2606
		private class EOCSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D62 RID: 19810 RVA: 0x006C2FCC File Offset: 0x006C11CC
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

			// Token: 0x06004D63 RID: 19811 RVA: 0x006C3090 File Offset: 0x006C1290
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

			// Token: 0x06004D64 RID: 19812 RVA: 0x006C313C File Offset: 0x006C133C
			private void BeginChasingPlayer(ref FastRandom random, VirtualCamera camera)
			{
				this._state = 2;
				this.LifeTime = random.Next(18, 31) * 60;
				this.Position = camera.Position + camera.Size * new Vector2(random.NextFloat(), random.NextFloat());
			}

			// Token: 0x06004D65 RID: 19813 RVA: 0x006C3194 File Offset: 0x006C1394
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

			// Token: 0x06004D66 RID: 19814 RVA: 0x006C31D3 File Offset: 0x006C13D3
			private void ZigzagMove(int frameCount)
			{
				this.Velocity = new Vector2((float)(this._direction * 3), (float)Math.Cos((double)((float)frameCount / 1200f * 6.2831855f)) * this._waviness);
			}

			// Token: 0x06004D67 RID: 19815 RVA: 0x006C3208 File Offset: 0x006C1408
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

			// Token: 0x040074E0 RID: 29920
			private const int STATE_ZIGZAG = 1;

			// Token: 0x040074E1 RID: 29921
			private const int STATE_GOOVERPLAYER = 2;

			// Token: 0x040074E2 RID: 29922
			private int _state;

			// Token: 0x040074E3 RID: 29923
			private int _direction;

			// Token: 0x040074E4 RID: 29924
			private float _waviness;
		}

		// Token: 0x02000A2F RID: 2607
		private class MeteorSkyEntity : AmbientSky.FadingSkyEntity
		{
			// Token: 0x06004D68 RID: 19816 RVA: 0x006C32B4 File Offset: 0x006C14B4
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

		// Token: 0x02000A30 RID: 2608
		// (Invoke) Token: 0x06004D6A RID: 19818
		private delegate AmbientSky.SkyEntity EntityFactoryMethod(Player player, int seed);
	}
}
