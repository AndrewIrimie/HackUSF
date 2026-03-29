using System;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using UnityEngine;

public class EEGController : MonoBehaviour
{
    [Header("Serial")]
    [SerializeField] private string portName = "/dev/tty.MindWaveMobile";
    [SerializeField] private int baudRate = 57600;

    [Header("Debug")]
    [SerializeField] private bool logConnection = true;
    [SerializeField] private bool logSignalWarnings = false;

    private SerialPort serialPort;
    private Thread readThread;
    private bool keepReading;

    private readonly object dataLock = new object();

    public int currentSignal = 200;
    private int attention = 0;
    private int meditation = 0;
    private int blinkStrength = 0;

    private bool newBlink = false;
    private bool connected = false;

    private int lastAttention = 0;

    private void Awake()
    {
        //if (Instance != null && Instance != this)
        //{
        //    Destroy(gameObject);
        //    return;
        //}

        //Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        OpenPort();
    }

    private void OnDestroy()
    {
        ClosePort();
    }

    private void OnApplicationQuit()
    {
        ClosePort();
    }

    private void OpenPort()
    {
        try
        {
            serialPort = new SerialPort(portName, baudRate);
            serialPort.ReadTimeout = 500;
            serialPort.Open();

            keepReading = true;
            readThread = new Thread(ReadLoop);
            readThread.IsBackground = true;
            readThread.Start();

            connected = true;

            if (logConnection)
                Debug.Log($"EEG connected on {portName}");
        }
        catch (Exception e)
        {
            connected = false;
            Debug.LogError($"EEG failed to open port {portName}: {e.Message}");
        }
    }

    private void ClosePort()
    {
        keepReading = false;

        if (readThread != null && readThread.IsAlive)
            readThread.Join(500);

        if (serialPort != null && serialPort.IsOpen)
            serialPort.Close();

        connected = false;
    }

    private void ReadLoop()
    {
        while (keepReading && serialPort != null && serialPort.IsOpen)
        {
            try
            {
                byte[] payload = ReadPacket();
                if (payload == null)
                    continue;

                int i = 0;
                while (i < payload.Length)
                {
                    int code = payload[i];

                    // Signal quality
                    if (code == 0x02 && i + 1 < payload.Length)
                    {
                        int signalValue = payload[i + 1];

                        lock (dataLock)
                        {
                            currentSignal = signalValue;
                        }

                        i += 2;
                    }
                    // Attention
                    else if (code == 0x04 && i + 1 < payload.Length)
                    {
                        int attentionValue = payload[i + 1];

                        lock (dataLock)
                        {
                            lastAttention = attention;
                            attention = attentionValue;
                        }

                        i += 2;
                    }
                    // Meditation
                    else if (code == 0x05 && i + 1 < payload.Length)
                    {
                        int meditationValue = payload[i + 1];

                        lock (dataLock)
                        {
                            meditation = meditationValue;
                        }

                        i += 2;
                    }
                    else if (code == 0x16 && i + 1 < payload.Length)
                    {
                        int blinkValue = payload[i + 1];

                        lock (dataLock)
                        {
                            blinkStrength = blinkValue;
                            if (blinkValue > 0)
                                newBlink = true;
                        }

                        i += 2;
                    }
                    else if (code >= 0x80 && i + 1 < payload.Length)
                    {
                        int valueLength = payload[i + 1];
                        i += 2 + valueLength;
                    }
                    else
                    {
                        i += 1;
                    }
                }
            }
            catch (TimeoutException)
            {
                // ignore
            }
            catch (Exception e)
            {
                if (logSignalWarnings)
                    Debug.LogWarning($"EEG read loop error: {e.Message}");
            }
        }
    }

    private byte[] ReadPacket()
    {
        while (keepReading && serialPort != null && serialPort.IsOpen)
        {
            int first = serialPort.ReadByte();
            if (first != 0xAA)
                continue;

            int second = serialPort.ReadByte();
            if (second != 0xAA)
                continue;

            int length = serialPort.ReadByte();
            if (length > 169)
                continue;

            byte[] payload = new byte[length];
            int bytesRead = 0;

            while (bytesRead < length)
                bytesRead += serialPort.Read(payload, bytesRead, length - bytesRead);

            int checksum = serialPort.ReadByte();
            int calc = (~payload.Sum(b => b)) & 0xFF;

            if (calc != checksum)
                continue;

            return payload;
        }

        return null;
    }


    public bool IsConnected()
    {
        lock (dataLock)
        {
            return connected;
        }
    }

    public int GetSignal()
    {
        lock (dataLock)
        {
            return currentSignal;
        }
    }

    public bool HasGoodSignal()
    {
        lock (dataLock)
        {
            return currentSignal == 0;
        }
    }
    public int GetLastAttention()
    {
        return lastAttention;
    }

    public int GetAttention()
    {
        lock (dataLock)
        {
            return attention;
        }
    }

    public int GetMeditation()
    {
        lock (dataLock)
        {
            return meditation;
        }
    }

    public int GetBlinkStrength()
    {
        lock (dataLock)
        {
            return blinkStrength;
        }
    }

    public bool HasNewBlink()
    {
        lock (dataLock)
        {
            if (newBlink)
            {
                newBlink = false;
                return true;
            }

            return false;
        }
    }

    public bool HasJumpAttention(int threshold)
    {
        lock (dataLock)
        {
            return currentSignal == 0 && attention >= threshold;
        }
    }
}