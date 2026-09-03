using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Camera_WPF_HCNetSDK
{
    public partial class MainWindow
    {
        private void ConvertYV12ToRGB(byte[] pBuf, IntPtr pDest, int width, int height)
        {
            int frameSize = width * height;
            int chromaSize = frameSize >> 2;

            unsafe
            {
                fixed (byte* pSrc = pBuf) // Blokujemy tablicę w pamięci na czas konwersji
                {
                    byte* yPtr = pSrc;
                    byte* vPtr = yPtr + frameSize;
                    byte* uPtr = vPtr + chromaSize;
                    byte* dPtr = (byte*)pDest;

                    // Przetwarzanie równoległe na wielu rdzeniach
                    Parallel.For(0, height, i =>
                    {
                        int yRowOffset = i * width;
                        int uvRowOffset = (i >> 1) * (width >> 1);
                        int destRowOffset = i * width * 3;

                        for (int j = 0; j < width; j++)
                        {
                            int Y = yPtr[yRowOffset + j];
                            int uvIdx = uvRowOffset + (j >> 1);
                            int V = vPtr[uvIdx] - 128;
                            int U = uPtr[uvIdx] - 128;

                            // Szybka konwersja na liczbach całkowitych (Shift zamiast Float)
                            int r = Y + ((V * 1436) >> 10);
                            int g = Y - ((U * 352 + V * 731) >> 10);
                            int b = Y + ((U * 1814) >> 10);

                            int pixelIdx = destRowOffset + (j * 3);

                            // Super szybki Clamp
                            dPtr[pixelIdx] = (byte)(b < 0 ? 0 : (b > 255 ? 255 : b)); // B
                            dPtr[pixelIdx + 1] = (byte)(g < 0 ? 0 : (g > 255 ? 255 : g)); // G
                            dPtr[pixelIdx + 2] = (byte)(r < 0 ? 0 : (r > 255 ? 255 : r)); // R
                        }
                    });
                }
            }
        }

    }
}
