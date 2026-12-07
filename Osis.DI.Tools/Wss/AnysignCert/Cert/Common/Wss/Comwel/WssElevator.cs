using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceProcess;
using System.Threading;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Common.Wss.Comwel
{
    // 상용 프로그램의 핵심 비즈니스 로직으로 상세 구현은 공개하지 않습니다.
    class WssElevator
    {
        public struct TOKEN_ELEVATION { public int TokenIsElevated; }
        public static void Elevate()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsCurrentProcessElevated()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsElevatedProcess(string processName)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static void CloseAnysign4PCProcess()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsAnysign4PCProcessRunning()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static void StartAnysign4PCProcess(string filePath, string arguments)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool IsAnysignInstalled()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static string GetAnySign4PCLauncherDir()
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool OpenProcessToken(IntPtr ProcessHandle, int DesiredAccess, out IntPtr TokenHandle)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool GetTokenInformation(IntPtr TokenHandle, int TokenInformationClass, ref TOKEN_ELEVATION TokenInformation, int TokenInformationLength, out int ReturnLength)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
        public static bool CloseHandle(IntPtr hObject)
        { throw new System.NotSupportedException("비공개 소스입니다."); }
    }
}
