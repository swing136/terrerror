using System;
using Microsoft.Xna.Framework;
using ReLogic.Peripherals.RGB;
using Terraria.IO;

namespace Terraria.Initializers
{
	// Token: 0x02000386 RID: 902
	public static class ChromaInitializer
	{
		// Token: 0x060027B5 RID: 10165 RVA: 0x00551BD1 File Offset: 0x0054FDD1
		public static void BindTo(Preferences preferences)
		{
			preferences.OnSave += ChromaInitializer.Configuration_OnSave;
			preferences.OnLoad += ChromaInitializer.Configuration_OnLoad;
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x00551BF8 File Offset: 0x0054FDF8
		private static void Configuration_OnLoad(Preferences obj)
		{
			ChromaInitializer._useRazer = obj.Get<bool>("UseRazerRGB", true);
			ChromaInitializer._useCorsair = obj.Get<bool>("UseCorsairRGB", true);
			ChromaInitializer._useLogitech = obj.Get<bool>("UseLogitechRGB", true);
			ChromaInitializer._useSteelSeries = obj.Get<bool>("UseSteelSeriesRGB", true);
			ChromaInitializer._razerColorProfile = obj.Get<VendorColorProfile>("RazerColorProfile", new VendorColorProfile(new Vector3(1f, 0.765f, 0.568f)));
			ChromaInitializer._corsairColorProfile = obj.Get<VendorColorProfile>("CorsairColorProfile", new VendorColorProfile());
			ChromaInitializer._logitechColorProfile = obj.Get<VendorColorProfile>("LogitechColorProfile", new VendorColorProfile());
			ChromaInitializer._steelSeriesColorProfile = obj.Get<VendorColorProfile>("SteelSeriesColorProfile", new VendorColorProfile());
			if (ChromaInitializer._razerColorProfile == null)
			{
				ChromaInitializer._razerColorProfile = new VendorColorProfile(new Vector3(1f, 0.765f, 0.568f));
			}
			if (ChromaInitializer._corsairColorProfile == null)
			{
				ChromaInitializer._corsairColorProfile = new VendorColorProfile();
			}
			if (ChromaInitializer._logitechColorProfile == null)
			{
				ChromaInitializer._logitechColorProfile = new VendorColorProfile();
			}
			if (ChromaInitializer._steelSeriesColorProfile == null)
			{
				ChromaInitializer._steelSeriesColorProfile = new VendorColorProfile();
			}
			ChromaInitializer._rgbUpdateRate = obj.Get<float>("RGBUpdatesPerSecond", 45f);
			if (ChromaInitializer._rgbUpdateRate <= 1E-07f)
			{
				ChromaInitializer._rgbUpdateRate = 45f;
			}
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x00551D34 File Offset: 0x0054FF34
		private static void Configuration_OnSave(Preferences preferences)
		{
			preferences.Put("RGBUpdatesPerSecond", ChromaInitializer._rgbUpdateRate);
			preferences.Put("UseRazerRGB", ChromaInitializer._useRazer);
			preferences.Put("RazerColorProfile", ChromaInitializer._razerColorProfile);
			preferences.Put("UseCorsairRGB", ChromaInitializer._useCorsair);
			preferences.Put("CorsairColorProfile", ChromaInitializer._corsairColorProfile);
			preferences.Put("UseLogitechRGB", ChromaInitializer._useLogitech);
			preferences.Put("LogitechColorProfile", ChromaInitializer._logitechColorProfile);
			preferences.Put("UseSteelSeriesRGB", ChromaInitializer._useSteelSeries);
			preferences.Put("SteelSeriesColorProfile", ChromaInitializer._steelSeriesColorProfile);
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x00551DEA File Offset: 0x0054FFEA
		public static void DisableAllDeviceGroups()
		{
			if (ChromaInitializer._engine != null)
			{
				ChromaInitializer._engine.DisableAllDeviceGroups();
			}
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x00551DFD File Offset: 0x0054FFFD
		public static void Load()
		{
			ChromaInitializer._engine = Main.Chroma;
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x0001997E File Offset: 0x00017B7E
		public static void UpdateEvents()
		{
		}

		// Token: 0x04001F88 RID: 8072
		private static ChromaEngine _engine;

		// Token: 0x04001F89 RID: 8073
		private const string GAME_NAME_ID = "TERRARIA";

		// Token: 0x04001F8A RID: 8074
		private static float _rgbUpdateRate = 45f;

		// Token: 0x04001F8B RID: 8075
		private static bool _useRazer = true;

		// Token: 0x04001F8C RID: 8076
		private static bool _useCorsair = true;

		// Token: 0x04001F8D RID: 8077
		private static bool _useLogitech = true;

		// Token: 0x04001F8E RID: 8078
		private static bool _useSteelSeries = true;

		// Token: 0x04001F8F RID: 8079
		private static VendorColorProfile _razerColorProfile = new VendorColorProfile(new Vector3(1f, 0.765f, 0.568f));

		// Token: 0x04001F90 RID: 8080
		private static VendorColorProfile _corsairColorProfile = new VendorColorProfile();

		// Token: 0x04001F91 RID: 8081
		private static VendorColorProfile _logitechColorProfile = new VendorColorProfile();

		// Token: 0x04001F92 RID: 8082
		private static VendorColorProfile _steelSeriesColorProfile = new VendorColorProfile();
	}
}
