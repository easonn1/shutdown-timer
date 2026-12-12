using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

// 纯代码绘制的倒计时时钟图标（不依赖任何外部图片）。
// 用法：生成时钟图标.exe <输出目录>
internal static class ClockIconBuilder
{
    private static Bitmap DrawClock(int size)
    {
        Bitmap canvas = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(canvas))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.Transparent);

            float pad = size * 0.06f;
            float diameter = size - pad * 2f;
            float center = size / 2f;
            float radius = diameter / 2f;

            // 表盘底色：深蓝渐变
            RectangleF face = new RectangleF(pad, pad, diameter, diameter);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                face, Color.FromArgb(255, 52, 96, 214), Color.FromArgb(255, 24, 44, 128),
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillEllipse(brush, face);
            }

            // 外圈描边
            using (Pen ring = new Pen(Color.FromArgb(255, 235, 240, 255), Math.Max(1f, size * 0.035f)))
            {
                g.DrawEllipse(ring, face);
            }

            // 12 个刻度
            for (int i = 0; i < 12; i++)
            {
                double angle = i * Math.PI / 6.0;
                bool major = (i % 3 == 0);
                float outer = radius * 0.82f;
                float inner = major ? radius * 0.66f : radius * 0.74f;
                float x1 = center + (float)(Math.Sin(angle) * inner);
                float y1 = center - (float)(Math.Cos(angle) * inner);
                float x2 = center + (float)(Math.Sin(angle) * outer);
                float y2 = center - (float)(Math.Cos(angle) * outer);
                using (Pen tick = new Pen(Color.FromArgb(255, 255, 255, 255),
                    Math.Max(1f, size * (major ? 0.03f : 0.016f))))
                {
                    tick.StartCap = LineCap.Round;
                    tick.EndCap = LineCap.Round;
                    g.DrawLine(tick, x1, y1, x2, y2);
                }
            }

            // 倒计时扇形（右上角，表示正在消耗的时间）
            using (SolidBrush wedge = new SolidBrush(Color.FromArgb(110, 255, 255, 255)))
            {
                g.FillPie(wedge, new Rectangle((int)pad, (int)pad, (int)diameter, (int)diameter), -90f, 120f);
            }

            // 分针（指向约 2 点方向）
            double minuteAngle = Math.PI / 3.0;
            float minuteLength = radius * 0.52f;
            using (Pen hand = new Pen(Color.FromArgb(255, 255, 255, 255), Math.Max(1.5f, size * 0.045f)))
            {
                hand.StartCap = LineCap.Round;
                hand.EndCap = LineCap.Round;
                g.DrawLine(hand, center, center,
                    center + (float)(Math.Sin(minuteAngle) * minuteLength),
                    center - (float)(Math.Cos(minuteAngle) * minuteLength));
            }

            // 时针（指向约 10 点方向）
            double hourAngle = -Math.PI / 3.0;
            float hourLength = radius * 0.36f;
            using (Pen hand = new Pen(Color.FromArgb(255, 255, 255, 255), Math.Max(1.5f, size * 0.055f)))
            {
                hand.StartCap = LineCap.Round;
                hand.EndCap = LineCap.Round;
                g.DrawLine(hand, center, center,
                    center + (float)(Math.Sin(hourAngle) * hourLength),
                    center - (float)(Math.Cos(hourAngle) * hourLength));
            }

            // 中心轴点
            float hubRadius = Math.Max(1.5f, size * 0.055f);
            using (SolidBrush hub = new SolidBrush(Color.FromArgb(255, 255, 255, 255)))
            {
                g.FillEllipse(hub, center - hubRadius, center - hubRadius, hubRadius * 2f, hubRadius * 2f);
            }
        }
        return canvas;
    }

    private static void WriteIcon(string path, int[] sizes)
    {
        List<byte[]> frames = new List<byte[]>();
        foreach (int size in sizes)
        {
            using (Bitmap frame = DrawClock(size))
            using (MemoryStream buffer = new MemoryStream())
            {
                frame.Save(buffer, ImageFormat.Png);
                frames.Add(buffer.ToArray());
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

            foreach (byte[] frame in frames)
            {
                writer.Write(frame);
            }
        }
    }

    private static int Main(string[] args)
    {
        string outputDirectory = args.Length > 0 ? args[0] : "assets";
        Directory.CreateDirectory(outputDirectory);

        foreach (int size in new int[] { 64, 128, 256 })
        {
            using (Bitmap bitmap = DrawClock(size))
            {
                bitmap.Save(Path.Combine(outputDirectory, "clock_" + size + ".png"), ImageFormat.Png);
            }
            Console.WriteLine("已生成 clock_" + size + ".png");
        }

        WriteIcon(Path.Combine(outputDirectory, "clock.ico"),
            new int[] { 16, 24, 32, 48, 64, 128, 256 });
        Console.WriteLine("已生成 clock.ico（7 帧）");
        return 0;
    }
}
