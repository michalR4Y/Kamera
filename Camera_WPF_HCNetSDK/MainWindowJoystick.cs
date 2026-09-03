using SharpDX.DirectInput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Camera_WPF_HCNetSDK
{
    public partial class MainWindow
    {
        private int time = 0;

        private void StartJoystickService()
        {
            try
            {
                directInput = new DirectInput();
                var devices = directInput.GetDevices(DeviceType.Joystick, DeviceEnumerationFlags.AllDevices);

                if ((devices.Count >= 1) && (devices.Count <= 2))
                {
                    if(devices.Count == 1)
                    {
                        JoystickLeft = new Joystick(directInput, devices[0].InstanceGuid);
                        JoystickLeft.Acquire();
                        JoyStatusLeft.Background = Brushes.Green;
                    }
                    else if (devices.Count == 2)
                    {
                        JoystickRight = new Joystick(directInput, devices[1].InstanceGuid);
                        JoystickRight.Acquire();
                        JoystickLeft = new Joystick(directInput, devices[0].InstanceGuid);
                        JoystickLeft.Acquire();
                        JoyStatusRight.Background = Brushes.Green;
                        JoyStatusLeft.Background = Brushes.Green;
                    }

                    cts = new CancellationTokenSource();
                    Task.Run(() => JoystickLoop(cts.Token));
                }
                else
                {
                    JoyStatusRight.Background = Brushes.Orange;
                    JoyStatusLeft.Background = Brushes.Orange;
                }
            }
            catch (Exception)
            {
                JoyStatusRight.Content = "Błąd inicjalizacji.";
                JoyStatusLeft.Content = "Błąd inicjalizacji.";
            }
        }

        private void StopJoystickService()
        {
            cts?.Cancel();
            directInput?.Dispose();
            directInput = null;
            JoystickRight?.Dispose();
            JoystickRight = null;
            JoystickLeft?.Dispose();
            JoystickLeft = null;
        }

        private void JoystickLoop(CancellationToken token)
        {
            JoystickState stateLeft = null;
            JoystickState stateRight = null;
            bool HeartBeat = false;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    // Odpytanie urządzenia
                    if(JoystickLeft != null)
                    {
                        JoystickLeft.Poll();
                        stateLeft = JoystickLeft.GetCurrentState();
                        Dispatcher.Invoke(() => UpdateUILeft(stateLeft));
                    }
                    if (JoystickRight != null)
                    {
                        JoystickRight.Poll();
                        stateRight = JoystickRight.GetCurrentState();
                        Dispatcher.Invoke(() => UpdateUIRight(stateRight));
                    }

                    UpdateSendDataModbusByTCPIP(stateLeft, stateRight);
                    Thread.Sleep(20);
                }
            }
            catch (SharpDX.SharpDXException)
            {
                Console.WriteLine($"JoystickLoop -  Wykryto odłączenie w trakcie pracy.\r\n");
            }
            finally
            {
                try { JoystickLeft?.Unacquire(); } catch { }
                try { JoystickRight?.Unacquire(); } catch { }
            }
        }

        private async void RestartJoystickService()
        {
            // Dajemy systemowi chwilę na zainstalowanie sterownika po włożeniu wtyczki
            await Task.Delay(1000);

            StopJoystickService(); // Zatrzymujemy stary wątek i zwalniamy zasoby
            StartJoystickService(); // Próbujemy zainicjować od nowa
        }

        private void UpdateUIRight(JoystickState state)
        {
            // Aktualizacja pasków postępu

            double joyX = state.X;
            double joyY = state.Y;

            double canvasWidth = MainCanvasRight.ActualWidth;
            double canvasHeight = MainCanvasRight.ActualHeight;

            // Zabezpieczenie przed błędem, gdy Canvas jeszcze się nie wyrenderował
            if (canvasWidth == 0 || canvasHeight == 0) return;

            // Przeliczamy wartości joysticka (0-65535) na piksele Canvasa.
            // Dzielenie przez 65535.0 daje nam pozycję procentową (od 0.0 do 1.0)
            double targetX = (joyX / 65535.0) * canvasWidth;
            double targetY = (joyY / 65535.0) * canvasHeight;

            // Przesuwamy punkt o połowę wielkości krzyżyka, aby celownik był idealnie wyśrodkowany
            double crosshairOffsetX = CrosshairRight.Width / 2.0;
            double crosshairOffsetY = CrosshairRight.Height / 2.0;

            double finalX = targetX - crosshairOffsetX;
            double finalY = targetY - crosshairOffsetY;

            // Ograniczamy ruch krzyżyka, żeby nie uciekał poza krawędzie Canvasa
            finalX = Math.Max(0, Math.Min(canvasWidth - CrosshairRight.Width, finalX));
            finalY = Math.Max(0, Math.Min(canvasHeight - CrosshairRight.Height, finalY));

            // Aktualizacja pozycji na ekranie
            Canvas.SetLeft(CrosshairRight, finalX);
            Canvas.SetTop(CrosshairRight, finalY);

        }

        private void UpdateUILeft(JoystickState state)
        {

            double joyX = state.X;
            double joyY = state.Y;

            double canvasWidth = MainCanvasLeft.ActualWidth;
            double canvasHeight = MainCanvasLeft.ActualHeight;

            // Zabezpieczenie przed błędem, gdy Canvas jeszcze się nie wyrenderował
            if (canvasWidth == 0 || canvasHeight == 0) return;

            // Przeliczamy wartości joysticka (0-65535) na piksele Canvasa.
            // Dzielenie przez 65535.0 daje nam pozycję procentową (od 0.0 do 1.0)
            double targetX = (joyX / 65535.0) * canvasWidth;
            double targetY = (joyY / 65535.0) * canvasHeight;

            // Przesuwamy punkt o połowę wielkości krzyżyka, aby celownik był idealnie wyśrodkowany
            double crosshairOffsetX = CrosshairLeft.Width / 2.0;
            double crosshairOffsetY = CrosshairLeft.Height / 2.0;

            double finalX = targetX - crosshairOffsetX;
            double finalY = targetY - crosshairOffsetY;

            // Ograniczamy ruch krzyżyka, żeby nie uciekał poza krawędzie Canvasa
            finalX = Math.Max(0, Math.Min(canvasWidth - CrosshairLeft.Width, finalX));
            finalY = Math.Max(0, Math.Min(canvasHeight - CrosshairLeft.Height, finalY));

            // Aktualizacja pozycji na ekranie
            Canvas.SetLeft(CrosshairLeft, finalX);
            Canvas.SetTop(CrosshairLeft, finalY);

            //for (int i = 0; i < 16; i++)
            //{
            //    var button = (Button)this.FindName($"TriggerButtonLeft_{i}");
            //    if (button != null)
            //    {
            //        if (state.Buttons[i])
            //        {
            //            button.Foreground = Brushes.Red;
            //            button.Background = Brushes.Red;
            //        }
            //        else
            //        {
            //            button.Foreground = Brushes.Green;
            //            button.Background = Brushes.Green;
            //        }
            //    }
            //}

        }

    }
}
