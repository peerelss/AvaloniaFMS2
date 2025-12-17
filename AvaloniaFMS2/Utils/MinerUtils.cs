
using System.IO;

namespace AvaloniaFMS2.Utils;
using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
public static class MinerUtils
{
    /// <summary>
    /// 读取 CGMiner summary 信息
    /// </summary>
    public static async Task<JsonNode?> CgminerSummaryAsync(string ip, int port = 4028, int timeoutMs = 1000)
   {
       TcpClient? client = null;
   
       try
       {
           client = new TcpClient();
           client.ReceiveTimeout = timeoutMs;
           client.SendTimeout = timeoutMs;
   
           await client.ConnectAsync(ip, port);
   
           using var stream = client.GetStream();
   
           var payload = Encoding.UTF8.GetBytes("{\"command\":\"summary\"}");
           await stream.WriteAsync(payload, 0, payload.Length);
   
           var buffer = new byte[4096];
           int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
   
           var text = Encoding.UTF8.GetString(buffer, 0, bytesRead);
   
           // 1️⃣ 按 NULL 分割
           var nullIndex = text.IndexOf('\0');
           if (nullIndex >= 0)
               text = text.Substring(0, nullIndex);
   
           // 2️⃣ 多个 JSON 拼接，取第一个
           if (text.Contains("}{"))
           {
               var idx = text.IndexOf("}{", StringComparison.Ordinal);
               text = text.Substring(0, idx) + "}";
           }
   
           // 3️⃣ 清理空白
           text = text.Trim();
   
           return JsonNode.Parse(text);
       }
       catch (Exception e)
       {
           Console.WriteLine($"访问 {ip} 时出错: {e.Message}");
           return null;
       }
       finally
       {
           client?.Close();
       }
   } 
    public static async Task<JsonNode?> GetStatusAsync(
            string ip,
            int port = 4028,
            int timeoutMs = 1000)
        {
            TcpClient? client = null;

            try
            {
                client = new TcpClient
                {
                    ReceiveTimeout = timeoutMs,
                    SendTimeout = timeoutMs
                };

                await client.ConnectAsync(ip, port);

                using var stream = client.GetStream();

                var payload = Encoding.UTF8.GetBytes("{\"command\":\"stats\"}");
                await stream.WriteAsync(payload, 0, payload.Length);

                var buffer = new byte[4096];
                var sb = new StringBuilder();

                // ⭐ 改进点：循环读取（cgminer 经常一次读不完）
                while (true)
                {
                    int bytesRead;
                    try
                    {
                        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    }
                    catch (IOException)
                    {
                        break; // 超时
                    }

                    if (bytesRead <= 0)
                        break;

                    sb.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));
                }

                var text = sb.ToString();

                // 1️⃣ 按 NULL 截断
                var nullIndex = text.IndexOf('\0');
                if (nullIndex >= 0)
                    text = text[..nullIndex];

                // 2️⃣ 多个 JSON 拼接，只取第一个
                var concatIndex = text.IndexOf("}{", StringComparison.Ordinal);
                if (concatIndex >= 0)
                    text = text[..(concatIndex + 1)];

                // 3️⃣ 清理
                text = text.Trim();

                if (string.IsNullOrWhiteSpace(text))
                    return null;

                return JsonNode.Parse(text);
            }
            catch (Exception e)
            {
                Console.WriteLine($"访问 {ip} 时出错: {e.Message}");
                return null;
            }
            finally
            {
                client?.Close();
            }
        }

        /// <summary>
        /// 合并 cgminer 返回的多个 JSON 对象
        /// </summary>
        private static JsonNode? MergeCgminerJson(string raw)
        {
            var result = new JsonObject();

            // cgminer 常见返回：{...}{...}{...}
            var segments = raw.Split('}', StringSplitOptions.RemoveEmptyEntries);

            foreach (var seg in segments)
            {
                var json = seg.Trim();
                if (!json.EndsWith("}"))
                    json += "}";

                try
                {
                    using var doc = JsonDocument.Parse(json);

                    foreach (var prop in doc.RootElement.EnumerateObject())
                    {
                        // ⭐ JsonElement → JsonNode（关键）
                        var node = JsonNode.Parse(prop.Value.GetRawText());
                        result[prop.Name] = node;
                    }
                }
                catch
                {
                    // 忽略损坏 JSON
                }
            }

            return result.Count > 0 ? result : null;
        }
    
}

