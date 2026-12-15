using System;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008DA RID: 2266
	public enum ParticleOrchestraType : byte
	{
		// Token: 0x04007026 RID: 28710
		Keybrand,
		// Token: 0x04007027 RID: 28711
		FlameWaders,
		// Token: 0x04007028 RID: 28712
		StellarTune,
		// Token: 0x04007029 RID: 28713
		WallOfFleshGoatMountFlames,
		// Token: 0x0400702A RID: 28714
		BlackLightningHit,
		// Token: 0x0400702B RID: 28715
		RainbowRodHit,
		// Token: 0x0400702C RID: 28716
		BlackLightningSmall,
		// Token: 0x0400702D RID: 28717
		StardustPunch,
		// Token: 0x0400702E RID: 28718
		PrincessWeapon,
		// Token: 0x0400702F RID: 28719
		PaladinsHammer,
		// Token: 0x04007030 RID: 28720
		NightsEdge,
		// Token: 0x04007031 RID: 28721
		SilverBulletSparkle,
		// Token: 0x04007032 RID: 28722
		TrueNightsEdge,
		// Token: 0x04007033 RID: 28723
		Excalibur,
		// Token: 0x04007034 RID: 28724
		TrueExcalibur,
		// Token: 0x04007035 RID: 28725
		TerraBlade,
		// Token: 0x04007036 RID: 28726
		ChlorophyteLeafCrystalPassive,
		// Token: 0x04007037 RID: 28727
		ChlorophyteLeafCrystalShot,
		// Token: 0x04007038 RID: 28728
		BestReforge,
		// Token: 0x04007039 RID: 28729
		PetExchange,
		// Token: 0x0400703A RID: 28730
		SlapHand,
		// Token: 0x0400703B RID: 28731
		FlyMeal,
		// Token: 0x0400703C RID: 28732
		VampireOnFire,
		// Token: 0x0400703D RID: 28733
		GasTrap,
		// Token: 0x0400703E RID: 28734
		ItemTransfer,
		// Token: 0x0400703F RID: 28735
		ShimmerArrow,
		// Token: 0x04007040 RID: 28736
		TownSlimeTransform,
		// Token: 0x04007041 RID: 28737
		LoadoutChange,
		// Token: 0x04007042 RID: 28738
		ShimmerBlock,
		// Token: 0x04007043 RID: 28739
		Digestion,
		// Token: 0x04007044 RID: 28740
		WaffleIron,
		// Token: 0x04007045 RID: 28741
		PooFly,
		// Token: 0x04007046 RID: 28742
		ShimmerTownNPC,
		// Token: 0x04007047 RID: 28743
		ShimmerTownNPCSend,
		// Token: 0x04007048 RID: 28744
		DeadCellsMushroomBoiExplosion,
		// Token: 0x04007049 RID: 28745
		DeadCellsDownDashExplosion,
		// Token: 0x0400704A RID: 28746
		DeadCellsBarnacleShotFiring,
		// Token: 0x0400704B RID: 28747
		BlueLightningSmall,
		// Token: 0x0400704C RID: 28748
		ShadowOrbExplosion,
		// Token: 0x0400704D RID: 28749
		UFOLaser,
		// Token: 0x0400704E RID: 28750
		DeadCellsBeheadedEffect,
		// Token: 0x0400704F RID: 28751
		DeadCellsFlint,
		// Token: 0x04007050 RID: 28752
		DeadCellsBarrelExplosion,
		// Token: 0x04007051 RID: 28753
		DeadCellsMushroomBoiTargetFound,
		// Token: 0x04007052 RID: 28754
		MoonLordWhipHit,
		// Token: 0x04007053 RID: 28755
		MoonLordWhipEye,
		// Token: 0x04007054 RID: 28756
		PlayerVoiceOverrideSound,
		// Token: 0x04007055 RID: 28757
		RainbowBoulder1,
		// Token: 0x04007056 RID: 28758
		RainbowBoulder2,
		// Token: 0x04007057 RID: 28759
		RainbowBoulder3,
		// Token: 0x04007058 RID: 28760
		RainbowBoulder4,
		// Token: 0x04007059 RID: 28761
		FakeFish,
		// Token: 0x0400705A RID: 28762
		LakeSparkle,
		// Token: 0x0400705B RID: 28763
		NatureFly,
		// Token: 0x0400705C RID: 28764
		FakeFishJump,
		// Token: 0x0400705D RID: 28765
		ClassyCane,
		// Token: 0x0400705E RID: 28766
		MagnetSphereBolt,
		// Token: 0x0400705F RID: 28767
		HeatRay,
		// Token: 0x04007060 RID: 28768
		ShadowbeamHostile,
		// Token: 0x04007061 RID: 28769
		ShadowbeamFriendly,
		// Token: 0x04007062 RID: 28770
		RainbowBoulderPetBounce,
		// Token: 0x04007063 RID: 28771
		StormLightning,
		// Token: 0x04007064 RID: 28772
		StormlightningWindup,
		// Token: 0x04007065 RID: 28773
		PaladinsShieldHit,
		// Token: 0x04007066 RID: 28774
		HeroicisSetSpawnSound,
		// Token: 0x04007067 RID: 28775
		BlueLightningSmallLong,
		// Token: 0x04007068 RID: 28776
		InScreenDungeonSpawn,
		// Token: 0x04007069 RID: 28777
		CattivaHit,
		// Token: 0x0400706A RID: 28778
		PaladinsHammerShockwave,
		// Token: 0x0400706B RID: 28779
		SnappingStone,
		// Token: 0x0400706C RID: 28780
		HarpyCharm,
		// Token: 0x0400706D RID: 28781
		ArcSurge,
		// Token: 0x0400706E RID: 28782
		FormatC,
		// Token: 0x0400706F RID: 28783
		SporeCloud,
		// Token: 0x04007070 RID: 28784
		SnappingStoneMelee,
		// Token: 0x04007071 RID: 28785
		SnappingStoneSummon,
		// Token: 0x04007072 RID: 28786
		PhoenixQuiver,
		// Token: 0x04007073 RID: 28787
		RedLightningSmall,
		// Token: 0x04007074 RID: 28788
		SeraphNecklace,
		// Token: 0x04007075 RID: 28789
		SnappingStoneRecharge,
		// Token: 0x04007076 RID: 28790
		PyroclasticStoneRecharge,
		// Token: 0x04007077 RID: 28791
		ArmletOfRuinRecharge,
		// Token: 0x04007078 RID: 28792
		Count
	}
}
