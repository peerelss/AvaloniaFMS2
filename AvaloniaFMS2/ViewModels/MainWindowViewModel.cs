namespace AvaloniaFMS2.ViewModels;

using System.Windows.Input;
using ReactiveUI;
using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Utils;
using System.Threading.Tasks;

public class MainWindowViewModel : ViewModelBase
{
    public ICommand StartMonitorCommand { get; }

    public MainWindowViewModel()
    {
        Console.WriteLine("hello world");
        StartMonitorCommand = ReactiveCommand.Create(StartMonitor);
    }

    private void StartMonitor()
    {
        Console.WriteLine("启动监控（VM）");
        Test();
        // TODO: 启动定时请求矿机状态
    }

    public async Task LoadAsync()
    {
        //  var result = await MinerUtils.CgminerSummaryAsync("10.1.1.1");
        //   var re2=await MinerUtils.GetStatusAsync("10.1.1.2");
        //  Console.WriteLine(result);
        //  Console.WriteLine(re2);
    }

    public async Task Test()
    {
        var fetcher = new LuxorPoolDataFetcher();
        var result = await fetcher.FetchDataAsync();
        var (ac, ah) = LuxorPoolDataFetcher.GetActiveMinerAndHashrate(result);
        Console.WriteLine($"Active Miners = {ac}");
        Console.WriteLine($"Active hrPh = {ah}");
    }
}