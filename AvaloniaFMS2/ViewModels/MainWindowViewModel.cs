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
using System.Collections.ObjectModel;
public class MainWindowViewModel : ViewModelBase
{    public ObservableCollection<User> Users { get; set; }
    public ICommand StartMonitorCommand { get; }
    public MainWindowViewModel()
    {
        Console.WriteLine("hello world");
        StartMonitorCommand = ReactiveCommand.Create(StartMonitor);
        Users = new ObservableCollection<User>
        {
            new User { Name = "张三", Age = 25, IsActive = true },
            new User { Name = "李四", Age = 30, IsActive = false },
            new User { Name = "王五", Age = 28, IsActive = true },
        };
    }
    private void StartMonitor()
    {
        Console.WriteLine("启动监控（VM）");
        LoadAsync();
        // TODO: 启动定时请求矿机状态
    }
    public async Task LoadAsync()
    {

        var result = await MinerUtils.CgminerSummaryAsync("10.1.1.2");
      //  Console.WriteLine(result);
        var hash = result["SUMMARY"][0]["MHS 30s"];
        Console.WriteLine(hash);
        var re2=await MinerUtils.GetStatusAsync("10.1.1.2");
      
     //   Console.WriteLine(re2);
    }

    
}
public class User
{
    public string Name { get; set; }
    public int Age { get; set; }
    public bool IsActive { get; set; }
}