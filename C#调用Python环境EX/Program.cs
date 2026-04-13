using Python.Runtime;
using System;
using System.IO;

namespace C_调用Python环境EX
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // !!!!! 使用前先 NuGet 安装 pythonnet & PythonNet.Helper 
            // !!!!! 配置管理器 -> 选择 x64 (必须与Python环境位数一致) (AnyCPU直接报错)
            // Python 环境路径
            string pythonEnvPath = @"C:\Torch\envs\CSharpUsePython";
            // CSharpUsePython为 conda 创建的环境名, PowerShell 直接输入 conda env list 复制路径即可
            string scriptDir = @"C:\Users\毛懿丞\Desktop\WPF上位机通信demo";
            // scriptDir为放置py_module.py的目录(此处路径不包含)
            string dllPath = Path.Combine(pythonEnvPath, "python310.dll"); // 绝对路径

            // !!!关键修正!!! 绕过环境变量，直接告诉pythonnet用哪个DLL
            Runtime.PythonDLL = dllPath;

            // 设置环境变量（辅助作用）
            Environment.SetEnvironmentVariable("PATH", $"{pythonEnvPath};{Environment.GetEnvironmentVariable("PATH")}");
            Environment.SetEnvironmentVariable("PYTHONHOME", pythonEnvPath);

            // 设置模块搜索路径
            PythonEngine.PythonPath = $"{pythonEnvPath}\\Lib\\site-packages;{pythonEnvPath}\\Lib;{pythonEnvPath}\\DLLs;{scriptDir}";

            Console.WriteLine("正在初始化引擎...");
            PythonEngine.Initialize(); // 此时会强制加载我们指定的DLL

            using (Py.GIL())
            {
                Console.WriteLine("✅ 引擎启动成功");

                dynamic pyModule = Py.Import("py_module");
                double a = 15.75, b = 28.44;

                double sum = pyModule.add_two_floats(a, b);
                double product = pyModule.multiply_two_floats(a, b);

                Console.WriteLine($"计算结果：加={sum}, 乘={product}");
            }

            Console.ReadLine();
        }
    }
}
