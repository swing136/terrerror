using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;

namespace Terraria.DataStructures
{
	// Token: 0x02000AED RID: 2797
	public struct PlayerDrawHeadSet
	{
		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060050DE RID: 20702 RVA: 0x006F52A0 File Offset: 0x006F34A0
		public Rectangle HairFrame
		{
			get
			{
				Rectangle result = this.bodyFrameMemory;
				result.Height--;
				return result;
			}
		}

		// Token: 0x060050DF RID: 20703 RVA: 0x006F52C4 File Offset: 0x006F34C4
		public void BoringSetup(Player drawPlayer2, List<DrawData> drawData, List<int> dust, List<int> gore, float X, float Y, float Alpha, float Scale)
		{
			this.DrawData = drawData;
			this.Dust = dust;
			this.Gore = gore;
			this.drawPlayer = drawPlayer2;
			this.Position = this.drawPlayer.position;
			this.cHead = 0;
			this.cFace = 0;
			this.cUnicornHorn = 0;
			this.cAngelHalo = 0;
			this.cBeard = 0;
			this.drawUnicornHorn = false;
			this.drawAngelHalo = false;
			this.skinVar = this.drawPlayer.skinVariant;
			this.hairShaderPacked = PlayerDrawHelper.PackShader((int)this.drawPlayer.hairDye, PlayerDrawHelper.ShaderConfiguration.HairShader);
			if (this.drawPlayer.head == 0 && this.drawPlayer.hairDye == 0)
			{
				this.hairShaderPacked = PlayerDrawHelper.PackShader(1, PlayerDrawHelper.ShaderConfiguration.HairShader);
			}
			this.skinDyePacked = this.drawPlayer.skinDyePacked;
			if (this.drawPlayer.face > 0 && this.drawPlayer.face < ArmorIDs.Face.Count)
			{
				Main.instance.LoadAccFace((int)this.drawPlayer.face);
			}
			this.cHead = this.drawPlayer.cHead;
			this.cFace = this.drawPlayer.cFace;
			this.cFaceHead = this.drawPlayer.cFaceHead;
			this.cFaceFlower = this.drawPlayer.cFaceFlower;
			this.cFaceMask = this.drawPlayer.cFaceMask;
			this.cUnicornHorn = this.drawPlayer.cUnicornHorn;
			this.cAngelHalo = this.drawPlayer.cAngelHalo;
			this.cBeard = this.drawPlayer.cBeard;
			this.drawUnicornHorn = this.drawPlayer.hasUnicornHorn;
			this.drawAngelHalo = this.drawPlayer.hasAngelHalo;
			Main.instance.LoadHair(this.drawPlayer.hair);
			this.scale = Scale;
			this.colorEyeWhites = Main.quickAlpha(Color.White, Alpha);
			this.colorEyes = Main.quickAlpha(this.drawPlayer.eyeColor, Alpha);
			this.colorHair = Main.quickAlpha(this.drawPlayer.GetHairColor(false), Alpha);
			this.colorHead = Main.quickAlpha(this.drawPlayer.skinColor, Alpha);
			this.colorArmorHead = Main.quickAlpha(Color.White, Alpha);
			if (this.drawPlayer.isDisplayDollOrInanimate)
			{
				this.colorDisplayDollSkin = Main.quickAlpha(PlayerDrawHelper.DISPLAY_DOLL_DEFAULT_SKIN_COLOR, Alpha);
			}
			else
			{
				this.colorDisplayDollSkin = this.colorHead;
			}
			this.playerEffect = SpriteEffects.None;
			if (this.drawPlayer.direction < 0)
			{
				this.playerEffect = SpriteEffects.FlipHorizontally;
			}
			this.headVect = new Vector2((float)this.drawPlayer.legFrame.Width * 0.5f, (float)this.drawPlayer.legFrame.Height * 0.4f);
			this.bodyFrameMemory = this.drawPlayer.bodyFrame;
			this.bodyFrameMemory.Y = 0;
			this.Position = Main.screenPosition;
			this.Position.X = this.Position.X + X;
			this.Position.Y = this.Position.Y + Y;
			this.Position.X = this.Position.X - 6f;
			this.Position.Y = this.Position.Y - 4f;
			this.Position.Y = this.Position.Y - (float)this.drawPlayer.HeightMapOffset;
			if (this.drawPlayer.head > 0 && this.drawPlayer.head < ArmorIDs.Head.Count)
			{
				Main.instance.LoadArmorHead(this.drawPlayer.head);
				int num = ArmorIDs.Head.Sets.FrontToBackID[this.drawPlayer.head];
				if (num >= 0)
				{
					Main.instance.LoadArmorHead(num);
				}
			}
			if (this.drawPlayer.face > 0 && this.drawPlayer.face < ArmorIDs.Face.Count)
			{
				Main.instance.LoadAccFace((int)this.drawPlayer.face);
			}
			if (this.drawPlayer.faceHead > 0 && this.drawPlayer.faceHead < ArmorIDs.Face.Count)
			{
				Main.instance.LoadAccFace((int)this.drawPlayer.faceHead);
			}
			if (this.drawPlayer.faceFlower > 0 && this.drawPlayer.faceFlower < ArmorIDs.Face.Count)
			{
				Main.instance.LoadAccFace((int)this.drawPlayer.faceFlower);
			}
			if (this.drawPlayer.faceMask > 0 && this.drawPlayer.faceMask < ArmorIDs.Face.Count)
			{
				Main.instance.LoadAccFace((int)this.drawPlayer.faceMask);
			}
			if (this.drawPlayer.beard > 0 && this.drawPlayer.beard < ArmorIDs.Beard.Count)
			{
				Main.instance.LoadAccBeard((int)this.drawPlayer.beard);
			}
			bool flag;
			this.drawPlayer.GetHairSettings(out this.fullHair, out this.hatHair, out this.hideHair, out flag, out this.helmetIsOverFullHair);
			this.hairOffset = this.drawPlayer.GetHairDrawOffset(this.drawPlayer.hair, this.hatHair);
			this.hairOffset.Y = this.hairOffset.Y * this.drawPlayer.Directions.Y;
			this.helmetOffset = this.drawPlayer.GetHelmetDrawOffset(true);
			this.helmetOffset.Y = this.helmetOffset.Y * this.drawPlayer.Directions.Y;
			this.helmetIsTall = (this.drawPlayer.head == 14 || this.drawPlayer.head == 56 || this.drawPlayer.head == 158);
			this.helmetIsNormal = (!this.helmetIsTall && !this.helmetIsOverFullHair && this.drawPlayer.head > 0 && this.drawPlayer.head < ArmorIDs.Head.Count && this.drawPlayer.head != 28);
		}

		// Token: 0x04007844 RID: 30788
		public List<DrawData> DrawData;

		// Token: 0x04007845 RID: 30789
		public List<int> Dust;

		// Token: 0x04007846 RID: 30790
		public List<int> Gore;

		// Token: 0x04007847 RID: 30791
		public Player drawPlayer;

		// Token: 0x04007848 RID: 30792
		public int cHead;

		// Token: 0x04007849 RID: 30793
		public int cFace;

		// Token: 0x0400784A RID: 30794
		public int cFaceHead;

		// Token: 0x0400784B RID: 30795
		public int cFaceFlower;

		// Token: 0x0400784C RID: 30796
		public int cFaceMask;

		// Token: 0x0400784D RID: 30797
		public int cUnicornHorn;

		// Token: 0x0400784E RID: 30798
		public int cAngelHalo;

		// Token: 0x0400784F RID: 30799
		public int cBeard;

		// Token: 0x04007850 RID: 30800
		public int skinVar;

		// Token: 0x04007851 RID: 30801
		public int hairShaderPacked;

		// Token: 0x04007852 RID: 30802
		public int skinDyePacked;

		// Token: 0x04007853 RID: 30803
		public float scale;

		// Token: 0x04007854 RID: 30804
		public Color colorEyeWhites;

		// Token: 0x04007855 RID: 30805
		public Color colorEyes;

		// Token: 0x04007856 RID: 30806
		public Color colorHair;

		// Token: 0x04007857 RID: 30807
		public Color colorHead;

		// Token: 0x04007858 RID: 30808
		public Color colorArmorHead;

		// Token: 0x04007859 RID: 30809
		public Color colorDisplayDollSkin;

		// Token: 0x0400785A RID: 30810
		public SpriteEffects playerEffect;

		// Token: 0x0400785B RID: 30811
		public Vector2 headVect;

		// Token: 0x0400785C RID: 30812
		public Rectangle bodyFrameMemory;

		// Token: 0x0400785D RID: 30813
		public bool fullHair;

		// Token: 0x0400785E RID: 30814
		public bool hatHair;

		// Token: 0x0400785F RID: 30815
		public bool hideHair;

		// Token: 0x04007860 RID: 30816
		public bool helmetIsTall;

		// Token: 0x04007861 RID: 30817
		public bool helmetIsOverFullHair;

		// Token: 0x04007862 RID: 30818
		public bool helmetIsNormal;

		// Token: 0x04007863 RID: 30819
		public bool drawUnicornHorn;

		// Token: 0x04007864 RID: 30820
		public bool drawAngelHalo;

		// Token: 0x04007865 RID: 30821
		public Vector2 Position;

		// Token: 0x04007866 RID: 30822
		public Vector2 hairOffset;

		// Token: 0x04007867 RID: 30823
		public Vector2 helmetOffset;
	}
}
