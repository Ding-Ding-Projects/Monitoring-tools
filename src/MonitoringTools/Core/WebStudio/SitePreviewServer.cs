using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MonitoringTools.Core.WebStudio
{
    /// <summary>
    /// Serves the generated site from memory on this computer only (127.0.0.1, a free port), so Preview opens the real
    /// pages in the browser without Docker. Nothing is reachable from other computers. Content is replaced on every
    /// change, so a browser refresh shows the latest edit.
    /// </summary>
    public sealed class SitePreviewServer : IDisposable
    {
        private TcpListener _listener;
        private CancellationTokenSource _cts;
        private volatile Dictionary<string, string> _files = new Dictionary<string, string>(StringComparer.Ordinal);
        public int Port { get; private set; }
        public string Url => "http://127.0.0.1:" + Port + "/";
        public bool Running => _listener != null;

        public void Update(SiteProject p)
        {
            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var kv in SiteGenerator.Generate(p))
                if (kv.Key.StartsWith("public/", StringComparison.Ordinal)) map["/" + kv.Key.Substring(7)] = kv.Value;
            _files = map;
        }

        public void Start()
        {
            if (_listener != null) return;
            _listener = new TcpListener(IPAddress.Loopback, 0);
            _listener.Start();
            Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            _ = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    TcpClient c;
                    try { c = await _listener.AcceptTcpClientAsync(token); }
                    catch { break; }
                    _ = Task.Run(() => Serve(c));
                }
            });
        }

        private void Serve(TcpClient c)
        {
            using (c)
            {
                try
                {
                    c.ReceiveTimeout = 5000;
                    var s = c.GetStream();
                    var reader = new StreamReader(s, Encoding.ASCII, false, 4096, leaveOpen: true);
                    var line = reader.ReadLine() ?? "";
                    string l;
                    while (!string.IsNullOrEmpty(l = reader.ReadLine())) { }
                    var parts = line.Split(' ');
                    var path = parts.Length > 1 ? Uri.UnescapeDataString(parts[1].Split('?')[0]) : "/";
                    if (path.EndsWith("/", StringComparison.Ordinal)) path += "index.html";
                    var files = _files;
                    if (!files.TryGetValue(path, out var body) && files.TryGetValue(path + "/index.html", out var dirBody)) body = dirBody;
                    var status = body == null ? "404 Not Found" : "200 OK";
                    body ??= "<!doctype html><title>Not found</title><p>This page is not part of the site.</p>";
                    var type = path.EndsWith(".css", StringComparison.Ordinal) ? "text/css" : path.EndsWith(".js", StringComparison.Ordinal) ? "text/javascript" : path.EndsWith("/health", StringComparison.Ordinal) ? "text/plain" : "text/html";
                    var bytes = Encoding.UTF8.GetBytes(body);
                    var head = Encoding.ASCII.GetBytes("HTTP/1.1 " + status + "\r\nContent-Type: " + type + "; charset=utf-8\r\nContent-Length: " + bytes.Length +
                                                       "\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff\r\nConnection: close\r\n\r\n");
                    s.Write(head, 0, head.Length);
                    s.Write(bytes, 0, bytes.Length);
                }
                catch { }
            }
        }

        public void Dispose()
        {
            try { _cts?.Cancel(); } catch { }
            try { _listener?.Stop(); } catch { }
            _listener = null;
        }
    }
}
