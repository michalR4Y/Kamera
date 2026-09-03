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

namespace Camera_WPF_HCNetSDK
{
    public partial class MainWindow
    {
        private async void CameraPresenceControl(int cameraId, string cameraName)
        {
            while (true)
            {
                await Task.Delay(100); // Sprawdzaj co 100 milisekundę

                CHCNetSDK.CHCNet.NET_DVR_WORKSTATE_V30 struWorkState = new CHCNetSDK.CHCNet.NET_DVR_WORKSTATE_V30();
                int nSize = Marshal.SizeOf(struWorkState);
                IntPtr ptrWorkState = Marshal.AllocHGlobal(nSize);
                Marshal.StructureToPtr(struWorkState, ptrWorkState, false);

                bool result = CHCNetSDK.CHCNet.NET_DVR_GetDVRWorkState_V30(cameraId, ptrWorkState);
                uint errorCode = CHCNetSDK.CHCNet.NET_DVR_GetLastError();

                if (cameraId == RightCamera_Id)
                {
                    if (result)
                    {
                        await Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            RightCameraError.Visibility = Visibility.Hidden;
                        }));
                    }
                    else
                    {
                        await Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            RightCameraError.Visibility = Visibility.Visible;
                        }));
                    }
                }

                if (cameraId == CentralCamera_Id)
                {
                    if (result)
                    {
                        await Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            CentralCameraError.Visibility = Visibility.Hidden;
                        }));
                    }
                    else
                    {
                        await Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            CentralCameraError.Visibility = Visibility.Visible;
                        }));
                    }
                }

                if (cameraId == LeftCamera_Id)
                {
                    if (result)
                    {
                        await Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            LeftCameraError.Visibility = Visibility.Hidden;
                        }));
                    }
                    else
                    {
                        await Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            LeftCameraError.Visibility = Visibility.Visible;
                        }));
                    }
                }
            }
        }

        private bool CheckCameraStatus(int userId)
        {
            // Wywołujemy dowolną prostą funkcję informacyjną
            CHCNetSDK.CHCNet.NET_DVR_TIME time = new CHCNetSDK.CHCNet.NET_DVR_TIME();
            int nSize = Marshal.SizeOf(time);
            IntPtr lpOutBuffer = Marshal.AllocHGlobal(nSize);
            IntPtr lpInBuffer = Marshal.AllocHGlobal(nSize);
            IntPtr lpStatusList = Marshal.AllocHGlobal(nSize);

            // Próba pobrania czasu kamery - jeśli zwróci false, kamera nie odpowiada
            //            bool result = CHCNetSDK.CHCNet.NET_DVR_GetConfig(userId, CHCNetSDK.NET_DVR_GET_TIMECFG, 1, lpOutBuffer, (uint)nSize, ref dwReturn);
            bool result = CHCNetSDK.CHCNet.NET_DVR_GetDeviceConfig(userId, CHCNetSDK.CHCNet.NET_DVR_GET_TIMECFG, 1, lpInBuffer, (uint)nSize, lpStatusList, lpOutBuffer, (uint)nSize);

            Marshal.FreeHGlobal(lpOutBuffer);
            Marshal.FreeHGlobal(lpInBuffer);
            Marshal.FreeHGlobal(lpStatusList);
            return result;
        }

    }
}
