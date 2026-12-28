using CHCNetSDK;
using NmeaParser;
using NmeaParser.Messages;
using NModbus;
using SharpDX;
using SharpDX.DirectInput;
using System;
using System.Collections.Generic;
using System.Drawing;             // Podstawowa obsługa Bitmap
using System.Drawing.Imaging;     // Obsługa formatów pikseli (np. Format24bppRgb)
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Sockets;
using System.Reflection;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static CHCNetSDK.CHCNet;
using static CHCNetSDK.PlayCtrl;
using static System.Diagnostics.Debug;
using static System.Net.Mime.MediaTypeNames;

namespace Camera_WPF_HCNetSDK
{
    /// <summary>
    /// Logika interakcji dla klasy MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool state_playing;

        public int CentralCamera_Id = -1;
        public int LeftCamera_Id = -1;
        public int RightCamera_Id = -1;
        public int azymut_buffer_counter = 0;
        public double[] azymut_buffer = new double[16];
        public ushort dataToSend = 0;
        public ushort dataToSend_J = 1;
        public bool stateM1 = true;
        public double azymut_result = 0.0;
        public IntPtr pUserCentral = new IntPtr();
        public IntPtr pUserLeft = new IntPtr();
        public IntPtr pUserRight = new IntPtr();
        public IntPtr pUserThermoVision = new IntPtr();
        public IntPtr pUserCentral_HD = new IntPtr();
        public IntPtr pUserRight_HD = new IntPtr();
        public IntPtr pUserLeft_HD = new IntPtr();
        public IntPtr pUserThermoVision_HD = new IntPtr();

        public int play_handle_Central = 0;
        public int play_handle_Left = 0;
        public int play_handle_Right = 0;
        public int play_handle_ThermoVision = 0;
        public int play_handle_Central_HD = 0;
        public int play_handle_Left_HD = 0;
        public int play_handle_Right_HD = 0;
        public int play_handle_ThermoVision_HD = 0;

        int m_Port_Center_Camera = -1;
        int m_Port_Left_Camera = -1;
        int m_Port_Right_Camera = -1;
        int m_Port_Center_Camera_ThermoVision = -1;
        int m_Port_Center_Camera_HD = -1;
        int m_Port_Left_Camera_HD = -1;
        int m_Port_Right_Camera_HD = -1;
        int m_Port_Center_Camera_ThermoVision_HD = -1;

        private CHCNetSDK.CHCNet.REALDATACALLBACK RealDataCentralCamera; // Przechowuj delegata, by GC go nie usunął
        private CHCNetSDK.CHCNet.REALDATACALLBACK RealDataLeftCamera; // Przechowuj delegata, by GC go nie usunął
        private CHCNetSDK.CHCNet.REALDATACALLBACK RealDataRightCamera; // Przechowuj delegata, by GC go nie usunął
        private CHCNetSDK.CHCNet.REALDATACALLBACK RealDataThermoVision; // Przechowuj delegata, by GC go nie usunął
        private CHCNetSDK.CHCNet.REALDATACALLBACK RealDataCentralCamera_HD; // Przechowuj delegata, by GC go nie usunął
        private CHCNetSDK.CHCNet.REALDATACALLBACK RealDataLeftCamera_HD; // Przechowuj delegata, by GC go nie usunął
        private CHCNetSDK.CHCNet.REALDATACALLBACK RealDataRightCamera_HD; // Przechowuj delegata, by GC go nie usunął
        private CHCNetSDK.CHCNet.REALDATACALLBACK RealDataThermoVision_HD; // Przechowuj delegata, by GC go nie usunął

        private DECCBFUN m_DecCentralCameraCallback; // Przechowuj delegata callbacku dekodowania
        private DECCBFUN m_DecLeftCameraCallback; // Przechowuj delegata callbacku dekodowania
        private DECCBFUN m_DecRightCameraCallback; // Przechowuj delegata callbacku dekodowania
        private DECCBFUN m_DecThermoVisionCallback; // Przechowuj delegata callbacku dekodowania
        private DECCBFUN m_DecCentralCameraCallback_HD; // Przechowuj delegata callbacku dekodowania
        private DECCBFUN m_DecLeftCameraCallback_HD; // Przechowuj delegata callbacku dekodowania
        private DECCBFUN m_DecRightCameraCallback_HD; // Przechowuj delegata callbacku dekodowania
        private DECCBFUN m_DecThermoVisionCallback_HD; // Przechowuj delegata callbacku dekodowania

        //WriteableBitmap CentralCameraWBMP = new WriteableBitmap(704, 576, 96, 96, PixelFormats.Bgr24, null);  // Kamera centralna
        //WriteableBitmap LeftCameraWBMP = new WriteableBitmap(640, 512, 96, 96, PixelFormats.Bgr24, null);  // Kamera Lewa
        //WriteableBitmap RightCameraWBMP = new WriteableBitmap(640, 512, 96, 96, PixelFormats.Bgr24, null);  // Kamera Prawa
        //WriteableBitmap ThermoVisionWBMP = new WriteableBitmap(704, 576, 96, 96, PixelFormats.Bgr24, null);    // Termowizja

        WriteableBitmap CentralCameraWBMP = new WriteableBitmap(704, 576, 96, 96, PixelFormats.Bgr24, null);  // Kamera centralna
        WriteableBitmap LeftCameraWBMP = new WriteableBitmap(640, 512, 96, 96, PixelFormats.Bgr24, null);  // Kamera Lewa
        WriteableBitmap RightCameraWBMP = new WriteableBitmap(640, 512, 96, 96, PixelFormats.Bgr24, null);  // Kamera Prawa
        WriteableBitmap ThermoVisionWBMP = new WriteableBitmap(704, 576, 96, 96, PixelFormats.Bgr24, null);    // Termowizja
        WriteableBitmap CentralCameraWBMP_HD = new WriteableBitmap(1920, 1080, 96, 96, PixelFormats.Bgr24, null);  // Kamera centralna
        WriteableBitmap LeftCameraWBMP_HD = new WriteableBitmap(1920, 1080, 96, 96, PixelFormats.Bgr24, null);  // Kamera Lewa
        WriteableBitmap RightCameraWBMP_HD = new WriteableBitmap(1920, 1080, 96, 96, PixelFormats.Bgr24, null);  // Kamera Prawa
        WriteableBitmap ThermoVisionWBMP_HD = new WriteableBitmap(1280, 720, 96, 96, PixelFormats.Bgr24, null);    // Termowizja

        //bool isCentralCameraWBMP_HD_Big = false;
        //bool isLeftCameraWBMP_HD_Big = false;
        //bool isrightCameraWBMP_HD_Big = false;
        //bool isThermoVisionWBMP_HD_Big = false;

        private byte[] rawBuffer1;
        private byte[] rawBuffer2;
        private byte[] rawBuffer3;
        private byte[] rawBufferThermo;

        private byte[] rawBuffer2_HD;
        private byte[] rawBuffer3_HD;
        private byte[] rawBufferThermo_HD;
        private byte[] rawBufferCentralCamera_HD;

        private DirectInput directInput;
        private Joystick JoystickRight;
        private Joystick JoystickLeft;
        private CancellationTokenSource cts;
        private CancellationTokenSource cts_modbus_1;
        private CancellationTokenSource cts_modbus_2;

        string DVRIPAddressCentralCamera = "192.168.1.64";
        string DVRIPAddressLeftCamera = "192.168.1.65";
        string DVRIPAddressrightCamera = "192.168.1.66";
        Int16  DVRPortNumber = Int16.Parse("8000");
        string MyIPAddress = "192.168.1.150";
        Int16  MyPortNumber = Int16.Parse("13000");
        string DriverIPAddress = "192.168.1.150";
        Int16  DriverPortNumber = Int16.Parse("13001");
        string DVRUserName = "admin";
        string DVRPassword = "1qaz2wsx";

        private const string DeviceIp = "192.168.1.150";
        private const int DevicePort = 13000;
        private CancellationTokenSource cts_2;

        string ModBusIpAdress = "192.168.1.6"; // Adres IP Twojego urządzenia lub 11
        int    ModBusIpPort = 502;                  // Port Modbus TCP
        byte   ModBusSlaveId = 1; // Identyfikator urządzenia (Unit ID)
        ushort adresStartowy = 20200;        // Od którego rejestru zaczynamy odczyt
        ushort iloscRejestrów = 4;       // Ile kolejnych rejestrów chcemy pobrać

        private bool Button_Day_Night_Central_LON = false;
        private bool Button_Day_Night_Left_LON = false;
        private bool Button_Day_Night_Right_LON = false;
        private CancellationTokenSource _cts;

        double nowyKat = 0;

        CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO lpPreviewInfoCentralCamera_HD = new CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO() // Kamera centralna
        {
            hPlayWnd = IntPtr.Zero,
            lChannel = Int16.Parse("1"),
            dwStreamType = 0,   // 0-główny, 1-podstrumień
            dwLinkMode = 0,
            bBlocked = true,
            dwDisplayBufNum = 1,
            byProtoType = 0,
            byPreviewMode = 0
        };

        CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO lpPreviewInfoLeftCamera_HD = new CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO() // Kamera lewa
        {
            hPlayWnd = IntPtr.Zero,
            lChannel = Int16.Parse("1"),
            dwStreamType = 0,   // 0-główny, 1-podstrumień
            dwLinkMode = 0,
            bBlocked = true,
            dwDisplayBufNum = 1,
            byProtoType = 0,
            byPreviewMode = 0
        };

        CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO lpPreviewInfoRightCamera_HD = new CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO() // Kamera prawa
        {
            hPlayWnd = IntPtr.Zero,
            lChannel = Int16.Parse("1"),
            dwStreamType = 0,   // 0-główny, 1-podstrumień
            dwLinkMode = 0,
            bBlocked = true,
            dwDisplayBufNum = 1,
            byProtoType = 0,
            byPreviewMode = 0
        };

        CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO lpPreviewInfoThermoVision_HD = new CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO() // Kamera centralna - termowizja
        {
            hPlayWnd = IntPtr.Zero,
            lChannel = Int16.Parse("2"),
            dwStreamType = 0,   // 0-główny, 1-podstrumień
            dwLinkMode = 1,
            bBlocked = true,
            dwDisplayBufNum = 1,
            byProtoType = 0,
            byPreviewMode = 0
        };

        CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO lpPreviewInfoCentralCamera = new CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO() // Kamera centralna
        {
            hPlayWnd = IntPtr.Zero,
            lChannel = Int16.Parse("1"),
            dwStreamType = 1,   // 0-główny, 1-podstrumień
            dwLinkMode = 0,
            bBlocked = true,
            dwDisplayBufNum = 1,
            byProtoType = 0,
            byPreviewMode = 0
        };

        CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO lpPreviewInfoLeftCamera = new CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO() // Kamera lewa
        {
            hPlayWnd = IntPtr.Zero,
            lChannel = Int16.Parse("1"),
            dwStreamType = 1,   // 0-główny, 1-podstrumień
            dwLinkMode = 0,
            bBlocked = true,
            dwDisplayBufNum = 1,
            byProtoType = 0,
            byPreviewMode = 0
        };

        CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO lpPreviewInfoRightCamera = new CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO() // Kamera prawa
        {
            hPlayWnd = IntPtr.Zero,
            lChannel = Int16.Parse("1"),
            dwStreamType = 1,   // 0-główny, 1-podstrumień
            dwLinkMode = 0,
            bBlocked = true,
            dwDisplayBufNum = 1,
            byProtoType = 0,
            byPreviewMode = 0
        };

        CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO lpPreviewInfoThermoVision = new CHCNetSDK.CHCNet.NET_DVR_PREVIEWINFO() // Kamera centralna - termowizja
        {
            hPlayWnd = IntPtr.Zero,
            lChannel = Int16.Parse("2"),
            dwStreamType = 1,   // 0-główny, 1-podstrumień
            dwLinkMode = 1,
            bBlocked = true,
            dwDisplayBufNum = 1,
            byProtoType = 0,
            byPreviewMode = 0
        };

        public struct NmeaEmsiMessage
        {
            private string NmeaFrame;
            private string Type;
            private float x { get; set; } = 0;
            private float y { get; set; } = 0;
            private float z { get; set; } = 0;
            public NmeaEmsiMessage(string parse_text)
            {
                NmeaFrame = parse_text;
            }

            public float read_x()
            {
                return x;
            }
            public float read_y()
            {
                return y;
            }
            public float read_z()
            {
                return z;
            }
            public string read_type()
            {
                return Type;
            }
            public int pgyr()
            {
                string MessageType = NmeaFrame.Split('*')[0];      // Usunięcie CRC wraz z poprzedzającą gwiazdką '*'
                string[] parts = MessageType.Split(',');            // Podzielenie tekstu względem przecinka ','
                Type = parts[0];

                if (chackCRC(NmeaFrame))
                {
                    if (float.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_x))
                    {
                        x = result_x;
                    }
                    if (float.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_y))
                    {
                        y = result_y;
                    }
                    if (float.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_z))
                    {
                        z = result_z;
                    }
                }
                else
                {
//                    Console.WriteLine($"CRC PGYR ERROR: {NmeaFrame}");
                }
                return 0;
            }
            public int pacc()
            {
                string MessageType = NmeaFrame.Split('*')[0];      // Usunięcie CRC wraz z poprzedzającą gwiazdką '*'
                string[] parts = MessageType.Split(',');            // Podzielenie tekstu względem przecinka ','
                Type = parts[0];

                if (chackCRC(NmeaFrame))
                {
                    if (float.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_x))
                    {
                        x = result_x;
                    }
                    if (float.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_y))
                    {
                        y = result_y;
                    }
                    if (float.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_z))
                    {
                        z = result_z;
                    }
                }
                else
                {
//                    Console.WriteLine($"CRC PACC ERROR: {NmeaFrame}");
                }
                return 0;
            }
            public int pmag()
            {
                string MessageType = NmeaFrame.Split('*')[0];      // Usunięcie CRC wraz z poprzedzającą gwiazdką '*'
                string[] parts = MessageType.Split(',');            // Podzielenie tekstu względem przecinka ','
                Type = parts[0];

                if (chackCRC(NmeaFrame))
                {
                    if (float.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_x))
                    {
                        x = result_x;
                    }
                    if (float.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_y))
                    {
                        y = result_y;
                    }
                    if (float.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out float result_z))
                    {
                        z = result_z;
                    }
                }
                else
                {
                    Console.WriteLine($"CRC PMAG ERROR: {NmeaFrame}");
                }
                return 0;
            }
            private bool chackCRC(string nmeaFrame)
            {
                if(nmeaFrame == null)
                {
                    Console.WriteLine($"CRC ERROR: {nmeaFrame}");
                }

                string[] nmeaSplit = nmeaFrame.Split('*');
                string nmeaFrameToCheck = "";
                string nmeaCRCReadFromFrame = "";

                if(nmeaSplit.Length == 1)
                {
                    nmeaFrameToCheck = nmeaSplit[0];
                    nmeaFrameToCheck = nmeaFrameToCheck.Substring(1, nmeaFrameToCheck.Length - 1);
                }   
                else if (nmeaSplit.Length == 2)
                {
                    nmeaFrameToCheck = nmeaSplit[0];
                    nmeaCRCReadFromFrame = nmeaSplit[1];
                    nmeaFrameToCheck = nmeaFrameToCheck.Substring(1, nmeaFrameToCheck.Length - 1);
                    nmeaCRCReadFromFrame = nmeaCRCReadFromFrame.Substring(0, nmeaCRCReadFromFrame.Length - 2);
                }
                else
                {
                    Console.WriteLine($"CRC ERROR: {nmeaFrame}");
                }   

                int checkSumXOR = 0;

                foreach (char c in nmeaFrameToCheck)
                {
                    checkSumXOR ^= c;               // c jest automatycznie rzutowane na swój kod numeryczny (np. ASCII/UTF-16)
                }
                checkSumXOR = checkSumXOR % 256;    // Ograniczenie do zakresu 0-255

                string checkSumXORCalculated = checkSumXOR.ToString("X2"); //Konwersja liczby na string w formacie hex

                if(checkSumXORCalculated == nmeaCRCReadFromFrame)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        };

        //public delegate void MSGExceptionCallBack(uint dwType, int lUserID, int lHandle, IntPtr pUser);
        //private CHCNetSDK.CHCNet.EXCEPYIONCALLBACK m_ExceptionCB = null;
        public MainWindow()
        {
            InitializeComponent();
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CHCNetSDK.CHCNet.NET_DVR_Init();
            // Uruchomienie po załadowaniu okna
            this.Loaded += (s, e) => StartJoystickService();
            this.Loaded += (s, e) => StartModbusService();
            // Bezpieczne zamknięcie przy wyjściu
            this.Closing += (s, e) => StopJoystickService();
            this.Closing += (s, e) => StopModbusService();

            this.StateChanged += MainWindow_StateChanged;

            CHCNetSDK.CHCNet.NET_DVR_DEVICEINFO_V30 CentralCameraInfo = new CHCNetSDK.CHCNet.NET_DVR_DEVICEINFO_V30();
            CHCNetSDK.CHCNet.NET_DVR_DEVICEINFO_V30 LeftCameraInfo = new CHCNetSDK.CHCNet.NET_DVR_DEVICEINFO_V30();
            CHCNetSDK.CHCNet.NET_DVR_DEVICEINFO_V30 rightCameraInfo = new CHCNetSDK.CHCNet.NET_DVR_DEVICEINFO_V30();

            CentralCamera_Id = CHCNetSDK.CHCNet.NET_DVR_Login_V30(DVRIPAddressCentralCamera, DVRPortNumber, DVRUserName, DVRPassword, ref CentralCameraInfo);
            LeftCamera_Id = CHCNetSDK.CHCNet.NET_DVR_Login_V30(DVRIPAddressLeftCamera, DVRPortNumber, DVRUserName, DVRPassword, ref LeftCameraInfo);
            RightCamera_Id = CHCNetSDK.CHCNet.NET_DVR_Login_V30(DVRIPAddressrightCamera, DVRPortNumber, DVRUserName, DVRPassword, ref rightCameraInfo);

            RealDataCentralCamera = new CHCNetSDK.CHCNet.REALDATACALLBACK(RealDataCentralCameraCallback);
            RealDataLeftCamera = new CHCNetSDK.CHCNet.REALDATACALLBACK(RealDataLeftCameraCallback);
            RealDataRightCamera = new CHCNetSDK.CHCNet.REALDATACALLBACK(RealDataRightCameraCallback);
            RealDataThermoVision = new CHCNetSDK.CHCNet.REALDATACALLBACK(RealDataThermoVisionCallback);

            RealDataCentralCamera_HD = new CHCNetSDK.CHCNet.REALDATACALLBACK(RealDataCentralCameraCallback_HD);
            RealDataLeftCamera_HD = new CHCNetSDK.CHCNet.REALDATACALLBACK(RealDataLeftCameraCallback_HD);
            RealDataRightCamera_HD = new CHCNetSDK.CHCNet.REALDATACALLBACK(RealDataRightCameraCallback_HD);
            RealDataThermoVision_HD = new CHCNetSDK.CHCNet.REALDATACALLBACK(RealDataThermoVisionCallback_HD);

            m_DecCentralCameraCallback = new DECCBFUN(DecCentralCameraCallback);
            m_DecLeftCameraCallback = new DECCBFUN(DecLeftCameraCallback);
            m_DecRightCameraCallback = new DECCBFUN(DecRightCameraCallback);
            m_DecThermoVisionCallback = new DECCBFUN(DecThermoVisionCallback);

            m_DecCentralCameraCallback_HD = new DECCBFUN(DecCentralCameraCallback_HD);
            m_DecLeftCameraCallback_HD = new DECCBFUN(DecLeftCameraCallback_HD);
            m_DecRightCameraCallback_HD = new DECCBFUN(DecRightCameraCallback_HD);
            m_DecThermoVisionCallback_HD = new DECCBFUN(DecThermoVisionCallback_HD);
        }

        private void MainWindow_StateChanged(object sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                // Dodajemy margines równy grubości niewidocznej ramki systemowej
                this.BorderThickness = new System.Windows.Thickness(8);
            }
            else
            {
                this.BorderThickness = new System.Windows.Thickness(0);
            }
        }

        private async void ButtonStart_Click(object sender, RoutedEventArgs e)
        {
            if (state_playing)
            {

                PlayM4_Stop(m_Port_Center_Camera_ThermoVision);
                PlayM4_Stop(m_Port_Center_Camera);
                PlayM4_Stop(m_Port_Left_Camera);
                PlayM4_Stop(m_Port_Right_Camera);
                
                PlayM4_CloseStream(m_Port_Center_Camera_ThermoVision);
                PlayM4_CloseStream(m_Port_Center_Camera);
                PlayM4_CloseStream(m_Port_Left_Camera);
                PlayM4_CloseStream(m_Port_Right_Camera);

                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_ThermoVision);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right);
                
                PlayM4_Stop(m_Port_Center_Camera_HD);
                PlayM4_CloseStream(m_Port_Center_Camera_HD);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central_HD);

                PlayM4_Stop(m_Port_Left_Camera_HD);
                PlayM4_CloseStream(m_Port_Left_Camera_HD);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left_HD);

                PlayM4_Stop(m_Port_Right_Camera_HD);
                PlayM4_CloseStream(m_Port_Right_Camera_HD);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right_HD);

                PlayM4_Stop(m_Port_Center_Camera_ThermoVision_HD);
                PlayM4_CloseStream(m_Port_Center_Camera_ThermoVision_HD);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(m_Port_Center_Camera_ThermoVision_HD);

                MainCamera.Visibility = Visibility.Collapsed;
                CentralCameraSmall.Visibility = Visibility.Collapsed;
                RightCameraSmall.Visibility = Visibility.Collapsed;
                LeftCameraSmall.Visibility = Visibility.Collapsed;

                BigMainCamera.Visibility = Visibility.Hidden;

                state_playing = false;
                ButtonStart.Content = "Start";
                ButtonStart.Background = System.Windows.Media.Brushes.Green;

                cts_2?.Cancel();
            }
            else
            {
                state_playing = true;
                ButtonStart.Content = "Stop";
                ButtonStart.Background = System.Windows.Media.Brushes.Red;
                //Task.Run(() => StartTcpServer());

                if (CentralCamera_Id >= 0)
                {
                    play_handle_ThermoVision = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(CentralCamera_Id, ref lpPreviewInfoThermoVision, RealDataThermoVision, pUserThermoVision);
                    MainCamera.Source = ThermoVisionWBMP;
                    MainCamera.Visibility = Visibility.Visible;
                    await Task.Run(() =>
                    {
                        CameraPresenceControl(CentralCamera_Id, "Kamera Centralna");
                    });
                }
                
                if (CentralCamera_Id >= 0)
                {
                    play_handle_Central = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(CentralCamera_Id, ref lpPreviewInfoCentralCamera, RealDataCentralCamera, pUserCentral);
                    CentralCameraSmall.Source = CentralCameraWBMP;
                    CentralCameraSmall.Visibility = Visibility.Visible;
                }

                if (LeftCamera_Id >= 0)
                {
                    play_handle_Left = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(LeftCamera_Id, ref lpPreviewInfoLeftCamera, RealDataLeftCamera, pUserLeft);
                    LeftCameraSmall.Source = LeftCameraWBMP;
                    LeftCameraSmall.Visibility = Visibility.Visible;
                    await Task.Run(() =>
                    {
                        // Praca w tle
                        CameraPresenceControl(LeftCamera_Id, "Kamera Lewa");
                    });
                    RightCameraSmall.Visibility = Visibility.Visible;
                }
                if (RightCamera_Id >= 0)
                {
                    play_handle_Right = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(RightCamera_Id, ref lpPreviewInfoRightCamera, RealDataRightCamera, pUserRight);
                    RightCameraSmall.Source = RightCameraWBMP;
                    RightCameraSmall.Visibility = Visibility.Visible;
                    await Task.Run(() =>
                    {
                        // Praca w tle
                        CameraPresenceControl(RightCamera_Id, "Kamera Prawa");
                    });
                }

                _cts?.Dispose();
                _cts = new CancellationTokenSource();
                cts_2 = new CancellationTokenSource();
                CancellationToken token = _cts.Token;

                try
                {
                    await ReadDataFromDeviceAsync(DeviceIp, DevicePort, cts_2.Token);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd połączenia Kompas \r\n _ReadDataFromDeviceAsyn_: {ex.Message}");
                }
            }
        }

        // Główna metoda odczytująca dane asynchronicznie
        private async Task ReadDataFromDeviceAsync(string ip, int port, CancellationToken token)
        {
            using (TcpClient client = new TcpClient()) // 
            {
                // 1. Nawiązanie połączenia z urządzeniem
                await client.ConnectAsync(ip, port); // 

                using (NetworkStream stream = client.GetStream()) // 
                {
                    byte[] buffer = new byte[1024];

                    while (!token.IsCancellationRequested)
                    {
                        // Sprawdzamy czy są dostępne dane do odczytu
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, token);

                        if (bytesRead == 0)
                        {
                            // 0 bajtów oznacza, że urządzenie zamknęło połączenie
                            break;
                        }

                        // 2. Konwersja odebranych bajtów na tekst (np. UTF-8 lub ASCII)
                        string receivedText = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        // Analiza ramek NMEA
                        NMEA_Analiza(receivedText);
                    }
                }
            }
        }

        private void NMEA_Analiza(string text)
        {
            string[] PartsWithoutDollar = text.Split(new[] { '$' }, StringSplitOptions.RemoveEmptyEntries);
            string[] parts = Array.ConvertAll(PartsWithoutDollar, item => "$" + item);

            if (text.StartsWith("$"))
            {
                if (parts.Length == 0)
                {
                    Console.WriteLine($"Length = 0");
                }
                else if(parts.Length < 0)
                {
                    Console.WriteLine($"Length < 0");
                }
                else
                {
                    for (int x = 0; x < parts.Length; x++)
                    {
                        if (parts[x].StartsWith("$PGYR"))
                        {
                            NmeaEmsiMessage emsiMessagePGYR = new NmeaEmsiMessage(parts[x]);
                            emsiMessagePGYR.pgyr();
                            string liczba_x = emsiMessagePGYR.read_x().ToString();
                            string liczba_y = emsiMessagePGYR.read_y().ToString();
                            string liczba_z = emsiMessagePGYR.read_z().ToString();
                            const float PI = 3.14159265358979323846f;

                            double azymut = Math.Atan2(double.Parse(liczba_y), double.Parse(liczba_x)) * 180.0 / PI / 1;
                            if (azymut < 0)
                            {
                                azymut += 360.0;
                            }

                            azymut_buffer[azymut_buffer_counter++] = azymut;
                            azymut_buffer_counter &= 0x0;
                            azymut_result = 0.0;

                            for (int i = 0; i < 16; i++)
                            {
                                azymut_result += azymut_buffer[i];
                            }
                            azymut_result /= 16.0;
                            nowyKat = azymut_result;

//                            Console.WriteLine($"{emsiMessagePGYR.read_type()}: X = {liczba_x}, Y = {liczba_y}, Z = {liczba_z}");
//                            Console.WriteLine($"Kąt = {nowyKat}");
                            ObrocObrazek(nowyKat);
                        }
                        if (parts[x].StartsWith("$PACC"))
                        {
                            NmeaEmsiMessage emsiMessagePACC = new NmeaEmsiMessage(parts[x]);
                            emsiMessagePACC.pacc();
                            string liczba_x = emsiMessagePACC.read_x().ToString();
                            string liczba_y = emsiMessagePACC.read_y().ToString();
                            string liczba_z = emsiMessagePACC.read_z().ToString();
//                            Console.WriteLine($"{emsiMessagePACC.read_type()}: X = {liczba_x}, Y = {liczba_y}, Z = {liczba_z}");
                        }
                        if (parts[x].StartsWith("$PMAG"))
                        {
                            NmeaEmsiMessage emsiMessagePMAG = new NmeaEmsiMessage(parts[x]);
                            emsiMessagePMAG.pmag();
                            string liczba_x = emsiMessagePMAG.read_x().ToString();
                            string liczba_y = emsiMessagePMAG.read_y().ToString();
                            string liczba_z = emsiMessagePMAG.read_z().ToString();
//                            Console.WriteLine($"{emsiMessagePMAG.read_type()}: X = {liczba_x}, Y = {liczba_y}, Z = {liczba_z}");
                        }

                        NmeaMessage message = NmeaMessage.Parse(parts[x]);

                        try
                        {
                            if (message is Gga gga)
                            {
                                //double latitude = gga.Latitude;             // np. 48.1173
                                //double longitude = gga.Longitude;           // np. 11.5166
                                //double altitude = gga.Altitude;             // np. 545.4
                                //int satellites = gga.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GGA Latitude:   {gga.Latitude}");
                                //Console.WriteLine($"GGA longitude:  {gga.Longitude}");
                                //Console.WriteLine($"GGA Altitude:   {gga.Altitude}");
                                //Console.WriteLine($"GGA Satellites: {gga.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GGA: {ex.Message}");
                        }

                        try
                        {
                            if (message is Gga gngl)
                            {
                                //double latitude = gngl.Latitude;             // np. 48.1173
                                //double longitude = gngl.Longitude;           // np. 11.5166
                                //double altitude = gngl.Altitude;             // np. 545.4
                                //int satellites = gngl.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GNGL Latitude:   {gngl.Latitude}");
                                //Console.WriteLine($"GNGL longitude:  {gngl.Longitude}");
                                //Console.WriteLine($"GNGL Altitude:   {gngl.Altitude}");
                                //Console.WriteLine($"GNGL Satellites: {gngl.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GNGL: {ex.Message}");
                        }
                        try
                        {
                            if (message is Gga gngsa) // pierwszy razy - do ogarnięcia
                            {
                                //double latitude = gngsa.Latitude;             // np. 48.1173
                                //double longitude = gngsa.Longitude;           // np. 11.5166
                                //double altitude = gngsa.Altitude;             // np. 545.4
                                //int satellites = gngsa.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GNGSA Latitude:   {gngsa.Latitude}");
                                //Console.WriteLine($"GNGSA longitude:  {gngsa.Longitude}");
                                //Console.WriteLine($"GNGSA Altitude:   {gngsa.Altitude}");
                                //Console.WriteLine($"GNGSA Satellites: {gngsa.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GNGSA: {ex.Message}");
                        }
                        try
                        {
                            if (message is Gga gngsa) // drugi raz - do ogarnięcia
                            {
                                //double latitude = gngsa.Latitude;             // np. 48.1173
                                //double longitude = gngsa.Longitude;           // np. 11.5166
                                //double altitude = gngsa.Altitude;             // np. 545.4
                                //int satellites = gngsa.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GNGSA Latitude:   {gngsa.Latitude}");
                                //Console.WriteLine($"GNGSA longitude:  {gngsa.Longitude}");
                                //Console.WriteLine($"GNGSA Altitude:   {gngsa.Altitude}");
                                //Console.WriteLine($"GNGSA Satellites: {gngsa.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GNGSA: {ex.Message}");
                        }
                        try
                        {
                            if (message is Gga gpsv)
                            {
                                //double latitude = gpsv.Latitude;             // np. 48.1173
                                //double longitude = gpsv.Longitude;           // np. 11.5166
                                //double altitude = gpsv.Altitude;             // np. 545.4
                                //int satellites = gpsv.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GPGSV Latitude:   {gpsv.Latitude}");
                                //Console.WriteLine($"GPGSV longitude:  {gpsv.Longitude}");
                                //Console.WriteLine($"GPGSV Altitude:   {gpsv.Altitude}");
                                //Console.WriteLine($"GPGSV Satellites: {gpsv.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GPGSV: {ex.Message}");
                        }
                        try
                        {
                            if (message is Gga bdgsv)
                            {
                                //double latitude = bdgsv.Latitude;             // np. 48.1173
                                //double longitude = bdgsv.Longitude;           // np. 11.5166
                                //double altitude = bdgsv.Altitude;             // np. 545.4
                                //int satellites = bdgsv.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"BDGSV Latitude:   {bdgsv.Latitude}");
                                //Console.WriteLine($"BDGSV longitude:  {bdgsv.Longitude}");
                                //Console.WriteLine($"BDGSV Altitude:   {bdgsv.Altitude}");
                                //Console.WriteLine($"BDGSV Satellites: {bdgsv.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia BDGSV: {ex.Message}");
                        }
                        try
                        {
                            if (message is Gga gnrmc)
                            {
                                //double latitude = gnrmc.Latitude;             // np. 48.1173
                                //double longitude = gnrmc.Longitude;           // np. 11.5166
                                //double altitude = gnrmc.Altitude;             // np. 545.4
                                //int satellites = gnrmc.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GNRMC Latitude:   {gnrmc.Latitude}");
                                //Console.WriteLine($"GNRMC longitude:  {gnrmc.Longitude}");
                                //Console.WriteLine($"GNRMC Altitude:   {gnrmc.Altitude}");
                                //Console.WriteLine($"GNRMC Satellites: {gnrmc.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GNRMC: {ex.Message}");
                        }
                        try
                        {
                            if (message is Gga gnvtg)
                            {
                                //double latitude = gnvtg.Latitude;             // np. 48.1173
                                //double longitude = gnvtg.Longitude;           // np. 11.5166
                                //double altitude = gnvtg.Altitude;             // np. 545.4
                                //int satellites = gnvtg.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GNVTG Latitude:   {gnvtg.Latitude}");
                                //Console.WriteLine($"GNVTG longitude:  {gnvtg.Longitude}");
                                //Console.WriteLine($"GNVTG Altitude:   {gnvtg.Altitude}");
                                //Console.WriteLine($"GNVTG Satellites: {gnvtg.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GNVTG: {ex.Message}");
                        }
                        try
                        {
                            if (message is Gga gnzda)
                            {
                                //double latitude = gnzda.Latitude;             // np. 48.1173
                                //double longitude = gnzda.Longitude;           // np. 11.5166
                                //double altitude = gnzda.Altitude;             // np. 545.4
                                //int satellites = gnzda.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GNZDA Latitude:   {gnzda.Latitude}");
                                //Console.WriteLine($"GNZDA longitude:  {gnzda.Longitude}");
                                //Console.WriteLine($"GNZDA Altitude:   {gnzda.Altitude}");
                                //Console.WriteLine($"GNZDA Satellites: {gnzda.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GNZDA: {ex.Message}");
                        }
                        try
                        {
                            if (message is Gga gptxt)
                            {
                                //double latitude = gptxt.Latitude;             // np. 48.1173
                                //double longitude = gptxt.Longitude;           // np. 11.5166
                                //double altitude = gptxt.Altitude;             // np. 545.4
                                //int satellites = gptxt.NumberOfSatellites;    // np. 8
                                //Console.WriteLine($"GPTXT Latitude:   {gptxt.Latitude}");
                                //Console.WriteLine($"GPTXT longitude:  {gptxt.Longitude}");
                                //Console.WriteLine($"GPTXT Altitude:   {gptxt.Altitude}");
                                //Console.WriteLine($"GPTXT Satellites: {gptxt.NumberOfSatellites}");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Błąd połączenia GPTXT: {ex.Message}");
                        }
                    }
                }
                //Console.WriteLine($"");
            }
            //            Console.WriteLine($"Koniec!!!\r\n");
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        // Zamykanie okna
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            PlayM4_Stop(m_Port_Center_Camera_ThermoVision);
            PlayM4_Stop(m_Port_Center_Camera);
            PlayM4_Stop(m_Port_Left_Camera);
            PlayM4_Stop(m_Port_Right_Camera);
            PlayM4_Stop(m_Port_Center_Camera_ThermoVision_HD);
            PlayM4_Stop(m_Port_Left_Camera_HD);
            PlayM4_Stop(m_Port_Right_Camera_HD);
            PlayM4_Stop(m_Port_Center_Camera_HD);

            PlayM4_CloseStream(m_Port_Center_Camera_ThermoVision);
            PlayM4_CloseStream(m_Port_Center_Camera);
            PlayM4_CloseStream(m_Port_Left_Camera);
            PlayM4_CloseStream(m_Port_Right_Camera);
            PlayM4_CloseStream(m_Port_Center_Camera_ThermoVision_HD);
            PlayM4_CloseStream(m_Port_Left_Camera_HD);
            PlayM4_CloseStream(m_Port_Right_Camera_HD);
            PlayM4_CloseStream(m_Port_Center_Camera_HD);

            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_ThermoVision);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_ThermoVision_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right_HD);

            CHCNetSDK.CHCNet.NET_DVR_Logout(CentralCamera_Id);
            CHCNetSDK.CHCNet.NET_DVR_Logout(LeftCamera_Id);
            CHCNetSDK.CHCNet.NET_DVR_Logout(RightCamera_Id);

            CHCNetSDK.CHCNet.NET_DVR_Cleanup();

            this.Close();
        }

        private void Maximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                // Jeśli okno jest już zmaksymalizowane, przywróć je do normalnego rozmiaru
                this.WindowState = WindowState.Normal;
            }
            else
            {
                // W przeciwnym razie zmaksymalizuj
                this.WindowState = WindowState.Maximized;
            }
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Minimized)
            {
                // Jeśli okno jest już zmaksymalizowane, przywróć je do normalnego rozmiaru
                this.WindowState = WindowState.Normal;
            }
            else
            {
                // W przeciwnym razie zmaksymalizuj
                this.WindowState = WindowState.Minimized;
            }
        }

        private void Image_LeftCameraMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            play_handle_Left_HD = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(LeftCamera_Id, ref lpPreviewInfoLeftCamera_HD, RealDataLeftCamera_HD, pUserLeft_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_ThermoVision);
            BigMainCamera.Source = LeftCameraWBMP_HD;
            LeftCameraSmall.Visibility = Visibility.Collapsed;
            RightCameraSmall.Visibility = Visibility.Collapsed;
            CentralCameraSmall.Visibility = Visibility.Collapsed;
            MainCamera.Visibility = Visibility.Collapsed;
            BigMainCamera.Visibility = Visibility.Visible;
        }
        private void Image_RightCameraMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            play_handle_Right_HD = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(RightCamera_Id, ref lpPreviewInfoRightCamera_HD, RealDataRightCamera_HD, pUserRight_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_ThermoVision);
            BigMainCamera.Source = RightCameraWBMP_HD;
            LeftCameraSmall.Visibility = Visibility.Collapsed;
            RightCameraSmall.Visibility = Visibility.Collapsed;
            CentralCameraSmall.Visibility = Visibility.Collapsed;
            MainCamera.Visibility = Visibility.Collapsed;
            BigMainCamera.Visibility = Visibility.Visible;
        }
        private void Image_CentralCameraMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            play_handle_Central_HD = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(CentralCamera_Id, ref lpPreviewInfoCentralCamera_HD, RealDataCentralCamera_HD, pUserCentral_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_ThermoVision);
            BigMainCamera.Source = CentralCameraWBMP_HD;
            LeftCameraSmall.Visibility = Visibility.Collapsed;
            RightCameraSmall.Visibility = Visibility.Collapsed;
            CentralCameraSmall.Visibility = Visibility.Collapsed;
            MainCamera.Visibility = Visibility.Collapsed;
            BigMainCamera.Visibility = Visibility.Visible;
        }
        private void Image_CentralCameraTermovisionMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            play_handle_ThermoVision_HD = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(CentralCamera_Id, ref lpPreviewInfoThermoVision_HD, RealDataThermoVision_HD, pUserThermoVision_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_ThermoVision);
            BigMainCamera.Source = ThermoVisionWBMP_HD;
            LeftCameraSmall.Visibility = Visibility.Collapsed;
            RightCameraSmall.Visibility = Visibility.Collapsed;
            CentralCameraSmall.Visibility = Visibility.Collapsed;
            MainCamera.Visibility = Visibility.Collapsed;
            BigMainCamera.Visibility = Visibility.Visible;
        }
        private void Image_BigMainCameraMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Rozpoczęcie podglądu
            MainCamera.Source = ThermoVisionWBMP;
            CentralCameraSmall.Source = CentralCameraWBMP;
            RightCameraSmall.Source = RightCameraWBMP;
            LeftCameraSmall.Source = LeftCameraWBMP;

            LeftCameraSmall.Visibility = Visibility.Visible;
            RightCameraSmall.Visibility = Visibility.Visible;
            CentralCameraSmall.Visibility = Visibility.Visible;
            MainCamera.Visibility = Visibility.Visible;

            PlayM4_Stop(m_Port_Center_Camera_HD);
            PlayM4_CloseStream(m_Port_Center_Camera_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central_HD);

            PlayM4_Stop(m_Port_Left_Camera_HD);
            PlayM4_CloseStream(m_Port_Left_Camera_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left_HD);

            PlayM4_Stop(m_Port_Right_Camera_HD);
            PlayM4_CloseStream(m_Port_Right_Camera_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right_HD);

            PlayM4_Stop(m_Port_Center_Camera_ThermoVision_HD);
            PlayM4_CloseStream(m_Port_Center_Camera_ThermoVision_HD);
            CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_ThermoVision_HD);

            play_handle_Right = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(RightCamera_Id, ref lpPreviewInfoRightCamera, RealDataRightCamera, pUserRight);
            play_handle_Left = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(LeftCamera_Id, ref lpPreviewInfoLeftCamera, RealDataLeftCamera, pUserLeft);
            play_handle_Central = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(CentralCamera_Id, ref lpPreviewInfoCentralCamera, RealDataCentralCamera, pUserCentral);
            play_handle_ThermoVision = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(CentralCamera_Id, ref lpPreviewInfoThermoVision, RealDataThermoVision, pUserThermoVision);

            BigMainCamera.Visibility = Visibility.Collapsed;
            BigMainCamera.Source = null;
            state_playing = true;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            HwndSource source = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
            source.AddHook(HwndMessageHook);

            RegisterHidNotification(); // To "budzi" system do wysyłania powiadomień
        }

        private IntPtr HwndMessageHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            const int WM_DEVICECHANGE = 0x0219;
            const int DBT_DEVICEARRIVAL = 0x8000;       // Podłączono urządzenie
            const int DBT_DEVICEREMOVECOMPLETE = 0x8004; // Odłączono urządzenie

            if (msg == WM_DEVICECHANGE)
            {
                System.Diagnostics.Debug.WriteLine("Wykryto zmianę sprzętową! wParam: " + wParam);
                int eventCode = wParam.ToInt32();
                if (eventCode == DBT_DEVICEARRIVAL || eventCode == DBT_DEVICEREMOVECOMPLETE)
                {
                    // System wykrył zmianę w USB - restartujemy usługę joysticka
                    RestartJoystickService();
                }
            }
            return IntPtr.Zero;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct DEV_BROADCAST_DEVICEINTERFACE
        {
            public int dbcc_size;
            public int dbcc_devicetype;
            public int dbcc_reserved;
            public Guid dbcc_classguid;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 255)]
            public string dbcc_name;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]

        static extern IntPtr RegisterDeviceNotification(IntPtr hRecipient, IntPtr NotificationFilter, uint Flags);

        private void RegisterHidNotification()
        {
            Guid hidGuid = new Guid("4d1e55b2-f16f-11cf-88cb-001111000030"); // GUID dla urządzeń HID
            DEV_BROADCAST_DEVICEINTERFACE notificationFilter = new DEV_BROADCAST_DEVICEINTERFACE();
            notificationFilter.dbcc_size = Marshal.SizeOf(notificationFilter);
            notificationFilter.dbcc_devicetype = 0x00000005; // DBT_DEVTYP_DEVICEINTERFACE
            notificationFilter.dbcc_classguid = hidGuid;

            IntPtr buffer = Marshal.AllocHGlobal(notificationFilter.dbcc_size);
            Marshal.StructureToPtr(notificationFilter, buffer, true);

            RegisterDeviceNotification(new WindowInteropHelper(this).Handle, buffer, 0);
        }


        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Używamy bloku using do poprawnego zarządzania połączeniem
                using (TcpClient client = new TcpClient(ModBusIpAdress, ModBusIpPort))
                {
                    var factory = new ModbusFactory();
                    IModbusMaster master = factory.CreateMaster(client);

                    string inputText = TextBoxToSend.Text;
                    if (int.TryParse(inputText, out int resultInt))
                    {
                        ushort[] registersWord = new ushort[1];
                        registersWord[0] = (ushort)resultInt;
                        await master.WriteMultipleRegistersAsync(ModBusSlaveId, 20200, registersWord);
                    }                        
                }
            }
            catch (Exception ex)
            {
                // Obsługa błędów, np. brak połączenia
                Console.WriteLine($"Błąd komunikacji: {ex.Message}");
            }
        }

        private void Day_Night_Click_Central(object sender, RoutedEventArgs e)
        {

            NET_DVR_CAMERAPARAMCFG_EX cameraParams = new NET_DVR_CAMERAPARAMCFG_EX();
            uint dwReturn = 0;
            int nSize = Marshal.SizeOf(cameraParams);
            IntPtr ptrCfg = Marshal.AllocHGlobal(nSize);

            // 1. Pobranie konfiguracji dla danego kanału (np. 1)
            if (NET_DVR_GetDVRConfig(CentralCamera_Id, 3368, 1, ptrCfg, (uint)nSize, ref dwReturn))
            {
                cameraParams = (NET_DVR_CAMERAPARAMCFG_EX)Marshal.PtrToStructure(ptrCfg, typeof(NET_DVR_CAMERAPARAMCFG_EX));

                if (Button_Day_Night_Central_LON == false)
                {
                    cameraParams.struDayNight.byDayNightFilterType = 1;
                    Button_Day_Night_Central_LON = true;
                    Day_Night_Central_Status.Background = System.Windows.Media.Brushes.Gray;
                }
                else
                {
                    cameraParams.struDayNight.byDayNightFilterType = 0;
                    Button_Day_Night_Central_LON = false;
                    Day_Night_Central_Status.Background = System.Windows.Media.Brushes.Yellow;
                }
                Marshal.StructureToPtr(cameraParams, ptrCfg, false);

                // 3. Zapisanie konfiguracji
                if (NET_DVR_SetDVRConfig(CentralCamera_Id, 3369, 1, ptrCfg, (uint)nSize))
                {
                    // Sukces
                }
            }
            Marshal.FreeHGlobal(ptrCfg);
        }

        private void Day_Night_Click_Left(object sender, RoutedEventArgs e)
        {

            NET_DVR_CAMERAPARAMCFG_EX cameraParams = new NET_DVR_CAMERAPARAMCFG_EX();
            uint dwReturn = 0;
            int nSize = Marshal.SizeOf(cameraParams);
            IntPtr ptrCfg = Marshal.AllocHGlobal(nSize);

            // 1. Pobranie konfiguracji dla danego kanału (np. 1)
            if (NET_DVR_GetDVRConfig(LeftCamera_Id, 3368, 1, ptrCfg, (uint)nSize, ref dwReturn))
            {
                cameraParams = (NET_DVR_CAMERAPARAMCFG_EX)Marshal.PtrToStructure(ptrCfg, typeof(NET_DVR_CAMERAPARAMCFG_EX));

                if (Button_Day_Night_Left_LON == false)
                {
                    cameraParams.struDayNight.byDayNightFilterType = 1;
                    Button_Day_Night_Left_LON = true;
                    Day_Night_Left_Status.Background = System.Windows.Media.Brushes.Gray;
                }
                else
                {
                    cameraParams.struDayNight.byDayNightFilterType = 0;
                    Button_Day_Night_Left_LON = false;
                    Day_Night_Left_Status.Background = System.Windows.Media.Brushes.Yellow;
                }
                Marshal.StructureToPtr(cameraParams, ptrCfg, false);

                // 3. Zapisanie konfiguracji
                if (NET_DVR_SetDVRConfig(LeftCamera_Id, 3369, 1, ptrCfg, (uint)nSize))
                {
                    // Sukces
                }
            }
            Marshal.FreeHGlobal(ptrCfg);
        }

        private void Day_Night_Click_Right(object sender, RoutedEventArgs e)
        {

            NET_DVR_CAMERAPARAMCFG_EX cameraParams = new NET_DVR_CAMERAPARAMCFG_EX();
            uint dwReturn = 0;
            int nSize = Marshal.SizeOf(cameraParams);
            IntPtr ptrCfg = Marshal.AllocHGlobal(nSize);

            // 1. Pobranie konfiguracji dla danego kanału (np. 1)
            if (NET_DVR_GetDVRConfig(RightCamera_Id, 3368, 1, ptrCfg, (uint)nSize, ref dwReturn))
            {
                cameraParams = (NET_DVR_CAMERAPARAMCFG_EX)Marshal.PtrToStructure(ptrCfg, typeof(NET_DVR_CAMERAPARAMCFG_EX));

                if (Button_Day_Night_Right_LON == false)
                {
                    cameraParams.struDayNight.byDayNightFilterType = 1;
                    Button_Day_Night_Right_LON = true;
                    Day_Night_Right_Status.Background = System.Windows.Media.Brushes.Gray;
                }
                else
                {
                    cameraParams.struDayNight.byDayNightFilterType = 0;
                    Button_Day_Night_Right_LON = false;
                    Day_Night_Right_Status.Background = System.Windows.Media.Brushes.Yellow;
                }
                Marshal.StructureToPtr(cameraParams, ptrCfg, false);

                // 3. Zapisanie konfiguracji
                if (NET_DVR_SetDVRConfig(RightCamera_Id, 3369, 1, ptrCfg, (uint)nSize))
                {
                    // Sukces
                }
            }
            Marshal.FreeHGlobal(ptrCfg);
        }
        private void ObrocObrazek(double nowyKat)
        {
            DoubleAnimation animacja = new DoubleAnimation
            {
                To = nowyKat,
                Duration = TimeSpan.FromSeconds(0.5), // Czas trwania animacji
                AccelerationRatio = 0.2,             // Płynne przyspieszenie
                DecelerationRatio = 0.2              // Płynne zwolnienie
            };

            kompasObrot.BeginAnimation(RotateTransform.AngleProperty, animacja);
        }
    }

}

