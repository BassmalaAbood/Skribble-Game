using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Sockets;
using System.Net;
using System.Linq.Expressions;
using System.Windows.Markup.Localizer;
using System.Security.Cryptography.Pkcs;

namespace player1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool isdrawing = false;
        private bool running = true;
        private Brush colors = Brushes.Black;
        private List<string> words = new List<string> { "Kangaro", "sandwich shawerma", "Giraffe", "sushi", "panda", "tom & jerry", "shebsheb"};
        private Random rnd = new Random();
        private Point lastpoint;
        private Line line=new Line();
        private int thickness=0;
        private int idx;
        private NetworkStream tcpstream;
        private TcpListener server;
        private TcpClient client;
        private Thread senddata;
        private byte[] arr2;
        private byte[] word;
        private bool iscleared=false;
        //private bool connected = false;
        public MainWindow()
        {
            InitializeComponent();
            senddata = new Thread(acceptclient);
            server = new TcpListener(IPAddress.Any, 2003);
            server.Start();
            senddata.Start();
        }

        private void acceptclient()
        {
            while (running)
            {
                client = server.AcceptTcpClient();
                tcpstream = client.GetStream();
                if (tcpstream != null)
                {
                    Dispatcher.Invoke(() =>
                    {
                        //connected = true;
                        drawarea.Children.Clear();
                    });
                    receive();
                }
            }
        }
        private void mousedown(object sender, MouseButtonEventArgs e)
        {
            isdrawing = true;
            lastpoint=e.GetPosition(drawarea);
            drawarea.CaptureMouse();
        }

        private void mousemove(object sender, MouseEventArgs e)
        {
            if (isdrawing)
            {

                if (eraser.IsChecked == true) colors = Brushes.White;
                else selectcolor();
                    Point curpoint = e.GetPosition(drawarea);
                if (curpoint.X < 0 || curpoint.Y < 0 || curpoint.X > drawarea.ActualWidth || curpoint.Y > drawarea.ActualHeight)
                    return;
                 line = new Line
                {
                    X1 = lastpoint.X,
                    Y1 = lastpoint.Y,
                    X2 = curpoint.X,
                    Y2 = curpoint.Y,
                    Stroke = colors,
                    StrokeThickness = thickness=eraser.IsChecked == true ? 30:4

                };
                drawarea.Children.Add(line);
                lastpoint = curpoint;
            send();
            }
        }

        private void mouseup(object sender, MouseButtonEventArgs e)
        {
            isdrawing=false;
            drawarea.ReleaseMouseCapture();
        }

        private void new_word(object sender, RoutedEventArgs e)
        {
            idx=rnd.Next(words.Count);
            txtWord.Text = words[idx];
            drawarea.Children.Clear();
            iscleared = true;
            colors = Brushes.White;
            send(); 
        }

        private void selectcolor()
        {
            if (colorPicker.SelectedIndex == 0) colors = Brushes.Black;
            else if (colorPicker.SelectedIndex == 1) colors = Brushes.Red;
            else if (colorPicker.SelectedIndex == 2) colors = Brushes.Blue;
            else if (colorPicker.SelectedIndex == 3) colors = Brushes.Green;
            else colors = Brushes.Yellow;
        }
        private void clearall(object sender, RoutedEventArgs e)
        {
            drawarea.Children.Clear();
            iscleared = true;
            colors = Brushes.White;
            send();
        }

        private void select(object sender, SelectionChangedEventArgs e)
        {
            selectcolor();
        }


        private void send()
        {
            
            Color col = ((SolidColorBrush)colors).Color;
            double R = col.R;
            double G = col.G;
            double B = col.B;
            double[] arr = {R, G, B, line.X1, line.Y1, line.X2, line.Y2 , isdrawing == true ? 1.0 : 0.0,thickness,iscleared==true?1.0:0.0};
            arr2 = new byte[arr.Length * sizeof(double)];
            Buffer.BlockCopy(arr, 0, arr2, 0, arr2.Length);
            word = System.Text.Encoding.UTF8.GetBytes(words[idx]);
           Thread sendarr = new Thread(sendarray);
            sendarr.Start(); 
            iscleared = false;
           
        }
        private void sendarray()
        {
            if (client==null ||!client.Connected) return;
            tcpstream.Write(arr2, 0, arr2.Length);
            tcpstream.Write(word, 0, word.Length);

            receive();
        }
        private void receive()
        {
  
            byte[] cur = new byte[1];
            tcpstream.Read(cur, 0, cur.Length);
            if (cur[0] == 1)
                MessageBox.Show("player 2 won");
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            running = false;
            tcpstream.Close();
            client.Close();
            server.Stop();
            //senddata.join();
        }

    }
}