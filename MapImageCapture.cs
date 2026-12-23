using UnityEngine;

namespace NOTacMap
{
	// Captures the loaded map (Heartland, Ignus Archipelago or any future map) from
	// the game's own MapSettings component, so there is no separate image or
	// calibration to maintain per map. MapSettings.GetTerrainColorAtCoordinate()
	// samples this texture with a centered mapping (world position normalized by
	// MapSize), so MapSize is all that is needed.
	internal static class MapImageCapture
	{
		internal static byte[] Png;
		// The game's ocean depth map (where the sea is and how deep), same area as the map picture. Null if the map has none.
		internal static byte[] WaterPng;
		// The picture of the game's own map screen. Only taken when the terrain picture has holes (Inverno Highlands in 0.35), else null.
		internal static byte[] GamePng;
		internal static float MapSizeX;
		internal static float MapSizeY;
		internal static string MapName;
		// Each map sets its own grid offsets (the cockpit grid reference counts from them). 80000 is the
		// game's default and what the 81920 m maps use, a wider map has more.
		internal static int OffsetX = 80000;
		internal static int OffsetY = 80000;

		private static MapSettings lastCaptured;

		// The map of the mission that is running now has been read (a mission change destroys the old MapSettings).
		internal static bool Current => lastCaptured != null;

		private static float nextRecheck;

		// Call this every couple of seconds from Plugin.Update(). FindObjectOfType is not cheap (about
		// 5 ms in a running mission, measured), so once a map is captured it only looks again every 30
		// seconds. A mission change destroys the old MapSettings, and then it looks on every call.
		public static void CaptureIfNeeded()
		{
			if (lastCaptured != null && Time.realtimeSinceStartup < nextRecheck)
			{
				return;
			}
			nextRecheck = Time.realtimeSinceStartup + 30f;
			MapSettings settings = Object.FindObjectOfType<MapSettings>();
			if (settings == null || settings == lastCaptured)
			{
				return;
			}
			lastCaptured = settings;
			LogPictureSizes(settings);

			if (settings.TerrainColorMap == null)
			{
				// some modded maps: without this the page would keep showing the map before it
				Png = null;
				WaterPng = null;
				GamePng = null;
				MapSizeX = settings.MapSize.x;
				MapSizeY = settings.MapSize.y;
				MapName = settings.name;
				OffsetX = settings.OffsetX;
				OffsetY = settings.OffsetY;
				Plugin.Log.LogWarning("NOTacMap: active MapSettings has no TerrainColorMap, no background image this session.");
				return;
			}

			Texture2D source = settings.TerrainColorMap;

			byte[] terrain = ToPng(source, out Color32[] land);
			Color32[] depth = null;
			WaterPng = settings.OceanDepthmap != null ? ToPng(settings.OceanDepthmap, out depth) : null;
			GamePng = null;
			if (depth != null && settings.MapImage != null && HasHoles(land, source.width, source.height, depth, settings.OceanDepthmap.width, settings.OceanDepthmap.height))
			{
				try
				{
					Rect part = settings.MapImage.rect;
					GamePng = SmallPng(settings.MapImage.texture, part);
					Plugin.Log.LogInfo($"NOTacMap: the terrain picture of '{settings.name}' has holes, took the game's own map picture too ({part.width}x{part.height} of {settings.MapImage.texture.width}x{settings.MapImage.texture.height}).");
				}
				catch (System.Exception ex)
				{
					Plugin.Log.LogWarning("NOTacMap: the game's own map picture could not be read, the holes in the terrain picture stay plain: " + ex.Message);
				}
			}
			Png = terrain;
			MapSizeX = settings.MapSize.x;
			MapSizeY = settings.MapSize.y;
			MapName = settings.name;
			OffsetX = settings.OffsetX;
			OffsetY = settings.OffsetY;

			Plugin.Log.LogInfo($"NOTacMap: captured map image '{MapName}' ({source.width}x{source.height}, MapSize={MapSizeX}x{MapSizeY}, grid offset {OffsetX},{OffsetY}, ocean depth map {(WaterPng == null ? "none" : settings.OceanDepthmap.width + "x" + settings.OceanDepthmap.height)})");
		}

		// How big the game's own picture of each map is, once per game start. To see if a sharper map is possible for all of them.
		private static bool sizesLogged;
		private static void LogPictureSizes(MapSettings settings)
		{
			if (sizesLogged) return;
			sizesLogged = true;
			try
			{
				Plugin.Log.LogInfo($"NOTacMap: map picture sizes: '{settings.name}' (this map) {SizeOf(settings.MapImage)}");
				foreach (var map in NuclearOption.SceneLoading.MapLoader.i.Maps)
				{
					if (map != null) Plugin.Log.LogInfo($"NOTacMap: map picture sizes: '{map.MapName}' {SizeOf(map.MapImage)}");
				}
			}
			catch (System.Exception ex)
			{
				Plugin.Log.LogInfo("NOTacMap: map picture sizes not available: " + ex.Message);
			}
		}
		private static string SizeOf(Sprite picture)
		{
			return picture == null || picture.texture == null ? "no picture" : $"{picture.rect.width}x{picture.rect.height} of {picture.texture.width}x{picture.texture.height}";
		}

		// The game's map picture is 8192 x 8192 on Inverno, 70 MB as a png. Halved step by step (so thin roads do not break up) until it
		// is small enough for a phone.
		private const int GamePictureMax = 2048;
		private static byte[] SmallPng(Texture2D source, Rect part)
		{
			int w = (int)part.width, h = (int)part.height;
			var scale = new Vector2(part.width / source.width, part.height / source.height);
			var offset = new Vector2(part.x / source.width, part.y / source.height);
			RenderTexture rt = null;
			do
			{
				if (w > GamePictureMax || h > GamePictureMax) { w = Mathf.Max(1, w / 2); h = Mathf.Max(1, h / 2); }
				RenderTexture next = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
				next.filterMode = FilterMode.Bilinear;
				if (rt == null) Graphics.Blit(source, next, scale, offset);
				else { Graphics.Blit(rt, next); RenderTexture.ReleaseTemporary(rt); }
				rt = next;
			}
			while (w > GamePictureMax || h > GamePictureMax);
			RenderTexture previous = RenderTexture.active;
			RenderTexture.active = rt;
			var readable = new Texture2D(w, h, TextureFormat.RGB24, false);
			readable.ReadPixels(new Rect(0, 0, w, h), 0, 0);
			readable.Apply();
			RenderTexture.active = previous;
			RenderTexture.ReleaseTemporary(rt);
			byte[] png = readable.EncodeToPNG();
			Object.Destroy(readable);
			return png;
		}

		// Squares of the terrain picture that are one flat color although the depth map says land: nothing was painted there.
		private const int HoleGrid = 32;
		private const int LandAbove = 210;   // the same line the page draws between sea and land
		private static bool HasHoles(Color32[] land, int w, int h, Color32[] depth, int dw, int dh)
		{
			int holes = 0;
			for (int gy = 0; gy < HoleGrid; gy++)
			{
				for (int gx = 0; gx < HoleGrid; gx++)
				{
					int x0 = gx * w / HoleGrid + 2, x1 = (gx + 1) * w / HoleGrid - 2, y0 = gy * h / HoleGrid + 2, y1 = (gy + 1) * h / HoleGrid - 2;
					int cx = (x0 + x1) / 2 * dw / w, cy = (y0 + y1) / 2 * dh / h;
					if (depth[cy * dw + cx].r < LandAbove) continue;
					Color32 first = land[y0 * w + x0];
					bool flat = true;
					for (int y = y0; y < y1 && flat; y += 2)
					{
						for (int x = x0; x < x1; x += 2)
						{
							Color32 c = land[y * w + x];
							if (c.r != first.r || c.g != first.g || c.b != first.b) { flat = false; break; }
						}
					}
					if (flat) holes++;
				}
			}
			return holes > HoleGrid * HoleGrid / 50;
		}

		// Blit through a RenderTexture rather than calling GetPixels/EncodeToPNG on the source directly:
		// that would only work if the source happens to be marked readable AND in a format EncodeToPNG
		// accepts. Going through the GPU like this works regardless of the source texture's own
		// readability or compression format.
		private static byte[] ToPng(Texture2D source, out Color32[] pixels)
		{
			RenderTexture rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
			Graphics.Blit(source, rt);
			RenderTexture previous = RenderTexture.active;
			RenderTexture.active = rt;

			var readable = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
			readable.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
			readable.Apply();

			RenderTexture.active = previous;
			RenderTexture.ReleaseTemporary(rt);

			pixels = readable.GetPixels32();
			byte[] png = readable.EncodeToPNG();
			Object.Destroy(readable);
			return png;
		}
	}
}
