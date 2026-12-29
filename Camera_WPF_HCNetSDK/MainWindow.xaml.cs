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
        private bool state_playing_left;
        private bool state_playing_right;
        private bool state_playing_termovision;

        public int CentralCamera_Id = -1;
        public int LeftCamera_Id = -1;
        public int RightCamera_Id = -1;
        public int azymut_buffer_counter = 0;
        public double[] azymut_buffer = new double[16];
        public ushort dataToSend = 0;
        public ushort dataToSend_J = 1;
        public bool stateM1 = true;
        public double azymut_result = 0.0;
        public IntPtr pUserCentral = new();
        public IntPtr pUserLeft = new();
        public IntPtr pUserRight = new();
        public IntPtr pUserThermoVision = new();
        public IntPtr pUserCentral_HD = new();
        public IntPtr pUserRight_HD = new();
        public IntPtr pUserLeft_HD = new();
        public IntPtr pUserThermoVision_HD = new();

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

        private readonly CHCNetSDK.CHCNet.REALDATACALLBACK RealDataCentralCamera; // Przechowuj delegata, by GC go nie usunął
        private readonly CHCNetSDK.CHCNet.REALDATACALLBACK RealDataLeftCamera; // Przechowuj delegata, by GC go nie usunął
        private readonly CHCNetSDK.CHCNet.REALDATACALLBACK RealDataRightCamera; // Przechowuj delegata, by GC go nie usunął
        private readonly CHCNetSDK.CHCNet.REALDATACALLBACK RealDataThermoVision; // Przechowuj delegata, by GC go nie usunął
        private readonly CHCNetSDK.CHCNet.REALDATACALLBACK RealDataCentralCamera_HD; // Przechowuj delegata, by GC go nie usunął
        private readonly CHCNetSDK.CHCNet.REALDATACALLBACK RealDataLeftCamera_HD; // Przechowuj delegata, by GC go nie usunął
        private readonly CHCNetSDK.CHCNet.REALDATACALLBACK RealDataRightCamera_HD; // Przechowuj delegata, by GC go nie usunął
        private readonly CHCNetSDK.CHCNet.REALDATACALLBACK RealDataThermoVision_HD; // Przechowuj delegata, by GC go nie usunął

        private readonly DECCBFUN m_DecCentralCameraCallback; // Przechowuj delegata callbacku dekodowania
        private readonly DECCBFUN m_DecLeftCameraCallback; // Przechowuj delegata callbacku dekodowania
        private readonly DECCBFUN m_DecRightCameraCallback; // Przechowuj delegata callbacku dekodowania
        private readonly DECCBFUN m_DecThermoVisionCallback; // Przechowuj delegata callbacku dekodowania
        private readonly DECCBFUN m_DecCentralCameraCallback_HD; // Przechowuj delegata callbacku dekodowania
        private readonly DECCBFUN m_DecLeftCameraCallback_HD; // Przechowuj delegata callbacku dekodowania
        private readonly DECCBFUN m_DecRightCameraCallback_HD; // Przechowuj delegata callbacku dekodowania
        private readonly DECCBFUN m_DecThermoVisionCallback_HD; // Przechowuj delegata callbacku dekodowania

        //WriteableBitmap CentralCameraWBMP = new WriteableBitmap(704, 576, 96, 96, PixelFormats.Bgr24, null);  // Kamera centralna
        //WriteableBitmap LeftCameraWBMP = new WriteableBitmap(640, 512, 96, 96, PixelFormats.Bgr24, null);  // Kamera Lewa
        //WriteableBitmap RightCameraWBMP = new WriteableBitmap(640, 512, 96, 96, PixelFormats.Bgr24, null);  // Kamera Prawa
        //WriteableBitmap ThermoVisionWBMP = new WriteableBitmap(704, 576, 96, 96, PixelFormats.Bgr24, null);    // Termowizja

        readonly WriteableBitmap CentralCameraWBMP = new (704, 576, 96, 96, PixelFormats.Bgr24, null);  // Kamera centralna
        readonly WriteableBitmap LeftCameraWBMP = new (640, 512, 96, 96, PixelFormats.Bgr24, null);  // Kamera Lewa
        readonly WriteableBitmap RightCameraWBMP = new (640, 512, 96, 96, PixelFormats.Bgr24, null);  // Kamera Prawa
        readonly WriteableBitmap ThermoVisionWBMP = new (704, 576, 96, 96, PixelFormats.Bgr24, null);    // Termowizja
        readonly WriteableBitmap CentralCameraWBMP_HD = new (1920, 1080, 96, 96, PixelFormats.Bgr24, null);  // Kamera centralna
        readonly WriteableBitmap LeftCameraWBMP_HD = new (1920, 1080, 96, 96, PixelFormats.Bgr24, null);  // Kamera Lewa
        readonly WriteableBitmap RightCameraWBMP_HD = new (1920, 1080, 96, 96, PixelFormats.Bgr24, null);  // Kamera Prawa
        readonly WriteableBitmap ThermoVisionWBMP_HD = new (1280, 720, 96, 96, PixelFormats.Bgr24, null);    // Termowizja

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

        readonly string DVRIPAddressCentralCamera = "192.168.1.64";
        readonly string DVRIPAddressLeftCamera = "192.168.1.65";
        readonly string DVRIPAddressrightCamera = "192.168.1.66";
        readonly Int16 DVRPortNumber = Int16.Parse("8000");
        readonly Int16 MyPortNumber = Int16.Parse("13000");
        readonly string DVRUserName = "admin";
        readonly string DVRPassword = "1qaz2wsx";

        private const string DeviceIp = "192.168.1.150";
        private const int DevicePort = 13000;
        private CancellationTokenSource cts_2;

        readonly string ModBusIpAdress = "192.168.1.6"; // Adres IP Twojego urządzenia lub 11
        readonly int    ModBusIpPort = 502;                  // Port Modbus TCP
        readonly byte   ModBusSlaveId = 1; // Identyfikator urządzenia (Unit ID)
        readonly ushort adresStartowy = 20200;        // Od którego rejestru zaczynamy odczyt
        readonly ushort iloscRejestrów = 4;       // Ile kolejnych rejestrów chcemy pobrać

        private bool Button_Day_Night_Central_LON = false;
        private bool Button_Day_Night_Left_LON = false;
        private bool Button_Day_Night_Right_LON = false;
        private CancellationTokenSource _cts;

        double nowyKat = 0;
        private List<string> linijkiTekstuD20200 = new List<string>();
        private List<string> linijkiTekstuD20202 = new List<string>();
        string ścieżkaPlikuD20200 = "KomendyD20200.txt";
        string ścieżkaPlikuD20202 = "KomendyD20202.txt";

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



            if (File.Exists(ścieżkaPlikuD20200))
            {
                // Odczytuje wszystkie linie i zapisuje je do dynamicznej listy
                linijkiTekstuD20200 = new List<string>(File.ReadAllLines(ścieżkaPlikuD20200));
            }
            if (File.Exists(ścieżkaPlikuD20202))
            {
                // Odczytuje wszystkie linie i zapisuje je do dynamicznej listy
                linijkiTekstuD20202 = new List<string>(File.ReadAllLines(ścieżkaPlikuD20202));
            }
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

        private async void ButtonMainCamera_Click(object sender, RoutedEventArgs e)
        {
            if (state_playing)
            {
                state_playing = false;
                PlayM4_Stop(play_handle_Central_HD);
                PlayM4_CloseStream(play_handle_Central_HD);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Central_HD);
                BigMainCamera.Visibility = Visibility.Hidden;
                ButtonStart.Content = "Połącz Kamery";
                ButtonStart.Background = System.Windows.Media.Brushes.Black;
                ButtonStart.Foreground = System.Windows.Media.Brushes.Aqua;

                cts_2?.Cancel();
            }
            else
            {
                state_playing = true;         
                ButtonStart.Content = "Rozłącz Kamery";
                ButtonStart.Background = System.Windows.Media.Brushes.Aqua;
                ButtonStart.Foreground = System.Windows.Media.Brushes.Black;

                if (CentralCamera_Id >= 0)
                {
                    play_handle_Central = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(CentralCamera_Id, ref lpPreviewInfoCentralCamera_HD, RealDataCentralCamera_HD, pUserCentral_HD);
                    BigMainCamera.Source = CentralCameraWBMP_HD;
                    BigMainCamera.Visibility = Visibility.Visible;
                }

                _cts?.Dispose();
                _cts = new CancellationTokenSource();
                cts_2 = new CancellationTokenSource();
                CancellationToken token = _cts.Token;
            }
        }

        private async void ButtonLeftCamera_Click(object sender, RoutedEventArgs e)
        {
            if (state_playing_left)
            {
                state_playing_left = false;
                PlayM4_Stop(play_handle_Left_HD);
                PlayM4_CloseStream(play_handle_Left_HD);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Left_HD);
                LeftCameraSmall.Visibility = Visibility.Hidden;
                Left_Camera_ON_OFF.Content = "Połącz\nKamerę";
                Left_Camera_ON_OFF.Background = System.Windows.Media.Brushes.Black;
                Left_Camera_ON_OFF.Foreground = System.Windows.Media.Brushes.Aqua;

                cts_2?.Cancel();
            }
            else
            {
                state_playing_left = true;
                Left_Camera_ON_OFF.Content = "Rozłącz\nKamerę";
                Left_Camera_ON_OFF.Background = System.Windows.Media.Brushes.Aqua;
                Left_Camera_ON_OFF.Foreground = System.Windows.Media.Brushes.Black;

                if (CentralCamera_Id >= 0)
                {
                    play_handle_Left_HD = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(LeftCamera_Id, ref lpPreviewInfoLeftCamera_HD, RealDataLeftCamera_HD, pUserLeft_HD);
                    LeftCameraSmall.Source = LeftCameraWBMP_HD;
                    LeftCameraSmall.Visibility = Visibility.Visible;
                }

                _cts?.Dispose();
                _cts = new CancellationTokenSource();
                cts_2 = new CancellationTokenSource();
                CancellationToken token = _cts.Token;
            }
        }

        private async void ButtonRightCamera_Click(object sender, RoutedEventArgs e)
        {
            if (state_playing_right)
            {
                state_playing_right = false;
                PlayM4_Stop(play_handle_Right_HD);
                PlayM4_CloseStream(play_handle_Right_HD);
                CHCNetSDK.CHCNet.NET_DVR_StopRealPlay(play_handle_Right_HD);
                RightCameraSmall.Visibility = Visibility.Hidden;
                Right_Camera_ON_OFF.Content = "Połącz\nKamerę";
                Right_Camera_ON_OFF.Background = System.Windows.Media.Brushes.Black;
                Right_Camera_ON_OFF.Foreground = System.Windows.Media.Brushes.Aqua;

                cts_2?.Cancel();
            }
            else
            {
                state_playing_right = true;
                Right_Camera_ON_OFF.Content = "Rozłącz\nKamerę";
                Right_Camera_ON_OFF.Background = System.Windows.Media.Brushes.Aqua;
                Right_Camera_ON_OFF.Foreground = System.Windows.Media.Brushes.Black;

                if (CentralCamera_Id >= 0)
                {
                    play_handle_Right_HD = CHCNetSDK.CHCNet.NET_DVR_RealPlay_V40(RightCamera_Id, ref lpPreviewInfoRightCamera_HD, RealDataRightCamera_HD, pUserRight_HD);
                    RightCameraSmall.Source = RightCameraWBMP_HD;
                    RightCameraSmall.Visibility = Visibility.Visible;
                }

                _cts?.Dispose();
                _cts = new CancellationTokenSource();
                cts_2 = new CancellationTokenSource();
                CancellationToken token = _cts.Token;
            }
        }
        private void ButtonCentralCameraTermovision(object sender, RoutedEventArgs e)
        {
            if(state_playing_termovision)
            {
                state_playing_termovision = false;
                Termovision_On_Off.Content = "Termowizja\n Wyłączona";
                Termovision_On_Off.Background = System.Windows.Media.Brushes.Black;
                Termovision_On_Off.Foreground = System.Windows.Media.Brushes.Aqua;
            }
            else 
            {
                state_playing_termovision = true;
                Termovision_On_Off.Content = "Termowizja\n Włączona";
                Termovision_On_Off.Background = System.Windows.Media.Brushes.Aqua;
                Termovision_On_Off.Foreground = System.Windows.Media.Brushes.Black;

            }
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


        private async void ButtonStart_Click_Old(object sender, RoutedEventArgs e)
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
                ButtonStart.Content = "Połącz\nKamery";
                ButtonStart.Background = System.Windows.Media.Brushes.Black;
                ButtonStart.Foreground = System.Windows.Media.Brushes.Aqua;

                cts_2?.Cancel();
            }
            else
            {
                state_playing = true;
                ButtonStart.Content = "Rozłącz\nKamery";
                ButtonStart.Background = System.Windows.Media.Brushes.Aqua;
                ButtonStart.Foreground = System.Windows.Media.Brushes.Black;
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


        //private async void SendButton_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        // Używamy bloku using do poprawnego zarządzania połączeniem
        //        using (TcpClient client = new TcpClient(ModBusIpAdress, ModBusIpPort))
        //        {
        //            var factory = new ModbusFactory();
        //            IModbusMaster master = factory.CreateMaster(client);

        //            string inputText = TextBoxToSend.Text;
        //            if (int.TryParse(inputText, out int resultInt))
        //            {
        //                ushort[] registersWord = new ushort[1];
        //                registersWord[0] = (ushort)resultInt;
        //                await master.WriteMultipleRegistersAsync(ModBusSlaveId, 20200, registersWord);
        //            }                        
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Obsługa błędów, np. brak połączenia
        //        Console.WriteLine($"Błąd komunikacji: {ex.Message}");
        //    }
        //}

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
                    Day_Night_Central_Status.Background = System.Windows.Media.Brushes.Aqua;
                    Day_Night_Central_Status.Foreground = System.Windows.Media.Brushes.Black;
                    Day_Night_Central_Status.Content = "Centralna\nKamera\nNoc";
                }
                else
                {
                    cameraParams.struDayNight.byDayNightFilterType = 0;
                    Button_Day_Night_Central_LON = false;
                    Day_Night_Central_Status.Foreground = System.Windows.Media.Brushes.Aqua;
                    Day_Night_Central_Status.Background = System.Windows.Media.Brushes.Black;
                    Day_Night_Central_Status.Content = "Centralna\nKamera\nDzień";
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
        private void Day_Night_Click_Central_2(object sender, RoutedEventArgs e)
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
                    Day_Night_Central_Status.Background = System.Windows.Media.Brushes.Aqua;
                    Day_Night_Central_Status.Foreground = System.Windows.Media.Brushes.Black;
                    Day_Night_Central_Status.Content = "Centralna\nKamera\nNoc";
                }
                else
                {
                    cameraParams.struDayNight.byDayNightFilterType = 0;
                    Button_Day_Night_Central_LON = false;
                    Day_Night_Central_Status.Foreground = System.Windows.Media.Brushes.Aqua;
                    Day_Night_Central_Status.Background = System.Windows.Media.Brushes.Black;
                    Day_Night_Central_Status.Content = "Centralna\nKamera\nDzień";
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
                    Day_Night_Left_Status.Background = System.Windows.Media.Brushes.Aqua;
                    Day_Night_Left_Status.Foreground = System.Windows.Media.Brushes.Black;
                    Day_Night_Left_Status.Content = "Lewa\nKamera\nNoc";
                }
                else
                {
                    cameraParams.struDayNight.byDayNightFilterType = 0;
                    Button_Day_Night_Left_LON = false;
                    Day_Night_Left_Status.Background = System.Windows.Media.Brushes.Black;
                    Day_Night_Left_Status.Foreground = System.Windows.Media.Brushes.Aqua;
                    Day_Night_Left_Status.Content = "Lewa\nKamera\nDzień";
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
                    Day_Night_Right_Status.Background = System.Windows.Media.Brushes.Aqua;
                    Day_Night_Right_Status.Foreground = System.Windows.Media.Brushes.Black;
                    Day_Night_Right_Status.Content = "Prawa\nKamera\nNoc";
                }
                else
                {
                    cameraParams.struDayNight.byDayNightFilterType = 0;
                    Button_Day_Night_Right_LON = false;
                    Day_Night_Right_Status.Foreground = System.Windows.Media.Brushes.Aqua;
                    Day_Night_Right_Status.Background = System.Windows.Media.Brushes.Black;
                    Day_Night_Right_Status.Content = "Prawa\nKamera\nDzień";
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

        private void TextBoxToReadD20200_TextChanged()
        {

        }

        //private void ObrocObrazek(double nowyKat)
        //{
        //    DoubleAnimation animacja = new DoubleAnimation
        //    {
        //        To = nowyKat,
        //        Duration = TimeSpan.FromSeconds(0.5), // Czas trwania animacji
        //        AccelerationRatio = 0.2,             // Płynne przyspieszenie
        //        DecelerationRatio = 0.2              // Płynne zwolnienie
        //    };

        //    kompasObrot.BeginAnimation(RotateTransform.AngleProperty, animacja);
        //}
    }

}

