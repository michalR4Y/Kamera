using SharpDX.DirectInput;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Media3D;

namespace Camera_WPF_HCNetSDK
{
    public partial class MainWindow
    {
        public ushort[] dataToSendMB = new ushort[12];
        
        private void UpdateSendDataModbusByTCPIP(JoystickState stateLeft, JoystickState stateRight)
        {
            // Wysyłanie danych joysticka lewego
            Array.Clear(dataToSendMB, 0, dataToSendMB.Length);
            if (stateRight != null)
            {
                dataToSendMB[0] = (ushort)(stateRight.X);
                dataToSendMB[1] = (ushort)(stateRight.Y);
                dataToSendMB[2] = (ushort)(stateRight.RotationZ);
                dataToSendMB[3] = (ushort)(stateRight.Sliders[0]);

                dataToSendMB[4] = stateRight.PointOfViewControllers[0] switch
                {
                    0 => dataToSendMB[4] |= (1),
                    4500 => dataToSendMB[4] |= (1 << 1), // góra - prawo
                    9000 => dataToSendMB[4] |= (1 << 2), // prawo
                    13500 => dataToSendMB[4] |= (1 << 3), // dół - prawo
                    18000 => dataToSendMB[4] |= (1 << 4), // dół
                    22500 => dataToSendMB[4] |= (1 << 5), // dół - lewo
                    27000 => dataToSendMB[4] |= (1 << 6), // lewo
                    31500 => dataToSendMB[4] |= (1 << 7), // góra - lewo
                    _ => dataToSendMB[4] = 0 // nie wciśnięto żadnego przycisku
                };

                //switch (stateRight.PointOfViewControllers[0])
                //{
                //    case (0):
                //        dataToSendMB[4] |= (1); // góra
                //        break;
                //    case (4500):
                //        dataToSendMB[4] |= (1 << 1); // góra - prawo
                //        break;
                //    case (9000):
                //        dataToSendMB[4] |= (1 << 2); // prawo
                //        break;
                //    case (13500):
                //        dataToSendMB[4] |= (1 << 3); // dół - prawo
                //        break;
                //    case (18000):
                //        dataToSendMB[4] |= (1 << 4); // dół
                //        break;
                //    case (22500):
                //        dataToSendMB[4] |= (1 << 5); // dół - lewo
                //        break;
                //    case (27000):
                //        dataToSendMB[4] |= (1 << 6); // lewo
                //        break;
                //    case (31500):
                //        dataToSendMB[4] |= (1 << 7); // góra - lewo
                //        break;
                //    default:
                //        dataToSendMB[4] = 0; // nie wciśnięto żadnego przycisku
                //        break;
                //}

                dataToSendMB[4] |= (ushort)((stateRight.Buttons[0] ? 1 : 0) << 8);
                dataToSendMB[4] |= (ushort)((stateRight.Buttons[1] ? 1 : 0) << 9);
                dataToSendMB[4] |= (ushort)((stateRight.Buttons[2] ? 1 : 0) << 10);
                dataToSendMB[4] |= (ushort)((stateRight.Buttons[3] ? 1 : 0) << 11);

                dataToSendMB[5] |= (ushort)((stateRight.Buttons[4] ? 1 : 0) << 0);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[5] ? 1 : 0) << 1);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[6] ? 1 : 0) << 2);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[7] ? 1 : 0) << 3);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[8] ? 1 : 0) << 4);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[9] ? 1 : 0) << 5);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[10] ? 1 : 0) << 6);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[11] ? 1 : 0) << 7);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[12] ? 1 : 0) << 8);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[13] ? 1 : 0) << 9);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[14] ? 1 : 0) << 10);
                dataToSendMB[5] |= (ushort)((stateRight.Buttons[15] ? 1 : 0) << 11);
            }

            // Wysyłanie danych joysticka lewego
            if (stateLeft != null)
            {
                dataToSendMB[6] = (ushort)(stateLeft.X);
                dataToSendMB[7] = (ushort)(stateLeft.Y);
                dataToSendMB[8] = (ushort)(stateLeft.RotationZ);
                dataToSendMB[9] = (ushort)(stateLeft.Sliders[0]);

                switch (stateLeft.PointOfViewControllers[0])
                {
                    case (0):
                        dataToSendMB[10] |= (1); // góra
                        break;
                    case (4500):
                        dataToSendMB[10] |= (1 << 1); // góra - prawo
                        break;
                    case (9000):
                        dataToSendMB[10] |= (1 << 2); // prawo
                        break;
                    case (13500):
                        dataToSendMB[10] |= (1 << 3); // dół - prawo
                        break;
                    case (18000):
                        dataToSendMB[10] |= (1 << 4); // dół
                        break;
                    case (22500):
                        dataToSendMB[10] |= (1 << 5); // dół - lewo
                        break;
                    case (27000):
                        dataToSendMB[10] |= (1 << 6); // lewo
                        break;
                    case (31500):
                        dataToSendMB[10] |= (1 << 7); // góra - lewo
                        break;
                    default:
                        dataToSendMB[10] = 0; // nie wciśnięto żadnego przycisku
                        break;
                }

                dataToSendMB[10] |= (ushort)((stateLeft.Buttons[0] ? 1 : 0) << 8);
                dataToSendMB[10] |= (ushort)((stateLeft.Buttons[1] ? 1 : 0) << 9);
                dataToSendMB[10] |= (ushort)((stateLeft.Buttons[2] ? 1 : 0) << 10);
                dataToSendMB[10] |= (ushort)((stateLeft.Buttons[3] ? 1 : 0) << 11);

                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[4] ? 1 : 0) << 0);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[5] ? 1 : 0) << 1);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[6] ? 1 : 0) << 2);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[7] ? 1 : 0) << 3);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[8] ? 1 : 0) << 4);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[9] ? 1 : 0) << 5);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[10] ? 1 : 0) << 6);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[11] ? 1 : 0) << 7);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[12] ? 1 : 0) << 8);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[13] ? 1 : 0) << 9);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[14] ? 1 : 0) << 10);
                dataToSendMB[11] |= (ushort)((stateLeft.Buttons[15] ? 1 : 0) << 11);
            }
        }
    }
}
