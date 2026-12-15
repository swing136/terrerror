using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200016E RID: 366
	public class WorldSeedOption_Everything : AWorldGenerationOption
	{
		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x0052672B File Offset: 0x0052492B
		protected override string KeyName
		{
			get
			{
				return "Seed_Everything";
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x00526732 File Offset: 0x00524932
		public override string ServerConfigName
		{
			get
			{
				return "zenith";
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x0052673C File Offset: 0x0052493C
		public List<AWorldGenerationOption> Dependencies
		{
			get
			{
				if (this._dependencies == null)
				{
					this._dependencies = new List<AWorldGenerationOption>
					{
						WorldGenerationOptions.Get<WorldSeedOption_Remix>(),
						WorldGenerationOptions.Get<WorldSeedOption_Drunk>(),
						WorldGenerationOptions.Get<WorldSeedOption_NotTheBees>(),
						WorldGenerationOptions.Get<WorldSeedOption_NoTraps>(),
						WorldGenerationOptions.Get<WorldSeedOption_DontStarve>(),
						WorldGenerationOptions.Get<WorldSeedOption_Anniversary>(),
						WorldGenerationOptions.Get<WorldSeedOption_ForTheWorthy>()
					};
				}
				return this._dependencies;
			}
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x005267AF File Offset: 0x005249AF
		public WorldSeedOption_Everything()
		{
			base.SpecialSeedNames = new string[]
			{
				"getfixedboi"
			};
			base.SpecialSeedValues = new int[0];
			AWorldGenerationOption.OnOptionStateChanged += this.UpdateDependentState;
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x005267E8 File Offset: 0x005249E8
		private void UpdateDependentState(AWorldGenerationOption changed)
		{
			if (this.Dependencies.Contains(changed) && changed.Enabled != base.Enabled)
			{
				base.Enabled = this.Dependencies.All((AWorldGenerationOption d) => d.Enabled);
			}
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00526844 File Offset: 0x00524A44
		protected override void OnEnabledStateChanged()
		{
			if (!base.Enabled)
			{
				if (this.Dependencies.Any((AWorldGenerationOption d) => !d.Enabled))
				{
					return;
				}
			}
			foreach (AWorldGenerationOption aworldGenerationOption in this.Dependencies)
			{
				aworldGenerationOption.Enabled = base.Enabled;
			}
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x005268D0 File Offset: 0x00524AD0
		public override UIElement ProvideUIElement()
		{
			UIImageFramed image = new UIImageFramed(base.Texture, base.Texture.Frame(7, 16, 0, 0, 0, 0))
			{
				Left = StyleDimension.FromPixels(-1f)
			};
			int glitchFrameCounter = 0;
			int glitchFrame = 0;
			int glitchVariation = 0;
			image.OnUpdate += delegate(UIElement _)
			{
				int minValue = 3;
				int num = 3;
				if (glitchFrame == 0)
				{
					minValue = 15;
					num = 120;
				}
				int num2 = glitchFrameCounter + 1;
				glitchFrameCounter = num2;
				if (num2 >= Main.rand.Next(minValue, num + 1))
				{
					glitchFrameCounter = 0;
					glitchFrame = (glitchFrame + 1) % 16;
					if ((glitchFrame == 4 || glitchFrame == 8 || glitchFrame == 12) && Main.rand.Next(3) == 0)
					{
						glitchVariation = Main.rand.Next(7);
					}
				}
				image.SetFrame(7, 16, glitchVariation, glitchFrame, 0, 0);
			};
			return image;
		}

		// Token: 0x0400177B RID: 6011
		protected List<AWorldGenerationOption> _dependencies;
	}
}
