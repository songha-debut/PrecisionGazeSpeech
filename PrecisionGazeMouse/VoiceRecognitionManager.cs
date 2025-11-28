using NAudio.Wave;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web;
using WebSocket4Net;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms; // 添加此引用
using System.Drawing;

namespace PrecisionGazeMouse
{
    public class VoiceRecognitionManager
    {
        private ProcessStartInfo startInfo;
        private Process process;

        private const int appid = 118177861;
        private const String apiSecret = "Jrtcpq94XASrfEjPLoAcns9YQgQPF2yX";
        private const String apiKey = "xZwg3yTaMhVIpZgqCUYHWZrG";
        private WebSocket webSocket;
        private IWaveIn recorder;
        private volatile Status status = Status.FirstFrame;

        public enum Status
        {
            FirstFrame = 0,
            ContinueFrame = 1,
            LastFrame = 2
        }

        public void StartRecognition()
        {
            string ts = GenerateTimeStamp();
            string yb = EncryptUtil.HMACSHA1Text(EncryptUtil.GetMd5Code(appid + ts), apiKey);
            string uril = "wss://vop.baidu.com/realtime_asr?sn=" + Guid.NewGuid().ToString();

            recorder = new WaveInEvent { WaveFormat = new WaveFormat(16000, 1) };
            recorder.DataAvailable += OnDataAvailable;
            recorder.RecordingStopped += OnRecordingStopped;

            webSocket = new WebSocket(uril);
            webSocket.Opened += OnOpened;
            webSocket.DataReceived += OnDataReceived;
            webSocket.MessageReceived += OnMessageReceived;
            webSocket.Open();

            Application.Run();
        }

        private void OnDataAvailable(object sender, WaveInEventArgs e)
        {
            switch (status)
            {
                case Status.FirstFrame:
                    {
                        dynamic frame = new JObject();
                        frame.type = "START";
                        frame.data = new JObject
                        {
                            { "appid", appid },
                            { "appkey", apiKey },
                            { "dev_pid", 15372 },
                            { "cuid", "cuid-1" },
                            { "format", "pcm" },
                            { "sample", 16000 },
                        };
                        Console.WriteLine(frame.ToString());
                        webSocket.Send(frame.ToString());
                        status = Status.ContinueFrame;
                    }
                    break;
                case Status.ContinueFrame:
                    {
                        webSocket.Send(e.Buffer, 0, e.Buffer.Length);
                    }
                    break;
                case Status.LastFrame:
                    {
                        dynamic frame = new JObject();
                        frame.type = "FINISH";
                        webSocket.Send(frame.ToString());
                        recorder.StopRecording();
                    }
                    break;
            }
        }

        private void OnMessageReceived(object sender, MessageReceivedEventArgs e)
        {
            try
            {
                Console.WriteLine(e.Message);
                dynamic msg = JsonConvert.DeserializeObject(e.Message);

                if (msg.err_msg != "OK")
                {
                    Console.WriteLine($"error => {msg.message}, err_no => {msg.err_no}");
                    return;
                }
                var ws = msg.result;
                if (ws == null)
                {
                    return;
                }

                string result = ws.ToString();
                Console.WriteLine($"识别结果: {result}");
                HandleSpeechResult(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JSON 解析错误: {ex.Message}");
            }
        }

        private void HandleSpeechResult(string result)
        {
            if (result.Contains("单击") || result.Contains("单机"))
            {
                MouseClick();
            }
            else if (result.Contains("双击") || result.Contains("双机"))
            {
                MouseDoubleClick();
            }
            else if (result.Contains("电子病历"))
            {
                StartDjangoServer();
                Thread.Sleep(5000);
                OpenBrowser("http://localhost:8000/admin/");
            }
        }

        private void StartDjangoServer()
        {
            string projectPath = @"D:\manege\EHR-django-main\DjangoEHR";
            string venvName = "Django-EHR";
            string command = $"/c activate {venvName} && python \"{projectPath}\\manage.py\" runserver";

            startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = command,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            process = new Process
            {
                StartInfo = startInfo
            };

            process.OutputDataReceived += new DataReceivedEventHandler(OnOutputDataReceived);
            process.ErrorDataReceived += new DataReceivedEventHandler(OnErrorDataReceived);

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
        }

        private void OnOutputDataReceived(object sender, System.Diagnostics.DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Console.WriteLine($"Output: {e.Data}");
            }
        }

        private void OnErrorDataReceived(object sender, System.Diagnostics.DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Console.WriteLine($"Error: {e.Data}");
            }
        }

        private void OpenBrowser(string url)
        {
            Process.Start(new ProcessStartInfo(url));
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);
        private const int MOUSEEVENTF_LEFTDOWN = 0x02;
        private const int MOUSEEVENTF_LEFTUP = 0x04;

        private void MouseClick()
        {
            Point currentPoint = Cursor.Position;
            uint X = (uint)currentPoint.X;
            uint Y = (uint)currentPoint.Y;
            mouse_event(MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, X, Y, 0, 0);
        }

        private void MouseDoubleClick()
        {
            Point currentPoint = Cursor.Position;
            uint X = (uint)currentPoint.X;
            uint Y = (uint)currentPoint.Y;
            mouse_event(MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, X, Y, 0, 0);
            Thread.Sleep(100);
            mouse_event(MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, X, Y, 0, 0);
        }

        private void OnError(object sender, SuperSocket.ClientEngine.ErrorEventArgs e)
        {
            Console.WriteLine($"WebSocket 错误: {e.Exception.Message}");
        }

        private void OnClosed(object sender, EventArgs e)
        {
            recorder.DataAvailable -= OnDataAvailable;
        }

        private void OnDataReceived(object sender, WebSocket4Net.DataReceivedEventArgs e)
        {
            Console.WriteLine("OnDataReceived");
            Console.WriteLine(e.Data.Length);
        }

        private void OnRecordingStopped(object sender, StoppedEventArgs e)
        {
            Console.WriteLine("OnRecordingStopped");
            Console.WriteLine(e.Exception?.Message);
        }

        private void OnOpened(object sender, EventArgs e)
        {
            try
            {
                recorder.StartRecording();
            }
            catch (Exception ex)
            {
                Console.WriteLine("未插入麦克风，程序关闭");
            }
        }

        public static string GenerateTimeStamp()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }
    }

    public class EncryptUtil
    {
        public static string GetMd5Code(string text)
        {
            try
            {
                MD5 md5 = MD5.Create();
                byte[] buffer = Encoding.Default.GetBytes(text);
                byte[] md5buffer = md5.ComputeHash(buffer);
                string str = null;
                foreach (byte b in md5buffer)
                {
                    str += b.ToString("x2");
                }
                Console.WriteLine(str);
                return str;
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine("GetMd5Code exception:" + e.Message);
            }
            return null;
        }

        public static string HMACSHA1Text(string text, string key)
        {
            try
            {
                HMACSHA1 hmacsha1 = new HMACSHA1
                {
                    Key = System.Text.Encoding.UTF8.GetBytes(key)
                };
                byte[] dataBuffer = System.Text.Encoding.UTF8.GetBytes(text);
                byte[] hashBytes = hmacsha1.ComputeHash(dataBuffer);
                return Convert.ToBase64String(hashBytes);
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine("HMACSHA1Text exception:" + e.Message);
            }
            return null;
        }
    }
}