using System;
using System.Diagnostics;
using System.IO;

namespace NeoGeminiDesktop
{
    class Program
    {
        static void Main(string[] args)
        {
            string chromePath = GetChromePath();
            if (string.IsNullOrEmpty(chromePath))
            {
                return;
            }

            // [安全復原版]：移除所有可能引起防毒軟體 (卡巴斯基) 誤判的監控邏輯。
            // 使用最標準的 Chrome 啟動方式。
            string appUrl = "https://gemini.google.com/app";
            string arguments = string.Format("--app=\"{0}\"", appUrl);

            ProcessStartInfo sip = new ProcessStartInfo
            {
                FileName = chromePath,
                Arguments = arguments,
                UseShellExecute = true,
                WindowStyle = ProcessWindowStyle.Maximized // 請求最大化，但由系統決定是否採納
            };

            try
            {
                Process.Start(sip);
                // 啟動後立即結束，不留後台進程，避開毒性偵測
            }
            catch (Exception)
            {
                // 忽略錯誤
            }
        }

        static string GetChromePath()
        {
            string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string[] prefixes = { programFiles, programFilesX86, localAppData };
            foreach (var pre in prefixes)
            {
                if (!string.IsNullOrEmpty(pre))
                {
                    string fullPath = Path.Combine(pre, @"Google\Chrome\Application\chrome.exe");
                    if (File.Exists(fullPath)) return fullPath;
                }
            }
            return null;
        }
    }
}
