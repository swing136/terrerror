using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace Terraria.WorldBuilding
{
	// Token: 0x0200010C RID: 268
	public class WorldSeedOption_Everything : AWorldGenerationOption
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x004F1DCF File Offset: 0x004EFFCF
		protected override string KeyName
		{
			get
			{
				return "Seed_Everything";
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x004F1DD6 File Offset: 0x004EFFD6
		public override string ServerConfigName
		{
			get
			{
				return "zenith";
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x004F1DE0 File Offset: 0x004EFFE0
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

		// Token: 0x06001846 RID: 6214 RVA: 0x004F1E53 File Offset: 0x004F0053
		public WorldSeedOption_Everything()
		{
			base.SpecialSeedNames = new string[]
			{
				"getfixedboi"
			};
			base.SpecialSeedValues = new int[0];
			AWorldGenerationOption.OnOptionStateChanged += this.UpdateDependentState;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x004F1E8C File Offset: 0x004F008C
		private void UpdateDependentState(AWorldGenerationOption changed)
		{
			if (this.Dependencies.Contains(changed) && changed.Enabled != base.Enabled)
			{
				base.Enabled = this.Dependencies.All((AWorldGenerationOption d) => d.Enabled);
			}
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x004F1EE8 File Offset: 0x004F00E8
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

		// Token: 0x06001849 RID: 6217 RVA: 0x004F1F74 File Offset: 0x004F0174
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

		// Token: 0x04001496 RID: 5270
		protected List<AWorldGenerationOption> _dependencies;
	}
}
