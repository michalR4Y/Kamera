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
                        //JoyStatusLeft.Background = Brushes.Green;
                    }
                    else if (devices.Count == 2)
                    {
                        JoystickRight = new Joystick(directInput, devices[1].InstanceGuid);
                        JoystickRight.Acquire();
                        JoystickLeft = new Joystick(directInput, devices[0].InstanceGuid);
                        JoystickLeft.Acquire();
                        //JoyStatusRight.Background = Brushes.Green;
                        //JoyStatusLeft.Background = Brushes.Green;
                    }

                    cts = new CancellationTokenSource();
                    Task.Run(() => JoystickLoop(cts.Token));
                }
                else
                {
                    //JoyStatusRight.Background = Brushes.Orange;
                    //JoyStatusLeft.Background = Brushes.Orange;
                }
            }
            catch (Exception)
            {
                //JoyStatusRight.Content = "Błąd inicjalizacji.";
                //JoyStatusLeft.Content = "Błąd inicjalizacji.";
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] JoystickLoop - Błąd inicjalizacji.\r\n");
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
                        //Dispatcher.Invoke(() => UpdateButtonLeft(stateLeft));
                    }
                    if (JoystickRight != null)
                    {
                        JoystickRight.Poll();
                        stateRight = JoystickRight.GetCurrentState();
                        Dispatcher.Invoke(() => UpdateUIRight(stateRight));
                        //Dispatcher.Invoke(() => UpdateButtonRight(stateRight));
                    }

                    UpdateSendDataModbusByTCPIP(stateLeft, stateRight);
                    Thread.Sleep(20);
                }
            }
            catch (SharpDX.SharpDXException)
            {
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] JoystickLoop -  Wykryto odłączenie w trakcie pracy.\r\n");
            }
            finally
            {
                try { JoystickLeft?.Unacquire(); } catch { Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] JoystickLoop Left - Błąd inicjalizacji.\r\n"); }
                try { JoystickRight?.Unacquire(); } catch { Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] JoystickLoop Right - Błąd inicjalizacji.\r\n"); }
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
        }

        private void UpdateButtonLeft(JoystickState state)
        {
            //PrzyciskSterownik_1_1.Background = (state.Buttons[7] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_1_2.Background = (state.Buttons[9] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_1_3.Background = (state.Buttons[4] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_1_4.Background = (state.Buttons[5] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_1_5.Background = (state.Buttons[6] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
        }
        private void UpdateButtonRight(JoystickState state)
        {
            //PrzyciskSterownik_2_1.Background = System.Windows.Media.Brushes.Green;
            //if (state.Buttons[8])
            //{
            //    PrzyciskSterownik_2_1.Background = System.Windows.Media.Brushes.Fuchsia;
            //}
            //else if (state.Buttons[7])
            //{
            //    PrzyciskSterownik_2_1.Background = System.Windows.Media.Brushes.Blue;
            //}

            //PrzyciskSterownik_2_5.Background = System.Windows.Media.Brushes.Green;
            //if (state.Buttons[13])
            //{
            //    PrzyciskSterownik_2_5.Background = System.Windows.Media.Brushes.Fuchsia;
            //}
            //else if (state.Buttons[14])
            //{
            //    PrzyciskSterownik_2_5.Background = System.Windows.Media.Brushes.Blue;
            //}

            //PrzyciskSterownik_3_1.Background = (state.Buttons[9] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_3_2.Background = (state.Buttons[4] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_3_3.Background = (state.Buttons[5] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_3_4.Background = (state.Buttons[6] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_3_5.Background = (state.Buttons[15] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
            //PrzyciskSterownik_3_6.Background = (state.Buttons[12] ? System.Windows.Media.Brushes.Fuchsia : System.Windows.Media.Brushes.Green);
        }
    }
}
