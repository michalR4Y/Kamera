using CHCNetSDK;
using SharpDX.DirectInput;
using System;
using System.Collections.Generic;
using System.Drawing;             // Podstawowa obsługa Bitmap
using System.Drawing.Imaging;     // Obsługa formatów pikseli (np. Format24bppRgb)
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Runtime.InteropServices; // Do pracy z pamięcią (Marshal, IntPtr)
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static CHCNetSDK.CHCNet;
using static CHCNetSDK.PlayCtrl;
using static System.Diagnostics.Debug;

namespace Camera_WPF_HCNetSDK
{
    public partial class MainWindow
    {
        private void RealDataCentralCameraCallback(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            switch (dwDataType)
            {
                case CHCNetSDK.CHCNet.NET_DVR_SYSHEAD:
                    if (!PlayM4_GetPort(ref m_Port_Center_Camera))
                        return;

                    if (dwBufSize > 0)
                    {
                        if (PlayM4_OpenStream(m_Port_Center_Camera, pBuffer, dwBufSize, 1024 * 1024))
                        {
                            PlayM4_SetDecCallBack(m_Port_Center_Camera, m_DecCentralCameraCallback);

                            try
                            {
                                PlayM4_Play(m_Port_Center_Camera, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Błąd: " + ex.Message);
                            }
                        }
                    }
                    break;

                case CHCNetSDK.CHCNet.NET_DVR_STREAMDATA: // Dane wideo
                    if (m_Port_Center_Camera != -1 && dwBufSize > 0)
                    {
                        try
                        {
                            PlayM4_InputData(m_Port_Center_Camera, pBuffer, dwBufSize);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Błąd: " + ex.Message);
                        }
                    }
                    break;
            }
        }
        private void RealDataLeftCameraCallback(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            switch (dwDataType)
            {
                case CHCNetSDK.CHCNet.NET_DVR_SYSHEAD:
                    if (!PlayM4_GetPort(ref m_Port_Left_Camera))
                        return;

                    if (dwBufSize > 0)
                    {
                        if (PlayM4_OpenStream(m_Port_Left_Camera, pBuffer, dwBufSize, 1024 * 1024))
                        {
                            PlayM4_SetDecCallBack(m_Port_Left_Camera, m_DecLeftCameraCallback);

                            try
                            {
                                PlayM4_Play(m_Port_Left_Camera, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Błąd: " + ex.Message);
                            }
                        }
                    }
                    break;

                case CHCNetSDK.CHCNet.NET_DVR_STREAMDATA: // Dane wideo
                    if (m_Port_Left_Camera != -1 && dwBufSize > 0)
                    {
                        //Console.WriteLine("RealDataCallback2 - STREAMDATA");
                        try
                        {
                            PlayM4_InputData(m_Port_Left_Camera, pBuffer, dwBufSize);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Błąd: " + ex.Message);
                        }
                    }
                    break;
            }
        }
        private void RealDataRightCameraCallback(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            switch (dwDataType)
            {
                case CHCNetSDK.CHCNet.NET_DVR_SYSHEAD:
                    if (!PlayM4_GetPort(ref m_Port_Right_Camera))
                        return;

                    if (dwBufSize > 0)
                    {
                        if (PlayM4_OpenStream(m_Port_Right_Camera, pBuffer, dwBufSize, 1024 * 1024))
                        {
                            PlayM4_SetDecCallBack(m_Port_Right_Camera, m_DecRightCameraCallback);

                            try
                            {
                                PlayM4_Play(m_Port_Right_Camera, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Błąd: " + ex.Message);
                            }
                        }
                    }
                    break;

                case CHCNetSDK.CHCNet.NET_DVR_STREAMDATA: // Dane wideo
                    if (m_Port_Right_Camera != -1 && dwBufSize > 0)
                    {
                        //Console.WriteLine("RealDataCallback3 - STREAMDATA");
                        try
                        {
                            PlayM4_InputData(m_Port_Right_Camera, pBuffer, dwBufSize);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Błąd: " + ex.Message);
                        }
                    }
                    break;
            }
        }
        private void RealDataThermoVisionCallback(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            switch (dwDataType)
            {
                case CHCNetSDK.CHCNet.NET_DVR_SYSHEAD:
                    if (!PlayM4_GetPort(ref m_Port_Center_Camera_ThermoVision)) return;

                    if (dwBufSize > 0)
                    {
                        if (PlayM4_OpenStream(m_Port_Center_Camera_ThermoVision, pBuffer, dwBufSize, 1024 * 1024))
                        {
                            PlayM4_SetDecCallBack(m_Port_Center_Camera_ThermoVision, m_DecThermoVisionCallback);

                            try
                            {
                                PlayM4_Play(m_Port_Center_Camera_ThermoVision, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Błąd: " + ex.Message);
                            }
                        }
                    }
                    break;

                case CHCNetSDK.CHCNet.NET_DVR_STREAMDATA: // Dane wideo
                    if (m_Port_Center_Camera_ThermoVision != -1 && dwBufSize > 0)
                    {
                        //Console.WriteLine("RealDataCallbackThermoVision - STREAMDATA");
                        try
                        {
                            PlayM4_InputData(m_Port_Center_Camera_ThermoVision, pBuffer, dwBufSize);
                            //Console.WriteLine("RealDataCallbackThermoVision - PlayM4_InputData");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Błąd: " + ex.Message);
                        }
                    }
                    break;
            }
        }

        private void DecCentralCameraCallback(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nUser, int nReserved2)
        {
            if (m_Port_Center_Camera == -1 || nSize <= 0 || pBuf == IntPtr.Zero)
                return;

            int width = pFrameInfo.nWidth;
            int height = pFrameInfo.nHeight;
            int expectedRgbSize = width * height * 3;

            if (rawBuffer1 == null || rawBuffer1.Length != nSize)
            {
                rawBuffer1 = new byte[nSize];
            }

            Marshal.Copy(pBuf, rawBuffer1, 0, nSize);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!state_playing || CentralCameraWBMP == null)
                    return;

                try
                {
                    CentralCameraWBMP.Lock();
                    ConvertYV12ToRGB(rawBuffer1, CentralCameraWBMP.BackBuffer, width, height);
                    CentralCameraWBMP.AddDirtyRect(new Int32Rect(0, 0, width, height));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd: " + ex.Message);
                }
                finally
                {
                    CentralCameraWBMP.Unlock();
                }
            }));
        }
        private void DecLeftCameraCallback(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nUser, int nReserved2)
        {
            if (m_Port_Left_Camera == -1 || nSize <= 0 || pBuf == IntPtr.Zero)
                return;

            int width = pFrameInfo.nWidth;
            int height = pFrameInfo.nHeight;
            int expectedRgbSize = width * height * 3;

            if (rawBuffer2 == null || rawBuffer2.Length != nSize)
            {
                rawBuffer2 = new byte[nSize];
            }

            Marshal.Copy(pBuf, rawBuffer2, 0, nSize);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!state_playing_left || LeftCameraWBMP == null)
                    return;

                try
                {
                    LeftCameraWBMP.Lock();

                    // Kopiujemy już gotowe dane RGB do naszej bitmapy WPF
                    ConvertYV12ToRGB(rawBuffer2, LeftCameraWBMP.BackBuffer, width, height);
                    LeftCameraWBMP.AddDirtyRect(new Int32Rect(0, 0, width, height));
                    //Console.WriteLine("DecCallback2");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd: " + ex.Message);
                }
                finally
                {
                    LeftCameraWBMP.Unlock();
                }
            }));
        }
        private void DecRightCameraCallback(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nUser, int nReserved2)
        {
            if (m_Port_Right_Camera == -1 || nSize <= 0 || pBuf == IntPtr.Zero)
                return;

            int width = pFrameInfo.nWidth;
            int height = pFrameInfo.nHeight;
            int expectedRgbSize = width * height * 3;

            if (rawBuffer3 == null || rawBuffer3.Length != nSize)
            {
                rawBuffer3 = new byte[nSize];
            }

            Marshal.Copy(pBuf, rawBuffer3, 0, nSize);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!state_playing_right || RightCameraWBMP == null)
                    return;

                try
                {
                    RightCameraWBMP.Lock();

                    // Kopiujemy już gotowe dane RGB do naszej bitmapy WPF
                    ConvertYV12ToRGB(rawBuffer3, RightCameraWBMP.BackBuffer, width, height);
                    RightCameraWBMP.AddDirtyRect(new Int32Rect(0, 0, width, height));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd: " + ex.Message);
                }
                finally
                {
                    RightCameraWBMP.Unlock();
                }
            }));
        }
        private void DecThermoVisionCallback(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nUser, int nReserved2)
        {
            if (m_Port_Center_Camera_ThermoVision == -1 || nSize <= 0 || pBuf == IntPtr.Zero)
            {
                Console.WriteLine("DecCallbackTV Begin");
                return;
            }

            int width = pFrameInfo.nWidth;
            int height = pFrameInfo.nHeight;
            int expectedRgbSize = width * height * 3;

            if (rawBufferThermo == null || rawBufferThermo.Length != nSize)
            {
                rawBufferThermo = new byte[nSize];
            }

            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!state_playing || ThermoVisionWBMP == null)
                {
                    Console.WriteLine("DecCallbackTV Return");
                    return;
                }

                try
                {
                    ThermoVisionWBMP.Lock();
                    Marshal.Copy(pBuf, rawBufferThermo, 0, nSize);
                    // Kopiujemy już gotowe dane RGB do naszej bitmapy WPF
                    ConvertYV12ToRGB(rawBufferThermo, ThermoVisionWBMP.BackBuffer, width, height);
                    ThermoVisionWBMP.AddDirtyRect(new Int32Rect(0, 0, width, height));
                    //Console.WriteLine("DecCallbackTV");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd: " + ex.Message);
                }
                finally
                {
                    //Console.WriteLine("DecCallbackTV Unlock");
                    ThermoVisionWBMP.Unlock();
                }
            }));
        }

        private void RealDataCentralCameraCallback_HD(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            switch (dwDataType)
            {
                case CHCNetSDK.CHCNet.NET_DVR_SYSHEAD:
                    if (!PlayM4_GetPort(ref m_Port_Center_Camera_HD))
                        return;

                    if (dwBufSize > 0)
                    {
                        if (PlayM4_OpenStream(m_Port_Center_Camera_HD, pBuffer, dwBufSize, 1024 * 1024))
                        {
                            PlayM4_SetDecCallBack(m_Port_Center_Camera_HD, m_DecCentralCameraCallback_HD);

                            try
                            {
                                PlayM4_Play(m_Port_Center_Camera_HD, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Błąd: " + ex.Message);
                            }
                        }
                    }
                    break;

                case CHCNetSDK.CHCNet.NET_DVR_STREAMDATA: // Dane wideo
                    if (m_Port_Center_Camera_HD != -1 && dwBufSize > 0)
                    {
                        try
                        {
                            PlayM4_InputData(m_Port_Center_Camera_HD, pBuffer, dwBufSize);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Błąd: " + ex.Message);
                        }
                    }
                    break;
            }
        }
        private void DecCentralCameraCallback_HD(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nUser, int nReserved2)
        {
            if (m_Port_Center_Camera_HD == -1 || nSize <= 0 || pBuf == IntPtr.Zero)
                return;

            int width = pFrameInfo.nWidth;
            int height = pFrameInfo.nHeight;
            int expectedRgbSize = width * height * 3;

            if (rawBufferCentralCamera_HD == null || rawBufferCentralCamera_HD.Length != nSize)
            {
                rawBufferCentralCamera_HD = new byte[nSize];
            }

            Marshal.Copy(pBuf, rawBufferCentralCamera_HD, 0, nSize);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                    if (!state_playing || CentralCameraWBMP_HD == null)
                        return;

                try
                {
                    CentralCameraWBMP_HD.Lock();
                    ConvertYV12ToRGB(rawBufferCentralCamera_HD, CentralCameraWBMP_HD.BackBuffer, width, height);
                    CentralCameraWBMP_HD.AddDirtyRect(new Int32Rect(0, 0, width, height));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd: " + ex.Message);
                }
                finally
                {
                    CentralCameraWBMP_HD.Unlock();
                }
            }));
        }

        private void RealDataLeftCameraCallback_HD(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            switch (dwDataType)
            {
                case CHCNetSDK.CHCNet.NET_DVR_SYSHEAD:
                    if (!PlayM4_GetPort(ref m_Port_Left_Camera_HD))
                        return;

                    if (dwBufSize > 0)
                    {
                        if (PlayM4_OpenStream(m_Port_Left_Camera_HD, pBuffer, dwBufSize, 1024 * 1024))
                        {
                            PlayM4_SetDecCallBack(m_Port_Left_Camera_HD, m_DecLeftCameraCallback_HD);

                            try
                            {
                                PlayM4_Play(m_Port_Left_Camera_HD, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Błąd: " + ex.Message);
                            }
                        }
                    }
                    break;

                case CHCNetSDK.CHCNet.NET_DVR_STREAMDATA: // Dane wideo
                    if (m_Port_Left_Camera_HD != -1 && dwBufSize > 0)
                    {
                        //Console.WriteLine("RealDataCallback2 - STREAMDATA");
                        try
                        {
                            PlayM4_InputData(m_Port_Left_Camera_HD, pBuffer, dwBufSize);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Błąd: " + ex.Message);
                        }
                    }
                    break;
            }
        }
        private void RealDataRightCameraCallback_HD(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            switch (dwDataType)
            {
                case CHCNetSDK.CHCNet.NET_DVR_SYSHEAD:
                    if (!PlayM4_GetPort(ref m_Port_Right_Camera_HD))
                        return;

                    if (dwBufSize > 0)
                    {
                        if (PlayM4_OpenStream(m_Port_Right_Camera_HD, pBuffer, dwBufSize, 1024 * 1024))
                        {
                            PlayM4_SetDecCallBack(m_Port_Right_Camera_HD, m_DecRightCameraCallback_HD);

                            try
                            {
                                PlayM4_Play(m_Port_Right_Camera_HD, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Błąd: " + ex.Message);
                            }
                        }
                    }
                    break;

                case CHCNetSDK.CHCNet.NET_DVR_STREAMDATA: // Dane wideo
                    if (m_Port_Right_Camera_HD != -1 && dwBufSize > 0)
                    {
                        //Console.WriteLine("RealDataCallback3 - STREAMDATA");
                        try
                        {
                            PlayM4_InputData(m_Port_Right_Camera_HD, pBuffer, dwBufSize);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Błąd: " + ex.Message);
                        }
                    }
                    break;
            }
        }
        private void RealDataThermoVisionCallback_HD(int lRealHandle, uint dwDataType, IntPtr pBuffer, uint dwBufSize, IntPtr pUser)
        {
            switch (dwDataType)
            {
                case CHCNetSDK.CHCNet.NET_DVR_SYSHEAD:
                    if (!PlayM4_GetPort(ref m_Port_Center_Camera_ThermoVision_HD)) return;

                    if (dwBufSize > 0)
                    {
                        if (PlayM4_OpenStream(m_Port_Center_Camera_ThermoVision_HD, pBuffer, dwBufSize, 1024 * 1024))
                        {
                            PlayM4_SetDecCallBack(m_Port_Center_Camera_ThermoVision_HD, m_DecThermoVisionCallback_HD);

                            try
                            {
                                PlayM4_Play(m_Port_Center_Camera_ThermoVision_HD, IntPtr.Zero);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Błąd: " + ex.Message);
                            }
                        }
                    }
                    break;

                case CHCNetSDK.CHCNet.NET_DVR_STREAMDATA: // Dane wideo
                    if (m_Port_Center_Camera_ThermoVision_HD != -1 && dwBufSize > 0)
                    {
                        //Console.WriteLine("RealDataCallbackThermoVision - STREAMDATA");
                        try
                        {
                            PlayM4_InputData(m_Port_Center_Camera_ThermoVision_HD, pBuffer, dwBufSize);
                            //Console.WriteLine("RealDataCallbackThermoVision - PlayM4_InputData");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Błąd: " + ex.Message);
                        }
                    }
                    break;
            }
        }

        private void DecLeftCameraCallback_HD(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nUser, int nReserved2)
        {
            if (m_Port_Left_Camera_HD == -1 || nSize <= 0 || pBuf == IntPtr.Zero)
                return;

            int width = pFrameInfo.nWidth;
            int height = pFrameInfo.nHeight;
            int expectedRgbSize = width * height * 3;

            if (rawBuffer2_HD == null || rawBuffer2_HD.Length != nSize)
            {
                rawBuffer2_HD = new byte[nSize];
            }

            Marshal.Copy(pBuf, rawBuffer2_HD, 0, nSize);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!state_playing_left || LeftCameraWBMP_HD == null)
                    return;

                try
                {
                    LeftCameraWBMP_HD.Lock();
                    // Kopiujemy już gotowe dane RGB do naszej bitmapy WPF
                    ConvertYV12ToRGB(rawBuffer2_HD, LeftCameraWBMP_HD.BackBuffer, width, height);
                    LeftCameraWBMP_HD.AddDirtyRect(new Int32Rect(0, 0, width, height));
                    //Console.WriteLine("DecCallback2");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd: " + ex.Message);
                }
                finally
                {
                    LeftCameraWBMP_HD.Unlock();
                }
            }));
        }
        private void DecRightCameraCallback_HD(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nUser, int nReserved2)
        {
            if (m_Port_Right_Camera_HD == -1 || nSize <= 0 || pBuf == IntPtr.Zero)
                return;

            int width = pFrameInfo.nWidth;
            int height = pFrameInfo.nHeight;
            int expectedRgbSize = width * height * 3;

            if (rawBuffer3_HD == null || rawBuffer3_HD.Length != nSize)
            {
                rawBuffer3_HD = new byte[nSize];
            }

            Marshal.Copy(pBuf, rawBuffer3_HD, 0, nSize);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!state_playing_right || RightCameraWBMP_HD == null)
                    return;

                try
                {
                    RightCameraWBMP_HD.Lock();
                    // Kopiujemy już gotowe dane RGB do naszej bitmapy WPF
                    ConvertYV12ToRGB(rawBuffer3_HD, RightCameraWBMP_HD.BackBuffer, width, height);
                    RightCameraWBMP_HD.AddDirtyRect(new Int32Rect(0, 0, width, height));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd: " + ex.Message);
                }
                finally
                {
                    RightCameraWBMP_HD.Unlock();
                }
            }));
        }
        private void DecThermoVisionCallback_HD(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nUser, int nReserved2)
        {
            if (m_Port_Center_Camera_ThermoVision_HD == -1 || nSize <= 0 || pBuf == IntPtr.Zero)
            {
                Console.WriteLine("DecCallbackTV Begin");
                return;
            }

            int width = pFrameInfo.nWidth;
            int height = pFrameInfo.nHeight;
            int expectedRgbSize = width * height * 3;

            if (rawBufferThermo_HD == null || rawBufferThermo_HD.Length != nSize)
            {
                rawBufferThermo_HD = new byte[nSize];
            }

            Marshal.Copy(pBuf, rawBufferThermo_HD, 0, nSize);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!state_playing || ThermoVisionWBMP_HD == null)
                {
                    Console.WriteLine("DecCallbackTV Return");
                    return;
                }

                try
                {
                    ThermoVisionWBMP_HD.Lock();
                    // Kopiujemy już gotowe dane RGB do naszej bitmapy WPF
                    ConvertYV12ToRGB(rawBufferThermo_HD, ThermoVisionWBMP_HD.BackBuffer, width, height);
                    ThermoVisionWBMP_HD.AddDirtyRect(new Int32Rect(0, 0, width, height));
                    //Console.WriteLine("DecCallbackTV");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Błąd: " + ex.Message);
                }
                finally
                {
                    //Console.WriteLine("DecCallbackTV Unlock");
                    ThermoVisionWBMP_HD.Unlock();
                }
            }));
        }
    }
}
