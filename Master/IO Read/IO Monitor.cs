using ExceptionLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Master.IO_Read
{
    public class IO_Monitor
    {
        public static CancellationTokenSource _cts_DIO;
        public static void Start_DIO()
        {
            _cts_DIO = new CancellationTokenSource();
            Task.Run(() => DIO_Monitor(_cts_DIO.Token));
        }
        public static void Stop_DIO()
        {
            if (_cts_DIO != null)
            {
                _cts_DIO?.Cancel();
                _cts_DIO?.Dispose();
                _cts_DIO = null;
            }
        }
        public static async Task DIO_Monitor(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    if (GlobalVariable.g_CardInitSucc)
                    {
                        await Task.Delay(10);
                        GlobalVariable.DI = GlobalVariable.ComObj.DI_RefreshValue(GlobalVariable.DI.Length, GlobalVariable.InputPortCfg, GlobalVariable.DI);
                        GlobalVariable.DO = GlobalVariable.ComObj.DO_RefreshValue(GlobalVariable.DO.Length, GlobalVariable.OutputPortCfg, GlobalVariable.DO);
                    }
                }
            }
            catch (Exception ex)
            {
                await Logger.WriteLogasTask(Logger.LogType.Running, "DIO Monitor", "DIO Read", ex.ToString(), "");
                Stop_DIO();
                await Task.Delay(10);
                Start_DIO();
            }
        }
    }
}
