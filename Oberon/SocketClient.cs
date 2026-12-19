using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
namespace Oberon {
 public class SocketClient {
  public ClientWebSocket Client;
  public PairedRemote Remote;
  private readonly CancellationTokenSource stop = new CancellationTokenSource();
  public SocketClient(PairedRemote remote) { Remote = remote; }
  public void Begin() { Task.Run(Run); }
  private async Task Run() {
   try {
    Client = new ClientWebSocket();
    using(var timeout = CancellationTokenSource.CreateLinkedTokenSource(stop.Token)) {
     timeout.CancelAfter(10000); await Client.ConnectAsync(new Uri(Remote.IPAddress), timeout.Token);
    }
    var buffer = new byte[256]; var request = new byte[]{0xFA};
    while(!stop.IsCancellationRequested && Client.State == WebSocketState.Open) {
     using(var timeout = CancellationTokenSource.CreateLinkedTokenSource(stop.Token)) {
      timeout.CancelAfter(5000);
      await Client.SendAsync(new ArraySegment<byte>(request), WebSocketMessageType.Binary, true, timeout.Token);
      int count=0; WebSocketReceiveResult r;
      do {
       if(count==buffer.Length) throw new Exception("Packet too large");
       r=await Client.ReceiveAsync(new ArraySegment<byte>(buffer,count,buffer.Length-count),timeout.Token);
       if(r.MessageType==WebSocketMessageType.Close) return;
       count+=r.Count;
      } while(!r.EndOfMessage);
      if(r.MessageType==WebSocketMessageType.Binary && count==100) {
       for(int i=0;i<4;i++) {
        var slots=App.Instance.InputInjectors;
        if(buffer[i*25]==0xFF) { if(slots[i]==null) slots[i]=new InputForwarder(); slots[i].InjectInput(buffer,i*25); }
        else if(slots[i]!=null) { slots[i].Reset(); slots[i]=null; }
       }
      }
     }
     await Task.Delay(8,stop.Token);
    }
   } catch(Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
   finally {
    try { InputForwarder.ResetAll(); } catch(Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
    Client?.Dispose();
    if(App.Instance.Client==this) App.Instance.Client=null;
    var page=MainPage.Instance;
    if(page!=null) await page.Dispatcher.RunAsync(Windows.UI.Core.CoreDispatcherPriority.Normal, async ()=>await page.RefreshSettings());
   }
  }
  public void Close() { stop.Cancel(); }
 }
}
