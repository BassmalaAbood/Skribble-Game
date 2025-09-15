using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace player2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private bool isdrawing = false;
        private TcpClient client;
        private NetworkStream stream;
        Thread thread;
        string correct;
        private byte[] answer= { 0 };
        
        public MainWindow()
        {
            InitializeComponent();
        }

        private void recieve()
        {
            client = new TcpClient("192.168.1.7", 2003);
            stream = client.GetStream();

            while (stream.CanRead)
            {
                byte[] buffer = new byte[80];
                byte[] curword = new byte[100];
                stream.Read(buffer, 0, buffer.Length);
                stream.Read(curword, 0, curword.Length);
                correct= System.Text.Encoding.ASCII.GetString(curword);
                correct.TrimEnd('\0');
                double[] narr = new double[buffer.Length / sizeof(double)];
                Buffer.BlockCopy(buffer, 0, narr, 0, buffer.Length);
                int R = (int)narr[0];
                int G = (int)narr[1];
                int B = (int)narr[2];
                double x1 = narr[3];
                double y1 = narr[4];
                double x2 = narr[5];
                double y2 = narr[6];
                isdrawing = (int)narr[7] == 1 ? true : false;
                int thickness = (int)narr[8];
                bool iscleared=(int)narr[9] == 1 ? true : false;
                if (iscleared)
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        cleararea();
                    });


                stream.Write(answer);
                answer[0] =0;
                Application.Current.Dispatcher.Invoke(() =>
                {
                    SolidColorBrush colors = new SolidColorBrush(Color.FromRgb((byte)R, (byte)G, (byte)B));
                    Line line = new Line();
                    line.X1 = x1;
                    line.Y1 = y1;
                    line.X2 = x2;
                    line.Y2 = y2;
                    line.Stroke = colors;
                    line.StrokeThickness = thickness;
                    AddChild(line);
                });
                }
        }

        private void AddChild(UIElement Obj) {

           
                drawarea.Children.Add(Obj);

        }
        private void cleararea()
        {
            drawarea.Children.Clear();
        }
        
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            stream.Close();
            client.Close();
        }

        private void Window_Initialized(object sender, EventArgs e)
        {
            thread = new Thread(recieve);
            thread.Start();
        }

        private void btnGuess_Click(object sender, RoutedEventArgs e)
        {
            if (txtGuess.Text.ToLower() == correct.TrimEnd('\0').ToLower())
            {
                MessageBox.Show("correct");
                answer[0] = 1;
                stream.Write(answer);
            }
            else
                MessageBox.Show("wrong! try again");
                
        }
    }
}