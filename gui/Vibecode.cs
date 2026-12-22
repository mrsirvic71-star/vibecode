using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace Vibecode
{
    static class Program
    {
        static string Root = @"D:\my-opencode";
        static string Exe = Root + @"\packages\cli\dist\cli-windows-x64\bin\vibecode.exe";
        static string StateFile = @"C:\Users\alex_\.local\state\opencode\service.json";
        static string ServerUrl = "http://127.0.0.1:28894";
        static string Password = "";

        [STAThread]
        static void Main()
        {
            // Start our own server and read its password.
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = Exe,
                    Arguments = "serve --port 0",
                    WorkingDirectory = Root,
                    WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden,
                    UseShellExecute = false,
                    EnvironmentVariables =
                    {
                        ["OPENCODE_LOCAL"] = "1",
                        ["TMP"] = @"D:\tmp",
                        ["TEMP"] = @"D:\tmp",
                        ["XDG_CONFIG_HOME"] = Root + @"\.config",
                    },
                });
            }
            catch { }

            for (int i = 0; i < 40; i++)
            {
                try
                {
                    string json = File.ReadAllText(StateFile);
                    var m = System.Text.RegularExpressions.Regex.Match(json, "\"url\":\"([^\"]+)\"");
                    var p = System.Text.RegularExpressions.Regex.Match(json, "\"password\":\"([^\"]+)\"");
                    if (m.Success && p.Success)
                    {
                        ServerUrl = m.Groups[1].Value;
                        Password = p.Groups[1].Value;
                        break;
                    }
                }
                catch { }
                System.Threading.Thread.Sleep(500);
            }

            ServicePointManager.ServerCertificateValidationCallback = (a, b, c, d) => true;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm(ServerUrl, Password));
        }
    }

    class MainForm : Form
    {
        WebView2 web;
        string server, password;

        public MainForm(string server, string password)
        {
            this.server = server;
            this.password = password;
            Text = "Vibecode";
            Width = 1200;
            Height = 800;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(24, 24, 28);

            var top = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(30, 30, 36) };
            var title = new Label
            {
                Text = "  Vibecode",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Left,
                Width = 200,
                TextAlign = ContentAlignment.MiddleLeft,
            };
            top.Controls.Add(title);
            Controls.Add(top);

            web = new WebView2 { Dock = DockStyle.Fill };
            Controls.Add(web);

            Shown += async (s, e) => await web.EnsureCoreWebView2Async();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            web.CoreWebView2InitializationCompleted += (s, ev) =>
            {
                if (!ev.IsSuccess) return;
                web.CoreWebView2.Navigate("data:text/html," + Uri.EscapeDataString(Html));
            };
        }

        string Html => @"<!doctype html><html><head><meta charset='utf-8'><style>
        body{margin:0;background:#18181c;color:#e8e8e8;font-family:'Segoe UI',sans-serif;display:flex;flex-direction:column;height:100vh}
        header{padding:14px 20px;background:#1e1e24;border-bottom:1px solid #333;font-weight:700;font-size:15px}
        #log{flex:1;overflow:auto;padding:20px}
        .msg{margin:0 0 16px;line-height:1.5;white-space:pre-wrap}
        .user{color:#7dd3fc}.assistant{color:#e8e8e8}.err{color:#f87171}
        #bar{display:flex;padding:12px;border-top:1px solid #333;background:#1e1e24}
        input{flex:1;padding:10px;background:#2a2a32;color:#fff;border:1px solid #444;border-radius:6px;font-size:14px}
        button{margin-left:8px;padding:10px 18px;background:#6366f1;color:#fff;border:0;border-radius:6px;cursor:pointer}
        </style></head><body>
        <header>Vibecode — your AI coding agent</header>
        <div id='log'><div class='msg assistant'>Ready. Ask me anything.</div></div>
        <div id='bar'><input id='q' placeholder='Message Vibecode…' autofocus><button onclick='send()'>Send</button></div>
        <script>
        const S=" + server + @", P=" + NewtonsoftJson(password) + @";
        const log=document.getElementById('log'), q=document.getElementById('q');
        function add(t,c){const d=document.createElement('div');d.className='msg '+c;d.textContent=t;log.appendChild(d);log.scrollTop=log.scrollHeight;}
        const auth='Basic '+btoa('opencode:'+P);
        let sid=null;
        async function api(path,method,body){const r=await fetch(S+path,{method:method||'GET',headers:{'Authorization':auth,'Content-Type':'application/json'},body:body?JSON.stringify(body):undefined});if(!r.ok)throw new Error(await r.text());return r.text()?await r.json():null;}
        async function send(){const text=q.value.trim();if(!text)return;q.value='';add(text,'user');
          try{
            if(!sid) sid=(await api('/api/session','POST',{})).data.id;
            await api('/api/session/'+sid+'/prompt','POST',{text:text});
            const msgs=(await api('/api/session/'+sid+'/message')).data;
            for(const m of msgs){if(m.type==='assistant'){const t=(m.content||[]).filter(p=>p.type==='text').map(p=>p.text).join('');if(t)add(t,'assistant');}}
          }catch(e){add('Error: '+e.message,'err');}
        }
        q.addEventListener('keydown',e=>{if(e.key==='Enter')send();});
        </script></body></html>";

        static string NewtonsoftJson(string s)
        {
            return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }
    }
}
