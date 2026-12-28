using NmeaParser.Gnss.Ntrip;
using NModbus;
using NModbus.Device;
using SharpDX.DirectInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Camera_WPF_HCNetSDK
{
        enum ModbusRegisterName : ushort
        {
            Reg_M1 = 1,
            Reg_M2 = 2,
            Reg_D500 = 500,
            Reg_D501 = 501,
            Reg_D502 = 502,
            Reg_D503 = 503,
            Reg_D504 = 504,
            Reg_D505 = 505,

            Reg_D510 = 510,
            Reg_D511 = 511,
            Reg_D512 = 512,
            Reg_D513 = 513,
            Reg_D514 = 514,
            Reg_D515 = 515,

            Reg_D520 = 520,
            Reg_D521 = 521
        }

  
    public partial class MainWindow
    {
        private bool Modbus_Connected_2_Last = false;
        private bool Modbus_Connected_2_Now = false;
        private bool Modbus_Connected = false;
        private SemaphoreSlim semaphoreModbusSend = new SemaphoreSlim(1, 1);

        public bool readModbusConnectedState()
        {
            return Modbus_Connected;
        }
        public void writeModbusConnectedState()
        {
            Modbus_Connected = false;
        }

        private void StartModbusService()
        {
            try
            {
                cts_modbus_1 = new CancellationTokenSource();
                Task.Run(() => OdczytDanychModBus(cts_modbus_1.Token));
            }
            catch (Exception)
            {
                Console.WriteLine("Błąd wątku odczytu modbus!!!!!");
            }
            try
            {
                cts_modbus_2 = new CancellationTokenSource();
                Task.Run(() => Modbus_Communication(cts_modbus_2.Token));
            }
            catch (Exception)
            {
                Console.WriteLine("Błąd wątku zapisu modbus!!!!!");
            }
        }

        private void StopModbusService()
        {
            cts_modbus_1?.Cancel();
            cts_modbus_2?.Cancel();
        }
        private async void Modbus_Communication(CancellationToken token)
        {
            bool HeartBeat = true;
            ushort[] Local_Data_To_Send = new ushort[20];
            ushort counter = 0;
            while (true)
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    using (TcpClient client = new TcpClient(ModBusIpAdress, ModBusIpPort))
                    {

                        var ModbucFactory = new ModbusFactory();
                        IModbusMaster ModbusMaster = ModbucFactory.CreateMaster(client);
                        ModbusMaster.Transport.ReadTimeout = 500; // Ustawienie limitu czasu odczytu na 1000 ms
                        ModbusMaster.Transport.WriteTimeout = 500; // Ustawienie limitu czasu zapisu na 1000 ms
                        ModbusMaster.Transport.Retries = 3;

                        while (true)
                        {
                            Local_Data_To_Send[0] = dataToSendMB[0];
                            Local_Data_To_Send[1] = dataToSendMB[1];
                            Local_Data_To_Send[2] = dataToSendMB[2];
                            Local_Data_To_Send[3] = dataToSendMB[3];
                            Local_Data_To_Send[4] = dataToSendMB[4];
                            Local_Data_To_Send[5] = dataToSendMB[5];
                            Local_Data_To_Send[10] = dataToSendMB[6];
                            Local_Data_To_Send[11] = dataToSendMB[7];
                            Local_Data_To_Send[12] = dataToSendMB[8];
                            Local_Data_To_Send[13] = dataToSendMB[9];
                            Local_Data_To_Send[14] = dataToSendMB[10];
                            Local_Data_To_Send[15] = dataToSendMB[11];
                            await ModbusMaster.WriteSingleCoilAsync(ModBusSlaveId, (ushort)ModbusRegisterName.Reg_M1, HeartBeat);
                            await ModbusMaster.WriteMultipleRegistersAsync(ModBusSlaveId, (ushort)ModbusRegisterName.Reg_D500, Local_Data_To_Send);

                            HeartBeat = !HeartBeat;
                            counter++;
                            await Task.Delay(100);
                        }
                    }
                }
                catch (Exception ex)
                {
                    await this.Dispatcher.InvokeAsync(() =>
                    {
                        Modbus_Connected_2.Background = System.Windows.Media.Brushes.Red;
                        ModbusLabel.Content = "Modbus Error";
                        ModbusLabel.Foreground = System.Windows.Media.Brushes.Red;
//                        SendButton.IsEnabled = false;
                        writeModbusConnectedState();
                        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] Modbus: Exception");
                    });
                }
                await Task.Delay(100); // Sprawdzaj co 100 milisekun
            }
        }
        private async void Send_Modbus_Data(ushort[] Data_ToSend)
        {
            try
            {
                // Używamy bloku using do poprawnego zarządzania połączeniem
                using (TcpClient client = new TcpClient(ModBusIpAdress, ModBusIpPort))
                {
                    var factory = new ModbusFactory();
                    IModbusMaster ModbusMaster = factory.CreateMaster(client);
                    ModbusMaster.Transport.ReadTimeout = 500; // Ustawienie limitu czasu odczytu na 500 ms
                    ModbusMaster.Transport.WriteTimeout = 500; // Ustawienie limitu czasu zapisu na 500 ms
                    ModbusMaster.Transport.Retries = 3;
                    ushort[] Local_Data_To_Send = new ushort[6];

                    Array.Copy(Data_ToSend, 1, Local_Data_To_Send, 0, Local_Data_To_Send.Length);
                    await ModbusMaster.WriteMultipleRegistersAsync(ModBusSlaveId, (ushort)ModbusRegisterName.Reg_D500, Local_Data_To_Send);

                    Array.Clear(Local_Data_To_Send, 0, Local_Data_To_Send.Length);
                    Array.Copy(Data_ToSend, 7, Local_Data_To_Send, 0, Local_Data_To_Send.Length);
                    await ModbusMaster.WriteMultipleRegistersAsync(ModBusSlaveId, (ushort)ModbusRegisterName.Reg_D510, Local_Data_To_Send);

                    Array.Clear(Local_Data_To_Send, 0, Local_Data_To_Send.Length);
                    Array.Copy(Data_ToSend, 0, Local_Data_To_Send, 0, 1);

                    if (Data_ToSend[0] == 1)
                    {
                        await ModbusMaster.WriteSingleCoilAsync(ModBusSlaveId, (ushort)ModbusRegisterName.Reg_M1, true);
                    }
                    else
                    {
                        await ModbusMaster.WriteSingleCoilAsync(ModBusSlaveId, (ushort)ModbusRegisterName.Reg_M1, false);
                    }
                }
            }
            catch (Exception ex)
            {
                writeModbusConnectedState();
                // Obsługa błędów, np. brak połączenia
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] Błąd wysłania danych po Modbus: {ex.Message}");
            }
        }

        // Wątek obsługujący odczyt danych ze sterownika PLC
        private async void OdczytDanychModBus(CancellationToken token)
        {
            bool ControlsState = false;
            byte slaveId = 1; // ID urządzenia (Unit ID)
            while (true)
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    using (TcpClient client = new TcpClient(ModBusIpAdress, ModBusIpPort))
                    {

                        var ModbucFactory = new ModbusFactory();
                        IModbusMaster ModbusMaster = ModbucFactory.CreateMaster(client);
                        ModbusMaster.Transport.ReadTimeout = 500; // Ustawienie limitu czasu odczytu na 1000 ms
                        ModbusMaster.Transport.WriteTimeout = 500; // Ustawienie limitu czasu zapisu na 1000 ms
                        ModbusMaster.Transport.Retries = 3;

                        ushort[] rejestry_old = new ushort[4] { 0xff, 0xff, 0xff, 0xff };

                        while (true)
                        {
                            ushort[] rejestry = await ModbusMaster.ReadHoldingRegistersAsync(slaveId, adresStartowy, iloscRejestrów);

                            bool[] ModbusConnectedState = await ModbusMaster.ReadCoilsAsync(slaveId, 2, 1);
                            // Wyświetlenie danych w kontrolkach WPF (przykład)
                            await this.Dispatcher.InvokeAsync(() =>
                            {
                                if (rejestry_old[0] != rejestry[0])
                                {
                                    if (rejestry[0] >= 0 && rejestry[0] < linijkiTekstuD20200.Count)
                                    {
                                        // Pobranie stringa o zmiennej długości i wyświetlenie w TextBoxie
                                        TextBoxToReadD20200.Text = linijkiTekstuD20200[rejestry[0]];
                                    }
                                    else
                                    {
                                        TextBoxToReadD20200.Text = "Poza zakresem!";
                                    }
                                }
                                if (rejestry_old[2] != rejestry[2])
                                {
                                    if (rejestry[2] >= 0 && rejestry[2] < linijkiTekstuD20202.Count)
                                    {
                                        // Pobranie stringa o zmiennej długości i wyświetlenie w TextBoxie
                                        TextBoxToReadD20202.Text = linijkiTekstuD20202[rejestry[2]];
                                    }
                                    else
                                    {
                                        TextBoxToReadD20202.Text = "Poza zakresem!";
                                    }
                                }
                                rejestry_old[0] = rejestry[0];
                                rejestry_old[1] = rejestry[1];
                                rejestry_old[2] = rejestry[2];
                                rejestry_old[3] = rejestry[3];
                                //TextBoxToReadFromTerminal.Text = tekstD20202;
                                Modbus_Connected_2.Background = (ModbusConnectedState[0]) ? System.Windows.Media.Brushes.Yellow : System.Windows.Media.Brushes.BlueViolet;
                          
                                Modbus_Connected_2_Now = ModbusConnectedState[0];

                                if ((Modbus_Connected_2_Now && !Modbus_Connected_2_Last) || (!Modbus_Connected_2_Now && Modbus_Connected_2_Last))
                                {
                                    Modbus_Connected = true;
                                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] Modbus: connected");
                                }
                                else
                                {
                                    Modbus_Connected = false;
                                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] Modbus: disconnected");
                                }
                                Modbus_Connected_2_Last = Modbus_Connected_2_Now;

                                if (!ControlsState)
                                {
                                    ModbusLabel.Content = "Modbus Conn.";                                   // Każdy odczyt z modbus-a modyfikuje stan przycisku - TODO: Zmienić to bo niepotrzebnie zaśmieca program
                                    ModbusLabel.Foreground = System.Windows.Media.Brushes.WhiteSmoke;       // Każdy odczyt z modbus-a modyfikuje stan przycisku - TODO: Zmienić to bo niepotrzebnie zaśmieca program
//                                    SendButton.IsEnabled = true;
                                    ControlsState = true;
                                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] ControlsState: false");
                                }
                            });
                            await Task.Delay(100);
                        }
                    }
                }
                catch (SocketException ex)
                {
                    await this.Dispatcher.InvokeAsync(() =>
                    {
                        Modbus_Connected_2.Background = System.Windows.Media.Brushes.Red;
                        ModbusLabel.Content = "Modbus Error";
                        ModbusLabel.Foreground = System.Windows.Media.Brushes.Red;
//                        SendButton.IsEnabled = false;
                        ControlsState = false;
                        writeModbusConnectedState();
                        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] Modbus: SocketException");
                    });
                }
                catch (TimeoutException ex)
                {
                    await this.Dispatcher.InvokeAsync(() =>
                    {
                        Modbus_Connected_2.Background = System.Windows.Media.Brushes.Red;
                        ModbusLabel.Content = "Modbus Error";
                        ModbusLabel.Foreground = System.Windows.Media.Brushes.Red;
//                        SendButton.IsEnabled = false;
                        ControlsState = false;
                        writeModbusConnectedState();
                        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] Modbus: TimeoutException");
                    });
                }
                catch (Exception ex)
                {
                    await this.Dispatcher.InvokeAsync(() =>
                    {
                        Modbus_Connected_2.Background = System.Windows.Media.Brushes.Red;
                        ModbusLabel.Content = "Modbus Error";
                        ModbusLabel.Foreground = System.Windows.Media.Brushes.Red;
//                        SendButton.IsEnabled = false;
                        ControlsState = false;
                        writeModbusConnectedState();
                        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}] Modbus: Exception");
                    });
                }
                await Task.Delay(100); // Sprawdzaj co 100 milisekun
            }
        }
    }
}