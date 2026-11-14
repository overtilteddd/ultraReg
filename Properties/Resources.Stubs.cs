using System.Drawing;
using System.IO;

namespace UltraRegV3.Properties
{
    internal partial class Resources
    {
        private static Image CreateDummy(Color bg, string text = "")
        {
            var bmp = new Bitmap(30, 30);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(bg);
                if (!string.IsNullOrEmpty(text))
                {
                    using (var f = new Font("Arial", 14, FontStyle.Bold))
                    using (var b = new SolidBrush(Color.White))
                    {
                        var size = g.MeasureString(text, f);
                        g.DrawString(text, f, b, (30 - size.Width) / 2, (30 - size.Height) / 2);
                    }
                }
            }
            return bmp;
        }

        // Генерируем картинки программно
        internal static Image opti => CreateDummy(Color.DarkGray);
        internal static Image check => CreateDummy(Color.Green, "✓");
        internal static Image down_arrow => CreateDummy(Color.Transparent, "↓");
        internal static Image EVE4GW => CreateDummy(Color.Transparent);
        internal static Image EVE4G => CreateDummy(Color.Transparent);
        internal static Image plus => CreateDummy(Color.Green, "+");
        internal static Image minus => CreateDummy(Color.Red, "-");
        internal static Image loading_image => CreateDummy(Color.Transparent);

        // Остальное оставляем как было
        internal static Stream sub_lo => new MemoryStream();
        internal static Stream not => new MemoryStream();
        internal static Stream reg => new MemoryStream();
        internal static Stream off => new MemoryStream();
        internal static Stream on => new MemoryStream();
        internal static byte[] TildaSans_VF => System.Array.Empty<byte>();
        internal static byte[] proximanova_bold => System.Array.Empty<byte>();
    }
}