using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// 把方形底色的 logo 源图裁成圆形透明背景，并导出多尺寸 PNG 与多帧 .ico。
// 用法：生成素材.exe <黑底源图> <白底源图> <输出目录>
internal static class AssetBuilder
{
    private static Bitmap MakeRound(string sourcePath, int size, bool ring)
    {
        using (Image source = Image.FromFile(sourcePath))
        using (Bitmap canvas = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(canvas))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                g.DrawImage(source, new Rectangle(0, 0, size, size));
            }

            float inset = size * 0.02f;
            float diameter = size - inset * 2f;

            using (Bitmap mask = new Bitmap(size, size, PixelFormat.Format32bppArgb))
            {
                using (Graphics mg = Graphics.FromImage(mask))
                {
                    mg.SmoothingMode = SmoothingMode.AntiAlias;
                    mg.Clear(Color.Transparent);
                    using (SolidBrush brush = new SolidBrush(Color.White))
                    {
                        mg.FillEllipse(brush, inset, inset, diameter, diameter);
                    }
                }

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        Color pixel = canvas.GetPixel(x, y);
                        int maskAlpha = mask.GetPixel(x, y).A;
                        if (maskAlpha == 0)
                        {
                            canvas.SetPixel(x, y, Color.FromArgb(0, 0, 0, 0));
                        }
                        else
                        {
                            int alpha = pixel.A * maskAlpha / 255;
                            canvas.SetPixel(x, y, Color.FromArgb(alpha, pixel.R, pixel.G, pixel.B));
                        }
                    }
                }
            }

            if (ring)
            {
                using (Graphics g = Graphics.FromImage(canvas))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (Pen pen = new Pen(Color.FromArgb(70, 128, 128, 128), Math.Max(1f, size / 160f)))
                    {
                        g.DrawEllipse(pen, inset, inset, diameter, diameter);
                    }
                }
            }

            return new Bitmap(canvas);
        }
    }

    private static void WriteIcon(string path, int[] sizes, Bitmap master)
    {
        byte[][] frames = new byte[sizes.Length][];
        for (int i = 0; i < sizes.Length; i++)
        {
            int size = sizes[i];
            using (Bitmap frame = new Bitmap(size, size, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(frame))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.Clear(Color.Transparent);
                    g.DrawImage(master, new Rectangle(0, 0, size, size));
                }
                using (MemoryStream buffer = new MemoryStream())
                {
                    frame.Save(buffer, ImageFormat.Png);
                    frames[i] = buffer.ToArray();
                }
            }
        }

        using (FileStream stream = File.Create(path))
        using (BinaryWriter writer = new BinaryWriter(stream))
        {
            writer.Write((ushort)0);
            writer.Write((ushort)1);
            writer.Write((ushort)sizes.Length);

            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                int size = sizes[i];
                writer.Write((byte)(size >= 256 ? 0 : size));
                writer.Write((byte)(size >= 256 ? 0 : size));
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Write((ushort)1);
                writer.Write((ushort)32);
                writer.Write(frames[i].Length);
                writer.Write(offset);
                offset += frames[i].Length;
            }

            for (int i = 0; i < sizes.Length; i++)
            {
                writer.Write(frames[i]);
            }
        }
    }

    private static int Main(string[] args)
    {
        if (args.Length < 3)
        {
            Console.WriteLine("用法: 生成素材.exe <黑底源图> <白底源图> <输出目录>");
            return 1;
        }

        string darkSource = args[0];
        string lightSource = args[1];
        string outputDirectory = args[2];

        if (!File.Exists(darkSource) || !File.Exists(lightSource))
        {
            Console.WriteLine("源图不存在: " + darkSource + " / " + lightSource);
            return 1;
        }

        Directory.CreateDirectory(outputDirectory);

        foreach (int size in new int[] { 64, 128, 256 })
        {
            using (Bitmap dark = MakeRound(darkSource, size, true))
            {
                dark.Save(Path.Combine(outputDirectory, "logo_dark_" + size + ".png"), ImageFormat.Png);
            }
            using (Bitmap light = MakeRound(lightSource, size, true))
            {
                light.Save(Path.Combine(outputDirectory, "logo_light_" + size + ".png"), ImageFormat.Png);
            }
            Console.WriteLine("已生成 " + size + "x" + size + " 圆形 logo（深色/浅色）");
        }

        using (Bitmap master = MakeRound(darkSource, 256, true))
        {
            WriteIcon(Path.Combine(outputDirectory, "app.ico"),
                new int[] { 16, 24, 32, 48, 64, 128, 256 }, master);
        }
        using (Bitmap master = MakeRound(lightSource, 256, true))
        {
            WriteIcon(Path.Combine(outputDirectory, "day.ico"),
                new int[] { 16, 24, 32, 48, 64, 128, 256 }, master);
        }
        Console.WriteLine("已生成 app.ico 和 day.ico（7 帧）");

        return 0;
    }
}
