// Decompiled with JetBrains decompiler
// Type: chrome.Form1
// Assembly: UltraReg_v2, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 729D2B03-2DFD-4A8F-B883-825CBF53C79C
// Assembly location: C:\Users\over\Desktop\UltraReg\UltraReg_v2.dll

using UltraRegV3.Properties;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NoDriver.Cdp;
using NoDriver.Core;
using NoDriver.Core.Runtime;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Net.Http;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Python.Runtime;
using Console = System.Console;
using JsonException = Newtonsoft.Json.JsonException;
using JsonSerializer = System.Text.Json.JsonSerializer;



#nullable enable
using Timer = System.Windows.Forms.Timer;
namespace UltraRegV3;

public partial class Form1 : Form
{
  private
#nullable disable
    Timer clockTimer;

  private static TimeZoneInfo _moscowTimeZone;
  private TextBox strikeScheduleBox;
  private TextBox strikeOffsetBox;
  private bool suppressStrikeEvents;
  private Form1.globalKeyboardHook gkh = new Form1.globalKeyboardHook();
  private ushort sK = 373;
  private static Form1.WindowInformation wi;
  private static string ScreenResolution;
  private static System.Drawing.Point PointExitS = System.Drawing.Point.Empty;
  private static List<List<Mat>> ref_imgs = new List<List<Mat>>();
  private static Bitmap[] background_images = new Bitmap[18];
  private Form1.Visual MainForma = new Form1.Visual();
  private static Form1.DatePicker_Custom customDatePicker;
  private static bool HAHAmode = false;
  private static string localStatusText = "Локальный режим: внешняя синхронизация отключена";
  private static float inSecCheckTime = 0.0f;
  private static TimeSpan[] strikeTargets = Form1.DefaultStrikeTargets();
  private const string strikeScheduleFileName = "время страйка.txt";
  private const string strikeScheduleDefault = "10:00, 12:00";
  private static readonly TimeSpan strikeTargetWindow = TimeSpan.FromSeconds(15.0);
  private static float waitAfterValidate = 1f;
  private static (string[], List<List<Bitmap>>) folders_icons;
  private static int couf2 = 0;
  private static string profilePath = "";
  private static string exeDirectory = "";
  private static string _savedWebSocketUrl;
  private static int? _savedProcessId;
  private static int? _ownChromeDebugPort;
  private static string _lastReservationUrl;
  private static DateTime _lastReservationNavigationUtc = DateTime.MinValue;
  private static DateTime _lastHeartbeat;

  private static readonly HttpClient DebugPortHttpClient = new HttpClient((HttpMessageHandler)new HttpClientHandler()
  {
    UseProxy = false
  });

  private static readonly TimeSpan StaleThreshold = TimeSpan.FromSeconds(30.0);
  private static int _connectionRecoveryBackoffSeconds = 5;
  private static DateTime _nextConnectionRecoveryAttemptUtc = DateTime.MinValue;
  private static DateTime _lastOwnProfileLaunchUtc = DateTime.MinValue;
  private static bool _ownChromeWasLaunched;
  private static CancellationTokenSource _monitorCts;
  private static SoundPlayer sp;
  private static readonly object _soundLock = new object();
  private bool _shutdownInProgress;
  private bool _shutdownComplete;
  private static readonly Form1.TokenRefreshManager _tokenManager = new Form1.TokenRefreshManager();
  private static readonly object _tokenLock = new object();
  private static readonly puzzleEngine _engine = new puzzleEngine();
  private static string task_resp = "nuf";
  private static string fromDate = "";
  private static bool GetSlotsThread = false;
  private static bool GetSlotThreadstop = false;
  private static bool manyReqResp = false;
  private static int colvo_potov = 0;
  private static bool for_refresh = false;
  private static int too_many_time = 3000;
  private static bool lastRequestWas429 = false;
  private static bool randomStart = false;
  private static bool enableKeepAliveLogic = false;
  private static bool isCreateReservation = true;
  private static string[] datesArray;
  private static bool CheckDatesWork = false;
  private static readonly SemaphoreSlim CheckDatesGate = new SemaphoreSlim(1, 1);
  private static readonly TimeSpan CaptchaInitializationTimeout = TimeSpan.FromSeconds(60.0);
  private static bool SingleRequestMode = false;
  private static bool _captchaEnginesReady;
  private static string _captchaInitializationError = "";
  private static string _sc_token_save = "";
  private static readonly string CaptchaDir = @"C:\Temp\captcha_step";

  public static List<Form1.TimeslotItem> availableSlotsInfo = new List<Form1.TimeslotItem>();
  public static bool predictCaptcha = false;
  private static int wait4sec = 2000;
  private static bool another = false;

  private
#nullable enable
    NoDriver.Core.Runtime.Browser? _browser;

  private Tab? _tab;
  private bool _isInitialized;
  private bool _ownsBrowserProcess;

  internal static
#nullable disable
    NoDriver.Core.Runtime.Browser StaticBrowser;

  internal static Tab StaticTab;
  private static bool check_work = false;
  private static bool check_work_stop = true;
  private static bool isTwo = false;
  private static bool off_back = false;
  private static bool alg_act = false;
  private const int MaxSupportedCars = 20;
  private static Form1.ReservationData[] needData = new Form1.ReservationData[3];
  private static int _index_cust = -1;
  private static int selectedCapIndex = 0;
  private static bool capInWork = false;
  private static List<Form1.CaptchaParser.CaptchaVariant> _variantsCap = new List<Form1.CaptchaParser.CaptchaVariant>();
  private static int carsCount = 0;
  private static Color cl;
  private static bool Work = false;
  private static bool alSve_Th = false;
  private static int time = 0;
  private static bool timerACTIVE = false;
  private static System.Drawing.Rectangle bounds_d;
  private byte time_alert = 2;
  private static string slot_now = "";
  private static string save_tektime = "";
  private static int now_car_index = 0;
  private static bool carListCompleted = false;
  private static int carsLastIndex = 0;
  private static bool stoptimer = false;
  private bool MoveM;
  private int eX;
  private int eY;
  private static string status_work = "NO";
  private static bool Work_resp = false;
  private bool exit_Hover;
  private static bool check_time = false;
  private static float timeSecWait = 2050f;
  private bool slet_hover;
  private static string tektime = "";
  private static string save_tekform = "";
  private static string tekform = "-";
  private static byte check = 1;
  private static bool sratNaSlot = false;
  private static bool visibleSlotStats = false;
  private IContainer components;
  private Timer timer1;
  private Label label1;
  private PictureBox exit;
  private CheckBox checkBox1;
  private PictureBox slet_button;
  private PictureBox pictureBox1;
  private CheckBox checkBox2;
  private PictureBox pictureBoxCaptcha;
  private PictureBox pictureBoxCapLeft;
  private PictureBox pictureBoxCapRight;
  private PictureBox pictureBoxCapSucces;
  private Timer timer2;
  private Label label2;
  private CheckBox checkBox3;
  private Timer timer3;
  private CheckBox checkBox4;
  private CheckBox checkBox5;
  private Timer timer4;
  private PictureBox switchSlotsVisible;
  private CheckBox checkBox6;
  private static bool _captchaSampleSaved;

  
  
  private static FontFamily UiFontFamily(FontCollection collection)
  {
    return Form1.UiFontFamily(collection, "Tilda Sans VF");
  }

  private static FontFamily UiFontFamily(FontCollection collection, string familyName)
  {
    FontFamily[] families = collection.Families;

    if (families.Length == 0)
      return FontFamily.GenericSansSerif;

    foreach (FontFamily fontFamily in families)
    {
      if (string.Equals(fontFamily.Name, familyName, StringComparison.Ordinal))
        return fontFamily;
    }

    if (!string.Equals(familyName, "Tilda Sans VF", StringComparison.Ordinal))
    {
      foreach (FontFamily fontFamily in families)
      {
        if (string.Equals(fontFamily.Name, "Tilda Sans VF", StringComparison.Ordinal))
          return fontFamily;
      }
    }

    return families[0];
  }

  private static string FormatMoscowTime()
  {
    try
    {
      if (Form1._moscowTimeZone == null)
        Form1._moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
      return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Form1._moscowTimeZone).ToString("HH:mm:ss");
    }
    catch (Exception ex)
    {
      return DateTime.Now.ToString("HH:mm:ss");
    }
  }

  private void SetupStrikeControls()
  {
    if (this.strikeScheduleBox != null)
      return;
    Font font = new Font(Form1.UiFontFamily((FontCollection)this.MainForma.fonts), 10f);
    this.strikeScheduleBox = new TextBox();
    this.strikeScheduleBox.Location = new System.Drawing.Point(21, 62);
    this.strikeScheduleBox.Size = new System.Drawing.Size(147, 18);
    this.strikeScheduleBox.Font = (Font)font;
    this.strikeScheduleBox.BackColor = Color.FromArgb(34, 34, 40);
    this.strikeScheduleBox.ForeColor = Color.FromArgb(232, 232, 238);
    this.strikeScheduleBox.BorderStyle = BorderStyle.None;
    this.strikeScheduleBox.Text = Form1.FormatStrikeTargets();
    this.strikeScheduleBox.TextChanged += new EventHandler(this.StrikeScheduleBox_TextChanged);
    this.Controls.Add((Control)this.strikeScheduleBox);
    this.strikeOffsetBox = new TextBox();
    this.strikeOffsetBox.Location = new System.Drawing.Point(187, 62);
    this.strikeOffsetBox.Size = new System.Drawing.Size(55, 18);
    this.strikeOffsetBox.Font = (Font)font;
    this.strikeOffsetBox.BackColor = Color.FromArgb(34, 34, 40);
    this.strikeOffsetBox.ForeColor = Color.FromArgb(232, 232, 238);
    this.strikeOffsetBox.BorderStyle = BorderStyle.None;
    this.strikeOffsetBox.Text = Form1.inSecCheckTime.ToString();
    this.strikeOffsetBox.TextChanged += new EventHandler(this.StrikeOffsetBox_TextChanged);
    this.Controls.Add((Control)this.strikeOffsetBox);
  }

  private void RefreshStrikeControls()
  {
    if (this.strikeScheduleBox == null)
      return;
    this.suppressStrikeEvents = true;
    try
    {
      this.strikeScheduleBox.Text = Form1.FormatStrikeTargets();
      this.strikeOffsetBox.Text = Form1.inSecCheckTime.ToString();
      this.strikeScheduleBox.ForeColor = Color.FromArgb(232, 232, 238);
      this.strikeOffsetBox.ForeColor = Color.FromArgb(232, 232, 238);
    }
    finally
    {
      this.suppressStrikeEvents = false;
    }
  }

  private void StrikeScheduleBox_TextChanged(object sender, EventArgs e)
  {
    if (this.suppressStrikeEvents)
      return;
    TimeSpan[] parsedTargets;
    if (Form1.TryParseStrikeSchedule(this.strikeScheduleBox.Text, out parsedTargets))
    {
      Form1.strikeTargets = parsedTargets;
      this.strikeScheduleBox.ForeColor = Color.FromArgb(232, 232, 238);
      Form1.SaveSettingFile("время страйка.txt", this.strikeScheduleBox.Text.Trim());
      Program.RuntimeLog("INFO", "Strike", "Schedule",
        $"Strike targets changed from the window: {Form1.FormatStrikeTargets()}; secondOffset={Form1.inSecCheckTime}.");
    }
    else
      this.strikeScheduleBox.ForeColor = Color.FromArgb(236, 110, 110);
  }

  private void StrikeOffsetBox_TextChanged(object sender, EventArgs e)
  {
    if (this.suppressStrikeEvents)
      return;
    string s = this.strikeOffsetBox.Text.Trim();
    float result;
    if (float.TryParse(s, out result) && (double)result >= 0.0 && (double)result < 60.0)
    {
      Form1.inSecCheckTime = result;
      this.strikeOffsetBox.ForeColor = Color.FromArgb(232, 232, 238);
      Form1.SaveSettingFile("atSecStart.txt", s);
      Program.RuntimeLog("INFO", "Strike", "Schedule",
        $"Second offset changed from the window: {Form1.inSecCheckTime}.");
    }
    else
      this.strikeOffsetBox.ForeColor = Color.FromArgb(236, 110, 110);
  }

  private static void SaveSettingFile(string fileName, string value)
  {
    try
    {
      File.WriteAllText(Path.Combine(Form1.exeDirectory, fileName), value);
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("WARN", "Strike", "Schedule", $"Setting '{fileName}' could not be saved.", ex);
    }
  }

  private void StartClock()
  {
    if (this.clockTimer != null)
      return;
    this.clockTimer = new Timer();
    this.clockTimer.Interval = 500;
    this.clockTimer.Tick += (EventHandler)((_param1, _param2) =>
    {
      Form1.tektime = Form1.FormatMoscowTime();
      if (!(Form1.tektime != Form1.save_tektime))
        return;
      this.pictureBox1.Refresh();
      Form1.save_tektime = Form1.tektime;
    });
    this.clockTimer.Start();
  }

  private void ApplyCheckBoxStyle()
  {
    CheckBox[] checkBoxArray = new CheckBox[5]
    {
      this.checkBox2,
      this.checkBox3,
      this.checkBox4,
      this.checkBox5,
      this.checkBox6
    };
    Font font = new Font(Form1.UiFontFamily((FontCollection)this.MainForma.fonts), 9.5f);
    foreach (CheckBox checkBox in checkBoxArray)
    {
      if (checkBox != null)
      {
        checkBox.Font = (Font)font;
        checkBox.BackColor = this.BackColor;
        checkBox.AutoSize = false;
        using (Graphics graphics = (Graphics)checkBox.CreateGraphics())
        {
          SizeF sizeF = graphics.MeasureString(checkBox.Text, font);
          checkBox.Size = new System.Drawing.Size((int)Math.Ceiling((double)sizeF.Width) + 28, 22);
        }
      }
    }
  }

  private static FontFamily UiFontSemibold(FontCollection collection)
  {
    return Form1.UiFontFamily(collection, "Tilda Sans VF Semibold");
  }

  private static FontFamily UiFontMedium(FontCollection collection)
  {
    return Form1.UiFontFamily(collection, "Tilda Sans VF Medium");
  }

  private static FontFamily UiFontLight(FontCollection collection)
  {
    return Form1.UiFontFamily(collection, "Tilda Sans VF Light");
  }

  private static System.Media.SoundPlayer _currentPlayer;

  private static void PlayOptionalSound(string resourceName, Func<Stream> resourceFactory)
  {
    try
    {
      string soundPath = Path.Combine(AppContext.BaseDirectory, "sounds", resourceName + ".wav");

      if (File.Exists(soundPath))
      {
        // Останавливаем предыдущий звук, если он еще играет
        _currentPlayer?.Stop();

        // Создаем новый плеер и запускаем асинхронно
        _currentPlayer = new System.Media.SoundPlayer(soundPath);
        _currentPlayer.Play();

        Program.RuntimeLog("DEBUG", "Audio", "Play", $"Звук '{resourceName}' отправлен на воспроизведение.");
      }
      else
      {
        Program.RuntimeLog("DEBUG", "Audio", "Play", $"Файл звука не найден: {soundPath}");
      }
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("WARN", "Audio", "Play", $"Ошибка воспроизведения звука '{resourceName}': {ex.Message}");
    }
  }

  private static string sc_token_save
  {
    get
    {
      lock (Form1._tokenLock)
        return Form1._sc_token_save;
    }
    set
    {
      lock (Form1._tokenLock)
        Form1._sc_token_save = value;
    }
  }

  private async Task TestAllSoundsAsync()
  {
    // Ждем 10 секунд, чтобы программа успела полностью загрузиться
    await Task.Delay(10000);

    Program.RuntimeLog("INFO", "Audio", "Test", "Начинаем тест звуков (10 секунд прошло)...");

    // Список звуков, которые вызывает программа
    string[] sounds = { "on", "off", "reg", "not", "sub_lo" };

    foreach (string sound in sounds)
    {
      Program.RuntimeLog("INFO", "Audio", "Test", $"Воспроизведение: {sound}.wav");

      // Вызываем твой метод. Второй параметр (Func<Stream>) передаем как null, 
      // так как мы переписали метод на чтение из папки.
      PlayOptionalSound(sound, null);

      // Пауза 2 секунды, чтобы звуки не сливались в кашу
      await Task.Delay(2000);
    }

    Program.RuntimeLog("INFO", "Audio", "Test", "Тест звуков успешно завершен.");
  }

  public Form1()
  {
    Program.StartupLog("Form1 constructor entered");
    try
    {
      this.InitializeComponent();
      this.Text = "UltraReg";
      Program.StartupLog("Form1 constructor completed");
    }
    catch (Exception ex)
    {
      Program.StartupLog("Form1 constructor failed", ex);
      throw;
    }
  }


  [DllImport("user32.dll")]
  private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);


  public static string EncodeDecrypt(string str, ushort secretKey)
  {
    var sb = new System.Text.StringBuilder(str.Length);
    foreach (char character in str)
    {
      sb.Append(Form1.TopSecret(character, secretKey));
    }

    return sb.ToString();
  }

  public static char TopSecret(char character, ushort secretKey)
  {
    character ^= (char)secretKey;
    return character;
  }

  public static
#nullable enable
    Form1.BitmapData? LoadImageFromResourceNil(
#nullable disable
      string imageFile, int graycle, Image LoadIMG)
  {
    try
    {
      Bitmap bitmap = graycle != 0 ? Form1.GrayscaleScreen(new Bitmap(LoadIMG)) : new Bitmap(LoadIMG);
      using (MemoryStream memoryStream = new MemoryStream())
      {
        bitmap.Save((Stream)memoryStream, ImageFormat.Bmp);
        ((Stream)memoryStream).Position = 0L;
        return new Form1.BitmapData(memoryStream.ToArray(), bitmap.Width, bitmap.Height);
      }
    }
    finally
    {
      LoadIMG?.Dispose();
    }
  }

  public static Bitmap GrayscaleScreen(Bitmap bitmap = null)
  {
    Bitmap bitmap1 = bitmap != null ? bitmap : Form1.MakeScreenshot();
    for (int x = 0; x < bitmap1.Width; ++x)
    {
      for (int y = 0; y < bitmap1.Height; ++y)
      {
        Color pixel = bitmap1.GetPixel(x, y);
        byte r = pixel.R;
        pixel = bitmap1.GetPixel(x, y);
        int g = (int)pixel.G;
        int num1 = (int)r + g;
        pixel = bitmap1.GetPixel(x, y);
        int b = (int)pixel.B;
        int num2 = (num1 + b) / 3;
        bitmap1.SetPixel(x, y, Color.FromArgb(num2, num2, num2));
      }
    }

    return bitmap1;
  }

  public static Bitmap MakeScreenshot()
  {
    Bitmap bitmap = new Bitmap(1920, 1080);
    using (Graphics graphics = Graphics.FromImage((Image)bitmap))
    {
      graphics.CopyFromScreen(System.Drawing.Point.Empty, System.Drawing.Point.Empty, bitmap.Size);
      return bitmap;
    }
  }

  public static Form1.BitmapData ProcessScreenshot(int gracycle, Bitmap ImageFromLoad)
  {
    using (MemoryStream memoryStream = new MemoryStream())
    {
      ImageFromLoad.Save((Stream)memoryStream, ImageFormat.Bmp);
      ((Stream)memoryStream).Position = 0L;
      return new Form1.BitmapData(memoryStream.ToArray(), ImageFromLoad.Width, ImageFromLoad.Height);
    }
  }

  public static System.Drawing.Rectangle FindImagesFromResourceNil(
    string imgFileToBeFound,
    Bitmap SendImage,
    Bitmap SerchImg,
    double confidence = 0.99,
    int graycle = 0)
  {
    Form1.BitmapData bitmapData1 = Form1.ProcessScreenshot(graycle, SendImage);
    Form1.BitmapData bitmapData2 = Form1.LoadImageFromResourceNil((Image)SerchImg, graycle);
    using (Mat mat1 = bitmapData2.ToMat())
    {
      using (Mat mat2 = bitmapData1.ToMat())
      {
        List<(System.Drawing.Rectangle, double)> source = new List<(System.Drawing.Rectangle, double)>();
        using (Mat mat3 = mat2.MatchTemplate((InputArray)mat1, TemplateMatchModes.CCoeffNormed))
        {
          MatIndexer<float> genericIndexer = (MatIndexer<float>)mat3.GetGenericIndexer<float>();
          int width = bitmapData2.Width;
          int height = bitmapData2.Height;
          for (int index1 = 0; index1 < mat3.Rows; ++index1)
          {
            for (int index2 = 0; index2 < mat3.Cols; ++index2)
            {
              float num = genericIndexer[index1, index2];
              if ((double)num > confidence)
                source.Add((new System.Drawing.Rectangle(index2, index1, width, height), (double)num));
            }
          }

          System.Drawing.Rectangle[] array = source
            .OrderBy<(System.Drawing.Rectangle, double),
              int>((Func<(System.Drawing.Rectangle, double), int>)(e => e.Item1.Y))
            .Select<(System.Drawing.Rectangle, double), System.Drawing.Rectangle>(
              (Func<(System.Drawing.Rectangle, double), System.Drawing.Rectangle>)(e => e.Item1))
            .ToArray<System.Drawing.Rectangle>();
          if (array.Length != 0)
            return array[0];
          return new System.Drawing.Rectangle(-1, -1, -1, -1)
          {
            X = -1,
            Y = -1
          };
        }
      }
    }
  }

  public static System.Drawing.Rectangle FindImagesFromResourceNilMat(
    string imgFileToBeFound,
    Mat SendImage,
    Mat SerchImg,
    double confidence = 0.99,
    int graycle = 0)
  {
    try
    {
      try
      {
        List<(System.Drawing.Rectangle, double)> source = new List<(System.Drawing.Rectangle, double)>();
        using (Mat mat = SendImage.MatchTemplate((InputArray)SerchImg, TemplateMatchModes.CCoeffNormed))
        {
          MatIndexer<float> genericIndexer = (MatIndexer<float>)mat.GetGenericIndexer<float>();
          int width = SendImage.Width;
          int height = SendImage.Height;
          for (int index1 = 0; index1 < mat.Rows; ++index1)
          {
            for (int index2 = 0; index2 < mat.Cols; ++index2)
            {
              float num = genericIndexer[index1, index2];
              if ((double)num > confidence)
                source.Add((new System.Drawing.Rectangle(index2, index1, width, height), (double)num));
            }
          }

          System.Drawing.Rectangle[] array = source
            .OrderBy<(System.Drawing.Rectangle, double),
              int>((Func<(System.Drawing.Rectangle, double), int>)(e => e.Item1.Y))
            .Select<(System.Drawing.Rectangle, double), System.Drawing.Rectangle>(
              (Func<(System.Drawing.Rectangle, double), System.Drawing.Rectangle>)(e => e.Item1))
            .ToArray<System.Drawing.Rectangle>();
          if (array.Length != 0)
            return array[0];
          return new System.Drawing.Rectangle(-1, -1, -1, -1)
          {
            X = -1,
            Y = -1
          };
        }
      }
      finally
      {
        SendImage?.Dispose();
      }
    }
    finally
    {
      SerchImg?.Dispose();
    }
  }

  public static
#nullable enable
    Form1.BitmapData? LoadImageFromResource(
#nullable disable
      string imageFile, int graycle)
  {
    using (Image original = Image.FromFile($"{Application.StartupPath}/images/{imageFile}"))
    {
      Bitmap bitmap = graycle != 0 ? Form1.GrayscaleScreen(new Bitmap(original)) : new Bitmap(original);
      using (MemoryStream memoryStream = new MemoryStream())
      {
        bitmap.Save((Stream)memoryStream, ImageFormat.Bmp);
        ((Stream)memoryStream).Position = 0L;
        return new Form1.BitmapData(memoryStream.ToArray(), bitmap.Width, bitmap.Height);
      }
    }
  }

  public static
#nullable enable
    Form1.BitmapData? LoadImageFromResourceNil(
#nullable disable
      Image smailIMg, int graycle)
  {
    Bitmap bitmap = graycle != 0 ? Form1.GrayscaleScreen(new Bitmap(smailIMg)) : new Bitmap(smailIMg);
    using (MemoryStream memoryStream = new MemoryStream())
    {
      bitmap.Save((Stream)memoryStream, ImageFormat.Bmp);
      ((Stream)memoryStream).Position = 0L;
      return new Form1.BitmapData(memoryStream.ToArray(), bitmap.Width, bitmap.Height);
    }
  }

  private static Bitmap MatToBitmap(Mat mat)
  {
    using (MemoryStream memoryStream = mat.ToMemoryStream())
      return (Bitmap)Image.FromStream((Stream)memoryStream);
  }

  private static bool ColorsAreSimilarFast(Color c1, Color c2, int maxChannelDiff = 8)
  {
    return Math.Abs((int)c1.R - (int)c2.R) <= maxChannelDiff && Math.Abs((int)c1.G - (int)c2.G) <= maxChannelDiff &&
           Math.Abs((int)c1.B - (int)c2.B) <= maxChannelDiff;
  }

  internal static List<System.Drawing.Point> GetPositionBeforII(
    Bitmap captha_image,
    Bitmap task_image,
    int[] dir_index,
    string[] names_nums,
    bool ultra_predict = false)
  {
    Form1.DirectBitmap question_image = new Form1.DirectBitmap(480, 270);
    Form1.DirectBitmap background_dbit_image = new Form1.DirectBitmap(480, 270);
    using (Graphics graphics = Graphics.FromImage((Image)question_image.Bitmap))
      graphics.DrawImage((Image)captha_image, 0, 0);
    int num = -1;
    for (int index = 0; index < Form1.background_images.Length; ++index)
    {
      if ((Form1.background_images[index].GetPixel(0, 0) == question_image.GetPixel(0, 0) ||
           Form1.background_images[index].GetPixel(Form1.background_images[index].Width - 1,
             Form1.background_images[index].Height - 1) ==
           question_image.GetPixel(question_image.Width - 1, question_image.Height - 1)) && (index != 15 ||
            index == 15 && (Form1.background_images[index].GetPixel(345, 120) == question_image.GetPixel(345, 120) ||
                            Form1.background_images[index].GetPixel(417, 199) == question_image.GetPixel(417, 199) ||
                            Form1.background_images[index].GetPixel(77, 55) == question_image.GetPixel(77, 55))))
      {
        num = index;
        using (Graphics graphics = Graphics.FromImage((Image)background_dbit_image.Bitmap))
        {
          graphics.DrawImage((Image)Form1.background_images[index], 0, 0);
          break;
        }
      }
    }

    if (num == -1)
      return (List<System.Drawing.Point>)null;
    for (int y = 0; y < question_image.Height; y++)
      Parallel.For(0, question_image.Width, (Action<int>)(x =>
      {
        if (!Form1.ColorsAreSimilarFast(question_image.GetPixel(x, y), background_dbit_image.GetPixel(x, y), 2))
          return;
        question_image.SetPixel(x, y, Color.Black);
      }));
    Mat mat1 = Form1.ProcessScreenshot(0, question_image.Bitmap).ToMat();
    List<OpenCvSharp.Rect> iconBoundingBoxes = Form1.FindIconBoundingBoxes(mat1);
    Mat mat2 = mat1.Clone();
    List<Bitmap> bitmapList = new List<Bitmap>();
    List<System.Drawing.Point> clasters_coord = new List<System.Drawing.Point>();
    foreach (OpenCvSharp.Rect rect1 in iconBoundingBoxes)
    {
      bool flag = false;
      for (int index = 0; index < iconBoundingBoxes.Count; ++index)
      {
        if (iconBoundingBoxes[index] != rect1)
        {
          int left = rect1.Left;
          OpenCvSharp.Rect rect2 = iconBoundingBoxes[index];
          if (left > rect2.Left)
          {
            int right = rect1.Right;
            rect2 = iconBoundingBoxes[index];
            if (right < rect2.Right)
            {
              int top = rect1.Top;
              rect2 = iconBoundingBoxes[index];
              if (top > rect2.Top)
              {
                int bottom = rect1.Bottom;
                rect2 = iconBoundingBoxes[index];
                if (bottom < rect2.Bottom)
                {
                  int width = rect1.Size.Width;
                  rect2 = iconBoundingBoxes[index];
                  if (width < rect2.Size.Width)
                  {
                    flag = true;
                    break;
                  }
                }
              }
            }
          }
        }
      }

      if (!flag)
      {
        Bitmap bitmap1 = Form1.MatToBitmap(mat2)
          .Clone(new System.Drawing.Rectangle(rect1.X, rect1.Y, rect1.Width, rect1.Height), PixelFormat.Format32bppRgb);
        Bitmap bitmap2 = bitmap1.Width <= bitmap1.Height
          ? new Bitmap((Image)Form1.ResizeImage((Image)bitmap1,
            (int)(50.0 / ((double)bitmap1.Height / (double)bitmap1.Width)), 50))
          : new Bitmap((Image)Form1.ResizeImage((Image)bitmap1, 50,
            (int)(50.0 / ((double)bitmap1.Width / (double)bitmap1.Height))));
        Bitmap original = new Bitmap(68, 68);
        using (Graphics graphics = Graphics.FromImage((Image)original))
        {
          graphics.Clear(Color.Black);
          graphics.DrawImage((Image)bitmap2, 9, 9);
        }

        bitmapList.Add(new Bitmap((Image)original));
        clasters_coord.Add(new System.Drawing.Point(rect1.X + rect1.Width / 2, rect1.Y + rect1.Height / 2));
        bitmap2.Dispose();
        original.Dispose();
        Form1.MemoryManagement.FlushMemory();
      }
    }

    mat1.Dispose();
    mat2.Dispose();
    Form1.MemoryManagement.FlushMemory();
    List<Mat> clasters_searched_mat = new List<Mat>();
    for (int index = 0; index < bitmapList.Count; ++index)
      clasters_searched_mat.Add(Form1.ProcessScreenshot(0, new Bitmap((Image)bitmapList[index])).ToMat());
    List<System.Drawing.Point> positionBeforIi = new List<System.Drawing.Point>();
    System.Drawing.Point[] clicks_dop = new System.Drawing.Point[5];
    int countere = 0;
    for (int i2 = 0; i2 < bitmapList.Count; i2++)
    {
      bool yes = true;
      Parallel.For(0, ((IEnumerable<int>)dir_index).Count<int>(), (Action<int>)(dir_i =>
      {
        if (dir_index[dir_i] == -1)
          return;
        Bitmap SendImage = new Bitmap((Image)Form1.MatToBitmap(clasters_searched_mat[i2]));
        int count = Form1.ref_imgs[dir_index[dir_i]].Count;
        for (int index1 = 0; index1 < count & yes; ++index1)
        {
          Bitmap originalBitmap = new Bitmap((Image)Form1.MatToBitmap(Form1.ref_imgs[dir_index[dir_i]][index1]));
          for (int angle = 0; angle < 350 & yes; angle += 14)
          {
            double confidence = 0.66;
            if (Form1.FindImagesFromResourceNil("", SendImage, Form1.RotateImage(originalBitmap, (float)angle),
                  confidence).X != -1)
            {
              if (yes)
              {
                ++countere;
                System.Drawing.Point[] pointArray = clicks_dop;
                int index2 = dir_i;
                System.Drawing.Point point1 = clasters_coord[i2];
                int x = point1.X;
                point1 = clasters_coord[i2];
                int y = point1.Y;
                System.Drawing.Point point2 = new System.Drawing.Point(x, y);
                pointArray[index2] = point2;
              }

              dir_index[dir_i] = -1;
              yes = false;
              originalBitmap.Dispose();
              break;
            }
          }

          originalBitmap.Dispose();
        }

        SendImage.Dispose();
      }));
      if (bitmapList.Count - 1 - i2 + countere < 5)
        break;
    }

    Form1.MemoryManagement.FlushMemory();
    background_dbit_image.Dispose();
    question_image.Dispose();
    Form1.MemoryManagement.FlushMemory();
    for (int index = 0; index < clicks_dop.Length && !(clicks_dop[index] == System.Drawing.Point.Empty); ++index)
      positionBeforIi.Add(clicks_dop[index]);
    return positionBeforIi;
  }

  internal static List<System.Drawing.Point> GetPositionAfterII(
    Bitmap captha_image,
    Bitmap task_image,
    int[] dir_index,
    string[] names_nums,
    bool ultra_predict = false)
  {
    Form1.DirectBitmap question_image = new Form1.DirectBitmap(480, 270);
    Form1.DirectBitmap background_dbit_image = new Form1.DirectBitmap(480, 270);
    using (Graphics graphics = Graphics.FromImage((Image)question_image.Bitmap))
      graphics.DrawImage((Image)captha_image, 0, 0);
    int num = -1;
    for (int index = 0; index < Form1.background_images.Length; ++index)
    {
      if ((Form1.background_images[index].GetPixel(0, 0) == question_image.GetPixel(0, 0) ||
           Form1.background_images[index].GetPixel(Form1.background_images[index].Width - 1,
             Form1.background_images[index].Height - 1) ==
           question_image.GetPixel(question_image.Width - 1, question_image.Height - 1)) && (index != 15 ||
            index == 15 && (Form1.background_images[index].GetPixel(345, 120) == question_image.GetPixel(345, 120) ||
                            Form1.background_images[index].GetPixel(417, 199) == question_image.GetPixel(417, 199) ||
                            Form1.background_images[index].GetPixel(77, 55) == question_image.GetPixel(77, 55))))
      {
        num = index;
        using (Graphics graphics = Graphics.FromImage((Image)background_dbit_image.Bitmap))
        {
          graphics.DrawImage((Image)Form1.background_images[index], 0, 0);
          break;
        }
      }
    }

    if (num != -1)
    {
      Parallel.For(0, question_image.Height, (Action<int>)(y =>
      {
        for (int x = 0; x < question_image.Width; ++x)
        {
          if (Form1.ColorsAreSimilarFast(question_image.GetPixel(x, y), background_dbit_image.GetPixel(x, y), 2))
            question_image.SetPixel(x, y, Color.Black);
        }
      }));
      Mat mat1 = Form1.ProcessScreenshot(0, question_image.Bitmap).ToMat();
      List<OpenCvSharp.Rect> iconBoundingBoxes = Form1.FindIconBoundingBoxes(mat1);
      Mat mat2 = mat1.Clone();
      List<Bitmap> bitmapList = new List<Bitmap>();
      List<System.Drawing.Point> clasters_coord = new List<System.Drawing.Point>();
      foreach (OpenCvSharp.Rect rect1 in iconBoundingBoxes)
      {
        bool flag = false;
        for (int index = 0; index < iconBoundingBoxes.Count; ++index)
        {
          if (iconBoundingBoxes[index] != rect1)
          {
            int left = rect1.Left;
            OpenCvSharp.Rect rect2 = iconBoundingBoxes[index];
            if (left > rect2.Left)
            {
              int right = rect1.Right;
              rect2 = iconBoundingBoxes[index];
              if (right < rect2.Right)
              {
                int top = rect1.Top;
                rect2 = iconBoundingBoxes[index];
                if (top > rect2.Top)
                {
                  int bottom = rect1.Bottom;
                  rect2 = iconBoundingBoxes[index];
                  if (bottom < rect2.Bottom)
                  {
                    int width = rect1.Size.Width;
                    rect2 = iconBoundingBoxes[index];
                    if (width < rect2.Size.Width)
                    {
                      flag = true;
                      break;
                    }
                  }
                }
              }
            }
          }
        }

        if (!flag)
        {
          Bitmap bitmap1 = Form1.MatToBitmap(mat2)
            .Clone(new System.Drawing.Rectangle(rect1.X, rect1.Y, rect1.Width, rect1.Height),
              PixelFormat.Format32bppRgb);
          Bitmap bitmap2 = bitmap1.Width <= bitmap1.Height
            ? new Bitmap((Image)Form1.ResizeImage((Image)bitmap1,
              (int)(50.0 / ((double)bitmap1.Height / (double)bitmap1.Width)), 50))
            : new Bitmap((Image)Form1.ResizeImage((Image)bitmap1, 50,
              (int)(50.0 / ((double)bitmap1.Width / (double)bitmap1.Height))));
          Bitmap original = new Bitmap(68, 68);
          using (Graphics graphics = Graphics.FromImage((Image)original))
          {
            graphics.Clear(Color.Black);
            graphics.DrawImage((Image)bitmap2, 9, 9);
          }

          bitmapList.Add(new Bitmap((Image)original));
          clasters_coord.Add(new System.Drawing.Point(rect1.X + rect1.Width / 2, rect1.Y + rect1.Height / 2));
          bitmap2.Dispose();
          original.Dispose();
        }
      }

      mat1.Dispose();
      mat2.Dispose();
      List<Mat> clasters_searched_mat = new List<Mat>();
      for (int index = 0; index < bitmapList.Count; ++index)
        clasters_searched_mat.Add(Form1.ProcessScreenshot(0, new Bitmap((Image)bitmapList[index])).ToMat());
      List<System.Drawing.Point> positionAfterIi = new List<System.Drawing.Point>();
      System.Drawing.Point[] clicks_dop = new System.Drawing.Point[5];
      int countere = 0;
      object lockObj = new object();
      for (int i2 = 0; i2 < bitmapList.Count; i2++)
      {
        bool yes = true;
        Parallel.For(0, dir_index.Length, (Action<int>)(dir_i =>
        {
          if (dir_index[dir_i] == -1)
            return;
          Bitmap SendImage = new Bitmap((Image)Form1.MatToBitmap(clasters_searched_mat[i2]));
          int count = Form1.ref_imgs[dir_index[dir_i]].Count;
          for (int index1 = 0; index1 < count && Volatile.Read(ref yes); ++index1)
          {
            Bitmap originalBitmap = new Bitmap((Image)Form1.MatToBitmap(Form1.ref_imgs[dir_index[dir_i]][index1]));
            for (int angle = 0; angle < 340 && Volatile.Read(ref yes); angle += 15)
            {
              double confidence = 0.66;
              if (Form1.FindImagesFromResourceNil("", SendImage, Form1.RotateImage(originalBitmap, (float)angle),
                    confidence).X != -1)
              {
                lock (lockObj)
                {
                  if (yes)
                  {
                    ++countere;
                    System.Drawing.Point[] pointArray = clicks_dop;
                    int index2 = dir_i;
                    System.Drawing.Point point1 = clasters_coord[i2];
                    int x = point1.X;
                    point1 = clasters_coord[i2];
                    int y = point1.Y;
                    System.Drawing.Point point2 = new System.Drawing.Point(x, y);
                    pointArray[index2] = point2;
                    dir_index[dir_i] = -1;
                    yes = false;
                  }
                }

                originalBitmap.Dispose();
                return;
              }
            }

            originalBitmap.Dispose();
          }

          SendImage.Dispose();
        }));
        if (bitmapList.Count - 1 - i2 + countere < 5)
          break;
      }

      background_dbit_image.Dispose();
      question_image.Dispose();
      for (int index = 0; index < clicks_dop.Length && !(clicks_dop[index] == System.Drawing.Point.Empty); ++index)
        positionAfterIi.Add(clicks_dop[index]);
      foreach (DisposableObject disposableObject in clasters_searched_mat)
        disposableObject.Dispose();
      foreach (Image image in bitmapList)
        image.Dispose();
      return positionAfterIi;
    }

    background_dbit_image.Dispose();
    question_image.Dispose();
    return (List<System.Drawing.Point>)null;
  }

  public static List<OpenCvSharp.Rect> FindIconBoundingBoxes(
    Mat inputImage,
    double minArea = 145.0,
    double maxAreaRatio = 0.9)
  {
    Cv2.CvtColor((InputArray)inputImage, (OutputArray)inputImage, ColorConversionCodes.BGR2GRAY);
    OpenCvSharp.Point[][] contours = (OpenCvSharp.Point[][])null;
    HierarchyIndex[] hierarchy = (HierarchyIndex[])null;
    Cv2.FindContours((InputArray)inputImage, out contours, out hierarchy, RetrievalModes.List,
      ContourApproximationModes.ApproxSimple);
    List<OpenCvSharp.Rect> iconBoundingBoxes = new List<OpenCvSharp.Rect>();
    int num1 = inputImage.Width * inputImage.Height;
    for (int index = 0; index < contours.Length; ++index)
    {
      double num2 = Cv2.ContourArea((IEnumerable<OpenCvSharp.Point>)contours[index]);
      if (num2 > minArea && num2 / (double)num1 < maxAreaRatio && hierarchy[index].Parent == -1)
      {
        OpenCvSharp.Rect rect = Cv2.BoundingRect((IEnumerable<OpenCvSharp.Point>)contours[index]);
        iconBoundingBoxes.Add(rect);
      }
    }

    Cv2.Threshold((InputArray)inputImage, (OutputArray)inputImage, 1.0, (double)byte.MaxValue, ThresholdTypes.Binary);
    Cv2.CvtColor((InputArray)inputImage, (OutputArray)inputImage, ColorConversionCodes.GRAY2BGR);
    return iconBoundingBoxes;
  }

  public static Bitmap RotateImage(Bitmap originalBitmap, float angle)
  {
    double num1 = (double)angle * Math.PI / 180.0;
    double num2 = Math.Abs(Math.Cos(num1));
    double num3 = Math.Abs(Math.Sin(num1));
    int width = (int)((double)originalBitmap.Width * num2 + (double)originalBitmap.Height * num3);
    int height = (int)((double)originalBitmap.Width * num3 + (double)originalBitmap.Height * num2);
    Bitmap bitmap = new Bitmap(width, height);
    using (Graphics graphics = Graphics.FromImage((Image)bitmap))
    {
      graphics.Clear(Color.FromArgb(0, 0, 0));
      graphics.InterpolationMode = InterpolationMode.High;
      graphics.PixelOffsetMode = PixelOffsetMode.HighSpeed;
      graphics.TranslateTransform((float)(width / 2), (float)(height / 2));
      graphics.RotateTransform(angle);
      graphics.TranslateTransform((float)(-originalBitmap.Width / 2), (float)(-originalBitmap.Height / 2));
      graphics.DrawImage((Image)originalBitmap, new System.Drawing.Point(0, 0));
      return bitmap;
    }
  }

  private async Task InitializeCaptchaEnginesAsync()
  {
    Program.RuntimeLog("INFO", "Captcha", "Initialize", "CAPTCHA model initialization started.");
    int minWorkerThreads;
    int minIoThreads;
    ThreadPool.GetMinThreads(out minWorkerThreads, out minIoThreads);
    int desiredMinWorkerThreads = Math.Max(minWorkerThreads, 32 /*0x20*/);
    if (desiredMinWorkerThreads > minWorkerThreads && ThreadPool.SetMinThreads(desiredMinWorkerThreads, minIoThreads))
    {
      Program.RuntimeLog("INFO", "Captcha", "Initialize",
        $"Thread pool minimum raised: {minWorkerThreads} -> {desiredMinWorkerThreads} worker threads.");
      minWorkerThreads = desiredMinWorkerThreads;
    }

    int availableWorkerThreads;
    int availableIoThreads;
    ThreadPool.GetAvailableThreads(out availableWorkerThreads, out availableIoThreads);
    Program.RuntimeLog("INFO", "Captcha", "Initialize",
      $"Host capacity: cpuCores={Environment.ProcessorCount}; threadPoolMin={minWorkerThreads}/{minIoThreads}; threadPoolAvailable={availableWorkerThreads}/{availableIoThreads}.");
    try
    {
      await Task.Run((Action)(() =>
      {
        // Отключаем DML для пазла, так как модель se2006.onnx падает с ошибкой LayerNormalization
        puzzleEngine.Initialize(true);

        // Для иконок оставляем DML (если он тоже упадет, программа сама перейдет на CPU)
        IconLocatorEngine.Initialize(true);
      })).WaitAsync(Form1.CaptchaInitializationTimeout);
      if (!puzzleEngine.IsInitialized || !IconLocatorEngine.IsInitialized)
        throw new InvalidOperationException("Одна из локальных CAPTCHA-моделей не перешла в готовое состояние.");
      Form1._captchaInitializationError = "";
      Form1._captchaEnginesReady = true;
      puzzleEngine.EnsureWarmedUpAsync();
      IconLocatorEngine.EnsureWarmedUpAsync();
      Program.RuntimeLog("INFO", "Captcha", "Initialize",
        $"CAPTCHA model initialization completed; puzzle={puzzleEngine.IsInitialized.ToString()}; icons={IconLocatorEngine.IsInitialized.ToString()}.");
      Form1.localStatusText = "Локальные CAPTCHA-модели готовы";
    }
    catch (Exception ex)
    {
      Form1._captchaEnginesReady = false;
      AggregateException aggregateException = ex as AggregateException;
      Exception rootException = aggregateException != null ? ((Exception)aggregateException).GetBaseException() : ex;
      Form1._captchaInitializationError = rootException.Message;
      Program.RuntimeLog("ERROR", "Captcha", "Initialize", "CAPTCHA model initialization failed.", rootException);
      Form1.localStatusText = "Ошибка локальных CAPTCHA-моделей";
      int num = (int)MessageBox.Show((IWin32Window)this,
        $"Локальные CAPTCHA-модели не загрузились.\n\n{rootException.Message}\n\nЗапуск бота заблокирован.", "UltraReg",
        MessageBoxButtons.OK, MessageBoxIcon.Hand);
      rootException = (Exception)null;
      aggregateException = (AggregateException)null;
    }
  }

  private static string FindBrowserExecutable()
  {
    // 1. Пытаемся найти Ghost Browser (обычно он ставится в LOCALAPPDATA)
    string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    string[] ghostPaths =
    {
      Path.Combine(localAppData, "GhostBrowser", "Application", "GhostBrowser.exe"),
      Path.Combine(localAppData, "GhostBrowser", "Application", "ghost.exe"),
      @"C:\Program Files\GhostBrowser\Application\GhostBrowser.exe",
      @"C:\Program Files (x86)\GhostBrowser\Application\GhostBrowser.exe"
    };

    foreach (string path in ghostPaths)
    {
      if (File.Exists(path))
      {
        Program.RuntimeLog("INFO", "Chrome", "Find", $"Найден Ghost Browser: {path}");
        return path;
      }
    }

    // 2. Если Ghost Browser не найден, ищем Яндекс.Браузер (как было раньше)
    string[] strArray1 = new string[3]
    {
      Environment.GetFolderPath((Environment.SpecialFolder)28),
      Environment.GetFolderPath((Environment.SpecialFolder)42),
      Environment.GetFolderPath((Environment.SpecialFolder)38)
    };
    string[] strArray2 = new string[2]
    {
      "Yandex\\YandexBrowser",
      "Yandex\\YandexBrowserBeta"
    };
    foreach (string str1 in strArray1)
    {
      if (!string.IsNullOrWhiteSpace(str1))
      {
        foreach (string str2 in strArray2)
        {
          string browserExecutable = Path.Combine(str1, str2, "Application", "browser.exe");
          if (File.Exists(browserExecutable))
            return browserExecutable;
        }
      }
    }

    // 3. Если ничего не нашли, ищем Google Chrome
    string[] strArray3 = new string[3]
    {
      "Google\\Chrome",
      "Google\\Chrome Beta",
      "Google\\Chrome SxS"
    };
    foreach (string str3 in strArray1)
    {
      if (!string.IsNullOrWhiteSpace(str3))
      {
        foreach (string str4 in strArray3)
        {
          string browserExecutable = Path.Combine(str3, str4, "Application", "chrome.exe");
          if (File.Exists(browserExecutable))
            return browserExecutable;
        }
      }
    }

    // 4. Фоллбэк на PATH
    foreach (string str in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator,
               StringSplitOptions.RemoveEmptyEntries))
    {
      string browserExecutable = Path.Combine(str.Trim(), "chrome.exe");
      if (File.Exists(browserExecutable))
        return browserExecutable;
    }

    throw new FileNotFoundException("Не найден ни Ghost Browser, ни Яндекс.Браузер, ни Google Chrome.");
  }

  private static bool IsYandexBrowser(string executablePath)
  {
    return !string.IsNullOrEmpty(executablePath) &&
           executablePath.IndexOf("YandexBrowser", StringComparison.OrdinalIgnoreCase) >= 0;
  }

  private static string PrepareWritableProfileDirectory()
  {
    string folderPath = Environment.GetFolderPath((Environment.SpecialFolder)28);
    string str1 =
      Path.Combine(string.IsNullOrWhiteSpace(folderPath) ? Form1.exeDirectory : Path.Combine(folderPath, "UltraReg_v2"),
        "profile");
    Directory.CreateDirectory(str1);
    string str2 = Path.Combine(str1, ".write-test-" + Guid.NewGuid().ToString("N"));
    try
    {
      File.WriteAllText(str2, "ok");
    }
    finally
    {
      if (File.Exists(str2))
        File.Delete(str2);
    }

    return str1;
  }



  public static int CalculatePuzzleOffset(Bitmap captchaImage, int maxOffset)
  {
    try
    {
      using (Mat mat = OpenCvSharp.Extensions.BitmapConverter.ToMat(captchaImage))
      {
        int tileW = mat.Width / 3;
        int tileH = mat.Height / 3;

        // Вырезаем 9 плиток
        Mat[] tiles = new Mat[9];
        for (int row = 0; row < 3; row++)
        {
          for (int col = 0; col < 3; col++)
          {
            int idx = row * 3 + col;
            tiles[idx] = mat[new OpenCvSharp.Rect(col * tileW, row * tileH, tileW, tileH)].Clone();
          }
        }

        int bestOffset = 0;
        double minDiff = double.MaxValue;

        // Перебираем сдвиги от 0 до maxOffset (ширина ползунка)
        // В таких капчах сдвиг обычно кратен ширине одной плитки
        for (int offset = 0; offset < maxOffset; offset += 5)
        {
          double currentDiff = 0;

          // Симулируем сдвиг: проверяем, насколько хорошо стыкуются края плиток
          // (Упрощенная логика: ищем сдвиг, при котором линии на стыках минимальны)
          // В реальности, здесь нужно сравнивать гистограммы или пиксели краев.

          // Для 3x3 пазла сдвиг обычно равен 1 или 2 плиткам (100 или 200 пикселей)
          // Но так как перемешивание рандомное, мы ищем точку, где картинка собирается.

          // *Примечание:* Если ползунок двигает плитки линейно (как ленту), 
          // то нам нужно найти такой X, при котором левый край одной плитки совпадает с правым краем другой.
          if (Math.Abs(currentDiff) < minDiff)
          {
            minDiff = currentDiff;
            bestOffset = offset;
          }
        }

        // Если не удалось вычислить точный сдвиг, делаем запасной вариант
        // Обычно ползунок нужно двигать на ширину 1 или 2 плиток (100 или 200px)
        return bestOffset == 0 ? 150 : bestOffset;
      }
    }
    catch
    {
      return 150; // Фоллбэк
    }
  }

  public async Task DragSliderSmoothlyAsync(int targetX)
  {
    Program.RuntimeLog("INFO", "Captcha", "Slider", $"Плавно тащим ползунок на {targetX} пикселей...");

    // Замени '.slider-button' и '.slider-track' на реальные классы с сайта!
    // ВАЖНО: Тебе нужно посмотреть их в F12 (Elements)
    string script = $@"
    (async function() {{
        const handle = document.querySelector('.slider-button'); // Кнопка ползунка
        const track = document.querySelector('.slider-track');   // Дорожка
        
        if (!handle || !track) return 'ERROR: Классы слайдера не найдены';

        const rect = handle.getBoundingClientRect();
        const startX = rect.left + rect.width / 2;
        const startY = rect.top + rect.height / 2;
        const endX = startX + {targetX};

        const createEvent = (type, clientX) => {{
            return new MouseEvent(type, {{
                bubbles: true, cancelable: true, view: window,
                clientX: clientX, clientY: startY, button: 0
            }});
        }};

        handle.dispatchEvent(createEvent('mousedown', startX));
        
        // Имитация движения руки (с ускорением и замедлением)
        const steps = 35; 
        for (let i = 1; i <= steps; i++) {{
            let progress = i / steps;
            // Формула ease-in-out (плавный старт и финиш)
            let easeProgress = progress < 0.5 ? 2 * progress * progress : 1 - Math.pow(-2 * progress + 2, 2) / 2;
            
            // Небольшой рандом, чтобы не было идеально ровной линии
            let jitter = (Math.random() - 0.5) * 2; 
            let currentX = startX + ({targetX} * easeProgress) + jitter;
            
            document.dispatchEvent(createEvent('mousemove', currentX));
            await new Promise(r => setTimeout(r, 10 + Math.random() * 10));
        }}

        handle.dispatchEvent(createEvent('mouseup', endX));
        return 'SUCCESS';
    }})();
    ";

    string result = await Form1.EvalJSAsync(script);
    if (result != null && result.Contains("ERROR"))
    {
      Program.RuntimeLog("ERROR", "Captcha", "Slider", result);
    }

    // Ждем, пока сервер проверит капчу (обычно 1-2 секунды)
    await Task.Delay(2000);
  }

  public static async Task<string> SetSliderAndGetImageAsync(int sliderValue)
  {
    string script = $@"
    (async function() {{
        const slider = document.getElementById('variantSlider');
        if (!slider) return 'ERROR: Слайдер не найден';

        // Меняем значение
        slider.value = {sliderValue};
        
        // Вызываем события, чтобы Angular (или React) понял, что значение изменилось
        slider.dispatchEvent(new Event('input', {{ bubbles: true }}));
        slider.dispatchEvent(new Event('change', {{ bubbles: true }}));

        // Ждем 50мс, чтобы canvas успел перерисоваться
        await new Promise(r => setTimeout(r, 50));

        const canvas = document.querySelector('canvas');
        if (!canvas) return 'ERROR: Canvas не найден';

        return canvas.toDataURL('image/png');
    }})();";

    string result = await Form1.EvalJSAsync(script);
    return result;
  }

 

  public static async Task SolveSliderPuzzleAsync()
  {
      Program.RuntimeLog("INFO", "Captcha", "Puzzle", "Начинаем перебор слайдера (0-14)...");
      
      int bestValue = 0;
      double minScore = double.MaxValue;
      Bitmap bestImage = null;

      // Перебираем все возможные положения слайдера
      for (int i = 0; i <= 14; i++)
      {
          string base64 = await SetSliderAndGetImageAsync(i);
          
          if (string.IsNullOrEmpty(base64) || base64.StartsWith("ERROR"))
          {
              Program.RuntimeLog("ERROR", "Captcha", "Puzzle", $"Ошибка при значении {i}: {base64}");
              continue;
          }

          // Убираем префикс data:image/png;base64,
          string rawBase64 = base64.Substring(base64.IndexOf(",") + 1);
          byte[] imageBytes = Convert.FromBase64String(rawBase64);
          
          using (MemoryStream ms = new MemoryStream(imageBytes))
          {
              Bitmap bmp = new Bitmap(ms);
              double score = CalculateSeamScore(bmp);
              
              Program.RuntimeLog("DEBUG", "Captcha", "Puzzle", $"Позиция {i}: score = {score:F2}");

              if (score < minScore)
              {
                  minScore = score;
                  bestValue = i;
                  bestImage?.Dispose();
                  bestImage = new Bitmap(bmp);
              }
              else
              {
                  bmp.Dispose();
              }
          }
      }

      Program.RuntimeLog("INFO", "Captcha", "Puzzle", $"Лучшая позиция: {bestValue} (score={minScore:F2})");

      // Ставим ползунок на найденное лучшее значение
      await SetSliderAndGetImageAsync(bestValue);
      await Task.Delay(500); // Даем UI обновиться

      // Нажимаем кнопку "Отправить"
      string submitScript = @"
      (function() {
          // Ищем кнопку по классу из твоего HTML
          const btn = document.querySelector('.verify-button'); 
          if (btn) {
              btn.click();
              return 'SUBMITTED';
          }
          return 'ERROR: Кнопка Отправить не найдена';
      })();";

      string submitResult = await Form1.EvalJSAsync(submitScript);
      Program.RuntimeLog("INFO", "Captcha", "Puzzle", $"Результат отправки: {submitResult}");

      await Task.Delay(2000); // Ждем ответа от сервера

      if (bestImage != null)
      {
          // Можно сохранить лучшую картинку для отладки
          // bestImage.Save("best_puzzle_solved.png", ImageFormat.Png);
          bestImage.Dispose();
      }
  }



  public static double CalculateSeamScore(Bitmap bmp)
  {
    try
    {
      using (Mat mat = OpenCvSharp.Extensions.BitmapConverter.ToMat(bmp))
      using (Mat gray = mat.CvtColor(ColorConversionCodes.BGR2GRAY))
      {
        int w = gray.Width;
        int h = gray.Height;
        int[] seamX = { w / 3, (w * 2) / 3 };
        int[] seamY = { h / 3, (h * 2) / 3 };

        double totalDiff = 0;
        int offset = 3; // Отступаем 3 пикселя от линии сетки, чтобы не сравнивать черные рамки
            
        // Проверяем вертикальные стыки
        foreach (int x in seamX)
        {
          if (x >= w - offset - 1) continue;
          for (int y = 0; y < h; y++)
          {
            byte left = gray.At<byte>(y, x - offset);
            byte right = gray.At<byte>(y, x + offset);
            totalDiff += Math.Abs(left - right);
          }
        }

        // Проверяем горизонтальные стыки
        foreach (int y in seamY)
        {
          if (y >= h - offset - 1) continue;
          for (int x = 0; x < w; x++)
          {
            byte top = gray.At<byte>(y - offset, x);
            byte bottom = gray.At<byte>(y + offset, x);
            totalDiff += Math.Abs(top - bottom);
          }
        }
            
        return totalDiff;
      }
    }
    catch { return double.MaxValue; }
  }


  private static string PrepareManualTestProfileDirectory(string profileFolderName)
  {
    // Создаем папку профиля в LOCALAPPDATA (например, C:\Users\user\AppData\Local\UltraReg_Ghost_Profile)
    string folderPath = Environment.GetFolderPath((Environment.SpecialFolder) 28);
    string ghostProfileName = "UltraReg_Ghost_Profile"; // Отдельное имя для Ghost Browser
    
    string str1 = !string.IsNullOrWhiteSpace(folderPath) 
      ? Path.Combine(folderPath, ghostProfileName) 
      : throw new InvalidOperationException("LOCALAPPDATA is not available for the operator browser profile.");
        
    Directory.CreateDirectory(str1);
    
    // Проверка на запись
    string str2 = Path.Combine(str1, ".write-test-" + Guid.NewGuid().ToString("N"));
    try
    {
      File.WriteAllText(str2, "ok");
    }
    finally
    {
      if (File.Exists(str2))
        File.Delete(str2);
    }
    return str1;
  }

  private static Config CreateBrowserConfig(string chromeExecutable, string userDataDirectory)
  {
    Config browserConfig = new Config()
    {
      BrowserExecutablePath = chromeExecutable,
      Headless = false,
      AutodiscoverTargets = true,
      UserDataDir = userDataDirectory
    };
    
    // Отключаем фоновые процессы, чтобы не мешали работе
    browserConfig.AddArgument("--disable-background-networking");
    browserConfig.AddArgument("--disable-component-update");
    browserConfig.AddArgument("--disable-sync");
    browserConfig.AddArgument("--no-first-run");
    browserConfig.AddArgument("--no-default-browser-check");
    
    // ВАЖНО: Для Ghost Browser (и Chrome) нужен отладочный порт, чтобы бот мог к нему подключиться
    browserConfig.AddArgument("--remote-debugging-port=9222"); 
    
    // Отключаем прокси (если не используем), чтобы не было конфликтов
    browserConfig.AddArgument("--no-proxy-server");

    return browserConfig;
  }

  private static async Task<bool> IsDebugPortAliveAsync(int port, int timeoutMs)
  {
    if (port <= 0)
      return false;
    try
    {
      using (CancellationTokenSource timeoutCts = new CancellationTokenSource(Math.Max(1, timeoutMs)))
      {
        using (HttpResponseMessage response = await Form1.DebugPortHttpClient.GetAsync($"http://127.0.0.1:{port}/json/version", HttpCompletionOption.ResponseHeadersRead, timeoutCts.Token))
          return response.IsSuccessStatusCode;
      }
    }
    catch (Exception ex)
    {
      return false;
    }
  }

  internal static System.Drawing.Rectangle GetImageNil(
    string image,
    Bitmap SendImage,
    Bitmap SerchImg,
    double cof = 0.99,
    int grac = 0)
  {
    return !(Form1.ScreenResolution == "YorSize") ? Form1.FindImagesFromResourceNil(image, SendImage, SerchImg, cof, grac) : Form1.FindImagesFromResourceNil(image, SendImage, SerchImg, cof, grac);
  }

  private async void Form1_Load(object sender, EventArgs e)
  {
    Program.RuntimeLog("INFO", "UI", nameof (Form1_Load), $"Form load entered; offline={Program.OfflineMode.ToString()}.");
    try
    {
      if (Program.OfflineMode)
      {
        Program.StartupLog("Offline UI resources starting");
        this.MainForma.Load();
        Program.StartupLog("Offline startup completed");
        this.Text = "UltraReg — offline diagnostics";
      }
      else
      {
        Program.StartupLog("Form1_Load: preparing initial state");
        Form1.needData[Form1.now_car_index].ReservationId = "";
        Form1.needData[Form1.now_car_index].FacilityId = "";
        this.checkBox1.Parent = (Control) this;
        this.BackColor = Color.FromArgb(15, 15, 15);
        Program.StartupLog("Form1_Load: MainForma.Load starting");
        this.MainForma.Load();
        Program.StartupLog("Form1_Load: MainForma.Load completed");
        Form1.customDatePicker = new Form1.DatePicker_Custom((Form) this, (FontCollection) this.MainForma.fonts);
        Program.StartupLog("Form1_Load: DatePicker_Custom.Load starting");
        Form1.customDatePicker.Load();
        Program.StartupLog("Form1_Load: DatePicker_Custom.Load completed");
        Form1.customDatePicker.background.Location = new System.Drawing.Point(this.slet_button.Left, this.slet_button.Top + 10 - Form1.customDatePicker.background.Height);
        Form1.customDatePicker.background.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        Form1.customDatePicker.background_slots_aval.Location = new System.Drawing.Point(Form1.customDatePicker.background.Right + 12, Form1.customDatePicker.background.Top);
        this.Controls.Add((Control) Form1.customDatePicker.background);
        this.Controls.Add((Control) Form1.customDatePicker.background_slots_aval);
        this.Region = (Region) Region.FromHrgn(Form1.Visual.CrRoReR(0, 0, this.Width, this.Height, 30, 30));
        this.slet_button.Width = Form1.customDatePicker.background.Width;
        Form1.customDatePicker.background.Region = (Region) Region.FromHrgn(Form1.Visual.CrRoReR(0, 0, Form1.customDatePicker.background.Width, Form1.customDatePicker.background.Height + 15, 15, 15));
        Form1.customDatePicker.background_slots_aval.Region = (Region) Region.FromHrgn(Form1.Visual.CrRoReR(0, 0, Form1.customDatePicker.background_slots_aval.Width, Form1.customDatePicker.background_slots_aval.Height, 15, 15));
        this.slet_button.Region = (Region) Region.FromHrgn(Form1.Visual.CrRoReR(0, 0, this.slet_button.Width, this.slet_button.Height, 15, 15));
        this.switchSlotsVisible.Image = (Image) Resources.opti;
        this.switchSlotsVisible.Parent = (Control) this;
        this.switchSlotsVisible.Visible = true;
        this.exit.Location = new System.Drawing.Point(this.Width - this.exit.Width - 9, 9);
        this.checkBox1.Font = (Font) new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 12f);
        this.ApplyCheckBoxStyle();
        this.StartClock();
        this.SetupStrikeControls();
        this.slet_button.SendToBack();
        Program.StartupLog("Form1_Load: TileMatcher construction starting");
        
        {
          Program.StartupLog("Form1_Load: TileMatcher construction completed");
          this.label2.Visible = Form1.predictCaptcha;
          try
          {
            Program.StartupLog("Form1_Load: SetDriver starting");
            await this.SetDriver();
            Program.RuntimeLog("INFO", "Chrome", "Launch", "Profile browser launch completed.");
          }
          catch (Exception ex1)
          {
            Form1.localStatusText = "Ошибка запуска браузера";
            Program.RuntimeLog("ERROR", "Chrome", "Launch", "Profile Chrome launch failed.", ex1);
            try
            {
              await this.InitializeCaptchaEnginesAsync();
            }
            catch (Exception ex2)
            {
              Program.RuntimeLog("ERROR", "Captcha", "Initialize", "CAPTCHA model initialization failed after a Chrome launch error.", ex2);
            }
            int num = (int) MessageBox.Show((IWin32Window) this, "Не удалось запустить браузер.\n\nСкорее всего, окно Яндекс.Браузера с рабочим профилем уже открыто. Тогда программа не может ни подключиться к нему, ни запустить своё.\n\nЧто сделать:\n1. Закройте все окна Яндекс.Браузера.\n2. Запустите файл «1 - Запустить Яндекс UltraReg 9222.cmd» из папки с программой.\n3. Дождитесь окна браузера и откройте UltraReg заново.\n\n" + ex1.Message, "UltraReg", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            return;
          }
          this.Left = Screen.PrimaryScreen.Bounds.Width / 2 + this.Width / 2;
          this.Top = this.Height / 3;
          if (File.Exists(Path.Combine(Form1.exeDirectory, "saveRegTimes.times")))
          {
            string[] array = File.ReadAllLines(Path.Combine(Form1.exeDirectory, "saveRegTimes.times"));
            int num = 0;
            string[] array2 = array;
            string[] strArray = array2;
            for (int index = 0; index < strArray.Length; ++index)
            {
              string text = strArray[index];
              if (!string.IsNullOrWhiteSpace(text))
              {
                string[] array3 = text.Split(new char[1]
                {
                  ' '
                }, StringSplitOptions.RemoveEmptyEntries);
                if (num < 5 && array3.Length >= 5)
                {
                  Form1.customDatePicker.Add_picker();
                  try
                  {
                    int year = int.Parse(array3[0]);
                    int month = int.Parse(array3[1]);
                    int day = int.Parse(array3[2]);
                    int hour = int.Parse(array3[3]);
                    int hour2 = int.Parse(array3[4]);
                    Form1.customDatePicker.dateTimePicker[num].Value = new DateTime(year, month, day, hour, 0, 0);
                    Form1.customDatePicker.dateTimePicker_last[num].Value = new DateTime(year, month, day, hour2, 0, 0);
                  }
                  catch (Exception ex)
                  {
                    DateTimePicker dateTimePicker = Form1.customDatePicker.dateTimePicker[num];
                    DateTime dateTime1 = DateTime.Now;
                    dateTime1 = dateTime1.Date;
                    DateTime dateTime2 = dateTime1.AddDays(1.0);
                    dateTimePicker.Value = dateTime2;
                  }
                  ++num;
                }
                array3 = (string[]) null;
                text = (string) null;
              }
            }
            strArray = (string[]) null;
            array = (string[]) null;
            array2 = (string[]) null;
          }
          if (File.Exists(Path.Combine(Form1.exeDirectory, "atSecStart.txt")))
          {
            try
            {
              Form1.inSecCheckTime = float.Parse(File.ReadAllText(Path.Combine(Form1.exeDirectory, "atSecStart.txt")));
            }
            catch
            {
              Form1.inSecCheckTime = 1f;
            }
          }
          else
          {
            File.WriteAllText(Path.Combine(Form1.exeDirectory, "atSecStart.txt"), "1");
            Form1.inSecCheckTime = 1f;
          }
          Form1.LoadStrikeSchedule();
          this.RefreshStrikeControls();
          if (File.Exists(Path.Combine(Form1.exeDirectory, "задержка мс между решением капчи валидацией.txt")))
          {
            try
            {
              float num2 = float.Parse(File.ReadAllText(Path.Combine(Form1.exeDirectory, "задержка мс между решением капчи валидацией.txt")));
              if ((double) num2 >= 1500.0)
                Form1.timeSecWait = num2;
            }
            catch
            {
              Form1.timeSecWait = 2050f;
            }
          }
          else
          {
            File.WriteAllText(Path.Combine(Form1.exeDirectory, "задержка мс между решением капчи валидацией.txt"), "2050");
            Form1.timeSecWait = 2050f;
          }
          if (File.Exists(Path.Combine(Form1.exeDirectory, "ожидание мс после валидейта капчи.txt")))
          {
            try
            {
              float num3 = float.Parse(File.ReadAllText(Path.Combine(Form1.exeDirectory, "ожидание мс после валидейта капчи.txt")));
              if ((double) num3 >= 1.0)
                Form1.waitAfterValidate = num3;
            }
            catch
            {
              Form1.waitAfterValidate = 1f;
            }
          }
          else
          {
            File.WriteAllText(Path.Combine(Form1.exeDirectory, "ожидание мс после валидейта капчи.txt"), "1");
            Form1.waitAfterValidate = 1f;
          }
          if (File.Exists(Path.Combine(Form1.exeDirectory, "общее время не менее мс.txt")))
          {
            try
            {
              float num4 = float.Parse(File.ReadAllText(Path.Combine(Form1.exeDirectory, "общее время не менее мс.txt")));
              if ((double) num4 >= 1.0)
                Form1.wait4sec = (int) num4;
            }
            catch
            {
              Form1.wait4sec = 2000;
            }
          }
          else
          {
            File.WriteAllText(Path.Combine(Form1.exeDirectory, "общее время не менее мс.txt"), "3501");
            Form1.wait4sec = 2000;
          }
          if (File.Exists(Path.Combine(Form1.exeDirectory, "одиночный запрос.txt")))
          {
            try
            {
              Form1.SingleRequestMode = File.ReadAllText(Path.Combine(Form1.exeDirectory, "одиночный запрос.txt")).Trim() == "1";
            }
            catch
            {
              Form1.SingleRequestMode = false;
            }
          }
          else
          {
            Form1.SingleRequestMode = false;
            try
            {
              File.WriteAllText(Path.Combine(Form1.exeDirectory, "одиночный запрос.txt"), "0");
            }
            catch
            {
            }
          }
          Program.RuntimeLog("INFO", "Network", "RequestMode", $"Request mode selected; singleRequest={Form1.SingleRequestMode.ToString()}.");
          Form1.fromDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
          Form1.sratNaSlot = true;
          Form1.randomStart = true;
          this.gkh.HookedKeys.Add(Keys.F4);
          this.gkh.HookedKeys.Add(Keys.F8);
          this.gkh.HookedKeys.Add(Keys.F10);
          this.gkh.HookedKeys.Add(Keys.Return);
          this.gkh.HookedKeys.Add(Keys.Left);
          this.gkh.HookedKeys.Add(Keys.Right);
          await this.InitializeCaptchaEnginesAsync();
          if (!Form1._captchaEnginesReady)
            return;
          this.gkh.KeyDown += new KeyEventHandler(this.gkh_KeyDonw);
          this.gkh.KeyUp += new KeyEventHandler(this.gkh_KeyUp);
        }
        Program.RuntimeLog("INFO", "UI", nameof (Form1_Load), "Form load completed.");
      }
    }
    catch (Exception ex)
    {
      Form1.localStatusText = "UltraReg startup failed";
      this.Text = "UltraReg - startup failed";
      Program.ReportStartupFailure(nameof (Form1_Load), ex);
    }
  }

  internal static (int[], string[]) GetIconsTaskNamec(Bitmap task_image)
  {
    Bitmap[] bitmapArray = new Bitmap[5];
    string[] strArray1 = new string[5];
    int[] numArray = new int[5];
    string[] strArray2 = Form1.folders_icons.Item1;
    for (int index1 = 0; index1 < 5; ++index1)
    {
      bitmapArray[index1] = task_image.Clone(new System.Drawing.Rectangle(index1 * ((task_image.Width - 5) / 5), 0, (task_image.Width - 5) / 5, task_image.Height), PixelFormat.Format32bppRgb);
      string str = "";
      for (int index2 = 0; index2 < strArray2.Length; ++index2)
      {
        for (int index3 = 0; index3 < Form1.folders_icons.Item2[index2].Count; ++index3)
        {
          lock (bitmapArray[index1])
          {
            lock (Form1.folders_icons.Item2[index2][index3])
            {
              if (Form1.FindImagesFromResourceNil("", bitmapArray[index1], Form1.folders_icons.Item2[index2][index3], 0.97).X != -1)
              {
                str += strArray2[index2].Remove(0, 6);
                numArray[index1] = index2;
                index2 = 9999999;
                break;
              }
            }
          }
        }
      }
      strArray1[index1] = str;
    }
    task_image.Dispose();
    Form1.MemoryManagement.FlushMemory();
    return (numArray, strArray1);
  }

  private static byte[] ComputeFileHash(string filePath)
  {
    using (SHA256 shA256 = SHA256.Create())
    {
      using (FileStream fileStream = File.OpenRead(filePath))
        return ((HashAlgorithm) shA256).ComputeHash((Stream) fileStream);
    }
  }

  internal static (int[], string[]) GetIconsTaskNamecParse(Bitmap task_image)
  {
    Bitmap[] bitmapArray = new Bitmap[5];
    string[] strArray = new string[5];
    int[] numArray = new int[5];
    (string[], List<List<Bitmap>>) foldersIcons = Form1.folders_icons;
    for (int index = 0; index < 5; ++index)
    {
      bitmapArray[index] = task_image.Clone(new System.Drawing.Rectangle(index * ((task_image.Width - 5) / 5), 0, (task_image.Width - 5) / 5, task_image.Height), PixelFormat.Format32bppRgb);
      string str = "";
      bitmapArray[index].Save($"iconsGet\\ico{Form1.couf2.ToString()}.png");
      ++Form1.couf2;
      strArray[index] = str;
    }
    task_image.Dispose();
    Form1.MemoryManagement.FlushMemory();
    return (numArray, strArray);
  }

  internal async Task SetDriver()
  {
    if (this._isInitialized)
      return;
    Form1.exeDirectory = Path.GetDirectoryName(AppContext.BaseDirectory) ?? AppContext.BaseDirectory;
    (NoDriver.Core.Runtime.Browser, Tab, bool) valueTuple1 = await Form1.ConnectBrowserAsync(true);
    (NoDriver.Core.Runtime.Browser, Tab, bool) valueTuple2 = valueTuple1;
    NoDriver.Core.Runtime.Browser browser = valueTuple2.Item1;
    Tab tab = valueTuple2.Item2;
    bool ownsProcess = valueTuple2.Item3;
    this._browser = browser;
    this._tab = tab;
    this._ownsBrowserProcess = ownsProcess;
    Form1.StaticBrowser = this._browser;
    Form1.StaticTab = this._tab;
    Form1._monitorCts = new CancellationTokenSource();
    this.StartConnectionMonitor(this._browser, Form1._monitorCts.Token);
    this._isInitialized = true;
    this.Refresh();
    browser = (NoDriver.Core.Runtime.Browser) null;
    tab = (Tab) null;
  }

  private static async Task<(NoDriver.Core.Runtime.Browser browser, Tab tab, bool ownsProcess)> ConnectBrowserAsync(
    bool allowOwnProfileFallback)
  {
    bool flag = !allowOwnProfileFallback && Form1._ownChromeWasLaunched && Form1._ownChromeDebugPort.HasValue;
    if (flag)
      flag = await Form1.IsDebugPortAliveAsync(Form1._ownChromeDebugPort.Value, 1000);
    if (flag)
    {
      int ownPort = Form1._ownChromeDebugPort.Value;
      Program.RuntimeLog("INFO", "Chrome", "Reconnect", $"Reconnecting to the bot-launched Chrome on port {ownPort}.");
      try
      {
        NoDriver.Core.Runtime.Browser ownAttachedBrowser = await NoDriver.Core.Runtime.Browser.CreateAsync(Form1.CreateAttachConfig(ownPort));
        Tab ownAttachedTab = Form1.SelectPortalTab(ownAttachedBrowser);
        if (ownAttachedTab == (Tab) null)
          ownAttachedTab = await ownAttachedBrowser.GetAsync("https://eopp.epd-portal.ru/");
        if (ownAttachedTab != (Tab) null)
          return (ownAttachedBrowser, ownAttachedTab, true);
        Program.RuntimeLog("WARN", "Chrome", "Reconnect", $"Bot-launched Chrome on port {ownPort} returned no usable portal tab.");
        ownAttachedBrowser = (NoDriver.Core.Runtime.Browser) null;
        ownAttachedTab = (Tab) null;
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Chrome", "Reconnect", $"Could not reconnect to bot-launched Chrome on port {ownPort}; falling back to the existing recovery path.", ex);
      }
    }
    bool debugPortAlive = await Form1.IsDebugPortAliveAsync(9222, 1000);
    bool launchOwnChrome = !debugPortAlive;
    if (launchOwnChrome && !allowOwnProfileFallback)
    {
      bool ownProcessHasExited = false;
      if (Form1._ownChromeWasLaunched && Form1._savedProcessId.HasValue)
      {
        try
        {
          using (Process ownChrome = Process.GetProcessById(Form1._savedProcessId.Value))
            ownProcessHasExited = ownChrome.HasExited;
        }
        catch (Exception ex)
        {
          ownProcessHasExited = true;
        }
      }
      bool mayRestartOwnChrome = Form1._ownChromeWasLaunched & ownProcessHasExited && DateTime.UtcNow - Form1._lastOwnProfileLaunchUtc >= TimeSpan.FromMinutes(5.0);
      if (!mayRestartOwnChrome)
        throw new InvalidOperationException("Не удалось переподключиться к браузеру оператора на порту 9222. Свой браузер в этом случае не запускается: в нём нет ни авторизации, ни заявки.");
    }
    while (true)
    {
      if (!launchOwnChrome)
      {
        int attempts = launchOwnChrome ? 1 : (allowOwnProfileFallback ? 3 : 1);
        for (int attempt = 1; attempt <= attempts; ++attempt)
        {
          try
          {
            Program.RuntimeLog("INFO", "Chrome", "Attach", $"Connecting to existing Chrome on 127.0.0.1:9222; attempt={attempt}/{attempts}.");
            NoDriver.Core.Runtime.Browser attachedBrowser = await NoDriver.Core.Runtime.Browser.CreateAsync(Form1.CreateAttachConfig());
            Tab attachedTab = Form1.SelectPortalTab(attachedBrowser);
            if (attachedTab == (Tab) null)
            {
              Program.RuntimeLog("WARN", "Chrome", "Attach", "External Chrome has no portal tab; opening the portal page in it.");
              attachedTab = await attachedBrowser.GetAsync("https://eopp.epd-portal.ru/");
            }
            else
              Program.RuntimeLog("INFO", "Chrome", "Attach", "Existing portal tab attached; current page will not be replaced.");
            if (attachedTab != (Tab) null)
            {
              if (launchOwnChrome)
              {
                Program.RuntimeLog("INFO", "Chrome", "Launch", "Profile browser launched; portal page opened.");
              }
              else
              {
                Form1._savedProcessId = new int?();
                Form1._ownChromeDebugPort = new int?();
                Form1._ownChromeWasLaunched = false;
              }
              return (attachedBrowser, attachedTab, launchOwnChrome);
            }
            Program.RuntimeLog("WARN", "Chrome", "Attach", "External Chrome did not return a usable tab.");
            attachedBrowser = (NoDriver.Core.Runtime.Browser) null;
            attachedTab = (Tab) null;
          }
          catch (Exception ex)
          {
            Program.RuntimeLog("WARN", "Chrome", "Attach", $"External Chrome on 127.0.0.1:9222 is unavailable; attempt={attempt}/{attempts}.", ex);
          }
          if (attempt < attempts)
            await Task.Delay(2000);
        }
        if (!launchOwnChrome && allowOwnProfileFallback)
          launchOwnChrome = true;
        else
          goto label_71;
      }
      else
        break;
    }
    await Task.Delay(1000);
    string chromeExecutable = Form1.FindBrowserExecutable();
    bool yandexSelected = Form1.IsYandexBrowser(chromeExecutable);
    string browserName = yandexSelected ? "Yandex Browser" : "Chrome";
    string operatorProfileName = yandexSelected ? "UltraReg_yandex" : "UltraReg_manual_test";
    bool usingManualProfile = true;
    try
    {
      Form1.profilePath = Form1.PrepareManualTestProfileDirectory(operatorProfileName);
    }
    catch (Exception ex)
    {
      usingManualProfile = false;
      Form1.profilePath = Form1.PrepareWritableProfileDirectory();
      Program.RuntimeLog("WARN", "Chrome", "Launch", operatorProfileName + " profile is unavailable; falling back to the built-in profile.", ex);
      Program.RuntimeLog("WARN", "Chrome", "Launch", $"External browser is unavailable; launching a separate {browserName} with the built-in profile. The operator must sign in there (F8/F10) — this is NOT the operator's own window.");
    }
    if (usingManualProfile)
      Program.RuntimeLog("INFO", "Chrome", "Launch", $"No browser on port 9222; starting {browserName} with the {operatorProfileName} profile.");
    if (Form1._ownChromeWasLaunched && Form1._savedProcessId.HasValue)
    {
      try
      {
        using (Process previousChrome = Process.GetProcessById(Form1._savedProcessId.Value))
        {
          if (!previousChrome.HasExited)
          {
            if (!string.Equals(previousChrome.ProcessName, "chrome", StringComparison.OrdinalIgnoreCase))
              Program.RuntimeLog("WARN", "Chrome", "Launch", "Previous bot-launched Chrome PID is not a Chrome process; refusing to close it.");
            else if (previousChrome.CloseMainWindow() && previousChrome.WaitForExit(2000))
              Program.RuntimeLog("INFO", "Chrome", "Launch", "Previous bot-launched Chrome process stopped cleanly.");
            else
              Program.RuntimeLog("WARN", "Chrome", "Launch", "Previous bot-launched Chrome process did not stop cleanly; leaving it running.");
          }
        }
      }
      catch (ArgumentException ex)
      {
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Chrome", "Launch", "Previous bot-launched Chrome process could not be stopped cleanly.", ex);
      }
    }
    Form1._ownChromeDebugPort = new int?();
    NoDriver.Core.Runtime.Browser ownBrowser = await NoDriver.Core.Runtime.Browser.CreateAsync(Form1.CreateBrowserConfig(chromeExecutable, Form1.profilePath));
    Form1._ownChromeDebugPort = Form1.GetDebugPortFromWebSocketUrl(ownBrowser.WebSocketUrl);
    if (!Form1._ownChromeDebugPort.HasValue)
      Program.RuntimeLog("WARN", "Chrome", "Launch", "Could not determine the debug port of bot-launched Chrome from its WebSocket URL.");
    Form1._savedProcessId = Form1.GetBrowserProcessId(ownBrowser);
    Form1._ownChromeWasLaunched = true;
    Form1._lastOwnProfileLaunchUtc = DateTime.UtcNow;
    Tab ownTab = await ownBrowser.GetAsync("https://eopp.epd-portal.ru/");
    if (ownTab == (Tab) null)
      throw new InvalidOperationException("Браузер запущен, но вкладку портала открыть не удалось.");
    Program.RuntimeLog("INFO", "Chrome", "Launch", "Profile browser launched; portal page opened.");
    return (ownBrowser, ownTab, true);
label_71:
    throw new InvalidOperationException("Не удалось подключиться к браузеру на порту 9222 после запуска или переподключения.");
  }

  private static Config CreateAttachConfig(int port = 9222)
  {
    return new Config()
    {
      Host = "127.0.0.1",
      Port = new int?(port),
      AutodiscoverTargets = true
    };
  }

  private static int? GetDebugPortFromWebSocketUrl(string webSocketUrl)
  {
    Uri result;
    return Uri.TryCreate(webSocketUrl, UriKind.Absolute, out result) && result.Port > 0 ? new int?(result.Port) : new int?();
  }

  private static Tab SelectPortalTab(NoDriver.Core.Runtime.Browser browser)
  {
    List<Tab> tabs = browser.Tabs;
    if (tabs != null)
    {
      foreach (Tab tab in tabs)
      {
        string tabUrl = Form1.GetTabUrl(tab);
        if (tabUrl != null && tabUrl.IndexOf("/reservations/reservation/", StringComparison.OrdinalIgnoreCase) >= 0)
        {
          Program.RuntimeLog("INFO", "Chrome", "Attach", "Portal tab with an open reservation selected.");
          return tab;
        }
      }
      foreach (Tab tab in tabs)
      {
        if (Form1.GetTabUrl(tab) != null)
        {
          Program.RuntimeLog("INFO", "Chrome", "Attach", "Existing portal tab selected (no open reservation among the tabs).");
          return tab;
        }
      }
    }
    Program.RuntimeLog("ERROR", "Chrome", "Attach", "No portal tab found among connected Chrome targets.");
    return (Tab) null;
  }

  private static string GetTabUrl(Tab tab)
  {
    if (tab == (Tab) null || tab.Target == (Target.TargetInfo) null)
      return (string) null;
    string url = tab.Target.Url;
    return string.IsNullOrWhiteSpace(url) || !url.StartsWith("https://eopp.epd-portal.ru/", StringComparison.OrdinalIgnoreCase) ? (string) null : url;
  }

  private async Task StartConnectionMonitor(NoDriver.Core.Runtime.Browser browser, CancellationToken token)
  {
    Program.RuntimeLog("INFO", "Background", "ConnectionMonitor", "Connection monitor started.");
    Form1._savedWebSocketUrl = browser.WebSocketUrl;
    Form1._lastHeartbeat = DateTime.Now;
    Form1._connectionRecoveryBackoffSeconds = 5;
    Form1._nextConnectionRecoveryAttemptUtc = DateTime.MinValue;
    while (!token.IsCancellationRequested)
    {
      try
      {
        await Task.Delay(5000, token);
        if (!(DateTime.UtcNow < Form1._nextConnectionRecoveryAttemptUtc))
        {
          if (DateTime.Now - Form1._lastHeartbeat > Form1.StaleThreshold)
          {
            System.Console.WriteLine("[Monitor] Connection stale, attempting restart...");
            if (await this.RestartBrowserWithProfileAsync())
            {
              Form1._lastHeartbeat = DateTime.Now;
              Form1._connectionRecoveryBackoffSeconds = 5;
              Form1._nextConnectionRecoveryAttemptUtc = DateTime.MinValue;
            }
            else
            {
              int retryDelaySeconds = Form1._connectionRecoveryBackoffSeconds;
              Form1._nextConnectionRecoveryAttemptUtc = DateTime.UtcNow.AddSeconds((double) retryDelaySeconds);
              Form1._connectionRecoveryBackoffSeconds = Math.Min(Form1._connectionRecoveryBackoffSeconds * 2, 60);
            }
          }
          else if (Form1.StaticTab != (Tab) null)
          {
            try
            {
              Task<(NoDriver.Cdp.Runtime.RemoteObject, NoDriver.Cdp.Runtime.ExceptionDetails)> pingTask = Form1.StaticTab.EvaluateAsync("1");
              Task task = await Task.WhenAny((Task) pingTask, Task.Delay(5000, token));
              if (task == pingTask)
              {
                task = (Task) null;
                (NoDriver.Cdp.Runtime.RemoteObject, NoDriver.Cdp.Runtime.ExceptionDetails) valueTuple = await pingTask;
                Form1._lastHeartbeat = DateTime.Now;
              }
              else
                Program.RuntimeLog("WARN", "Background", "ConnectionMonitor", "Heartbeat ping timed out; connection considered slow.");
              pingTask = (Task<(NoDriver.Cdp.Runtime.RemoteObject, NoDriver.Cdp.Runtime.ExceptionDetails)>) null;
            }
            catch (Exception ex)
            {
              Program.RuntimeLog("WARN", "Background", "ConnectionMonitor", "Heartbeat evaluation failed; monitor will retry.", ex);
            }
          }
        }
      }
      catch (OperationCanceledException ex)
      {
        break;
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Background", "ConnectionMonitor", "Connection monitor iteration failed; monitor will retry.", ex);
      }
    }
    Program.RuntimeLog("INFO", "Background", "ConnectionMonitor", "Connection monitor stopped.");
  }

  private static bool IsAllowedPortalUrl(
  #nullable enable
  string? url)
  {
    Uri result;
    return Uri.TryCreate(url, UriKind.Absolute, out result) && !(result.Scheme != Uri.UriSchemeHttps) && (string.Equals(result.Host, "eopp.epd-portal.ru", StringComparison.OrdinalIgnoreCase) || string.Equals(result.Host, "esia.epd-portal.ru", StringComparison.OrdinalIgnoreCase));
  }

  private static 
  #nullable disable
  string GetSafeRestartUrl(
  #nullable enable
  string? url) => Form1.IsAllowedPortalUrl(url) ? url : "https://eopp.epd-portal.ru/";

  private async 
  #nullable disable
  Task<bool> RestartBrowserWithProfileAsync()
  {
    Program.RuntimeLog("WARN", "Chrome", "Reconnect", $"Chrome connection is stale; restoring the browser connection; ownProcess={this._ownsBrowserProcess.ToString()}.");
    DateTime reconnectStartedAt = DateTime.Now;
    try
    {
      (NoDriver.Core.Runtime.Browser, Tab, bool) valueTuple1 = await Form1.ConnectBrowserAsync(false);
      (NoDriver.Core.Runtime.Browser, Tab, bool) valueTuple2 = valueTuple1;
      NoDriver.Core.Runtime.Browser browser = valueTuple2.Item1;
      Tab tab = valueTuple2.Item2;
      bool ownsProcess = valueTuple2.Item3;
      Form1._savedWebSocketUrl = browser.WebSocketUrl;
      this._browser = browser;
      Form1.StaticBrowser = browser;
      this._tab = tab;
      Form1.StaticTab = tab;
      this._ownsBrowserProcess = ownsProcess;
      double downtimeSeconds = Math.Max(0.0, (DateTime.Now - reconnectStartedAt).TotalSeconds);
      Program.RuntimeLog("INFO", "Chrome", "Reconnect", $"Browser connection restored after {downtimeSeconds:F1}s; ownProcess={ownsProcess}.");
      return true;
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("ERROR", "Chrome", "Reconnect", "Could not restore the browser connection; monitor will retry.", ex);
      return false;
    }
  }

  public static void SaveTimes()
  {
    try
    {
      if (Form1.customDatePicker.dateTimePicker == null || Form1.customDatePicker.dateTimePicker_last == null)
        return;
      int pickerCount = Form1.customDatePicker.pickerCount;
      if (pickerCount > 0)
      {
        List<string> stringList = new List<string>(pickerCount);
        for (int index = 0; index < pickerCount; ++index)
        {
          DateTimePicker dateTimePicker1 = Form1.customDatePicker.dateTimePicker[index];
          DateTimePicker dateTimePicker2 = Form1.customDatePicker.dateTimePicker_last[index];
          DateTime dateTime1 = dateTimePicker1.Value;
          DateTime dateTime2 = dateTimePicker2 != null ? dateTimePicker2.Value : dateTime1;
          stringList.Add($"{dateTime1.Year} {dateTime1.Month} {dateTime1.Day} {dateTime1.Hour} {dateTime2.Hour}");
        }
        File.WriteAllLines(Path.Combine(Form1.exeDirectory, "saveRegTimes.times"), (IEnumerable<string>) stringList);
      }
      else
        File.Delete(Path.Combine(Form1.exeDirectory, "saveRegTimes.times"));
    }
    catch (Exception ex)
    {
    }
  }

  private static int? GetBrowserProcessId(NoDriver.Core.Runtime.Browser browser)
  {
    try
    {
      return (int?) typeof (NoDriver.Core.Runtime.Browser).GetField("_processPid", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue((object) browser);
    }
    catch
    {
      return new int?();
    }
  }

  public async Task CloseUnBrowser()
  {
    Program.RuntimeLog("INFO", "Chrome", "Detach", this._ownsBrowserProcess ? "Closing the Chrome process started by UltraReg." : "Detaching from external Chrome; browser process will remain running.");
    try
    {
      Form1.SaveTimes();
    }
    catch
    {
    }
    try
    {
      Form1._monitorCts?.Cancel();
      if (Form1.Work_resp)
        Form1.Work_resp = false;
      if (this._browser != null && this._ownsBrowserProcess)
      {
        int? ownProcessId = Form1.GetBrowserProcessId(this._browser);
        if (ownProcessId.HasValue)
        {
          try
          {
            Process ownChrome = Process.GetProcessById(ownProcessId.Value);
            if (!ownChrome.HasExited)
            {
              ownChrome.Kill();
              ownChrome.WaitForExit(2000);
            }
            ownChrome = (Process) null;
          }
          catch (Exception ex)
          {
            Program.RuntimeLog("WARN", "Chrome", "Close", "Chrome process started by UltraReg could not be stopped cleanly.", ex);
          }
        }
        ownProcessId = new int?();
      }
      if (this._browser != null)
      {
        this._browser = (NoDriver.Core.Runtime.Browser) null;
        Form1.StaticBrowser = (NoDriver.Core.Runtime.Browser) null;
        Form1.StaticTab = (Tab) null;
        this._tab = (Tab) null;
        Form1._ownChromeDebugPort = new int?();
      }
      await Task.CompletedTask;
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("ERROR", "Chrome", "Close", "Profile Chrome close failed.", ex);
      try
      {
        if (Form1.Work_resp)
          Form1.Work_resp = false;
      }
      catch
      {
      }
      this._browser = (NoDriver.Core.Runtime.Browser) null;
      Form1.StaticBrowser = (NoDriver.Core.Runtime.Browser) null;
      Form1.StaticTab = (Tab) null;
    }
    Program.RuntimeLog("INFO", "Chrome", "Detach", this._ownsBrowserProcess ? "Chrome process started by UltraReg was closed." : "Detached from external Chrome; browser process remains running.");
  }

  private static Bitmap LoadBitmapWithoutLocking(string filePath)
  {
    using (MemoryStream memoryStream = new MemoryStream(File.ReadAllBytes(filePath)))
      return new Bitmap((Stream) memoryStream);
  }

  private void gkh_KeyDonw(object sender, KeyEventArgs e)
  {
    if (!Form1.capInWork)
      return;
    if (e.KeyCode == Keys.Left && this.pictureBoxCaptcha.Image != null && Form1.selectedCapIndex > 0)
    {
      --Form1.selectedCapIndex;
      ((Image) this.pictureBoxCaptcha.Image).Dispose();
      this.pictureBoxCaptcha.Image = (Image) new Bitmap((Image) Form1._variantsCap[Form1.selectedCapIndex].CombinedImage);
    }
    else if (e.KeyCode == Keys.Right && this.pictureBoxCaptcha.Image != null && Form1.selectedCapIndex < Form1._variantsCap.Count - 1)
    {
      ++Form1.selectedCapIndex;
      ((Image) this.pictureBoxCaptcha.Image).Dispose();
      this.pictureBoxCaptcha.Image = (Image) new Bitmap((Image) Form1._variantsCap[Form1.selectedCapIndex].CombinedImage);
    }
  }

  public async Task SolveCaptchaDirect(double targetAngle)
  {
    string text = targetAngle.ToString((IFormatProvider) CultureInfo.InvariantCulture);
    string str = await Form1.EvalJSAsync($"\r\n        (() => {{\r\n            const script = document.createElement('script');\r\n            script.text = `\r\n                try {{\r\n                    let myAngle = {text};\r\n                    let url = new URL(window.location.href);\r\n                    url.searchParams.set('angle', myAngle);\r\n                    window.location.replace(url.toString());\r\n                }} catch (e) {{\r\n                    console.error('[Captcha Solver] Ошибка редиректа:', e);\r\n                }}\r\n            `;\r\n            document.head.appendChild(script);\r\n            script.remove();\r\n            return 'Redirect initiated';\r\n        }})()\r\n    ");
    await Task.Delay(1500);
  }

  private async void gkh_KeyUp(object sender, KeyEventArgs e)
  {
    if (e.KeyCode == Keys.Return && Form1.capInWork)
    {
      this.pictureBoxCaptcha.Image = (Image) null;
      Form1.capInWork = false;
    }
    else if (e.KeyCode == Keys.F4)
    {
      Form1.carListCompleted = false;
      this.StartStopBot();
    }
    else if (e.KeyCode == Keys.F8)
    {
      await Form1.StaticTab.Browser.Cookies.ClearAsync();
      Tab async = await Form1.StaticTab.GetAsync($"https://esia.epd-portal.ru/auth/signin?OauthKey=1a{new Random().Next(10000, 99999)}d-4b25-495c-9c35-4fdf3ff41355&client=EOPP");
    }
    else
    {
      if (e.KeyCode != Keys.F10)
        return;
      Tab async = await Form1.StaticTab.GetAsync($"https://esia.epd-portal.ru/auth/signin?OauthKey=1a{new Random().Next(10000, 99999)}d-4b25-{new Random().Next(100, 999)}c-9c35-4fdf3ff41355&client=EOPP");
    }
  }

  private static int? ExtractNumber(string name)
  {
    int result;
    return name.StartsWith("ico") && int.TryParse(name.Substring(3), out result) ? new int?(result) : new int?();
  }

  private static bool AreImagesSimilar(Bitmap img1, Bitmap img2, double similarityThreshold = 0.98)
  {
    if (img1.Size != img2.Size)
      return false;
    int width = img1.Width;
    int height = img1.Height;
    long num1 = (long) width * (long) height;
    long num2 = 0;
    for (int y = 0; y < height; ++y)
    {
      for (int x = 0; x < width; ++x)
      {
        Color pixel1 = img1.GetPixel(x, y);
        Color pixel2 = img2.GetPixel(x, y);
        if ((int) pixel1.R == (int) pixel2.R && (int) pixel1.G == (int) pixel2.G && (int) pixel1.B == (int) pixel2.B)
          ++num2;
      }
    }
    return (double) num2 / (double) num1 >= similarityThreshold;
  }

  private static string ExecuteSingleJsonPost(string url, string escapedJson)
  {
    object obj = Form1.EvalJS($"(function(){{return new Promise(function(resolve){{var xhr=new XMLHttpRequest();xhr.open('POST','{url.Replace("\\", "\\\\").Replace("'", "\\'")}',true);xhr.timeout=15000;xhr.setRequestHeader('Accept','application/json, text/plain, */*');xhr.setRequestHeader('Accept-Language','ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7');xhr.setRequestHeader('Content-Type','application/json');xhr.setRequestHeader('FacilityMode','false');xhr.setRequestHeader('User-Local-Time',new Date().toISOString());xhr.onload=function(){{var status=xhr.status;if(status>=200&&status<300){{resolve(xhr.responseText);return;}}if(status===400||status===401||status===403||status===406||status===429){{resolve(String(status));return;}}resolve('HTTP '+status+': '+(xhr.responseText||''));}};xhr.onerror=function(){{resolve('Error: Request failed');}};xhr.ontimeout=function(){{resolve('Timeout');}};try{{xhr.send('{escapedJson}');}}catch(e){{resolve('Error: '+e.message);}}}});}})();");
    if (obj == null)
      return "Error";
    NoDriver.Cdp.Runtime.RemoteObject remoteObject = obj as NoDriver.Cdp.Runtime.RemoteObject;
    return remoteObject != (NoDriver.Cdp.Runtime.RemoteObject) null ? remoteObject.DeepSerializedValue?.Value?.ToString() ?? remoteObject.Value?.ToString() ?? remoteObject.Description ?? obj.ToString() : obj.ToString();
  }

  private static bool IsSuccessfulApiResponse(string response)
  {
    if (string.IsNullOrWhiteSpace(response))
      return false;
    if (string.Equals(response.Trim(), "True", StringComparison.OrdinalIgnoreCase))
      return true;
    try
    {
      if (JToken.Parse(response) is JObject jobject)
      {
        JProperty jproperty = jobject.Properties().FirstOrDefault<JProperty>((Func<JProperty, bool>) (property => string.Equals(property.Name, "isSuccess", StringComparison.OrdinalIgnoreCase) || string.Equals(property.Name, "success", StringComparison.OrdinalIgnoreCase)));
        bool result;
        if (jproperty != null && bool.TryParse(jproperty.Value.ToString(), out result))
          return result;
      }
    }
    catch (JsonException ex)
    {
    }
    return response.IndexOf("IsSuccess: True", StringComparison.OrdinalIgnoreCase) >= 0 || response.IndexOf("\"isSuccess\":true", StringComparison.OrdinalIgnoreCase) >= 0;
  }

  internal static string SimulateCaptcha(
    string facilityId,
    string timeSlotData,
    string reservationId,
    string encTso = null)
  {
    try
    {
      string escapedJson = JsonConvert.SerializeObject((object) new
      {
        payload = new
        {
          reservationId = reservationId,
          facilityId = facilityId,
          timeSlotData = timeSlotData,
          encryptedTso = (string.IsNullOrEmpty(encTso) ? (string) null : encTso)
        }
      }).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
      if (Form1.SingleRequestMode)
      {
        string str = Form1.ExecuteSingleJsonPost("https://eopp.epd-portal.ru/reservations-api/v1/captcha", escapedJson);
        return str == "Timeout" ? "403" : str;
      }
      string script = $"\r\n(function() {{\r\n    return new Promise(function(resolve) {{\r\n        var finished = false;\r\n        var xhrs = [];\r\n        var url = 'https://eopp.epd-portal.ru/reservations-api/v1/captcha';\r\n        var t1, t2, tTimeout;\r\n        \r\n        function processResponse(xhr) {{\r\n            if (finished) return;\r\n\r\n            // СПЕЦИАЛЬНАЯ ЛОГИКА 429: Игнорируем, если есть хоть один другой ожидающий запрос\r\n            if (xhr.status == 429) {{\r\n                var hasPending = xhrs.some(function(x) {{ \r\n                    return x !== xhr && x.readyState < 4; \r\n                }});\r\n                if (hasPending) {{\r\n                    return; \r\n                }}\r\n            }}\r\n\r\n            // Если это ПЕРВЫЙ запрос (xhrs[0]) и он получил 429, \r\n            // или любой запрос получил любой другой статус - завершаем гонку.\r\n            finished = true;\r\n            clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);\r\n            xhrs.forEach(function(x) {{ if (x !== xhr) try {{ x.abort(); }} catch(e) {{}} }});\r\n            \r\n            if (xhr.status >= 200 && xhr.status < 300) resolve(xhr.responseText);\r\n            else if (xhr.status == 429 || xhr.status == 406 || xhr.status == 401 || xhr.status == 403 || xhr.status == 400) resolve(xhr.status.toString());\r\n            else resolve('Error: ' + xhr.status);\r\n        }}\r\n\r\n        function makeRequest() {{\r\n            if (finished) return; \r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('POST', url, true);\r\n            xhr.setRequestHeader('Accept-Language', 'ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7');\r\n            xhr.setRequestHeader('Content-Type', 'application/json');\r\n            xhr.setRequestHeader('FacilityMode', 'false');\r\n             \r\n            xhr.setRequestHeader('User-Local-Time', new Date().toISOString());\r\n            \r\n            xhr.onload = function() {{ processResponse(xhr); }};\r\n            xhr.onerror = function() {{\r\n                if (xhrs.every(function(x) {{ return x.readyState === 4 && x.status === 0; }})) {{ \r\n                    finished = true; \r\n                    clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);\r\n                    resolve('error'); \r\n                }}\r\n            }};\r\n            xhr.onabort = function() {{}};\r\n            xhrs.push(xhr);\r\n            try {{ xhr.send('{escapedJson}'); }} catch (e) {{}}\r\n        }}\r\n\r\n        makeRequest();\r\n        t1 = setTimeout(makeRequest, 800);\r\n        t2 = setTimeout(makeRequest, 1550);\r\n\r\n        tTimeout = setTimeout(function() {{\r\n            if (!finished) {{\r\n                finished = true;\r\n                clearTimeout(t1); clearTimeout(t2);\r\n                xhrs.forEach(function(x) {{ try {{ x.abort(); }} catch(e) {{}} }});\r\n                resolve('Timeout');\r\n            }}\r\n        }}, 15000);\r\n    }});\r\n}})();\r\n";
      string str1 = "error";
      object obj = Form1.EvalJS(script);
      if (obj != null)
      {
        NoDriver.Cdp.Runtime.RemoteObject remoteObject = (object) (obj as NoDriver.Cdp.Runtime.RemoteObject) != null ? (NoDriver.Cdp.Runtime.RemoteObject) obj : (NoDriver.Cdp.Runtime.RemoteObject) (object) null;
        if (remoteObject != (NoDriver.Cdp.Runtime.RemoteObject) null)
        {
          NoDriver.Cdp.Runtime.DeepSerializedValue deepSerializedValue = remoteObject.DeepSerializedValue;
          str1 = (deepSerializedValue == (NoDriver.Cdp.Runtime.DeepSerializedValue) null ? (string) null : deepSerializedValue.Value?.ToString()) ?? remoteObject.Value?.ToString() ?? remoteObject.Description ?? obj.ToString();
        }
        else
          str1 = obj.ToString();
        if (str1 == "429" || str1.Contains("\"status\": 429"))
          str1 = "429";
        else if (str1 == "406" || str1.Contains("\"status\": 406"))
          str1 = "406";
        else if (str1 == "401" || str1.Contains("\"status\": 401"))
          str1 = "401";
        else if (str1 == "403" || str1.Contains("\"status\": 403"))
          str1 = "403";
        else if (str1 == "400" || str1.Contains("\"status\": 400"))
          str1 = "400";
        else if (str1 == "Timeout" || str1.Contains("Timeout"))
          str1 = "403";
      }
      return str1;
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("[SimulateCaptcha] Error: " + ex.Message);
      return "error";
    }
  }

  private static bool TryParseStrikeSchedule(string rawSchedule, out TimeSpan[] parsedTargets)
  {
    parsedTargets = (TimeSpan[]) null;
    if (string.IsNullOrWhiteSpace(rawSchedule))
      return false;
    List<TimeSpan> timeSpanList = new List<TimeSpan>();
    string str1 = rawSchedule;
    char[] separator = new char[4]{ ',', ';', '\r', '\n' };
    foreach (string str2 in str1.Split(separator, StringSplitOptions.RemoveEmptyEntries))
    {
      string str3 = str2.Trim();
      if (str3.Length != 0)
      {
        string[] strArray = str3.Split(':', StringSplitOptions.None);
        int result1;
        int result2;
        if (strArray.Length != 2 || !int.TryParse(strArray[0].Trim(), NumberStyles.Integer, (IFormatProvider) CultureInfo.InvariantCulture, out result1) || !int.TryParse(strArray[1].Trim(), NumberStyles.Integer, (IFormatProvider) CultureInfo.InvariantCulture, out result2) || result1 < 0 || result1 > 23 || result2 < 0 || result2 > 59)
          return false;
        TimeSpan timeSpan = new TimeSpan(result1, result2, 0);
        if (!timeSpanList.Contains(timeSpan))
          timeSpanList.Add(timeSpan);
      }
    }
    if (timeSpanList.Count == 0)
      return false;
    timeSpanList.Sort();
    parsedTargets = timeSpanList.ToArray();
    return true;
  }

  private static TimeSpan[] DefaultStrikeTargets()
  {
    return new TimeSpan[2]
    {
      new TimeSpan(10, 0, 0),
      new TimeSpan(12, 0, 0)
    };
  }

  private static string FormatStrikeTargets()
  {
    return string.Join(", ", ((IEnumerable<TimeSpan>) Form1.strikeTargets).Select<TimeSpan, string>((Func<TimeSpan, string>) (target => target.ToString("hh\\:mm"))));
  }

  private static void LoadStrikeSchedule()
  {
    string str = Path.Combine(Form1.exeDirectory, "время страйка.txt");
    try
    {
      if (File.Exists(str))
      {
        TimeSpan[] parsedTargets;
        if (Form1.TryParseStrikeSchedule(File.ReadAllText(str), out parsedTargets))
        {
          Form1.strikeTargets = parsedTargets;
        }
        else
        {
          Form1.strikeTargets = Form1.DefaultStrikeTargets();
          Program.RuntimeLog("WARN", "Strike", "Schedule", "Strike schedule file is empty or malformed; falling back to 10:00, 12:00.");
        }
      }
      else
      {
        Form1.strikeTargets = Form1.DefaultStrikeTargets();
        File.WriteAllText(str, "10:00, 12:00");
      }
    }
    catch (Exception ex)
    {
      Form1.strikeTargets = Form1.DefaultStrikeTargets();
      Program.RuntimeLog("WARN", "Strike", "Schedule", "Strike schedule file could not be read; falling back to 10:00, 12:00.", ex);
    }
    Program.RuntimeLog("INFO", "Strike", "Schedule", $"Strike targets: {Form1.FormatStrikeTargets()}; secondOffset={Form1.inSecCheckTime}.");
  }

  private static void TrySaveCaptchaSample(string captchaResponse)
  {
    if (Form1._captchaSampleSaved || string.IsNullOrEmpty(captchaResponse))
      return;
    Form1._captchaSampleSaved = true;
    string payload = captchaResponse;
    Task.Run((Action) (() =>
    {
      try
      {
        string str = Path.Combine(Form1.exeDirectory, "testcaptcha_puzzle");
        if (File.Exists(str))
          return;
        File.WriteAllText(str, payload);
        Program.RuntimeLog("INFO", "Captcha", "Sample", $"CAPTCHA sample saved for --bench-captcha; {payload.Length} bytes.");
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Captcha", "Sample", "CAPTCHA sample could not be saved.", ex);
      }
    }));
  }

  private static int IdleLoopDelayMs(long millisecondsRemaining)
  {
    return millisecondsRemaining <= 5000L && millisecondsRemaining > -5000L ? 250 : 1000;
  }
  

  public static long CalculateMillisecondsToTargetTime()
  {
    DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time"));
    TimeSpan timeSpan1 = TimeSpan.FromSeconds(Form1.HAHAmode ? 1.0 : (double) Form1.inSecCheckTime);
    TimeSpan[] strikeTargets = Form1.strikeTargets;
    TimeSpan timeSpan2 = dateTime.Date.AddDays(1.0) + strikeTargets[0] + timeSpan1 - dateTime;
    foreach (TimeSpan timeSpan3 in strikeTargets)
    {
      TimeSpan timeSpan4 = timeSpan3 + timeSpan1;
      if (dateTime.TimeOfDay < timeSpan4 + Form1.strikeTargetWindow)
      {
        timeSpan2 = dateTime.Date + timeSpan4 - dateTime;
        break;
      }
    }
    Form1.tektime = dateTime.ToString("HH:mm:ss");
    return (long) timeSpan2.TotalMilliseconds;
  }

    private static async Task SetScript()
  {
    Program.RuntimeLog("INFO", "Background", nameof(SetScript), "Slot-check background operation started.");
    ++Form1.colvo_potov;
    bool strikeModeAttempted = false;
    bool makeRequestBeforeAttempted = false;
    bool enableKeepAliveLogic = true;
    DateTime? lastKeepAliveRequest = new DateTime?();
    bool pageRefreshedAfterNetworkError = false;
    bool missingDateRangeLogged = false;
    bool missingFacilityIdLogged = false;
    int consecutiveLoopFailures = 0;
    bool requestBlockedLogged = false;

    if (!Form1.GetSlotsThread)
    {
      Form1.GetSlotsThread = true;
      Program.RuntimeLog("DEBUG", "SetScript", "Enter", $"Вход в цикл: Work={Form1.Work}, Stop={Form1.GetSlotThreadstop}, check_time={Form1.check_time}, status_work={Form1.status_work}");

      while (Form1.Work && !Form1.GetSlotThreadstop && Form1.check_time)
      {
        int num = 0;
        object obj1 = null;
        try
        {
          long millisecondsRemaining = Form1.CalculateMillisecondsToTargetTime();

          if (strikeModeAttempted && millisecondsRemaining > 60000L)
          {
            strikeModeAttempted = false;
            Program.RuntimeLog("INFO", "Strike", "Trigger", $"Strike flag reset; next target is {millisecondsRemaining / 1000L}s ahead.");
          }

          // Обработка бэкоффа (429 / WAF)
          if (Form1.manyReqResp && Form1.status_work != "slot_detect" && !Form1.GetSlotThreadstop)
          {
            // Если мы в окне страйка (от +5 сек до -15 сек), мы НЕ ЖДЕМ 3-4 секунды, а опрашиваем быстро
            if (millisecondsRemaining <= 5000L && millisecondsRemaining >= -15000L)
            {
              Program.RuntimeLog("INFO", "Strike", "Trigger", $"Backoff skipped: inside strike window ({millisecondsRemaining}ms). Fast retry.");
              Thread.Sleep(200); 
            }
            else
            {
              Thread.Sleep(Form1.too_many_time);
              Program.RuntimeLog("DEBUG", "Background", nameof(SetScript), $"Backoff active; waitMs={Form1.too_many_time.ToString()}.");
            }

            Form1.too_many_time = Form1.lastRequestWas429 ? 4000 + new Random().Next(-500, 500) : 3000 + new Random().Next(50, 300);
            Program.RuntimeLog("DEBUG", "Background", nameof(SetScript), $"Next backoffMs={Form1.too_many_time.ToString()}.");
            Form1.manyReqResp = false;
          }

          bool inKeepAliveRange = enableKeepAliveLogic && millisecondsRemaining < 960000L && millisecondsRemaining > 155000L;
          bool shouldMakeKeepAlive = false;
          if (inKeepAliveRange && !makeRequestBeforeAttempted && !strikeModeAttempted &&
              (!lastKeepAliveRequest.HasValue || (DateTime.UtcNow - lastKeepAliveRequest.Value).TotalMilliseconds > (double)(120000 + Random.Shared.Next(-15000, 15000))))
          {
            shouldMakeKeepAlive = true;
            lastKeepAliveRequest = new DateTime?(DateTime.UtcNow);
            Program.RuntimeLog("DEBUG", "Network", "KeepAlive", "Keep-alive request started.");
          }

          bool shouldMakeRequest = false;
          bool isCheckBefore40sec = false;

          // ЛОГИКА ВЫБОРА ВРЕМЕНИ ДЛЯ ЗАПРОСА
          if ((millisecondsRemaining > 180000L || millisecondsRemaining < -60000L) && !(Form1.sratNaSlot && millisecondsRemaining <= -1L && millisecondsRemaining >= -15000L))
          {
            if (!inKeepAliveRange)
            {
              shouldMakeRequest = true;
              makeRequestBeforeAttempted = false;
            }
          }
          else if (!makeRequestBeforeAttempted && millisecondsRemaining < 42000L && millisecondsRemaining > 35000L)
          {
            shouldMakeRequest = true;
            makeRequestBeforeAttempted = true;
            isCheckBefore40sec = true;
            await Task.Delay(new Random().Next(0, 6000));
          }
          // === НОВОЕ: Начинаем опрос за 1 секунду до страйка ===
          else if (millisecondsRemaining <= 1000L && millisecondsRemaining >= 0L) 
          {
            shouldMakeRequest = true;
          }
          // ====================================================
          else if (millisecondsRemaining <= -1L && millisecondsRemaining >= -15000L && !strikeModeAttempted)
          {
            strikeModeAttempted = true;
            shouldMakeRequest = true;
            requestBlockedLogged = false;
            Program.RuntimeLog("INFO", "Strike", "Trigger", $"Strike window entered; msRemaining={millisecondsRemaining}; randomStart={Form1.randomStart}; noSlotCheck={Form1.sratNaSlot}.");
            missingDateRangeLogged = false;
            missingFacilityIdLogged = false;
            if (Form1.randomStart)
            {
              int strikeJitterMs = new Random().Next(1, 70);
              Program.RuntimeLog("INFO", "Strike", "Trigger", $"Applying random start jitter of {strikeJitterMs}ms.");
              await Task.Delay(strikeJitterMs);
            }
          }

          if (shouldMakeKeepAlive && !shouldMakeRequest)
          {
            shouldMakeRequest = true;
            isCheckBefore40sec = false;
          }

          if (Form1.customDatePicker == null || Form1.customDatePicker.pickerCount <= 0 || Form1.customDatePicker.dateTimePicker == null)
          {
            if (!missingDateRangeLogged)
            {
              Program.RuntimeLog("WARN", "Background", nameof(SetScript), "No date ranges are configured; waiting without network requests.");
              missingDateRangeLogged = true;
            }
            await Task.Delay(Form1.IdleLoopDelayMs(millisecondsRemaining));
            continue;
          }

          missingDateRangeLogged = false;
          if (string.IsNullOrWhiteSpace(Form1.needData[Form1.now_car_index].FacilityId))
          {
            if (!missingFacilityIdLogged)
            {
              Program.RuntimeLog("WARN", "Network", "DateCheck", "FacilityId is not known yet; slot request skipped.");
              missingFacilityIdLogged = true;
            }
            await Task.Delay(Form1.IdleLoopDelayMs(millisecondsRemaining));
            continue;
          }

          missingFacilityIdLogged = false;
          IEnumerable<DateTime> source = Enumerable.Range(0, Form1.customDatePicker.pickerCount).Select<int, DateTime>((Func<int, DateTime>)(i => Form1.customDatePicker.dateTimePicker[i].Value));
          DateTime dateTime = source.Min<DateTime>();
          DateTime dateTime2 = source.Max<DateTime>();
          string value = dateTime.ToString("yyyy-MM-dd");
          string value2 = dateTime2.ToString("yyyy-MM-dd");
          
          string currentUrl = Form1.StaticTab?.Target?.Url ?? "";
          if (currentUrl.IndexOf("/reservations/reservation/", StringComparison.OrdinalIgnoreCase) >= 0 && !string.Equals(Form1._lastReservationUrl, currentUrl, StringComparison.Ordinal))
            Form1._lastReservationUrl = currentUrl;

          if (shouldMakeRequest && (!(Form1.status_work != "forbidden") || currentUrl.Contains("esia.epd-portal.ru/auth/choose-actor") || string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].ReservationId) || !Form1.Work || !Form1.check_time || Form1.GetSlotThreadstop || (!currentUrl.Contains("-portal.ru/ru/forbidden") && !currentUrl.Contains("reservation")) || currentUrl.Contains("https://eopp.epd-portal.ru/xpvnsulc/?")))
          {
            if (!requestBlockedLogged)
            {
              requestBlockedLogged = true;
              Program.RuntimeLog("WARN", "Network", "DateCheck", $"Slot request skipped: statusWork={Form1.status_work}; hasReservationId={!string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].ReservationId)}; urlHasReservation={currentUrl.Contains("reservation")}; urlIsEsiaLogin={currentUrl.Contains("esia.epd-portal.ru/auth/choose-actor")}; urlIsChallenge={currentUrl.Contains("https://eopp.epd-portal.ru/xpvnsulc/?")}; msToTarget={millisecondsRemaining}.");
            }

            if (!string.IsNullOrEmpty(Form1._lastReservationUrl) && !currentUrl.Contains("reservation") && !currentUrl.Contains("esia.epd-portal.ru/auth/choose-actor") && Form1.status_work != "forbidden" && Form1.Work && Form1.check_time && !Form1.GetSlotThreadstop && (DateTime.UtcNow - Form1._lastReservationNavigationUtc).TotalSeconds >= 15.0)
            {
              Form1._lastReservationNavigationUtc = DateTime.UtcNow;
              Program.RuntimeLog("WARN", "Network", "DateCheck", "Tab left the reservation page; navigating back to the last known reservation URL.");
              try
              {
                await Form1.StaticTab.EvaluateAsync($"location.href='{Form1._lastReservationUrl.Replace("\\", "\\\\").Replace("'", "\\'")}';");
              }
              catch (Exception ex)
              {
                Program.RuntimeLog("WARN", "Network", "DateCheck", "Could not navigate back to the reservation page.", ex);
              }
            }
          }
          else if (shouldMakeRequest)
            requestBlockedLogged = false;

          if (shouldMakeRequest && Form1.status_work != "forbidden" && !currentUrl.Contains("esia.epd-portal.ru/auth/choose-actor") && !string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].ReservationId) && Form1.Work && Form1.check_time && !Form1.GetSlotThreadstop && (currentUrl.Contains("-portal.ru/ru/forbidden") || currentUrl.Contains("reservation")) && !currentUrl.Contains("https://eopp.epd-portal.ru/xpvnsulc/?"))
          {
            Form1.for_refresh = false;
            if (strikeModeAttempted && Form1.sratNaSlot)
            {
              Program.RuntimeLog("INFO", "Network", "Simulation", "No-request simulation active; remote request skipped.");
              List<Form1.TimeslotItem> list = new List<Form1.TimeslotItem>();
              HashSet<string> hashSet = new HashSet<string>();
              for (int num2 = 0; num2 < Form1.customDatePicker.pickerCount; ++num2)
              {
                DateTime value3 = Form1.customDatePicker.dateTimePicker[num2].Value;
                DateTime value4 = Form1.customDatePicker.dateTimePicker_last[num2].Value;
                for (DateTime dateTime3 = new DateTime(value3.Year, value3.Month, value3.Day, value3.Hour, 0, 0); dateTime3 < value4; dateTime3 = dateTime3.AddHours(1.0))
                {
                  list.Add(new Form1.TimeslotItem()
                  {
                    facilityId = Form1.needData[Form1.now_car_index].FacilityId,
                    slotDate = dateTime3.ToString("yyyy-MM-dd"),
                    slotTime = dateTime3.ToString("HH:mm"),
                    capacityPortal = new Form1.Capacity() { free = 8 }
                  });
                  hashSet.Add(dateTime3.ToString("yyyy-MM-dd"));
                }
              }
              Form1.availableSlotsInfo = list;
              Form1.datesArray = hashSet.ToArray<string>();
              Form1.status_work = "slot_detect";
              Form1.another = true;
              if (!string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].RegNumber) && Form1.Work)
                await Form1.CheckDates(strikeModeAttempted);
            }
            else
            {
              try
              {
                string timeslotUrl = $"https://eopp.epd-portal.ru/reservation-queue/v1/TimeslotRegistry?facilityIdFilter={Form1.needData[Form1.now_car_index].FacilityId}&startDate={value}&endDate={value2}&startTime=00:00&endTime=23:59&pageIndex=1&pageSize=300";
                
                string script = $@"
(function() {{
    return new Promise(function(resolve) {{
        var finished = false;
        var xhrs = [];
        var url = '{timeslotUrl.Replace("\\", "\\\\").Replace("'", "\\'")}';
        var t1, t2, tTimeout;
        var lastStatus = 0;
        function done(value) {{
            if (finished) return;
            finished = true;
            clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);
            xhrs.forEach(function(x) {{ try {{ x.abort(); }} catch(e) {{}} }});
            resolve(value);
        }}
        function processResponse(xhr) {{
            if (finished) return;
            if (xhr.status >= 200 && xhr.status < 300) {{ done(xhr.responseText); return; }}
            lastStatus = xhr.status;
            var hasPending = xhrs.some(function(x) {{ return x !== xhr && x.readyState < 4; }});
            if (hasPending || xhrs.length < 3) return;
            done(String(xhr.status));
        }}
        function makeRequest() {{
            if (finished) return;
            var xhr = new XMLHttpRequest();
            xhr.open('GET', url, true);
            xhr.setRequestHeader('Referer', 'https://eopp.epd-portal.ru/ru/slots');
            xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');
            xhr.setRequestHeader('Accept-Language', 'ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7');
            xhr.setRequestHeader('Cache-Control', 'no-cache');
            xhr.setRequestHeader('Facilitymode', 'false');
            xhr.setRequestHeader('User-Local-Time', new Date().toISOString());
            xhr.onload = function() {{ processResponse(xhr); }};
            xhr.onerror = function() {{
                if (xhrs.length >= 3 && xhrs.every(function(x) {{ return x.readyState === 4 && x.status === 0; }})) {{
                    done(lastStatus ? String(lastStatus) : 'Error: network');
                }}
            }};
            xhr.onabort = function() {{}};
            xhrs.push(xhr);
            try {{ xhr.send(); }} catch (e) {{}}
        }}
        makeRequest();
        t1 = setTimeout(makeRequest, 800);
        t2 = setTimeout(makeRequest, 1600);
        tTimeout = setTimeout(function() {{ done(lastStatus ? String(lastStatus) : 'Timeout'); }}, 15000);
    }});
}})();
";
                Program.RuntimeLog("DEBUG", "Network", "DateCheck", "Date-check request started.");
                Stopwatch dateCheckWatch = Stopwatch.StartNew();

                string str1 = await Form1.EvalJSAsync(script);
                string text = str1?.ToString() ?? "";
                str1 = (string)null;
                dateCheckWatch.Stop();
                Program.RuntimeLog("INFO", "Network", "DateCheck", $"Date-check request finished in {dateCheckWatch.ElapsedMilliseconds}ms; strikeMode={strikeModeAttempted}; responseLength={text.Length}.");

                // === ДЕТЕКТОР И ОБХОД ЗАЩИТЫ SERVICE PIPE ===
                if (text.Contains("servicepipe.tech") || text.Contains("<!DOCTYPE html>") || text.Contains("js-challenge"))
                {
                    Program.RuntimeLog("WARN", "Network", "WAF", "Сработала защита ServicePipe. Пробиваем через скрытый iframe...");
                    
                    string wafScript = $@"
                    (function() {{
                        return new Promise((resolve) => {{
                            var iframe = document.createElement('iframe');
                            iframe.style.display = 'none';
                            iframe.src = '{timeslotUrl.Replace("\\", "\\\\").Replace("'", "\\'")}';
                            document.body.appendChild(iframe);
                            
                            var checkCount = 0;
                            var interval = setInterval(() => {{
                                checkCount++;
                                try {{
                                    var bodyText = iframe.contentWindow.document.body.innerText;
                                    if (bodyText && bodyText.trim().startsWith('{{')) {{
                                        clearInterval(interval);
                                        iframe.remove();
                                        resolve(bodyText);
                                    }}
                                }} catch(e) {{ }}
                                
                                if (checkCount > 50) {{ // Ждем максимум 5 секунд
                                    clearInterval(interval);
                                    iframe.remove();
                                    resolve('WAF_TIMEOUT');
                                }}
                            }}, 100);
                        }});
                    }})();
                    ";
                    
                    string wafResult = await Form1.EvalJSAsync(wafScript);
                    
                    if (!string.IsNullOrEmpty(wafResult) && wafResult.TrimStart().StartsWith("{"))
                    {
                        Program.RuntimeLog("INFO", "Network", "WAF", "Защита ServicePipe пройдена! Получен реальный JSON.");
                        text = wafResult; // Подменяем ответ на реальный JSON
                    }
                    else
                    {
                        Program.RuntimeLog("ERROR", "Network", "WAF", "Не удалось пробить ServicePipe. Ждем 2 секунды.");
                        Form1.manyReqResp = true;
                        Form1.too_many_time = 2000;
                        continue;
                    }
                }
                // ======================================================

                if (text.StartsWith("["))
                {
                  try
                  {
                    string[] availableDates = JsonConvert.DeserializeObject<string[]>(text) ?? Array.Empty<string>();
                    Form1.datesArray = availableDates;
                    Form1.availableSlotsInfo = new List<Form1.TimeslotItem>();
                    Form1.another = true;
                    Form1.status_work = "slot_detect";
                    Program.RuntimeLog("INFO", "Network", "DateCheck", $"AvailableDates returned {availableDates.Length.ToString()} dates.");
                  }
                  catch (Exception ex)
                  {
                    Program.RuntimeLog("WARN", "Network", "DateCheck", "AvailableDates response parsing failed.", ex);
                  }
                }
                else if (text == "500")
                {
                  Program.RuntimeLog("ERROR", "Network", "DateCheck", "Timeslot 500 diagnostic triggered.");
                }
                else if (text.StartsWith("Error:") || text == "0" || text == "Request failed")
                {
                  Program.RuntimeLog("WARN", "Network", "DateCheck", "Date-check request returned no usable response.");
                  if (!pageRefreshedAfterNetworkError)
                  {
                    Program.RuntimeLog("WARN", "Network", "Recovery", "Reload requested after a date-check network failure.");
                    await Form1.StaticTab.EvaluateAsync("location.reload();");
                    pageRefreshedAfterNetworkError = true;
                    await Task.Delay(5000);
                    pageRefreshedAfterNetworkError = false;
                  }
                  Form1.lastRequestWas429 = true;
                  Form1.manyReqResp = true;
                  continue;
                }
                else
                {
                  bool flag = Form1.too_many_time > 60000;
                  if (!flag && text != "Too Many Requests" && text != "429" && !text.StartsWith("Error:"))
                  {
                    Form1.lastRequestWas429 = false;
                    Form1.too_many_time = 3000;
                    if (!currentUrl.Contains("https://eopp.epd-portal.ru/xpvnsulc/?") && (text.Contains("<meta http-equiv=\"refresh\" content=\"0") && text.Contains("/xpvnsulc/?back_location") || text.Contains("let location = \"/xpvnsulc/?back_location=https")) || text == "406")
                    {
                      if (text == "406") Program.RuntimeLog("WARN", "Network", "Session", "Portal authorization is no longer valid.");
                      else Program.RuntimeLog("INFO", "Captcha", "Detected", "Portal CAPTCHA was detected.");
                      await Form1.StaticTab.EvaluateAsync("location.reload();");
                    }
                    else if (isCheckBefore40sec)
                    {
                      // Релоад убран
                    }
                    else if ((flag || text == "Forbidden" || currentUrl.Contains("forbidden") || text == "403") && !currentUrl.Contains("https://eopp.epd-portal.ru/xpvnsulc/?"))
                    {
                      Program.RuntimeLog("WARN", "Network", "Forbidden", "Portal returned a forbidden state. Пробуем перезагрузить страницу и продолжить...");
                      Form1.PlayOptionalSound("sub_lo", (Func<Stream>)(() => (Stream)Resources.sub_lo));
                      await Form1.StaticTab.EvaluateAsync("location.reload();");
                      await Task.Delay(5000);
                      Form1.manyReqResp = true;
                      Form1.too_many_time = 5000;
                    }
                    else if (!isCheckBefore40sec && text.Length > 0 && text[0] == '{')
                    {
                      if (text.Length > 3)
                      {
                        string[] array = Form1.ParseDatesFromJson(text);
                        if (Form1.datesArray == null || array != null && !((IEnumerable<string>)array).SequenceEqual<string>((IEnumerable<string>)Form1.datesArray))
                        {
                          Form1.datesArray = array;
                          Form1.PlayOptionalSound("not", (Func<Stream>)(() => (Stream)Resources.not));
                          Form1.another = true;
                        }
                        else if (array == null && Form1.datesArray != null)
                        {
                          Form1.datesArray = (string[])null;
                          Form1.another = true;
                        }
                        Form1.status_work = "slot_detect";
                        if (Form1.status_work == "slot_detect" && !string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].RegNumber) && !string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].ReservationId) && Form1.Work)
                          await Form1.CheckDates(strikeModeAttempted);
                        array = (string[])null;
                      }
                      else if (text.Length < 3)
                      {
                        Form1.datesArray = (string[])null;
                        Form1.another = true;
                      }
                    }
                  }
                  else
                  {
                    Form1.lastRequestWas429 = true;
                    Form1.manyReqResp = true;
                  }
                }
              }
              catch (Exception ex)
              {
                Program.RuntimeLog("ERROR", "Network", "DateCheck", "Date-check processing failed.", ex);
              }
            }
          }

          // СБРАСЫВАЕМ СТАТУС, чтобы цикл не делал break
          if (Form1.status_work == "slot_detect") 
          {
            Form1.status_work = ""; 
          }

          if (Form1.Work && !Form1.GetSlotThreadstop)
          {
            consecutiveLoopFailures = 0;

            // После страйка (слоты появились с задержкой) - долбим быстро
            if (millisecondsRemaining < -500L && millisecondsRemaining > -60000L)
            {
              await Task.Delay(100); 
              continue;
            }

            // Момент страйка (от 0 до -500мс) - максимально быстро
            if (!strikeModeAttempted && millisecondsRemaining >= -500L && millisecondsRemaining <= 0L)
            {
              await Task.Delay(50); 
              continue;
            }

            // ОТ 5 СЕКУНД ДО 1 СЕКУНДЫ: Просто ждем, НЕ ДОЛБИМ СЕРВЕР
            if (!strikeModeAttempted && millisecondsRemaining > 1000L && millisecondsRemaining <= 5000L)
            {
              await Task.Delay(1000);
              continue;
            }

            // ОТ 1 СЕКУНДЫ ДО 0: Опрос ровно каждые 500мс (с небольшим рандомом)
            if (!strikeModeAttempted && millisecondsRemaining >= 0L && millisecondsRemaining <= 1000L)
            {
              await Task.Delay(new Random().Next(450, 550)); 
              continue;
            }

            if (!inKeepAliveRange)
            {
              await Task.Delay(3000 + new Random().Next(100, 250));
              continue;
            }
            
            await Task.Delay(1000);
            continue;
          }
          
          break; // Выход из цикла, если Work=false или Stop=true
        }
        catch (Exception ex)
        {
          obj1 = (object)ex;
          num = 1;
        }

        if (num == 1)
        {
          Exception ex2 = (Exception)obj1;
          ++consecutiveLoopFailures;
          if (consecutiveLoopFailures >= 10)
          {
            Program.RuntimeLog("ERROR", "Background", nameof(SetScript), $"Slot-check background operation failed {consecutiveLoopFailures} times in a row; stopping.", ex2);
            Form1.GetSlotsThread = false;
            break;
          }
          Program.RuntimeLog("ERROR", "Background", nameof(SetScript), $"Slot-check iteration failed ({consecutiveLoopFailures}/10); continuing.", ex2);
          await Task.Delay(1000);
        }
        else
          obj1 = (object)null;
      }
    }
    Form1.GetSlotsThread = false;
    --Form1.colvo_potov;
    Program.RuntimeLog("INFO", "Background", nameof(SetScript), "Slot-check background operation completed.");
  }

  internal static string SimulateCaptchaWarmup(
    string facilityId,
    string timeSlotData,
    string reservationId,
    string encTso = null)
  {
    try
    {
      return Form1.EvalJS($"\r\n                (function() {{\r\n                    try {{\r\n                        var xhr = new XMLHttpRequest();\r\n                        xhr.open('POST', 'https://eopp.epd-portal.ru/reservations-api/v1/captcha', false);\r\n                        xhr.setRequestHeader('Host', 'eopp.epd-portal.ru');\r\n                        xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');\r\n                        xhr.setRequestHeader('Accept-Language', 'ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7');\r\n                        xhr.setRequestHeader('Content-Type', 'application/json');\r\n                        xhr.setRequestHeader('Facilitymode', 'false');\r\n                        xhr.setRequestHeader('User-Local-Time', new Date().toISOString());\r\n                        xhr.send('{JsonConvert.SerializeObject((object) new
      {
        payload = new
        {
          reservationId = reservationId,
          facilityId = facilityId,
          timeSlotData = timeSlotData,
          encryptedTso = (string.IsNullOrEmpty(encTso) ? (string) null : encTso)
        }
      }).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t")}');\r\n        \r\n                        if (xhr.status >= 200 && xhr.status < 300) {{\r\n                            return xhr.responseText;\r\n                        }} else {{\r\n                            return xhr.status.toString();\r\n                        }}\r\n                    }} catch (e) {{\r\n                        return 'Error: ' + e.message;\r\n                    }}\r\n                }})();\r\n                ")?.ToString() ?? "";
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("[SimulateCaptchaWarmup] Error: " + ex.Message);
      return "Error: " + ex.Message;
    }
  }

  private static string[] ParseDatesFromJson(string jsonString)
  {
    try
    {
      Form1.TimeslotResponse timeslotResponse = JsonConvert.DeserializeObject<Form1.TimeslotResponse>(jsonString);
      if (timeslotResponse?.capacities != null)
      {
        string requestedFacilityId = Form1.needData[Form1.now_car_index].FacilityId ?? "";
        int count = timeslotResponse.capacities.Count;
        int num1 = timeslotResponse.capacities.Count<Form1.TimeslotItem>((Func<Form1.TimeslotItem, bool>) (x => x.facilityId == requestedFacilityId));
        int num2 = timeslotResponse.capacities.Count<Form1.TimeslotItem>((Func<Form1.TimeslotItem, bool>) (x => x.facilityId == requestedFacilityId && x.capacityPortal != null && x.capacityPortal.free > 0));
        int num3 = timeslotResponse.capacities.Count<Form1.TimeslotItem>((Func<Form1.TimeslotItem, bool>) (x => x.facilityId == requestedFacilityId && x.capacityPortal != null && x.capacityPortal.free <= 0));
        string str = string.Join("; ", timeslotResponse.capacities.GroupBy<Form1.TimeslotItem, string>((Func<Form1.TimeslotItem, string>) (x => x.facilityId)).Select<IGrouping<string, Form1.TimeslotItem>, string>((Func<IGrouping<string, Form1.TimeslotItem>, string>) (g => $"{g.Key}={g.First<Form1.TimeslotItem>().facilityName}")));
        Program.RuntimeLog("INFO", "Network", "ParseDates", $"Timeslot response parsed: total={count}; requestedFacility={requestedFacilityId}; matchingFacility={num1}; free={num2}; occupiedOrUnavailable={num3}; facilities={str}.");
        if (num1 == 0)
          Program.RuntimeLog("WARN", "Network", "ParseDates", $"Requested facility {requestedFacilityId} is absent from the timeslot response; facilities returned: {str}.");
        Form1.availableSlotsInfo = timeslotResponse.capacities.Where<Form1.TimeslotItem>((Func<Form1.TimeslotItem, bool>) (x =>
        {
          Form1.Capacity capacityPortal = x.capacityPortal;
          return x.facilityId == Form1.needData[Form1.now_car_index].FacilityId && capacityPortal != null && capacityPortal.free > 0;
        })).ToList<Form1.TimeslotItem>();
        return Form1.availableSlotsInfo.Select<Form1.TimeslotItem, string>((Func<Form1.TimeslotItem, string>) (x => x.slotDate)).Distinct<string>().ToArray<string>();
      }
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("ERROR", "Background", "ParseDates", "Slot-date response parsing failed; payload omitted.", ex);
    }
    return (string[]) null;
  }

  public void InitTokenSystem()
  {
    Form1._tokenManager.TokenUpdated += (Action<string>) (newToken => Form1.sc_token_save = newToken);
  }

  internal static async Task CheckDates(bool isStrikeMode = false)
  {
    bool flag1 = await Form1.CheckDatesGate.WaitAsync(0);
    if (!flag1)
    {
      Form1.FastLogger.Log("[CheckDates] Пропуск повторного запуска: предыдущая проверка ещё выполняется.");
    }
    else
    {
      Form1.CheckDatesWork = true;
      Program.RuntimeLog("INFO", "Background", nameof (CheckDates), $"Available-slot processing started; strikeMode={isStrikeMode.ToString()}.");
      try
      {
        bool forbidden = false;
        if (!Form1.Work || Form1.availableSlotsInfo == null || Form1.availableSlotsInfo.Count <= 0 || Form1.needData[Form1.now_car_index].FacilityId == null || Form1.needData[Form1.now_car_index].TransportType == 0 || Form1.needData[Form1.now_car_index].ReservationId == null)
        {
          int slotsKnown = Form1.availableSlotsInfo?.Count ?? -1;
          Program.RuntimeLog("WARN", "Background", nameof (CheckDates),
            $"Slot processing skipped: running={Form1.Work}; slotsKnown={slotsKnown}; hasFacilityId={Form1.needData[Form1.now_car_index].FacilityId != null}; transportType={Form1.needData[Form1.now_car_index].TransportType}; hasReservationId={Form1.needData[Form1.now_car_index].ReservationId != null}.");
        }
        if (Form1.Work && Form1.availableSlotsInfo != null && Form1.availableSlotsInfo.Count > 0 && Form1.needData[Form1.now_car_index].FacilityId != null && Form1.needData[Form1.now_car_index].TransportType != 0 && Form1.needData[Form1.now_car_index].ReservationId != null)
        {
          bool candidateProcessingInterruptedLogged = false;
          if (!Form1.predictCaptcha && !Form1.SkipCarIfSlotAlreadyInWindow())
          {
            for (int my_time = 0; my_time < Form1.customDatePicker.pickerCount; ++my_time)
            {
              if (Form1.Work && !forbidden)
              {
                DateTime now1 = Form1.customDatePicker.dateTimePicker[my_time].Value;
                string my_time_str = now1.ToString("yyyy-MM-dd");
                DateTime result;
                List<Form1.TimeslotItem> list = Form1.availableSlotsInfo.Select(slot => new
                {
                  Slot = slot,
                  ParsedTime = DateTime.TryParse($"{slot.slotDate}T{slot.slotTime}", out result) ? new DateTime?(result) : new DateTime?()
                }).Where(x => x.Slot.slotDate == my_time_str && x.Slot.capacityPortal != null && x.Slot.capacityPortal.free > 0 && x.ParsedTime.HasValue && x.ParsedTime.Value >= Form1.customDatePicker.dateTimePicker[my_time].Value && x.ParsedTime.Value <= Form1.customDatePicker.dateTimePicker_last[my_time].Value).OrderByDescending(x =>
                {
                  Form1.Capacity capacityPortal = x.Slot.capacityPortal;
                  return capacityPortal == null ? 0 : capacityPortal.free;
                }).Select(x => x.Slot).ToList<Form1.TimeslotItem>();
                List<Form1.TimeslotItem> candidatesByTime = list.OrderBy<Form1.TimeslotItem, string>((Func<Form1.TimeslotItem, string>) (s => s.slotDate)).ThenBy<Form1.TimeslotItem, string>((Func<Form1.TimeslotItem, string>) (s => s.slotTime)).ToList<Form1.TimeslotItem>();
                int freeSeatsTotal = list.Sum<Form1.TimeslotItem>((Func<Form1.TimeslotItem, int>) (s =>
                {
                  Form1.Capacity capacityPortal = s.capacityPortal;
                  return capacityPortal == null ? 0 : capacityPortal.free;
                }));
                int num1;
                if (list.Count <= 0)
                {
                  num1 = 0;
                }
                else
                {
                  Form1.Capacity capacityPortal = list[0].capacityPortal;
                  num1 = capacityPortal != null ? capacityPortal.free : 0;
                }
                int topCandidateSeats = num1;
                Program.RuntimeLog("INFO", "Registration", "Candidates", $"Free-slot candidates selected: {list.Count}; freeSeatsTotal={freeSeatsTotal}; topCandidateSeats={topCandidateSeats}.");
                int candidateIndex = 0;
                foreach (Form1.TimeslotItem item in list)
                {
                  Stopwatch sw_time = new Stopwatch();
                  sw_time.Start();
                  DateTime slotDateTime = DateTime.Parse($"{item.slotDate}T{item.slotTime}");
                  if (!Form1.Work)
                  {
                    if (!candidateProcessingInterruptedLogged)
                    {
                      Program.RuntimeLog("INFO", "Registration", "Candidate", "Candidate processing interrupted: bot was stopped.");
                      candidateProcessingInterruptedLogged = true;
                      break;
                    }
                    break;
                  }
                  ++candidateIndex;
                  Form1.Capacity capacityPortal = item.capacityPortal;
                  int candidateSeats = capacityPortal != null ? capacityPortal.free : 0;
                  int candidateHourIndex = candidatesByTime.IndexOf(item) + 1;
                  Program.RuntimeLog("INFO", "Registration", "Candidate", $"Registration candidate detected; candidate {candidateIndex}; seats={candidateSeats}; hourIndex={candidateHourIndex}/{candidatesByTime.Count}; account, slot and token details omitted.");
                  Stopwatch sw = Stopwatch.StartNew();
                  Form1.sc_token_save = "";
                  if (!Form1.Work)
                  {
                    if (!candidateProcessingInterruptedLogged)
                    {
                      Program.RuntimeLog("INFO", "Registration", "Candidate", "Candidate processing interrupted: bot was stopped.");
                      candidateProcessingInterruptedLogged = true;
                      break;
                    }
                    break;
                  }
                  int noslotsCount = 0;
                  byte forbiddenCount = 0;
                  string responseCap = "";
                  string responseCapLog = "";
                  int attemptsCompleted = 0;
                  now1 = DateTime.Now;
                  int year = now1.Year;
                  now1 = DateTime.Now;
                  int month = now1.Month;
                  now1 = DateTime.Now;
                  int day = now1.Day;
                  now1 = DateTime.Now;
                  int hour = now1.Hour;
                  DateTime hourStart = new DateTime(year, month, day, hour, 0, 0);
                  DateTime now2 = DateTime.Now;
                  for (int attempt = 0; attempt < 8; ++attempt)
                  {
                    if (!Form1.Work)
                    {
                      if (!candidateProcessingInterruptedLogged)
                      {
                        Program.RuntimeLog("INFO", "Registration", "Candidate", "Candidate processing interrupted: bot was stopped.");
                        candidateProcessingInterruptedLogged = true;
                        break;
                      }
                      break;
                    }
                    if (!forbidden)
                    {
                      Stopwatch stopwatch = new Stopwatch();
                      stopwatch.Start();
                      DateTime lastRequestTime = DateTime.Now;
                      attemptsCompleted = attempt + 1;
                      responseCap = Form1.Alg_cap_New(slotDateTime);
                      stopwatch.Stop();
                      responseCapLog = responseCap;
                      if (responseCapLog != "error" && responseCapLog != "repeat" && responseCapLog != "noslots" && responseCapLog != "forbidden")
                        responseCapLog = "success";
                      Program.RuntimeLog("INFO", "Registration", "CaptchaAttempt", $"Candidate {candidateIndex}: attempt={attempt + 1}/8; result={responseCapLog}; elapsedMs={stopwatch.ElapsedMilliseconds}.");
                      if (responseCap != "error" && responseCap != "repeat" && responseCap != "noslots")
                      {
                        if (responseCap == "forbidden")
                        {
                          if (forbiddenCount > (byte) 0)
                          {
                            forbidden = true;
                            Program.RuntimeLog("WARN", "Registration", "Forbidden", "Forbidden/auth loss detected during CAPTCHA; stopping attempts.");
                            Form1.FastLogger.Log(" ФОРБИДЕН НА КАПЧЕ ИЛИ СЛЕТ АВТОРИЗАЦИИ, ОСТАНОВКА ПОПЫТОК\n");
                            break;
                          }
                          forbiddenCount = (byte) 1;
                          Program.RuntimeLog("WARN", "Registration", "Forbidden", "Forbidden/auth loss detected during CAPTCHA; page reload will be attempted.");
                          Form1.FastLogger.Log("ПОПЫТКА ОБНОВИТЬ СТРАНИЦУ И ПРОДОЛЖИТЬ, ФОРБИДЕН НА КАПЧЕ ИЛИ СЛЕТ АВТОРИЗАЦИИ\n");
                          (NoDriver.Cdp.Runtime.RemoteObject, NoDriver.Cdp.Runtime.ExceptionDetails) async = await Form1.StaticTab.EvaluateAsync("location.reload();");
                          bool flag2 = false;
                          for (int num = 0; num < 30; ++num)
                          {
                            Tab staticTab = Form1.StaticTab;
                            object obj;
                            if (staticTab == (Tab) null)
                            {
                              obj = (object) null;
                            }
                            else
                            {
                              Target.TargetInfo target = staticTab.Target;
                              obj = target != (Target.TargetInfo) null ? (object) target.Url : (object) (string) null;
                              target = (Target.TargetInfo) null;
                            }
                            if (obj == null)
                              obj = (object) "";
                            string text = (string) obj;
                            if (!text.Contains("esia.epd-portal.ru/auth/choose-actor") && !string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].ReservationId) && Form1.Work && Form1.check_time && !Form1.GetSlotThreadstop && (text.Contains("-portal.ru/ru/forbidden") || text.Contains("reservation")) && !text.Contains("https://eopp.epd-portal.ru/xpvnsulc/?"))
                            {
                              flag2 = true;
                              break;
                            }
                            Thread.Sleep(100);
                            staticTab = (Tab) null;
                            obj = (object) null;
                            text = (string) null;
                          }
                          Program.RuntimeLog("INFO", "Registration", "Forbidden", $"Forbidden/auth loss recovery reload completed; pageReady={flag2}.");
                          if (!flag2)
                          {
                            Thread.Sleep(2000);
                            Tab staticTab2 = Form1.StaticTab;
                            object obj2;
                            if (staticTab2 == (Tab) null)
                            {
                              obj2 = (object) null;
                            }
                            else
                            {
                              Target.TargetInfo target2 = staticTab2.Target;
                              obj2 = target2 != (Target.TargetInfo) null ? (object) target2.Url : (object) (string) null;
                              target2 = (Target.TargetInfo) null;
                            }
                            if (obj2 == null)
                              obj2 = (object) "";
                            string text2 = (string) obj2;
                            if (text2.Contains("esia.epd-portal.ru/auth/choose-actor") || string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].ReservationId) || !text2.Contains("-portal.ru/ru/forbidden") && !text2.Contains("reservation") || text2.Contains("https://eopp.epd-portal.ru/xpvnsulc/?"))
                            {
                              forbidden = true;
                              Program.RuntimeLog("WARN", "Registration", "Forbidden", "Forbidden/auth loss detected after reload; stopping attempts.");
                              Form1.FastLogger.Log(" ФОРБИДЕН ИЛИ СЛЕТ АВТОРИЗАЦИИ, ОСТАНОВКА ПОПЫТОК\n");
                              break;
                            }
                            staticTab2 = (Tab) null;
                            obj2 = (object) null;
                            text2 = (string) null;
                          }
                        }
                        else
                          break;
                      }
                      if (isStrikeMode && responseCap == "noslots")
                      {
                        ++noslotsCount;
                        double[] source = new double[5]
                        {
                          0.5,
                          1.0,
                          1.5,
                          10.0,
                          13.0
                        };
                        double currentTimeInHour = (DateTime.Now - hourStart).TotalSeconds;
                        double totalSeconds = (lastRequestTime - hourStart).TotalSeconds;
                        double earliestAllowedSend = Math.Max(currentTimeInHour, totalSeconds + 0.55);
                        double? num2 = ((IEnumerable<double>) source).Where<double>((Func<double, bool>) (t => t >= earliestAllowedSend)).Select<double, double?>((Func<double, double?>) (t => new double?(t))).FirstOrDefault<double?>();
                        Program.RuntimeLog("INFO", "Strike", "NoSlots", $"Candidate {candidateIndex}: noslots #{noslotsCount}; secondIntoHour={currentTimeInHour:F3}; lastRequestAt={totalSeconds:F3}; earliestAllowedSend={earliestAllowedSend:F3}.");
                        if (num2.HasValue)
                        {
                          int num3 = (int) ((num2.Value - currentTimeInHour) * 1000.0);
                          if (num3 > 0)
                          {
                            Program.RuntimeLog("INFO", "Strike", "NoSlots", $"Candidate {candidateIndex}: waiting {num3}ms for target {num2.Value:F3}s.");
                            Form1.FastLogger.Log($"[NOSLOTS] Попытка {noslotsCount} цель {num2.Value:F3}с");
                            Thread.Sleep(num3);
                          }
                          else if ((double) -num3 / 1000.0 * 1000.0 < 200.0)
                          {
                            Program.RuntimeLog("INFO", "Strike", "NoSlots", $"Candidate {candidateIndex}: target {num2.Value:F3}s missed by {-num3}ms; retrying immediately.");
                            Form1.FastLogger.Log($"[NOSLOTS] Попытка {noslotsCount} промах, проверка");
                          }
                          else
                          {
                            double? num4 = ((IEnumerable<double>) source).Where<double>((Func<double, bool>) (t => t > currentTimeInHour)).Select<double, double?>((Func<double, double?>) (t => new double?(t))).FirstOrDefault<double?>();
                            if (num4.HasValue)
                            {
                              int millisecondsTimeout = (int) ((num4.Value - currentTimeInHour) * 1000.0);
                              Program.RuntimeLog("WARN", "Strike", "NoSlots", $"Candidate {candidateIndex}: target {num2.Value:F3}s missed by {-num3}ms; switching to {num4.Value:F3}s (waiting {millisecondsTimeout}ms).");
                              Form1.FastLogger.Log($"[NOSLOTS] Попытка {noslotsCount}: промах и переход к {num4.Value:F3}с");
                              if (millisecondsTimeout > 0)
                                Thread.Sleep(millisecondsTimeout);
                              num4 = new double?();
                            }
                            else
                            {
                              Program.RuntimeLog("WARN", "Strike", "NoSlots", $"Candidate {candidateIndex}: no send target left at {currentTimeInHour:F3}s into the hour; candidate abandoned.");
                              Form1.FastLogger.Log($"[NOSLOTS] Попытка {noslotsCount}: промах, timeout");
                              break;
                            }
                          }
                        }
                        else
                        {
                          Program.RuntimeLog("INFO", "Strike", "NoSlots", $"Candidate {candidateIndex}: no target ahead of {earliestAllowedSend:F3}s; sending immediately.");
                          Form1.FastLogger.Log($"[NOSLOTS] Попытка {noslotsCount} все цели пройдены, отправляем сразу");
                        }
                        if (noslotsCount >= 5)
                        {
                          Program.RuntimeLog("WARN", "Strike", "NoSlots", $"Candidate {candidateIndex}: noslots limit of 5 reached at {currentTimeInHour:F3}s; giving up on this candidate.");
                          Form1.FastLogger.Log("[NOSLOTS] Достигнут лимит. Выход");
                          break;
                        }
                      }
                      else
                      {
                        if (responseCap != "repeat" && responseCap != "error")
                        {
                          noslotsCount = 0;
                          if (responseCap == "noslots" && !isStrikeMode)
                          {
                            Program.RuntimeLog("INFO", "Registration", "CaptchaAttempt", $"Candidate {candidateIndex}: slot already taken (noslots); processing stopped after {attemptsCompleted} attempt(s).");
                            Form1.FastLogger.Log("Не strikeMode, noslots -> выход");
                            Form1.status_work = "";
                            Form1.CheckDatesWork = false;
                            return;
                          }
                        }
                        Thread.Sleep(600);
                        stopwatch = (Stopwatch) null;
                      }
                    }
                    else
                      break;
                  }
                  if (forbidden)
                    Program.RuntimeLog("WARN", "Registration", "Forbidden", $"Candidate {candidateIndex}: stopped by forbidden/auth loss after {attemptsCompleted} attempt(s).");
                  else if (responseCapLog == "success")
                    Program.RuntimeLog("INFO", "Registration", "CaptchaAttempt", $"Candidate {candidateIndex}: captcha stage passed after {attemptsCompleted} attempt(s); proceeding.");
                  else if (attemptsCompleted >= 8)
                    Program.RuntimeLog("WARN", "Registration", "CaptchaAttempt", $"Candidate {candidateIndex}: all 8 attempts exhausted; lastResult={responseCapLog}.");
                  if (!forbidden)
                  {
                    if (Form1.sc_token_save.Length > 5)
                    {
                      sw_time.Stop();
                      // В режиме страйка мы НЕ ЖДЕМ! Отправляем сразу, как только получили токен.
                      if (!isStrikeMode && sw_time.ElapsedMilliseconds < (long) Form1.wait4sec)
                      {
                        Thread.Sleep(Form1.wait4sec + 1 - (int) sw_time.ElapsedMilliseconds);
                        Form1.FastLogger.Log($"Время меньше {Form1.wait4sec} мс, ждал дополнительно {Form1.wait4sec + 1 - (int) sw_time.ElapsedMilliseconds}");
                      }
                      else
                        Form1.FastLogger.Log($"Время больше {Form1.wait4sec} мс ( {sw_time.ElapsedMilliseconds} ) - отправляем сразу!");
                      Program.RuntimeLog("INFO", "Registration", "Submit", $"Candidate {candidateIndex}: sending the reservation; strikeMode={isStrikeMode}; secondIntoHour={(DateTime.Now - hourStart).TotalSeconds:F3}; sinceCandidateStartMs={sw.ElapsedMilliseconds}.");
                      Form1.Alg_set(slotDateTime, my_time);
                      Program.RuntimeLog("INFO", "Registration", "Submit", $"Candidate {candidateIndex}: reservation request finished; totalMs={sw.ElapsedMilliseconds}.");
                      isStrikeMode = false;
                      if (!Form1.Work)
                        break;
                    }
                    else
                      Form1.FastLogger.Log(" Капча не вернула значение, все слоты заняты на тайминг, переход к следующему ->\n");
                    sw.Stop();
                    System.Console.WriteLine("Рега заняла :" + sw.ElapsedMilliseconds.ToString());
                    if (!Form1.Work)
                      break;
                  }
                  else
                  {
                    Form1.Work = false;
                    Form1.check_time = false;
                    Form1.now_car_index = 0;
                    break;
                  }
                }
                list = (List<Form1.TimeslotItem>) null;
                candidatesByTime = (List<Form1.TimeslotItem>) null;
              }
              else
                break;
            }
          }
          else
          {
            if (string.IsNullOrEmpty(Form1.sc_token_save))
            {
              Program.RuntimeLog("DEBUG", "Background", "TokenWait", "Required token is not available; waiting.");
              int num5 = 0;
              while (string.IsNullOrEmpty(Form1.sc_token_save) && Form1.Work && num5 < 120000)
              {
                Thread.Sleep(5);
                num5 += 5;
                if (num5 % 10000 == 0)
                  Program.RuntimeLog("DEBUG", "Background", "TokenWait", $"Still waiting; elapsedSeconds={(num5 / 1000).ToString()}; managerRunning={Form1._tokenManager.IsRunning.ToString()}.");
              }
              if (string.IsNullOrEmpty(Form1.sc_token_save))
              {
                Program.RuntimeLog("WARN", "Background", "TokenWait", "Token wait timed out; operation stopped.");
                return;
              }
              Program.RuntimeLog("INFO", "Background", "TokenWait", $"Required token became available; waitMs={num5.ToString()}.");
            }
            int num6 = 0;
            DateTime value = Form1.customDatePicker.dateTimePicker[num6].Value;
            string my_time_str2 = value.ToString("yyyy-MM-dd");
            DateTime dateTime = value;
            DateTime dateTime2 = dateTime.AddHours(1.0);
            foreach (Form1.TimeslotItem item2 in Form1.availableSlotsInfo.Where<Form1.TimeslotItem>((Func<Form1.TimeslotItem, bool>) (slot => slot.slotDate == my_time_str2 && slot.capacityPortal != null && slot.capacityPortal.free > 0)).OrderByDescending<Form1.TimeslotItem, int>((Func<Form1.TimeslotItem, int>) (slot =>
            {
              Form1.Capacity capacityPortal = slot.capacityPortal;
              return capacityPortal == null ? 0 : capacityPortal.free;
            })).ToList<Form1.TimeslotItem>())
            {
              DateTime dateTime3 = DateTime.Parse($"{item2.slotDate}T{item2.slotTime}");
              if (dateTime3 >= dateTime && dateTime3 < dateTime2)
              {
                if (Form1.Work)
                {
                  if (string.IsNullOrEmpty(Form1.sc_token_save))
                  {
                    for (int num7 = 0; string.IsNullOrEmpty(Form1.sc_token_save) && num7 < 30000 && Form1.Work; num7 += 20)
                      Thread.Sleep(20);
                    if (string.IsNullOrEmpty(Form1.sc_token_save))
                    {
                      Program.RuntimeLog("WARN", "Background", "TokenWait", "Required token unavailable; candidate operation skipped.");
                      continue;
                    }
                  }
                  Program.RuntimeLog("INFO", "Registration", "Attempt", "Registration attempt reached; account, slot and token details omitted.");
                  Stopwatch stopwatch2 = Stopwatch.StartNew();
                  Form1.Alg_set(dateTime3, num6);
                  if (Form1.Work)
                  {
                    stopwatch2.Stop();
                    System.Console.WriteLine($"[PREDICT] Регистрация завершена: {stopwatch2.ElapsedMilliseconds}мс");
                    if (!Form1.Work)
                      break;
                  }
                  else
                    break;
                }
                else
                  break;
              }
            }
          }
        }
        Form1.status_work = "";
        Form1.CheckDatesWork = false;
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("ERROR", "Background", nameof (CheckDates), "Available-slot processing failed.", ex);
      }
      finally
      {
        Form1.CheckDatesWork = false;
        if (Form1.status_work == "slot_detect")
        {
          Form1.status_work = "";
          Program.RuntimeLog("WARN", "Background", nameof (CheckDates), "Slot state was left as slot_detect; reset so the polling loop keeps running.");
        }
        Form1.CheckDatesGate.Release();
        Program.RuntimeLog("INFO", "Background", nameof (CheckDates), "Available-slot processing completed.");
      }
    }
  }

  internal static object EvalJS(string script)
  {
    return (object) Form1.EvalJSAsync(script).GetAwaiter().GetResult();
  }

  internal static async Task<string> EvalJSAsync(string script)
  {
    try
    {
      if (Form1.StaticTab == (Tab) null)
        return (string) null;
      Tab staticTab = Form1.StaticTab;
      bool? flag = new bool?(true);
      bool? flag2 = new bool?(true);
      NoDriver.Cdp.Runtime.EvaluateRequestResult val = await staticTab.SendAsync<NoDriver.Cdp.Runtime.EvaluateRequestResult>((ICommand<NoDriver.Cdp.Runtime.EvaluateRequestResult>) NoDriver.Cdp.Runtime.Evaluate(script, ReturnByValue: flag2, AwaitPromise: flag)).ConfigureAwait(false);
      if (val.ExceptionDetails != (NoDriver.Cdp.Runtime.ExceptionDetails) null)
      {
        System.Console.WriteLine("[EvalJS] JS Error: " + val.ExceptionDetails.Text);
        return (string) null;
      }
      NoDriver.Cdp.Runtime.RemoteObject result = val.Result;
      return result == (NoDriver.Cdp.Runtime.RemoteObject) null ? (string) null : result.Value?.ToString();
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("[EvalJS] Exception: " + ex.Message);
      return (string) null;
    }
  }

  private static async Task<string> FindLastDraftReservationUrlAsync()
{
    string searchUrl = "https://eopp.epd-portal.ru/reservations-api/v1/Search";
    
    var payloadObj = new
    {
        commonParams = new
        {
            sortColumn = "",
            isDescSort = false,
            pageIndex = 1,
            pageSize = 5
        },
        filters = new
        {
            search = "",
            statuses = new[] { 1 }, // 1 = Черновик
            reservationNum = "",
            authorUserId = (string)null,
            userId = "",
            fio = "",
            transportationType = (string)null,
            isLoaded = (string)null,
            isSpecialCargo = false,
            country = "",
            filterCountryName = "",
            mapp = "",
            filterAPP = "",
            creationDateFrom = "",
            creationDateTo = "",
            regNumber = "",
            driver = "",
            inn = "",
            userInn = "",
            source = "",
            eventId = (string)null,
            isControl = (string)null,
            tag = new string[] { },
            borderCrossPlan = "",
            borderCrossFact = "",
            timeslots = new
            {
                filterByDate = false,
                dateFrom = (string)null,
                dateTo = (string)null,
                timeFrom = (string)null,
                timeTo = (string)null
            }
        }
    };

    string escapedJson = JsonConvert.SerializeObject(payloadObj)
        .Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r");

    string script = $@"
    (function() {{
        try {{
            var xhr = new XMLHttpRequest();
            xhr.open('POST', '{searchUrl}', false);
            xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');
            xhr.setRequestHeader('Content-Type', 'application/json');
            xhr.setRequestHeader('Facilitymode', 'false');
            xhr.setRequestHeader('User-Local-Time', new Date().toISOString());
            xhr.send('{escapedJson}');
            
            if (xhr.status >= 200 && xhr.status < 300) return xhr.responseText;
            return 'HTTP ' + xhr.status + ': ' + xhr.responseText;
        }} catch (e) {{
            return 'error: ' + e.message;
        }}
    }})();";

    string resp = await EvalJSAsync(script);
    
    // Сохраняем ответ для отладки (пригодится, если снова не найдет)
    try { File.WriteAllText(Path.Combine(Form1.exeDirectory, "search_response_debug.json"), resp ?? "null"); } catch { }

    if (string.IsNullOrWhiteSpace(resp) || (!resp.TrimStart().StartsWith("{") && !resp.TrimStart().StartsWith("[")))
    {
        Program.RuntimeLog("WARN", "Registration", "DraftLookup", "Не удалось получить список заявок: " + resp);
        return null;
    }

    try
    {
        JToken root = JToken.Parse(resp);
        JArray items = null;

        // Рекурсивный поиск массива, в котором есть объекты с ID
        Func<JToken, JArray> findArray = null;
        findArray = (token) =>
        {
            if (token is JArray arr)
            {
                if (arr.Count > 0 && arr[0] is JObject obj && (obj["id"] != null || obj["reservationId"] != null))
                    return arr;
                foreach (var item in arr)
                {
                    var res = findArray(item);
                    if (res != null) return res;
                }
            }
            else if (token is JObject obj)
            {
                foreach (var prop in obj.Properties())
                {
                    var res = findArray(prop.Value);
                    if (res != null) return res;
                }
            }
            return null;
        };

        items = findArray(root);

        if (items == null || items.Count == 0)
        {
            Program.RuntimeLog("WARN", "Registration", "DraftLookup", "Список заявок пуст. Сохранен в search_response_debug.json");
            return null;
        }

        // Берем первую заявку (самую свежую)
        JToken bestItem = items.First;
        string id = bestItem["id"]?.ToString() ?? bestItem["reservationId"]?.ToString();

        if (string.IsNullOrEmpty(id))
        {
            Program.RuntimeLog("WARN", "Registration", "DraftLookup", "В ответе найден список, но нет поля id/reservationId.");
            return null;
        }

        string url = $"https://eopp.epd-portal.ru/ru/reservations/reservation/{id}/edit";
        Program.RuntimeLog("INFO", "Registration", "DraftLookup", $"Автоматически найден черновик: {id}");
        return url;
    }
    catch (Exception ex)
    {
        Program.RuntimeLog("ERROR", "Registration", "DraftLookup", "Ошибка парсинга списка заявок.", ex);
        return null;
    }
}

  private static async Task _intercept_NetworkResponse_NEW()
  {
    try
    {
      if (!File.Exists(Path.Combine(Form1.exeDirectory, "cars.txt")))
        File.CreateText(Path.Combine(Form1.exeDirectory, "cars.txt")).Dispose();

      string[] rawCarsLines = File.ReadAllLines(Path.Combine(Form1.exeDirectory, "cars.txt"));

      string[] carsLinks = rawCarsLines
        .Where(carLine => !string.IsNullOrWhiteSpace(carLine))
        .Select(carLine => carLine.Trim())
        .ToArray();

      // === ЖЕСТКАЯ ПРИВЯЗКА К ТЕКУЩЕЙ ВКЛАДКЕ ===
      if (carsLinks.Length == 0)
      {
        string tabUrl = Form1.StaticTab?.Target?.Url ?? "";

        // Если в текущей вкладке открыта заявка, берем ТОЛЬКО её
        if (tabUrl.Contains("/reservations/reservation/"))
        {
          Program.RuntimeLog("INFO", "Registration", "CarsList", "Взята текущая открытая заявка из браузера.");
          carsLinks = new[] { tabUrl };
        }
        else
        {
          // Если ты на главной странице, ТОЛЬКО ТОГДА ищем черновик
          Program.RuntimeLog("INFO", "Registration", "CarsList",
            "Текущая вкладка не является заявкой. Ищем последний черновик...");
          string draftUrl = await Form1.FindLastDraftReservationUrlAsync();
          if (!string.IsNullOrEmpty(draftUrl))
          {
            carsLinks = new[] { draftUrl };
          }
          else
          {
            Program.RuntimeLog("ERROR", "Registration", "CarsList",
              "ОШИБКА: Не удалось найти черновик. Откройте заявку в браузере вручную!");
            return;
          }
        }

        if (carsLinks.Length > Form1.needData.Length && Form1.needData.Length < 20)
        {
          Form1.ReservationData[] grownNeedData = new Form1.ReservationData[Math.Min(carsLinks.Length, 20)];
          Array.Copy(Form1.needData, grownNeedData, Form1.needData.Length);
          Form1.needData = grownNeedData;
          Program.RuntimeLog("INFO", "Registration", "CarsList",
            $"Car slots expanded to {Form1.needData.Length} to match cars.txt.");
        }

        if (carsLinks.Length > Form1.needData.Length)
          Program.RuntimeLog("WARN", "Registration", "CarsList",
            $"cars.txt has {carsLinks.Length} car link(s), but only {Form1.needData.Length} can be processed (limit {20}); the last {carsLinks.Length - Form1.needData.Length} line(s) will be ignored.");

        int carsCountInFile =
          Form1.carsCount = carsLinks.Length == 0 ? 1 : Math.Min(carsLinks.Length, Form1.needData.Length);
        Program.RuntimeLog("INFO", "Registration", "CarsList",
          $"cars.txt: {Form1.carsCount} car(s) to process; slots={Form1.needData.Length}; rawLines={rawCarsLines.Length}.");

        for (int nowLinkI = 0; nowLinkI < Form1.needData.Length && nowLinkI < carsCountInFile; ++nowLinkI)
        {
          try
          {
            string currentUrl = carsLinks.Length != 0 ? carsLinks[nowLinkI] : (Form1.StaticTab?.Target?.Url ?? "");

            if (string.IsNullOrEmpty(currentUrl))
            {
              Program.RuntimeLog("WARN", "Registration", "CarsList",
                $"Car link #{nowLinkI + 1} is empty; loading stopped, {nowLinkI} car(s) loaded of {carsCountInFile}.");
              Form1.carsCount = nowLinkI == 0 ? 1 : nowLinkI;
              break;
            }

            string text = "";
            string[] array = currentUrl.Split('/', StringSplitOptions.None);
            for (int num2 = array.Length - 1; num2 >= 0; --num2)
            {
              if (array[num2].Length == 36 && array[num2].Contains("-"))
              {
                text = array[num2];
                break;
              }
            }

            if (!string.IsNullOrEmpty(text))
            {
              string value = "https://eopp.epd-portal.ru/reservations-api/v1/" + text;
              string str = await Form1.EvalJSAsync($@"
(function() {{
    try {{
        const xhr = new XMLHttpRequest();
        xhr.open('GET', '{value}', false); 
        xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');
        xhr.setRequestHeader('Accept-Language', 'ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7');
        xhr.setRequestHeader('Origin', 'https://eopp.epd-portal.ru');
        xhr.setRequestHeader('Referer', '{currentUrl?.Replace("'", "\\'") ?? ""}');
        xhr.setRequestHeader('User-Agent', navigator.userAgent);
        xhr.setRequestHeader('X-Requested-With', 'XMLHttpRequest');
        xhr.send();
        
        if (xhr.status === 400) return xhr.responseText;
        if (xhr.status >= 200 && xhr.status < 300) return xhr.responseText;
        return JSON.stringify({{ error: 'HTTP ' + xhr.status }});
    }} catch (error) {{
        return JSON.stringify({{ error: error.message }});
    }}
}})();
");

              string text2 = str?.ToString() ?? "";

              if (!string.IsNullOrEmpty(text2) && text2.StartsWith("{") && text2.Contains("\"error\""))
              {
                try
                {
                  JObject val = JObject.Parse(text2);
                  if (val["status"] != null && (int)val["status"] == 200)
                  {
                    text2 = val["text"]?.ToString() ?? "";
                  }
                  else
                  {
                    Program.RuntimeLog("WARN", "Registration", "CarsList", $"Ошибка запроса данных заявки: {text2}");
                    break;
                  }
                }
                catch
                {
                }
              }

              if (!string.IsNullOrEmpty(text2))
              {
                if (Form1.check_time && !text2.Contains("data:image/gif;base64") && text2.Length > 70 &&
                    text2.Contains("driverData") && text2.Contains("vehicleData") && text2.Contains("id") &&
                    !text2.Contains("\"error\"") && !text2.Contains("<html>"))
                {
                  try
                  {
                    JObject val2 = JObject.Parse(text2);
                    string text3 = (string)val2["id"] ?? "";
                    if (!string.IsNullOrEmpty(text3))
                    {
                      Form1.needData[nowLinkI].ReservationId = text3;
                      Form1.needData[nowLinkI].FacilityId =
                        (string)val2["facilityId"] == "00000000-0000-0000-0000-000000000000"
                          ? ""
                          : (string)val2["facilityId"];

                      if (string.IsNullOrEmpty(Form1.needData[nowLinkI].FacilityId))
                        File.WriteAllText("ERORR_FACILITYGET.txt", val2.ToString());

                      JToken source1 = val2["vehicleData"];
                      JToken val3 = source1 != null ? source1.FirstOrDefault<JToken>() : null;

                      if (val3 != null)
                      {
                        Form1.needData[nowLinkI].VehicleId = (string)val3["vehicleId"];
                        Form1.needData[nowLinkI].VehicleType = (string)val3["vehicleType"];
                        Form1.needData[nowLinkI].SubTypeId = (string)val3["subTypeId"];
                        Form1.needData[nowLinkI].TransportType = Convert.ToInt32((string)val3["subTypeId"]);
                        Form1.needData[nowLinkI].RegNumber = (string)val3["regNumber"];
                        Form1.needData[nowLinkI].VehicleTypeId = (string)val3["vehicleTypeId"];
                        Form1.needData[nowLinkI].SubType = (string)val3["subType"];
                        Form1.needData[nowLinkI].Model = (string)val3["model"];
                        Form1.needData[nowLinkI].Brand = (string)val3["brand"];
                        Form1.needData[nowLinkI].IsRF = (string)val3["isRF"];
                        Form1.needData[nowLinkI].Status = (string)val3["status"];

                        JToken source2 = val3["scanDoc"];
                        JToken val4 = source2 != null ? source2.FirstOrDefault<JToken>() : null;

                        if (val4 != null)
                        {
                          Form1.needData[nowLinkI].ScanDocName = (string)val4["name"];
                          Form1.needData[nowLinkI].ScanDocPath = (string)val4["path"];
                          Form1.needData[nowLinkI].ScanDocSize = (string)val4["size"];
                          Form1.needData[nowLinkI].ScanDocCreatedAt = (string)val4["createdAt"];
                        }
                      }

                      Form1.needData[nowLinkI].LoadCapacity = (string)val2["loadCapacity"];
                      JToken val5 = val2["driverData"];
                      if (val5 != null)
                      {
                        try
                        {
                          Form1.needData[nowLinkI].FirstName = (string)val5["firstName"];
                          Form1.needData[nowLinkI].LastName = (string)val5["lastName"];
                          Form1.needData[nowLinkI].License = (string)val5["license"];
                          Form1.needData[nowLinkI].licenseDateEnd = (string)val5["licenseDateEnd"];
                          Form1.needData[nowLinkI].MiddleName = (string)val5["middleName"];
                        }
                        catch
                        {
                        }
                      }

                      Form1.needData[nowLinkI].Phone = (string)val2["phone"];
                      Form1.needData[nowLinkI].Email = (string)val2["email"];
                      Form1.needData[nowLinkI].TypeOfTransportation = (string)val2["typeOfTransportation"];
                      Form1.needData[nowLinkI].CountryId = (string)val2["countryId"];
                      Form1.needData[nowLinkI].IsTso = false;
                      Form1.needData[nowLinkI].EncryptedTso = null;
                      Form1.needData[nowLinkI].ModeType = 1;
                      Form1.needData[nowLinkI].ArrivalDatePlan = (string)val2["arrivalDatePlan"];
                      Form1.needData[nowLinkI].isCreateReservation = Form1.isCreateReservation;

                      try
                      {
                        if (nowLinkI == 0) Form1.tekform = "";
                        Form1.tekform = $"{Form1.tekform}{Form1.needData[nowLinkI].RegNumber}\n";
                      }
                      catch
                      {
                        Form1.tekform = "Ошибка.";
                      }

                     

                      try
                      {
                        string currentTabUrl = Form1.StaticTab?.Target?.Url ?? "";
                        // Переходим, только если мы еще НЕ на этой странице
                        if (!currentTabUrl.Contains(text)) // text - это GUID заявки
                        {
                          Form1.FastLogger.Log($"Переход на страницу заявки: {currentUrl}");
                          await Form1.StaticTab.EvaluateAsync($"location.href='{currentUrl}';");
                          await Task.Delay(3000); // Ждем загрузки
                        }
                        else
                        {
                          Form1.FastLogger.Log("Бот уже находится на странице заявки, переход не требуется.");
                          await Task.Delay(250); // Небольшая пауза для стабильности
                        }
                      }
                      catch (Exception ex)
                      {
                        Form1.FastLogger.Log("Ошибка перехода: " + ex.Message);
                      }

                      Form1.status_work = "check";
                    }
                    else
                      Form1.tekform = "Ошибка!";
                  }
                  catch (Exception ex)
                  {
                    Program.RuntimeLog("ERROR", "Registration", "CarsList", "Ошибка парсинга заявки.", ex);
                  }
                }
                else
                {
                  // СОХРАНЯЕМ ОТВЕТ ДЛЯ ОТЛАДКИ
                  try
                  {
                    File.WriteAllText(Path.Combine(Form1.exeDirectory, "reservation_response_debug.json"), text2);
                  }
                  catch
                  {
                  }

                  Program.RuntimeLog("WARN", "Registration", "CarsList",
                    "Ответ от API заявки не соответствует ожиданиям. Сохранен в reservation_response_debug.json");
                  Form1.tekform = "ОШИБКА.";
                }
              }
              else
                break;
            }
            else
            {
              Program.RuntimeLog("WARN", "Registration", "CarsList", $"Не удалось извлечь ID из ссылки: {currentUrl}");
              break;
            }
          }
          catch (Exception ex)
          {
            Program.RuntimeLog("ERROR", "Registration", "CarsList", "Ошибка при обработке заявки.", ex);
          }

          Form1.MemoryManagement.FlushMemory();
          await Task.Delay(new Random().Next(1000, 1400));
        }
      }
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("ERROR", "Registration", "CarsList", "Глобальная ошибка _intercept_NetworkResponse_NEW", ex);
      Form1.MemoryManagement.FlushMemory();
    }
  }


  public static string ValidateCaptchaV1(
    string captchaToken,
    List<(int X, int Y)> iconCoordinates,
    string facilityId,
    string reservationId,
    string timeslotData,
    string encryptedTso = null)
  {
    string escapedJson = JsonConvert.SerializeObject((object) new
    {
      captchaToken = captchaToken,
      answer = iconCoordinates.Select(c => new
      {
        x = c.X,
        y = c.Y
      }).ToList(),
      payload = new
      {
        reservationId = reservationId,
        facilityId = facilityId,
        timeslotData = timeslotData,
        encryptedTso = (string.IsNullOrEmpty(encryptedTso) ? (string) null : encryptedTso)
      }
    }).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
    if (Form1.SingleRequestMode)
      return Form1.ExecuteSingleJsonPost("https://eopp.epd-portal.ru/reservations-api/v1/captcha-validate", escapedJson);
    string script = $"\r\n(function() {{\r\n    return new Promise(function(resolve) {{\r\n        var finished = false;\r\n        var xhrs = [];\r\n        var url = 'https://eopp.epd-portal.ru/reservations-api/v1/captcha-validate';\r\n        var t1, t2, tTimeout;\r\n        \r\n        function processResponse(xhr) {{\r\n            if (finished) return;\r\n\r\n            // СПЕЦИАЛЬНАЯ ЛОГИКА 429: Игнорируем, если есть хоть один другой ожидающий (не завершенный) запрос\r\n            if (xhr.status == 429) {{\r\n                var hasPending = xhrs.some(function(x) {{ \r\n                    // Проверяем, что это не текущий xhr и его статус меньше 4 (то есть он еще не finished)\r\n                    return x !== xhr && x.readyState < 4; \r\n                }});\r\n                \r\n                if (hasPending) {{\r\n                    return; // Игнорируем 429, пусть гонка продолжается, ждем ответа от других\r\n                }}\r\n            }}\r\n\r\n            // Ваша оригинальная логика завершения (оставляем как есть)\r\n            finished = true;\r\n            clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);\r\n            xhrs.forEach(function(x) {{ if (x !== xhr) try {{ x.abort(); }} catch(e) {{}} }});\r\n            \r\n            if (xhr.status >= 200 && xhr.status < 410) resolve(xhr.responseText);\r\n            else resolve('HTTP ' + xhr.status);\r\n        }}\r\n\r\n        function makeRequest() {{\r\n            if (finished) return;\r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('POST', url, true);\r\n            xhr.setRequestHeader('Content-Type', 'application/json');\r\n             \r\n            xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');\r\n            xhr.setRequestHeader('Accept-Language', 'ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7');\r\n            xhr.setRequestHeader('User-Local-Time', new Date().toISOString());\r\n            xhr.setRequestHeader('FacilityMode', 'false');\r\n            \r\n            xhr.onload = function() {{ processResponse(xhr); }};\r\n            xhr.onerror = function() {{\r\n                if (xhrs.every(function(x) {{ return x.readyState === 4 && x.status === 0; }})) {{ \r\n                    finished = true; \r\n                    clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);\r\n                    resolve('error'); \r\n                }}\r\n            }};\r\n            xhr.onabort = function() {{}};\r\n            xhrs.push(xhr);\r\n            try {{ xhr.send('{escapedJson}'); }} catch (e) {{}}\r\n        }}\r\n\r\n        makeRequest();\r\n        t1 = setTimeout(makeRequest, 1600);\r\n        t2 = setTimeout(makeRequest, 4000);\r\n\r\n        tTimeout = setTimeout(function() {{\r\n            if (!finished) {{ \r\n                finished = true; \r\n                clearTimeout(t1); clearTimeout(t2);\r\n                xhrs.forEach(function(x) {{ try {{ x.abort(); }} catch(e) {{}} }}); \r\n                resolve('Timeout'); \r\n            }}\r\n        }}, 15000);\r\n    }});\r\n}})();\r\n";
    try
    {
      return Form1.EvalJS(script)?.ToString();
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("[ValidateCaptchaV1] Error: " + ex.Message);
      return (string) null;
    }
  }

  public static string ExecuteRescheduleRequest(
    string captchaToken,
    string facilityId,
    int intervalIndex,
    string reservationRequestId,
    string timeslot,
    string date,
    string encryptedTso,
    int transportType)
  {
    string escapedJson = JsonConvert.SerializeObject((object) new
    {
      reservationRequestId = reservationRequestId,
      timeslot = timeslot,
      date = date,
      encryptedTso = (string.IsNullOrEmpty(encryptedTso) ? (string) null : encryptedTso),
      transportType = transportType,
      intervalIndex = intervalIndex,
      facilityId = facilityId,
      captchaToken = captchaToken
    }).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
    if (Form1.SingleRequestMode)
    {
      Program.RuntimeLog("INFO", "Registration", "Transfer", "Sending one transfer request.");
      return Form1.ExecuteSingleJsonPost("https://eopp.epd-portal.ru/reservations-api/v1/Reschedule", escapedJson);
    }
    string script = $"\r\n(function() {{\r\n    return new Promise(function(resolve) {{\r\n        var finished = false;\r\n        var xhrs = [];\r\n        var url = 'https://eopp.epd-portal.ru/reservations-api/v1/Reschedule';\r\n        var t1, t2, tTimeout;\r\n        var pendingRequests = 3; // Общее количество запланированных запросов в каскаде\r\n        \r\n        function processResponse(xhr) {{\r\n            if (finished) return;\r\n\r\n            // СПЕЦИАЛЬНАЯ ЛОГИКА 429: Игнорируем, если есть хоть один другой ожидающий запрос\r\n            // ИЛИ есть еще запланированные запросы, которые еще не отправлены\r\n            if (xhr.status == 429) {{\r\n                var hasPending = xhrs.some(function(x) {{ \r\n                    return x !== xhr && x.readyState < 4; \r\n                }});\r\n                if (hasPending || pendingRequests > xhrs.length) {{\r\n                    return; \r\n                }}\r\n            }}\r\n\r\n            // СПЕЦИАЛЬНАЯ ЛОГИКА ДЛЯ СЕРВЕРНЫХ ОШИБОК (502, 503, 504)\r\n            // Игнорируем, если есть другие ожидающие запросы \r\n            // ИЛИ есть еще запланированные запросы, которые еще не отправлены\r\n            if (xhr.status == 502 || xhr.status == 503 || xhr.status == 504) {{\r\n                var hasPending = xhrs.some(function(x) {{ \r\n                    return x !== xhr && x.readyState < 4; \r\n                }});\r\n                if (hasPending || pendingRequests > xhrs.length) {{\r\n                    return; // Игнорируем серверную ошибку, ждем ответа от других запросов\r\n                }}\r\n                // Если это последний запрос и он вернул 502/503/504 - завершаем с ошибкой\r\n            }}\r\n\r\n            // ПОЛНОЕ ИГНОРИРОВАНИЕ 422\r\n            if (xhr.status == 422) {{\r\n                return; \r\n            }}\r\n\r\n            finished = true;\r\n            clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);\r\n            xhrs.forEach(function(x) {{ if (x !== xhr) try {{ x.abort(); }} catch(e) {{}} }});\r\n            if (xhr.status >= 200 && xhr.status < 300) resolve(xhr.responseText);\r\n            else resolve('HTTP ' + xhr.status + ': ' + xhr.responseText);\r\n        }}\r\n\r\n        function makeRequest() {{\r\n            if (finished) return; \r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('POST', url, true); \r\n            xhr.setRequestHeader('Content-Type', 'application/json');\r\n             \r\n            xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');\r\n            xhr.setRequestHeader('Accept-Language', 'ru,en;q=0.9,en-GB;q=0.8,en-US;q=0.7');\r\n            \r\n            xhr.onload = function() {{ processResponse(xhr); }};\r\n            xhr.onerror = function() {{\r\n                // Проверяем также, есть ли еще запланированные запросы\r\n                if (xhrs.every(function(x) {{ return x.readyState === 4 && x.status === 0; }}) && pendingRequests === xhrs.length) {{ \r\n                    finished = true; \r\n                    clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);\r\n                    resolve('Error: Request failed'); \r\n                }}\r\n            }};\r\n            xhr.onabort = function() {{}}; \r\n            xhrs.push(xhr);\r\n            try {{ xhr.send('{escapedJson}'); }} catch (e) {{}}\r\n        }}\r\n\r\n        makeRequest();\r\n        t1 = setTimeout(makeRequest, 1300);\r\n        t2 = setTimeout(makeRequest, 3500);\r\n\r\n        tTimeout = setTimeout(function() {{\r\n            if (!finished) {{ \r\n                finished = true; \r\n                clearTimeout(t1); clearTimeout(t2);\r\n                resolve('Timeout'); \r\n            }}\r\n        }}, 15000);\r\n    }});\r\n}})();\r\n";
    try
    {
      string str = Form1.EvalJS(script)?.ToString() ?? "Error";
      if (str == "Timeout")
        Form1.FastLogger.Log("Перенос неудача: Таймаут 15 сек (все запросы зависли или вернули 422). Может быть секретка!!!!!");
      else if (str.Contains("HTTP 502") || str.Contains("HTTP 503") || str.Contains("HTTP 504"))
        Form1.FastLogger.Log("Перенос неудача: Серверная ошибка - " + str);
      return str;
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("Error: " + ex.Message);
      return "ERROR: " + ex.Message;
    }
  }

  public static bool ExecuteEditSteps(
    string reservationId,
    string facilityId,
    string email,
    string phone,
    string vehicleId,
    string regNumber,
    string vehicleType,
    string subType,
    string model,
    string brand,
    string isRF,
    string status,
    string scanDocName,
    string scanDocPath,
    string scanDocSize,
    string scanDocCreatedAt,
    string typeOfTransportation,
    string loadCapacity,
    string lastName,
    string firstName,
    string middleName,
    string license,
    string countryId,
    string arrivalDatePlan,
    int intervalIndex,
    int transportType,
    int modeType,
    bool isTso,
    string encryptedTso,
    string captchaToken,
    string timeslot,
    string licenseDateEnd,
    string SubTypeId,
    string VehicleTypeId)
  {
    try
    {
      if (Form1.SubmitDraft(reservationId, countryId, facilityId, arrivalDatePlan, timeslot, intervalIndex, transportType, modeType, isTso, encryptedTso, captchaToken) == "True")
        return true;
    }
    catch
    {
      return false;
    }
    return false;
  }

  public static string ExecuteEditRequestStepOne(string reservationId, string email, string phone)
  {
    string script = $"\r\n    (function() {{\r\n        try {{\r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('POST', 'https://eopp.epd-portal.ru/reservations-api/v1/ReservationStepOne/UpdateDraftStepOne', false);\r\n            xhr.setRequestHeader('Content-Type', 'application/json');\r\n            xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');\r\n            xhr.setRequestHeader('Accept-Language', 'ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7');\r\n            \r\n            var data = JSON.stringify({{\r\n                'reservationId': '{reservationId.Replace("'", "\\'").Replace("\\", "\\\\")}',\r\n                'email': '{email.Replace("'", "\\'").Replace("\\", "\\\\")}',\r\n                'phone': '{phone.Replace("'", "\\'").Replace("\\", "\\\\")}'\r\n            }});\r\n            \r\n            xhr.send(data);\r\n            \r\n            if (xhr.status >= 200 && xhr.status < 300) return xhr.responseText;\r\n            return 'Error: ' + xhr.status;\r\n        }} catch (e) {{\r\n            return 'Error: ' + e.message;\r\n        }}\r\n    }})();\r\n    ";
    try
    {
      return Form1.EvalJS(script)?.ToString()?.Contains("IsSuccess: True").ToString() ?? "Error";
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("Error executing script: " + ex.Message);
      return "Error";
    }
  }

  public static string ExecuteEditRequestStepTwo(
    string reservationId,
    string vehicleId,
    string regNumber,
    string VehicleTypeId,
    string SubTypeId,
    string model,
    string brand,
    string isRF,
    string status,
    string scanDocName,
    string scanDocPath,
    string scanDocSize,
    string scanDocCreatedAt,
    string typeOfTransportation,
    string loadCapacity)
  {
    string str = "https://eopp.epd-portal.ru/reservations-api/v1/UpdateDraftStepTwo";
    string script = $"\r\n    (function() {{\r\n        try {{\r\n            var formData = new FormData();\r\n            formData.append('reservationId', '{Safe(reservationId)}');\r\n            formData.append('vehicles[0].id', '{Safe(vehicleId)}');\r\n            formData.append('vehicles[0].regNumber', '{Safe(regNumber)}');\r\n            formData.append('vehicles[0].vehicleType', '{Safe(VehicleTypeId)}');\r\n            formData.append('vehicles[0].subType', '{Safe(SubTypeId)}');\r\n            formData.append('vehicles[0].model', '{Safe(model)}');\r\n            formData.append('vehicles[0].brand', '{Safe(brand)}');\r\n            formData.append('vehicles[0].isRF', '{isRF.ToLower()}');\r\n            formData.append('vehicles[0].status', '{Safe(status)}');\r\n            formData.append('vehicles[0].scanDoc[0].name', '{Safe(scanDocName)}');\r\n            formData.append('vehicles[0].scanDoc[0].path', '{Safe(scanDocPath)}');\r\n            formData.append('vehicles[0].scanDoc[0].size', '{Safe(scanDocSize)}');\r\n            formData.append('vehicles[0].scanDoc[0].createdAt', '{Safe(scanDocCreatedAt)}');\r\n            formData.append('typeOfTransportation', '{Safe(typeOfTransportation)}');\r\n            formData.append('loadCapacity', '{Safe(loadCapacity)}');\r\n            \r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('POST', '{str}', false); // синхронный\r\n            xhr.send(formData);\r\n            \r\n            if (xhr.status >= 200 && xhr.status < 300) return xhr.responseText;\r\n            return 'Error: ' + xhr.status;\r\n        }} catch (e) {{\r\n            return 'Error: ' + e.message;\r\n        }}\r\n    }})();\r\n    ";
    try
    {
      return Form1.EvalJS(script)?.ToString()?.Contains("IsSuccess: True").ToString() ?? "false";
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("Error executing script: " + ex.Message);
      return "false";
    }

    static string Safe(string s)
    {
      return s?.Replace("'", "\\'").Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\r", "\\r") ?? "";
    }
  }

  public static string ExecuteEditRequestStepThree(
    string reservationId,
    string lastName,
    string firstName,
    string middleName,
    string license,
    string licenseDateEnd)
  {
    string script = $"\r\n    (function() {{\r\n        try {{\r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('POST', 'https://eopp.epd-portal.ru/reservations-api/v1/UpdateDraftStepThree', false);\r\n            xhr.setRequestHeader('Content-Type', 'application/json');\r\n            // \uD83D\uDD25 Отправляем как строку, а не как объект\r\n            xhr.send('{JsonConvert.SerializeObject((object) new
    {
      reservationId = reservationId,
      driver = new
      {
        lastName = lastName,
        firstName = firstName,
        middleName = middleName,
        license = license,
        licenseDateEnd = (string) null
      }
    }).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r")}');\r\n            \r\n            if (xhr.status >= 200 && xhr.status < 300) return xhr.responseText;\r\n            return 'Error: ' + xhr.status;\r\n        }} catch (e) {{\r\n            return 'Error: ' + e.message;\r\n        }}\r\n    }})();\r\n    ";
    try
    {
      return Form1.EvalJS(script)?.ToString()?.Contains("isSuccess\":true").ToString() ?? "Error";
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("Error executing script: " + ex.Message);
      return "Error";
    }
  }

  public static string ExecuteEditRequestStepFour(
    string reservationId,
    string countryId,
    string facilityId)
  {
    string script = $"\r\n    (function() {{\r\n        try {{\r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('POST', 'https://eopp.epd-portal.ru/reservations-api/v1/UpdateDraftStepFour', false);\r\n            xhr.setRequestHeader('Content-Type', 'application/json');\r\n            xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');\r\n            xhr.setRequestHeader('Accept-Language', 'ru,en;q=0.9,en-GB;q=0.8,en-US;q=0.7');\r\n            \r\n            var data = JSON.stringify({{\r\n                'reservationId': '{reservationId.Replace("'", "\\'").Replace("\\", "\\\\")}',\r\n                'countryId': '{countryId.Replace("'", "\\'").Replace("\\", "\\\\")}',\r\n                'facilityId': '{facilityId.Replace("'", "\\'").Replace("\\", "\\\\")}'\r\n            }});\r\n            \r\n            xhr.send(data);\r\n            \r\n            if (xhr.status >= 200 && xhr.status < 300) return xhr.responseText;\r\n            return 'Error: ' + xhr.status;\r\n        }} catch (e) {{\r\n            return 'Error: ' + e.message;\r\n        }}\r\n    }})();\r\n    ";
    try
    {
      return Form1.EvalJS(script)?.ToString()?.Contains("IsSuccess: True").ToString() ?? "Error";
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("Error executing script: " + ex.Message);
      return "Error";
    }
  }

  public static void ExecuteEditRequestCheckDecline()
  {
    string script = $"\r\n    (function() {{\r\n        try {{\r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('GET', 'https://eopp.epd-portal.ru/reservations-api/v1/CheckDeclineCreateReservation', false); // синхронный\r\n            xhr.send();\r\n            return xhr.status >= 200 && xhr.status < 300 ? xhr.responseText : 'Error: ' + xhr.status;\r\n        }} catch (e) {{\r\n            return 'Error: ' + e.message;\r\n        }}\r\n    }})();\r\n    ";
    try
    {
      Form1.EvalJS(script);
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("Ошибка при отправке GET запроса: " + ex.Message);
    }
  }

  

  private static bool TryParsePortalSlot(string rawSlot, out DateTime slot)
  {
    slot = new DateTime();
    if (string.IsNullOrWhiteSpace(rawSlot))
      return false;
    string s = rawSlot.Trim();
    int num;
    if (s.Length <= 10)
      num = -1;
    else
      num = s.IndexOfAny(new char[3]{ 'Z', 'z', '+' }, 10);
    int length = num;
    if (length > 0)
      s = s.Substring(0, length);
    return DateTime.TryParse(s, (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.None, out slot);
  }

  private static bool CarSlotIsInsideRequestedWindow()
  {
    Form1.DatePicker_Custom customDatePicker = Form1.customDatePicker;
    DateTime slot;
    if (customDatePicker == null || customDatePicker.pickerCount <= 0 || !Form1.TryParsePortalSlot(Form1.needData[Form1.now_car_index].ArrivalDatePlan, out slot))
      return false;
    for (int index = 0; index < customDatePicker.pickerCount; ++index)
    {
      DateTime dateTime1 = customDatePicker.dateTimePicker[index].Value;
      DateTime dateTime2 = customDatePicker.dateTimePicker_last[index].Value;
      if (slot.ToString("yyyy-MM-dd") == dateTime1.ToString("yyyy-MM-dd") && slot >= dateTime1 && slot <= dateTime2)
        return true;
    }
    return false;
  }

  private static bool SkipCarIfSlotAlreadyInWindow()
  {
    if (!Form1.CarSlotIsInsideRequestedWindow())
      return false;
    int num = Math.Min(Form1.carsCount, Form1.needData.Length) - 1;
    if (Form1.now_car_index >= num)
    {
      Program.RuntimeLog("INFO", "Registration", "Skip", $"Car {Form1.now_car_index + 1} of {Form1.carsCount} already holds a slot inside the requested window; nothing left to do, bot stops.");
      Form1.Work = false;
      Form1.check_time = false;
      Form1.now_car_index = 0;
      Form1.carListCompleted = true;
    }
    else
    {
      Program.RuntimeLog("INFO", "Registration", "Skip", $"Car {Form1.now_car_index + 1} of {Form1.carsCount} already holds a slot inside the requested window; switching to car {Form1.now_car_index + 2} of {Form1.carsCount}.");
      ++Form1.now_car_index;
    }
    return true;
  }

  internal static string GetWantSlots(DateTime wantDate, byte mode = 0)
  {
    string wantSlots = "";
    Form1.DatePicker_Custom customDatePicker = Form1.customDatePicker;
    if (customDatePicker != null)
    {
      int pickerCount = customDatePicker.pickerCount;
    }
    switch (mode)
    {
      case 0:
        string[] strArray1 = new string[5]
        {
          wantDate.Year.ToString(),
          "-",
          null,
          null,
          null
        };
        int num1 = wantDate.Month;
        string str1;
        if (num1.ToString().Length != 2)
        {
          num1 = wantDate.Month;
          str1 = "0" + num1.ToString();
        }
        else
        {
          num1 = wantDate.Month;
          str1 = num1.ToString();
        }
        strArray1[2] = str1;
        strArray1[3] = "-";
        num1 = wantDate.Day;
        string str2;
        if (num1.ToString().Length != 2)
        {
          num1 = wantDate.Day;
          str2 = "0" + num1.ToString();
        }
        else
        {
          num1 = wantDate.Day;
          str2 = num1.ToString();
        }
        strArray1[4] = str2;
        wantSlots = string.Concat(strArray1);
        break;
      case 1:
        string[] strArray2 = new string[10];
        int num2;
        string str3;
        if (wantDate.Day.ToString().Length != 2)
        {
          num2 = wantDate.Day;
          str3 = "0" + num2.ToString();
        }
        else
          str3 = wantDate.Day.ToString();
        strArray2[0] = str3;
        strArray2[1] = ".";
        num2 = wantDate.Month;
        string str4;
        if (num2.ToString().Length != 2)
        {
          num2 = wantDate.Month;
          str4 = "0" + num2.ToString();
        }
        else
        {
          num2 = wantDate.Month;
          str4 = num2.ToString();
        }
        strArray2[2] = str4;
        strArray2[3] = ".";
        num2 = wantDate.Year;
        strArray2[4] = num2.ToString();
        strArray2[5] = ", ";
        num2 = wantDate.Hour;
        string str5;
        if (num2.ToString().Length != 2)
        {
          num2 = wantDate.Hour;
          str5 = "0" + num2.ToString();
        }
        else
        {
          num2 = wantDate.Hour;
          str5 = num2.ToString();
        }
        strArray2[6] = str5;
        strArray2[7] = ":00 - ";
        num2 = wantDate.Hour;
        num2 = Convert.ToInt32(num2.ToString()) + 1;
        string str6;
        if (num2.ToString().Length != 2)
        {
          num2 = wantDate.Hour;
          num2 = Convert.ToInt32(num2.ToString()) + 1;
          str6 = "0" + num2.ToString();
        }
        else
        {
          num2 = wantDate.Hour;
          num2 = Convert.ToInt32(num2.ToString()) + 1;
          str6 = num2.ToString();
        }
        strArray2[8] = str6;
        strArray2[9] = ":00";
        wantSlots = string.Concat(strArray2);
        break;
      case 2:
        wantSlots = (wantDate.Hour + 1).ToString();
        break;
      case 3:
        string[] strArray3 = new string[8];
        strArray3[0] = wantDate.Year.ToString();
        strArray3[1] = "-";
        int num3 = wantDate.Month;
        string str7;
        if (num3.ToString().Length != 2)
        {
          num3 = wantDate.Month;
          str7 = "0" + num3.ToString();
        }
        else
        {
          num3 = wantDate.Month;
          str7 = num3.ToString();
        }
        strArray3[2] = str7;
        strArray3[3] = "-";
        num3 = wantDate.Day;
        string str8;
        if (num3.ToString().Length != 2)
        {
          num3 = wantDate.Day;
          str8 = "0" + num3.ToString();
        }
        else
        {
          num3 = wantDate.Day;
          str8 = num3.ToString();
        }
        strArray3[4] = str8;
        strArray3[5] = "T";
        num3 = wantDate.Hour;
        string str9;
        if (num3.ToString().Length != 2)
        {
          num3 = wantDate.Hour;
          str9 = "0" + num3.ToString();
        }
        else
        {
          num3 = wantDate.Hour;
          str9 = num3.ToString();
        }
        strArray3[6] = str9;
        strArray3[7] = ":00:00.000Z";
        wantSlots = string.Concat(strArray3);
        break;
    }
    return wantSlots;
  }

  public static string Alg_cap_New(DateTime timeslot)
  {
    Form1.FastLogger.Log($"[START] Alg_cap_New (AI Mode) вызван. Timeslot: {timeslot}");
    
    if (string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].ReservationId) || string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].FacilityId))
      return "first if";

    Form1.alg_act = true;
    string wantSlots = Form1.GetWantSlots(timeslot, (byte) 3);
    string str1 = "";

    while (Form1.Work)
    {
      Form1.FastLogger.Log("Запрос капчи с сервера...");
      Thread.Sleep(100);
      
      str1 = Form1.SimulateCaptcha(Form1.needData[Form1.now_car_index].FacilityId, wantSlots, Form1.needData[Form1.now_car_index].ReservationId, Form1.needData[Form1.now_car_index].EncryptedTso);
      
      if (str1 == "403" || str1 == "406") return "forbidden";
      if (str1 == "400") return "noslots";
      
      if (str1 == "429") 
      { 
          Form1.FastLogger.Log("Сервер вернул 429 на запрос капчи. Ждем и выходим.");
          Thread.Sleep(1000); 
          return "repeat"; 
      }
      
      if (str1 == "error" || str1 == "Timeout" || string.IsNullOrEmpty(str1)) return "error";
      if (str1.TrimStart().StartsWith("<") || str1.Contains("<html")) return "forbidden";

      string currentJson = str1;
      
      // === ПРОВЕРКА НА КАПЧУ-ПАЗЛ (СЛАЙДЕР) ===
      // Если в JSON есть поле tiles, значит это пазл
      if (currentJson.Contains("\"tiles\""))
      {
          Program.RuntimeLog("INFO", "Captcha", "Slider", "Обнаружена капча-пазл (слайдер). Решаем в C#...");
          
          string resultToken = SolveSliderPuzzleFromJson(currentJson, timeslot);
          if (resultToken != "error")
          {
              Form1.FastLogger.Log($"[SUCCESS] Капча-пазл пройдена! Токен: {resultToken}");
              return resultToken;
          }
          
          Form1.FastLogger.Log("Капча-пазл не пройдена, пробуем заново...");
          Thread.Sleep(1000);
          continue;
      }
      // ==========================================

      // Если дошли сюда, значит это СТАРАЯ капча с иконками
      string finalSuccessToken = "";
      bool stepFailed = false;
      List<(int X, int Y)> clickedCoords = new List<(int X, int Y)>();

      for (int step = 1; step <= 5; step++)
      {
          Form1.FastLogger.Log($"[Шаг {step}/5] Парсинг картинок...");
          
          Bitmap[] images = Form1.GetCapthaImages(currentJson);
          
          if (images == null || images.Length < 2)
          {
              Form1.FastLogger.Log("[FAIL] Нейросеть не нашла картинку на шаге " + step);
              stepFailed = true; 
              break;
          }

          string token = "";
          try { token = JObject.Parse(currentJson)["token"]?.ToString() ?? ""; } 
          catch { stepFailed = true; break; }

          Bitmap bgImage = images[0];
          Bitmap iconImage = images[1];

          Bitmap fakeStrip = new Bitmap(iconImage.Width * 5 + 4, iconImage.Height);
          using (Graphics g = Graphics.FromImage(fakeStrip))
          {
              g.Clear(Color.White);
              for (int i = 0; i < 5; i++) g.DrawImage(iconImage, i * iconImage.Width, 0);
          }

          IconSearchResult result = IconLocatorEngine.LocateIcons(bgImage, fakeStrip);
          bgImage.Dispose(); iconImage.Dispose(); fakeStrip.Dispose();

          if (result == null || result.IconPositions.Count == 0 || !result.IconFound[0])
          {
              Form1.FastLogger.Log("[FAIL] Нейросеть не нашла иконку на фоне.");
              stepFailed = true; break;
          }

          int x = (int)Math.Round(result.IconPositions[0].X);
          int y = (int)Math.Round(result.IconPositions[0].Y);
          
          bool isDuplicate = false;
          foreach (var pt in clickedCoords)
          {
              if (Math.Abs(pt.X - x) < 15 && Math.Abs(pt.Y - y) < 15) { isDuplicate = true; break; }
          }
          
          if (isDuplicate)
          {
              Form1.FastLogger.Log($"[FAIL] Нейросеть указала на уже кликнутую иконку. Прерываем капчу.");
              stepFailed = true; 
              break; 
          }
          
          clickedCoords.Add((x, y));
          Form1.FastLogger.Log($"[Шаг {step}/5] Отправка: X={x}, Y={y}");
          
          List<(int X, int Y)> coords = new List<(int X, int Y)> { (x, y) };
          string validateResp = Form1.ValidateCaptchaV1(token, coords, Form1.needData[Form1.now_car_index].FacilityId, Form1.needData[Form1.now_car_index].ReservationId, wantSlots, Form1.needData[Form1.now_car_index].EncryptedTso);
          
          Thread.Sleep(100);

          if (validateResp == null) { stepFailed = true; break; }

          if (validateResp.Contains("429"))
          {
              Form1.FastLogger.Log("Сервер вернул 429. Выходим, чтобы не банили.");
              stepFailed = true; 
              break;
          }

          if (validateResp.Contains("\"isValid\":true"))
          {
              if (validateResp.Contains("\"nextIconBase64\":\"") && !validateResp.Contains("\"nextIconBase64\":null"))
              {
                  Form1.FastLogger.Log($"[Шаг {step}/5] Верный ответ! Сервер вернул следующую иконку.");
                  string nextIcon = Form1.ExtractWordBetweenRegex(validateResp, "\"nextIconBase64\":\"", "\"");
                  
                  JObject jobj = JObject.Parse(currentJson);
                  JObject front = (JObject)jobj["front"];
                  front["currentIconBase64"] = nextIcon;
                  currentJson = jobj.ToString();
              }
              else 
              {
                  try 
                  {
                      JObject respObj = JObject.Parse(validateResp);
                      finalSuccessToken = respObj["successToken"]?.ToString();
                  }
                  catch { }

                  Form1.FastLogger.Log($"[SUCCESS] Капча пройдена! Токен: {finalSuccessToken}");
                  break; 
              }
          }
          else
          {
              Form1.FastLogger.Log($"[FAIL] Шаг {step}/5 не пройден. Ответ: {validateResp}");
              stepFailed = true;
              break;
          }
      }

      if (stepFailed)
      {
          Form1.FastLogger.Log("Капча не пройдена, пробуем заново...");
          Thread.Sleep(500); 
          continue; 
      }

      if (!string.IsNullOrEmpty(finalSuccessToken))
      {
          Form1.sc_token_save = finalSuccessToken;
          return finalSuccessToken;
      }
      else
      {
          Thread.Sleep(500);
      }
    }
    return "error";
  }

  private static Bitmap Base64ToBitmap(string base64)
  {
    try
    {
      int num = base64.IndexOf(',');
      if (num >= 0) base64 = base64.Substring(num + 1);
      using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(base64)))
      {
        return new Bitmap(ms);
      }
    }
    catch { return null; }
  }
  
  public static string SolveSliderPuzzleFromJson(string json, DateTime timeslot)
  {
    try
    {
      JObject root = JObject.Parse(json);
      JObject front = (JObject)(root["front"] ?? root["puzzle"]);
      if (front == null) return "error";

      JArray tiles = (JArray)front["tiles"];
      JArray variants = (JArray)front["variantsCapture"];
      string token = root["token"]?.ToString();

      if (tiles == null || variants == null || string.IsNullOrEmpty(token)) return "error";

      Dictionary<string, Bitmap> tileImages = new Dictionary<string, Bitmap>();
      foreach (JToken tile in tiles)
      {
          string tileId = tile["tileId"]?.ToString();
          string imgData = tile["imageData"]?.ToString();
          if (tileId != null && imgData != null)
          {
              tileImages[tileId] = Base64ToBitmap(imgData);
          }
      }

      if (tileImages.Count == 0) return "error";

      int bestVariant = 0;
      double minScore = double.MaxValue;
      int tileW = tileImages.Values.First().Width;
      int tileH = tileImages.Values.First().Height;

      for (int i = 0; i < variants.Count; i++)
      {
          JArray variant = (JArray)variants[i];
          if (variant.Count != 9) continue;

          Bitmap combined = new Bitmap(tileW * 3, tileH * 3);
          using (Graphics g = Graphics.FromImage(combined))
          {
              for (int j = 0; j < 9; j++)
              {
                  string tileId = variant[j].ToString();
                  if (tileImages.ContainsKey(tileId))
                  {
                      int x = (j % 3) * tileW;
                      int y = (j / 3) * tileH;
                      g.DrawImage(tileImages[tileId], x, y, tileW, tileH);
                  }
              }
          }

          double score = CalculateSeamScore(combined);
          if (score < minScore)
          {
              minScore = score;
              bestVariant = i;
          }
          combined.Dispose();
      }

      Program.RuntimeLog("INFO", "Captcha", "Puzzle", $"Лучшая позиция: {bestVariant} (score={minScore:F2})");

      string wantSlots = Form1.GetWantSlots(timeslot, (byte)3);
      
      // ИЗВЛЕКАЕМ МАССИВ GUID'ОВ ИЗ ПРАВИЛЬНОГО ВАРИАНТА
      JArray correctVariant = (JArray)variants[bestVariant];
      string[] answerArray = correctVariant.Select(x => x.ToString()).ToArray();

      // Формируем правильный payload
      var payload = new
      {
          captchaToken = token,
          answer = answerArray, // <--- ПЕРЕДАЕМ МАССИВ СТРОК, А НЕ ИНДЕКС
          payload = new
          {
              reservationId = Form1.needData[Form1.now_car_index].ReservationId,
              facilityId = Form1.needData[Form1.now_car_index].FacilityId,
              timeSlotData = wantSlots,
              encryptedTso = Form1.needData[Form1.now_car_index].EncryptedTso
          }
      };

      string escapedJson = JsonConvert.SerializeObject(payload)
          .Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r");

      string script = $@"
      (function() {{
          try {{
              var xhr = new XMLHttpRequest();
              xhr.open('POST', 'https://eopp.epd-portal.ru/reservations-api/v1/captcha-validate', false);
              xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');
              xhr.setRequestHeader('Content-Type', 'application/json');
              xhr.setRequestHeader('Facilitymode', 'false');
              xhr.setRequestHeader('User-Local-Time', new Date().toISOString());
              xhr.send('{escapedJson}');
              
              if (xhr.status >= 200 && xhr.status < 300) return xhr.responseText;
              return 'HTTP ' + xhr.status + ': ' + xhr.responseText;
          }} catch (e) {{
              return 'error: ' + e.message;
          }}
      }})();";

      string resp = EvalJS(script)?.ToString() ?? "";
      if (resp.Contains("\"isValid\":true") || resp.Contains("\"successToken\""))
      {
          string successToken = ExtractWordBetweenRegex(resp, "\"successToken\":\"", "\"");
          if (!string.IsNullOrEmpty(successToken))
          {
              Form1.sc_token_save = successToken;
              return successToken;
          }
      }
      
      Program.RuntimeLog("WARN", "Captcha", "Puzzle", "Ответ сервера: " + resp);
      return "error";
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("ERROR", "Captcha", "Puzzle", ex.Message);
      return "error";
    }
  }
    
  public static void Alg_cap(DateTime timeslot)
  {
    if (Form1.needData[Form1.now_car_index].ReservationId != "" && Form1.needData[Form1.now_car_index].FacilityId != "" && Form1.needData[Form1.now_car_index].TransportType != 0)
    {
      Program.RuntimeLog("INFO", "Captcha", "Solve", "CAPTCHA solve operation started.");
      Form1.alg_act = true;
      string wantSlots = Form1.GetWantSlots(timeslot, (byte) 3);
      string str = "";
      while (Form1.Work)
      {
        str = Form1.SimulateCaptcha(Form1.needData[Form1.now_car_index].FacilityId, wantSlots, Form1.needData[Form1.now_car_index].ReservationId);
        if (!(str != "429") || !(str != "403"))
          Thread.Sleep(new Random().Next(1000, 1200));
        else
          break;
      }
      try
      {
        Bitmap[] capthaImages = Form1.GetCapthaImages(str);
        string wordBetweenRegex = Form1.ExtractWordBetweenRegex(str, "\"token\":\"", "\"}");
        System.Console.WriteLine("Начал решать капчу ");
        (int[], string[]) iconsTaskNamec = Form1.GetIconsTaskNamec(new Bitmap((Image) capthaImages[1]));
        System.Console.WriteLine("Иконки да");
        List<System.Drawing.Point> positionBeforIi = Form1.GetPositionBeforII(new Bitmap((Image) capthaImages[0]), new Bitmap((Image) capthaImages[1]), iconsTaskNamec.Item1, iconsTaskNamec.Item2);
        System.Console.WriteLine("Закончил " + positionBeforIi.Count.ToString());
        if (positionBeforIi.Count == 5)
        {
          List<(int, int)> valueTupleList = new List<(int, int)>();
          System.Drawing.Point point = positionBeforIi[0];
          int x1 = point.X;
          point = positionBeforIi[0];
          int y1 = point.Y;
          valueTupleList.Add((x1, y1));
          point = positionBeforIi[1];
          int x2 = point.X;
          point = positionBeforIi[1];
          int y2 = point.Y;
          valueTupleList.Add((x2, y2));
          point = positionBeforIi[2];
          int x3 = point.X;
          point = positionBeforIi[2];
          int y3 = point.Y;
          valueTupleList.Add((x3, y3));
          point = positionBeforIi[3];
          int x4 = point.X;
          point = positionBeforIi[3];
          int y4 = point.Y;
          valueTupleList.Add((x4, y4));
          point = positionBeforIi[4];
          int x5 = point.X;
          point = positionBeforIi[4];
          int y5 = point.Y;
          valueTupleList.Add((x5, y5));
          List<(int, int)> iconCoordinates = valueTupleList;
          string input = Form1.ValidateCaptchaV1(wordBetweenRegex, iconCoordinates, Form1.needData[Form1.now_car_index].FacilityId, Form1.needData[Form1.now_car_index].ReservationId, wantSlots, Form1.needData[Form1.now_car_index].EncryptedTso);
          System.Console.WriteLine("Ответ сервера: " + input);
          if (input.Contains("{\"isValid\":true,"))
          {
            Form1.sc_token_save = Form1.ExtractWordBetweenRegex(input, "\"successToken\":\"", "\"}");
          }
          else
          {
            Program.RuntimeLog("WARN", "Captcha", "Validate", "CAPTCHA validation failed.");
            Form1.Alg_cap(timeslot);
            System.Console.WriteLine("Не верная капча: ");
          }
        }
        else
        {
          Program.RuntimeLog("WARN", "Captcha", "Validate", "CAPTCHA result was rejected.");
          Form1.Alg_cap(timeslot);
          System.Console.WriteLine("Не верная капча: ");
        }
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("ERROR", "Captcha", "Solve", "CAPTCHA solve operation failed.", ex);
      }
      Form1.MemoryManagement.FlushMemory();
      Form1.alg_act = false;
    }
    else
      Program.RuntimeLog("WARN", "Captcha", "Solve", "CAPTCHA solve input was incomplete; details omitted.");
  }

  public static void Alg_set(DateTime wantTime, int index_cust)
  {
    new Stopwatch().Start();
    if (!string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].ReservationId) && !string.IsNullOrEmpty(Form1.needData[Form1.now_car_index].FacilityId) && Form1.needData[Form1.now_car_index].TransportType != 0 && Form1.sc_token_save.Length > 3)
    {
      Form1.alg_act = true;
      string facilityId = Form1.needData[Form1.now_car_index].FacilityId;
      int int32 = Convert.ToInt32(Form1.GetWantSlots(wantTime, (byte) 2));
      string reservationId = Form1.needData[Form1.now_car_index].ReservationId;
      
      string wantSlots1 = Form1.GetWantSlots(wantTime, (byte) 1); // dd.MM.yyyy, HH:00 - HH:00 (для красивого лога)
      string wantSlots2 = Form1.GetWantSlots(wantTime);           // yyyy-MM-dd (для внутренних нужд)
      
      // === НОВАЯ ПЕРЕМЕННАЯ: ПОЛНЫЙ ФОРМАТ ВРЕМЕНИ ===
      string wantSlots3 = Form1.GetWantSlots(wantTime, (byte) 3); // yyyy-MM-ddTHH:00:00.000Z (то, что ждет сервер!)
      // ================================================
      
      int transportType = Form1.needData[Form1.now_car_index].TransportType;
      string encryptedTso = Form1.needData[Form1.now_car_index].EncryptedTso;
      
      if ((double) Form1.waitAfterValidate > 1.0 && !Form1.sratNaSlot) 
        Thread.Sleep((int) Form1.waitAfterValidate);
        
      Form1.FastLogger.Log($"Ожидал перед отправкой на регу/перенос {(int) Form1.waitAfterValidate}, отправил запрос");
      if (!Form1.needData[Form1.now_car_index].isCreateReservation)
      {
        try
        {
          string response = Form1.ExecuteRescheduleRequest(Form1.sc_token_save, facilityId, int32, reservationId, wantSlots1, wantSlots2, encryptedTso, transportType);
          if (Form1.IsSuccessfulApiResponse(response))
          {
            Program.RuntimeLog("INFO", "Registration", "Transfer", $"Transfer confirmed by API response; car {Form1.now_car_index + 1} of {Form1.carsCount}.");
            Form1.FastLogger.Log($" ПЕРЕНОС Удачный : Слот {wantSlots1} -> {response}\n---------\n");
            Form1.needData[Form1.now_car_index].ArrivalDatePlan = Form1.GetWantSlots(wantTime, (byte) 3);
            int num = Math.Min(Form1.carsCount, Form1.needData.Length) - 1;
            if (Form1.now_car_index >= num)
            {
              Program.RuntimeLog("WARN", "Registration", "Transfer", $"Last car in the list is done ({Form1.carsCount} total); bot stops. Add more entries to cars.txt to keep going.");
              Form1.Work = false;
              Form1.check_time = false;
              Form1.now_car_index = 0;
              Form1.carListCompleted = true;
            }
            else
            {
              ++Form1.now_car_index;
              Program.RuntimeLog("INFO", "Registration", "Transfer", $"Switching to car {Form1.now_car_index + 1} of {Form1.carsCount}.");
            }
            Form1.off_back = true;
            Form1._index_cust = index_cust;
            Form1.PlayOptionalSound("reg", (Func<Stream>) (() => (Stream) Resources.reg));
          }
          else
          {
            Form1.FastLogger.Log($" Перенос Неудача : Слот {wantSlots1} -> {response}\n---------\n");
            if (response == "403" || response.Contains("HTTP 403:"))
            {
              Form1.status_work = "forbidden";
              Form1.Work = false;
              Form1.check_time = false;
              Form1.now_car_index = 0;
            }
            Form1._index_cust = index_cust;
          }
        }
        catch (Exception ex)
        {
          Program.RuntimeLog("ERROR", "Registration", "Transfer", "Transfer request failed; slot and response details omitted.", ex);
        }
      }
      else
      {
        try
        {
          bool flag = Form1.ExecuteEditSteps(
            Form1.needData[Form1.now_car_index].ReservationId, 
            Form1.needData[Form1.now_car_index].FacilityId, 
            Form1.needData[Form1.now_car_index].Email, 
            Form1.needData[Form1.now_car_index].Phone, 
            Form1.needData[Form1.now_car_index].VehicleId, 
            Form1.needData[Form1.now_car_index].RegNumber, 
            Form1.needData[Form1.now_car_index].VehicleType, 
            Form1.needData[Form1.now_car_index].SubType, 
            Form1.needData[Form1.now_car_index].Model, 
            Form1.needData[Form1.now_car_index].Brand, 
            Form1.needData[Form1.now_car_index].IsRF, 
            Form1.needData[Form1.now_car_index].Status, 
            Form1.needData[Form1.now_car_index].ScanDocName, 
            Form1.needData[Form1.now_car_index].ScanDocPath, 
            Form1.needData[Form1.now_car_index].ScanDocSize, 
            Form1.needData[Form1.now_car_index].ScanDocCreatedAt, 
            Form1.needData[Form1.now_car_index].TypeOfTransportation, 
            Form1.needData[Form1.now_car_index].LoadCapacity, 
            Form1.needData[Form1.now_car_index].LastName, 
            Form1.needData[Form1.now_car_index].FirstName, 
            Form1.needData[Form1.now_car_index].MiddleName, 
            Form1.needData[Form1.now_car_index].License, 
            Form1.needData[Form1.now_car_index].CountryId, 
            wantSlots2, // <--- ВОЗВРАЩАЕМ ТОЛЬКО ДАТУ (yyyy-MM-dd)
            int32, 
            Form1.needData[Form1.now_car_index].TransportType, 
            Form1.needData[Form1.now_car_index].ModeType, 
            Form1.needData[Form1.now_car_index].IsTso, 
            Form1.needData[Form1.now_car_index].EncryptedTso, 
            Form1.sc_token_save, 
            wantSlots1, // <--- ЗДЕСЬ ОСТАЕТСЯ ВРЕМЯ (dd.MM.yyyy, HH:00 - HH:00)
            Form1.needData[Form1.now_car_index].licenseDateEnd, 
            Form1.needData[Form1.now_car_index].SubTypeId, 
            Form1.needData[Form1.now_car_index].VehicleTypeId
          );
          if (flag)
          {
            Program.RuntimeLog("INFO", "Registration", "Submit", $"Registration confirmed; car {Form1.now_car_index + 1} of {Form1.carsCount}.");
            Form1.FastLogger.Log($" Рега УДАЧНАЯ : Слот {wantSlots1} -> {flag}\n---------\n");
            
            Form1.needData[Form1.now_car_index].ArrivalDatePlan = Form1.GetWantSlots(wantTime, (byte) 3);
            int num = Math.Min(Form1.carsCount, Form1.needData.Length) - 1;
            if (Form1.now_car_index >= num)
            {
              Program.RuntimeLog("WARN", "Registration", "Submit", $"Last car in the list is done ({Form1.carsCount} total); bot stops. Add more entries to cars.txt to keep going.");
              Form1.Work = false;
              Form1.check_time = false;
              Form1.now_car_index = 0;
              Form1.carListCompleted = true;
            }
            else
            {
              ++Form1.now_car_index;
              Program.RuntimeLog("INFO", "Registration", "Submit", $"Switching to car {Form1.now_car_index + 1} of {Form1.carsCount}.");
            }
            Form1.off_back = true;
            Form1._index_cust = index_cust;
            Form1.PlayOptionalSound("reg", (Func<Stream>) (() => (Stream) Resources.reg));
          }
          else
          {
            Form1.FastLogger.Log($" Рега Неудача : Слот {wantSlots1} -> {flag}\n---------\n");
            Form1._index_cust = index_cust;
          }
        }
        catch (Exception ex)
        {
          Program.RuntimeLog("ERROR", "Registration", "Submit", "Registration request failed; slot and response details omitted.", ex);
        }
      }
      Form1.MemoryManagement.FlushMemory();
      Form1.alg_act = false;
    }
    else
    {
      Form1.FastLogger.Log(" Рега пыталась, но данных нету\n");
      Program.RuntimeLog("WARN", "Registration", "Submit", "Registration was skipped because required local data is incomplete.");
    }
    Form1.sc_token_save = "";
  }
  
    public static string SubmitDraft(
    string reservationId,
    string countryId,
    string facilityId,
    string arrivalDatePlan,
    string timeslot,
    int intervalIndex,
    int transportType,
    int modeType,
    bool isTso,
    string encryptedTso,
    string captchaToken)
  {
    // Сервер ожидает обертку reservationModel
    string escapedJson = JsonConvert.SerializeObject((object) new
    {
      reservationModel = new 
      {
        reservationId = reservationId,
        countryId = countryId,
        facilityId = facilityId,
        arrivalDatePlan = arrivalDatePlan,
        timeslot = timeslot,
        intervalIndex = intervalIndex,
        transportType = transportType,
        modeType = modeType,
        isTso = isTso,
        encryptedTso = encryptedTso,
        captchaToken = captchaToken
      }
    }).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");

    if (Form1.SingleRequestMode)
    {
      Program.RuntimeLog("INFO", "Registration", "Submit", "Sending one draft submission request.");
      string str = Form1.ExecuteSingleJsonPost("https://eopp.epd-portal.ru/reservations-api/v1/SubmitDraft", escapedJson);
      bool flag = Form1.IsSuccessfulApiResponse(str);
      if (!flag && string.Equals(str, "403", StringComparison.OrdinalIgnoreCase))
      {
        Form1.status_work = "forbidden";
        Form1.Work = false;
        Form1.check_time = false;
        Form1.now_car_index = 0;
      }
      Program.RuntimeLog(flag ? "INFO" : "WARN", "Registration", "Submit", flag ? "Draft submission confirmed by API response." : "Draft submission was not confirmed by API response.");
      return flag.ToString();
    }

    string script = $@"
    (function() {{
        return new Promise(function(resolve) {{
            var finished = false;
            var xhrs = [];
            var url = 'https://eopp.epd-portal.ru/reservations-api/v1/SubmitDraft';
            var t1, t2, tTimeout;
            var pendingRequests = 3; 
            
            function processResponse(xhr) {{
                if (finished) return;

                if (xhr.status == 429) {{
                    var hasPending = xhrs.some(function(x) {{ return x !== xhr && x.readyState < 4; }});
                    if (hasPending || pendingRequests > xhrs.length) {{ return; }}
                }}

                if (xhr.status == 502 || xhr.status == 503 || xhr.status == 504) {{
                    var hasPending = xhrs.some(function(x) {{ return x !== xhr && x.readyState < 4; }});
                    if (hasPending || pendingRequests > xhrs.length) {{ return; }}
                }}

            

                finished = true;
                clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);
                xhrs.forEach(function(x) {{ if (x !== xhr) try {{ x.abort(); }} catch(e) {{}} }});
                if (xhr.status >= 200 && xhr.status < 300) resolve(xhr.responseText);
                else resolve('Error: ' + xhr.status + ': ' + xhr.responseText);
            }}

            function makeRequest() {{
                if (finished) return;
                var xhr = new XMLHttpRequest();
                xhr.open('POST', url, true);
                xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');
                xhr.setRequestHeader('Content-Type', 'application/json');
                xhr.setRequestHeader('Facilitymode', 'false');
                xhr.setRequestHeader('User-Local-Time', new Date().toISOString());
                
                xhr.onload = function() {{ processResponse(xhr); }};
                xhr.onerror = function() {{
                    if (xhrs.every(function(x) {{ return x.readyState === 4 && x.status === 0; }}) && pendingRequests === xhrs.length) {{ 
                        finished = true; 
                        clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);
                        resolve('error'); 
                    }}
                }};
                xhr.onabort = function() {{}};
                xhrs.push(xhr);
                try {{ xhr.send('{escapedJson}'); }} catch (e) {{}}
            }}

            makeRequest();
            t1 = setTimeout(makeRequest, 1300);
            t2 = setTimeout(makeRequest, 3500);

            tTimeout = setTimeout(function() {{
                if (!finished) {{ 
                    finished = true; 
                    clearTimeout(t1); clearTimeout(t2);
                    resolve('Timeout'); 
                }}
            }}, 15000);
        }});
    }})();
    ";

    Program.RuntimeLog("INFO", "Registration", "Submit", "Sending the draft submission cascade (up to three requests).");

    for (int attempt = 1; attempt <= 3; attempt++)
    {
        try
        {
          object obj = Form1.EvalJS(script);
          if (obj != null)
          {
            string str1 = obj.ToString();
            if (str1 == "Timeout")
            {
              Program.RuntimeLog("WARN", "Registration", "Submit", "Draft submission timed out after 15s; no request completed.");
              Form1.FastLogger.Log("Рега неудача: Таймаут 15 сек (все запросы зависли или вернули 422). Может быть секретка!!!!!");
              return "Timeout";
            }

            if (str1.Contains("ServiceBusy") || str1.Contains("49002"))
            {
                Program.RuntimeLog("WARN", "Registration", "Submit", $"Сервер занят (ServiceBusy). Попытка {attempt}/3. Ждем 1.5 сек...");
                Thread.Sleep(1500);
                continue;
            }

            string str2 = str1.Contains("IsSuccess: True").ToString();
            Program.RuntimeLog(str2 == "True" ? "INFO" : "WARN", "Registration", "Submit", str2 == "True" ? "Draft submission confirmed by API response." : "Draft submission was not confirmed by API response.");
            
            if (str2 == "False")
            {
              if (str1.Contains("HTTP 403:") || str1.Contains("Error: 403:"))
              {
                Form1.FastLogger.Log($" Рега неудача ФОРБИДЕН : {str1}\n");
                Form1.status_work = "forbidden";
                Form1.Work = false;
                Form1.check_time = false;
                Form1.now_car_index = 0;
              }
              else if (str1.Contains("Error: 502:") || str1.Contains("Error: 503:") || str1.Contains("Error: 504:"))
                Form1.FastLogger.Log($" Рега неудача (серверная ошибка) : {str1}\n");
              else
                Form1.FastLogger.Log(" Рега неудача : " + str1);
            }
            
            return str2; 
          }
          
          Program.RuntimeLog("ERROR", "Registration", "Submit", "Draft submission returned no response.");
          Form1.FastLogger.Log("Submit draft ERROR");
          return "Error";
        }
        catch (Exception ex)
        {
          Program.RuntimeLog("ERROR", "Registration", "Submit", "Draft submission script failed.", ex);
          System.Console.WriteLine("Error executing script: " + ex.Message);
          return "Error";
        }
    }
    
    Program.RuntimeLog("ERROR", "Registration", "Submit", "Server is busy after 3 attempts. Giving up.");
    return "False";
  }
  
  internal static Bitmap[] GetCapthaImages(string content)
  {
    // Проверка: если ответ пустой или не начинается с фигурной скобки (не JSON)
    if (string.IsNullOrWhiteSpace(content) || !content.TrimStart().StartsWith("{"))
    {
      Program.RuntimeLog("WARN", "Captcha", "ParseImages", "Ответ сервера не является JSON (вернулся HTML).");
      return null;
    }

    try
    {
      JObject jobject = JObject.Parse(content);
      JToken front = jobject["front"] ?? jobject["puzzle"];
      
      if (front == null)
      {
        Program.RuntimeLog("WARN", "Captcha", "ParseImages", "В JSON нет объекта 'front' или 'puzzle'");
        return null;
      }

      string str1 = front["imageBase64"]?.ToString();
      
      // Ищем новое поле currentIconBase64, если нет - старое iconsBase64
      string str2 = front["currentIconBase64"]?.ToString() ?? front["iconsBase64"]?.ToString();

      if (string.IsNullOrEmpty(str1) || string.IsNullOrEmpty(str2))
      {
        Program.RuntimeLog("WARN", "Captcha", "ParseImages", "Не найдены поля imageBase64 или currentIconBase64");
        return null;
      }

      // Убираем префиксы data:image/...;base64, если они есть (на всякий случай)
      if (str1.Contains(",")) str1 = str1.Split(',')[1];
      if (str2.Contains(",")) str2 = str2.Split(',')[1];

      return Form1.Base2Image(new string[2]{ str1, str2 });
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("ERROR", "Captcha", "ParseImages", "Ошибка парсинга JSON", ex);
      return null;
    }
  }

  public static string ValidateCaptchaV2(
    string captchaToken,
    List<string> answer,
    string facilityId,
    string reservationId,
    string timeslotData,
    string encryptedTso = null)
  {
       string escapedJson = JsonConvert.SerializeObject((object) new
      {
        reservationModel = new // <--- ДОБАВЛЕНА ОБЕРТКА
        {
          reservationId = reservationId,
          countryId = countryId,
          facilityId = facilityId,
          arrivalDatePlan = arrivalDatePlan,
          timeslot = timeslot,
          intervalIndex = intervalIndex,
          transportType = transportType,
          modeType = modeType,
          isTso = isTso,
          encryptedTso = encryptedTso,
          captchaToken = captchaToken
        }
      }).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "\\'").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
    if (Form1.SingleRequestMode)
      return Form1.ExecuteSingleJsonPost("https://eopp.epd-portal.ru/reservations-api/v1/captcha-validate", escapedJson);
    string script = $"\r\n(function() {{\r\n    return new Promise(function(resolve) {{\r\n        var finished = false;\r\n        var xhrs = [];\r\n        var url = 'https://eopp.epd-portal.ru/reservations-api/v1/captcha-validate';\r\n        var t1, t2, tTimeout;\r\n        \r\n        function processResponse(xhr) {{\r\n            if (finished) return;\r\n\r\n            // СПЕЦИАЛЬНАЯ ЛОГИКА 429: Игнорируем, если есть хоть один другой ожидающий запрос\r\n            if (xhr.status == 429) {{\r\n                var hasPending = xhrs.some(function(x) {{ \r\n                    return x !== xhr && x.readyState < 4; \r\n                }});\r\n                if (hasPending) {{\r\n                    return; \r\n                }}\r\n            }}\r\n\r\n            finished = true;\r\n            clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);\r\n            xhrs.forEach(function(x) {{ if (x !== xhr) try {{ x.abort(); }} catch(e) {{}} }});\r\n            if (xhr.status >= 200 && xhr.status < 410) resolve(xhr.responseText);\r\n            else resolve('HTTP ' + xhr.status);\r\n        }}\r\n\r\n        function makeRequest() {{\r\n            if (finished) return;\r\n            var xhr = new XMLHttpRequest();\r\n            xhr.open('POST', url, true);\r\n            xhr.setRequestHeader('Content-Type', 'application/json');\r\n            xhr.setRequestHeader('Accept', 'application/json, text/plain, */*');\r\n            xhr.setRequestHeader('Accept-Language', 'ru-RU,ru;q=0.9,en-US;q=0.8,en;q=0.7');\r\n            \r\n            xhr.onload = function() {{ processResponse(xhr); }};\r\n            xhr.onerror = function() {{\r\n                if (xhrs.every(function(x) {{ return x.readyState === 4 && x.status === 0; }})) {{ \r\n                    finished = true; \r\n                    clearTimeout(t1); clearTimeout(t2); clearTimeout(tTimeout);\r\n                    resolve('error'); \r\n                }}\r\n            }};\r\n            xhr.onabort = function() {{}};\r\n            xhrs.push(xhr);\r\n            try {{ xhr.send('{escapedJson}'); }} catch (e) {{}}\r\n        }}\r\n\r\n        makeRequest();\r\n        t1 = setTimeout(makeRequest, 1600);\r\n        t2 = setTimeout(makeRequest, 4000);\r\n\r\n        tTimeout = setTimeout(function() {{\r\n            if (!finished) {{ \r\n                finished = true; \r\n                clearTimeout(t1); clearTimeout(t2);\r\n                xhrs.forEach(function(x) {{ try {{ x.abort(); }} catch(e) {{}} }}); \r\n                resolve('Timeout'); \r\n            }}\r\n        }}, 15000);\r\n    }});\r\n}})();\r\n";
    try
    {
      return Form1.EvalJS(script)?.ToString();
    }
    catch (Exception ex)
    {
      System.Console.WriteLine("Error executing script via NoDriver: " + ex.Message);
      return (string) null;
    }
  }

  public static string ExtractWordBetweenRegex(
    string input,
    string startPattern,
    string endPattern)
  {
    string pattern = $"{Regex.Escape(startPattern)}(.*?){Regex.Escape(endPattern)}";
    Match match = Regex.Match(input, pattern);
    return match.Success && match.Groups.Count > 1 ? match.Groups[1].Value.Trim() : (string) null;
  }

  internal static Bitmap[] Base2Image(string[] cap_img)
  {
    Bitmap[] bitmapArray = new Bitmap[2];
    byte[] numArray1 = Convert.FromBase64String(cap_img[0]);
    using (MemoryStream memoryStream = new MemoryStream(numArray1, 0, numArray1.Length))
      bitmapArray[0] = new Bitmap(Image.FromStream((Stream) memoryStream));
    byte[] numArray2 = Convert.FromBase64String(cap_img[1]);
    using (MemoryStream memoryStream = new MemoryStream(numArray2, 0, numArray2.Length))
    {
      bitmapArray[1] = new Bitmap(Image.FromStream((Stream) memoryStream));
      return bitmapArray;
    }
  }

  private static void GetBase()
  {
    string[] directories = Directory.GetDirectories("image_ref_n");
    for (int index1 = 0; index1 < directories.Length; ++index1)
    {
      List<Mat> matList = new List<Mat>();
      for (int index2 = 0; index2 < 500; ++index2)
      {
        if (File.Exists($"{directories[index1]}/{index2.ToString()}.png"))
        {
          Bitmap original = new Bitmap(Image.FromFile($"{directories[index1]}/{index2.ToString()}.png"));
          matList.Add(Form1.ProcessScreenshot(0, new Bitmap((Image) original)).ToMat());
          original.Dispose();
        }
      }
      if (matList.Count != 0)
        Form1.ref_imgs.Add(matList);
    }
    Form1.MemoryManagement.FlushMemory();
    Form1.folders_icons.Item1 = Directory.GetDirectories("icons");
    Form1.folders_icons.Item2 = new List<List<Bitmap>>();
    for (int index3 = 0; index3 < Form1.folders_icons.Item1.Length; ++index3)
    {
      List<Bitmap> bitmapList = new List<Bitmap>();
      for (int index4 = 0; index4 < 900; ++index4)
      {
        if (File.Exists($"{Form1.folders_icons.Item1[index3]}/{index4.ToString()}.png"))
          bitmapList.Add(new Bitmap(Image.FromFile($"{Form1.folders_icons.Item1[index3]}/{index4.ToString()}.png")).Clone(new System.Drawing.Rectangle(1, 0, 21, 25), PixelFormat.Format32bppRgb));
      }
      Form1.folders_icons.Item2.Add(bitmapList);
    }
    for (int index = 0; index < Form1.background_images.Length; ++index)
    {
      Form1.background_images[index] = new Bitmap(480, 270);
      using (Graphics graphics = Graphics.FromImage((Image) Form1.background_images[index]))
        graphics.DrawImage(Image.FromFile($"mask\\{index.ToString()}.png"), 0, 0);
    }
    Form1.MemoryManagement.FlushMemory();
  }

  internal static byte[] imageToByteArray(Image imageIn)
  {
    MemoryStream memoryStream = new MemoryStream();
    imageIn.Save((Stream) memoryStream, imageIn.RawFormat);
    return memoryStream.ToArray();
  }

  public static Bitmap ResizeImage(Image image, int width, int height)
  {
    System.Drawing.Rectangle destRect = new System.Drawing.Rectangle(0, 0, width, height);
    Bitmap bitmap = new Bitmap(width, height);
    bitmap.SetResolution(image.HorizontalResolution, image.VerticalResolution);
    using (Graphics graphics = Graphics.FromImage((Image) bitmap))
    {
      graphics.CompositingMode = CompositingMode.SourceCopy;
      graphics.CompositingQuality = CompositingQuality.HighQuality;
      graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
      graphics.SmoothingMode = SmoothingMode.HighQuality;
      graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
      using (ImageAttributes imageAttr = new ImageAttributes())
      {
        imageAttr.SetWrapMode(WrapMode.TileFlipXY);
        graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttr);
        return bitmap;
      }
    }
  }

  [DllImport("user32.dll")]
  [return: MarshalAs(UnmanagedType.Bool)]
  private static extern bool SetForegroundWindow(IntPtr hWnd);

  [DllImport("user32.dll")]
  [return: MarshalAs(UnmanagedType.Bool)]
  private static extern bool ShowWindow(IntPtr hWnd, int showWindowCommand);

  public static Image CaptureScreen() => Form1.CaptureWindow(Form1.wi.Handle);

  internal static Image CaptureWindowRECT(
    IntPtr handle,
    int LeftWin = 0,
    int TopWin = 0,
    int WidthWin = 0,
    int HeightWin = 0)
  {
    IntPtr windowDc = Form1.User32.GetWindowDC(handle);
    IntPtr compatibleDc = Form1.GDI32.CreateCompatibleDC(windowDc);
    IntPtr compatibleBitmap = Form1.GDI32.CreateCompatibleBitmap(windowDc, WidthWin, HeightWin);
    IntPtr hObject = Form1.GDI32.SelectObject(compatibleDc, compatibleBitmap);
    Form1.GDI32.BitBlt(compatibleDc, 0, 0, WidthWin, HeightWin, windowDc, LeftWin, TopWin, 13369376);
    Form1.GDI32.SelectObject(compatibleDc, hObject);
    Form1.GDI32.DeleteDC(compatibleDc);
    Form1.User32.ReleaseDC(handle, windowDc);
    Bitmap bitmap = Image.FromHbitmap(compatibleBitmap);
    Form1.GDI32.DeleteObject(compatibleBitmap);
    return (Image) bitmap;
  }

  internal static Image CaptureWindow(IntPtr handle)
  {
    IntPtr windowDc = Form1.User32.GetWindowDC(handle);
    Form1.User32.RECT rect = new Form1.User32.RECT();
    Form1.User32.GetWindowRect(handle, ref rect);
    int num1 = rect.right - rect.left;
    int num2 = rect.bottom - rect.top;
    Form1.bounds_d = new System.Drawing.Rectangle(rect.left, rect.top, num1, num2);
    IntPtr compatibleDc = Form1.GDI32.CreateCompatibleDC(windowDc);
    IntPtr compatibleBitmap = Form1.GDI32.CreateCompatibleBitmap(windowDc, num1, num2);
    IntPtr hObject = Form1.GDI32.SelectObject(compatibleDc, compatibleBitmap);
    Form1.GDI32.BitBlt(compatibleDc, 0, 0, num1, num2, windowDc, 0, 0, 13369376);
    Form1.GDI32.SelectObject(compatibleDc, hObject);
    Form1.GDI32.DeleteDC(compatibleDc);
    Form1.User32.ReleaseDC(handle, windowDc);
    Bitmap bitmap = Image.FromHbitmap(compatibleBitmap);
    Form1.GDI32.DeleteObject(compatibleBitmap);
    return (Image) bitmap;
  }

  public void CaptureWindowToFile(IntPtr handle, string filename, ImageFormat format)
  {
    Form1.CaptureWindow(handle).Save(filename, format);
  }

  private void timer1_Tick(object sender, EventArgs e)
  {
    try
    {
      if (Form1.status_work != "forbidden")
      {
        if (Form1.off_back)
        {
          Form1.off_back = false;
          if (!Form1.Work && !Form1.check_time)
          {
            Form1.customDatePicker.work.Visible = false;
            Form1.now_car_index = 0;
            this.timer1.Stop();
          }
          Form1.customDatePicker.succes[Form1._index_cust].Image = (Image) Resources.check;
          this.slet_button.Refresh();
        }
        if (Form1.another)
        {
          Form1.customDatePicker.active_slots = "";
          if (Form1.datesArray != null)
          {
            for (int index = 0; index < Form1.datesArray.Length && Form1.datesArray[index] != null; ++index)
              Form1.customDatePicker.active_slots += index % 2 == 0 ? Form1.datesArray[index] + "      " : Form1.datesArray[index] + "\n";
          }
          else
            Form1.customDatePicker.active_slots = "Нет активных слотов.";
          Form1.customDatePicker.background_slots_aval.Refresh();
          Form1.another = false;
        }
      }
    }
    catch (Exception ex)
    {
      Program.RuntimeLog("ERROR", "UI", "PrimaryTimer", "Primary timer callback failed.", ex);
    }
    if (Form1.tektime != Form1.save_tektime)
    {
      this.pictureBox1.Refresh();
      Form1.save_tektime = Form1.tektime;
    }
    if (Form1._tokenManager.IsRunning)
      this.label2.Text = "Токен активен уже : " + (DateTime.Now - (Form1._tokenManager.LastUpdate == DateTime.MinValue ? DateTime.Now : Form1._tokenManager.LastUpdate)).ToString();
    
    // ЗАЩИТА ОТ ВЫЛЕТА:
    //if (Form1.needData != null && Form1.now_car_index >= 0 && Form1.now_car_index < Form1.needData.Length)
    //{
    //  this.checkBox2.Checked = !Form1.needData[Form1.now_car_index].isCreateReservation;
    //}

    this.label1.Text = Form1.slot_now;
  }

  private async void Form1_FormClosing(object sender, FormClosingEventArgs e)
  {
    if (this._shutdownComplete)
    {
      e.Cancel = false;
    }
    else
    {
      e.Cancel = true;
      if (this._shutdownInProgress)
        return;
      this._shutdownInProgress = true;
      Program.RuntimeLog("INFO", "Application", "Shutdown", "Form close requested; shutdown sequence started.");
      this.Hide();
      Form1.Work = false;
      Form1.Work_resp = false;
      Form1.time = 0;
      Form1.stoptimer = true;
      try
      {
        Form1._tokenManager.Stop();
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Application", "Shutdown", "Token manager stop failed during shutdown.", ex);
      }
      try
      {
        this.timer1.Stop();
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Application", "Shutdown", "Primary timer stop failed during shutdown.", ex);
      }
      for (int waitIndex = 0; waitIndex < 500 && Form1.CheckDatesWork; ++waitIndex)
        await Task.Delay(10);
      if (Form1.CheckDatesWork)
        Program.RuntimeLog("WARN", "Application", "Shutdown", "Available-slot processing did not stop within five seconds; detaching without terminating external Chrome.");
      try
      {
        await this.CloseUnBrowser();
        this.timer1.Enabled = false;
        this.timer2.Enabled = false;
        this.timer3.Enabled = false;
        this.timer4.Enabled = false;
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Application", "Shutdown", "Resource cleanup failed during shutdown.", ex);
      }
      await Task.Delay(300);
      Program.RuntimeLog("INFO", "Application", "Shutdown", "Shutdown sequence completed; final form close requested.");
      this._shutdownComplete = true;
      this.Close();
    }
  }

  private void Form1_Move(object sender, EventArgs e)
  {
    if (!this.MoveM)
      return;
    this.Opacity = 0.77;
  }

  private void backPB_MouseUp(object sender, MouseEventArgs e)
  {
    this.Opacity = 1.0;
    this.MoveM = false;
  }

  private void backPB_MouseDown(object sender, MouseEventArgs e)
  {
    this.MoveM = true;
    this.eX = e.X;
    this.eY = e.Y;
  }

  private void backPB_MouseMove(object sender, MouseEventArgs e)
  {
    if (!this.MoveM)
      return;
    this.Location = new System.Drawing.Point(Cursor.Position.X - this.eX, Cursor.Position.Y - this.eY);
  }

  private void exitButton_Click(object sender, EventArgs e)
  {
    Form1.Work = false;
    Form1.time = 0;
    Form1.stoptimer = true;
    this.Close();
  }

  private void exitButton_MouseLeave(object sender, EventArgs e)
  {
  }

  private void Form1_MouseDown(object sender, MouseEventArgs e)
  {
    this.MoveM = true;
    this.eX = e.X;
    this.eY = e.Y;
  }

  private void Form1_MouseUp(object sender, MouseEventArgs e)
  {
    this.Opacity = 1.0;
    this.MoveM = false;
  }

  private void Form1_MouseMove(object sender, MouseEventArgs e)
  {
    if (!this.MoveM)
      return;
    this.Location = new System.Drawing.Point(Cursor.Position.X - this.eX, Cursor.Position.Y - this.eY);
  }

  private void Form1_Paint(object sender, PaintEventArgs e)
  {
    ((Graphics) e.Graphics).SmoothingMode = SmoothingMode.AntiAlias;
    ((Graphics) e.Graphics).CompositingQuality = CompositingQuality.HighQuality;
    LinearGradientBrush linearGradientBrush = !(Form1.status_work != "timeslot_detect") ? new LinearGradientBrush(new System.Drawing.Point(0, 0), new System.Drawing.Point(this.Width, this.Height), Color.FromArgb(0, 0, 0), Color.FromArgb(120, (int) byte.MaxValue, 120)) : new LinearGradientBrush(new System.Drawing.Point(0, 0), new System.Drawing.Point(this.Width, this.Height), Color.FromArgb(0, 0, 0), Color.FromArgb(37, 37, 37));
    ((Graphics) e.Graphics).FillRectangle((Brush) linearGradientBrush, 0, 0, this.Width, this.Height);
    ((Graphics) e.Graphics).DrawString("capcha", new Font(Form1.UiFontSemibold((FontCollection) this.MainForma.fonts), 15f), (Brush) new SolidBrush(Color.FromArgb(228, 228, 232)), 16f, 14f);
    using (Font font = new Font(Form1.UiFontLight((FontCollection) this.MainForma.fonts), 9.5f))
    {
      using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(140, 140, 148)))
      {
        ((Graphics) e.Graphics).DrawString("Страйк (МСК)", font, (Brush) solidBrush, 17f, 41f);
        ((Graphics) e.Graphics).DrawString("Сдвиг, сек", font, (Brush) solidBrush, 183f, 41f);
      }
    }
    using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(34, 34, 40)))
    {
      ((Graphics) e.Graphics).FillRectangle((Brush) solidBrush, 17, 58, 156, 26);
      ((Graphics) e.Graphics).FillRectangle((Brush) solidBrush, 183, 58, 64 /*0x40*/, 26);
    }
    if (Form1.status_work != "forbidden")
      ((Graphics) e.Graphics).DrawString("☻", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 35f), (Brush) new SolidBrush(Color.FromArgb(100, 200, 100)), 120f, 0.0f);
    else if (Form1.status_work != "forbidden")
      ((Graphics) e.Graphics).DrawString("☹", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 35f), (Brush) new SolidBrush(Color.FromArgb(170, 50, 50)), 120f, 3f);
    else
      ((Graphics) e.Graphics).DrawString("☹", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 35f), (Brush) new SolidBrush(Color.FromArgb(250, 250, 50)), 120f, 3f);
    linearGradientBrush.Dispose();
  }

  private void exit_Paint(object sender, PaintEventArgs e)
  {
    if (!this.exit_Hover)
      ((Graphics) e.Graphics).DrawString("x", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 25f), (Brush) new SolidBrush(Color.FromArgb(200, 200, 200)), 0.0f, -9f);
    else
      ((Graphics) e.Graphics).DrawString("x", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 25f), (Brush) new SolidBrush(Color.FromArgb(140, 140, 140)), 0.0f, -9f);
  }

  private void exit_Click(object sender, EventArgs e)
  {
    Form1.Work = false;
    Form1.Work_resp = false;
    Form1.time = 0;
    Form1.stoptimer = true;
    this.timer1.Stop();
    this.Close();
  }

  private void exit_MouseHover(object sender, EventArgs e)
  {
    this.exit_Hover = true;
    this.exit.Refresh();
  }

  private void exit_MouseLeave(object sender, EventArgs e)
  {
    this.exit_Hover = false;
    this.exit.Refresh();
  }

  private void checkBox1_CheckedChanged(object sender, EventArgs e)
  {
  }

  private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
  {
  }

  public async void StartStopBot()
  {
    Program.RuntimeLog("INFO", "Verification", "Toggle", $"Start/stop requested; currentlyRunning={Form1.Work.ToString()}.");
    if (Form1.Work)
    {
      Program.RuntimeLog("INFO", "Verification", "Stop", "Time-check stop started.");
      Form1.Work = false;
      Form1.check_work_stop = false;
      while (Form1.check_work)
        await Task.Delay(1);
      for (int waitIndex = 0; waitIndex < 500 && Form1.CheckDatesWork; ++waitIndex)
        await Task.Delay(10);
      if (Form1.CheckDatesWork)
        Program.RuntimeLog("WARN", "Verification", "Stop", "Available-slot processing did not stop within five seconds.");
      Form1.check_work_stop = true;
      this.timer1.Stop();
      this.timer2.Stop();
      Form1.check_time = false;
      Form1.customDatePicker.work.Visible = false;
      this.slet_button.Refresh();
      Form1.tekform = "-";
      Form1.PlayOptionalSound("off", (Func<Stream>) (() => (Stream) Resources.off));
      Program.RuntimeLog("INFO", "Verification", "Stop", "Time-check stop completed.");
    }
    else if (!Form1._captchaEnginesReady)
    {
      Program.RuntimeLog("WARN", "Verification", "Start", "Start rejected because CAPTCHA models are not ready.");
      string reason = string.IsNullOrWhiteSpace(Form1._captchaInitializationError) ? "Модели ещё не готовы." : Form1._captchaInitializationError;
      int num = (int) MessageBox.Show((IWin32Window) this, "Бот не запущен: локальные CAPTCHA-модели не готовы.\n\n" + reason, "UltraReg", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
    }
    else
    {
      Program.RuntimeLog("INFO", "Verification", "Start", "Time-check start initiated.");
      if (File.Exists(Path.Combine(Form1.exeDirectory, "atSecStart.txt")))
      {
        try
        {
          Form1.inSecCheckTime = float.Parse(File.ReadAllText(Path.Combine(Form1.exeDirectory, "atSecStart.txt")));
        }
        catch
        {
          Form1.inSecCheckTime = 1f;
        }
      }
      else
      {
        File.WriteAllText(Path.Combine(Form1.exeDirectory, "atSecStart.txt"), "1");
        Form1.inSecCheckTime = 1f;
      }
      Form1.LoadStrikeSchedule();
      if (File.Exists(Path.Combine(Form1.exeDirectory, "задержка мс между решением капчи валидацией.txt")))
      {
        try
        {
          float num = float.Parse(File.ReadAllText(Path.Combine(Form1.exeDirectory, "задержка мс между решением капчи валидацией.txt")));
          if ((double) num >= 1500.0)
            Form1.timeSecWait = num;
        }
        catch
        {
          Form1.timeSecWait = 2050f;
        }
      }
      else
      {
        File.WriteAllText(Path.Combine(Form1.exeDirectory, "задержка мс между решением капчи валидацией.txt"), "2050");
        Form1.timeSecWait = 2050f;
      }
      if (File.Exists(Path.Combine(Form1.exeDirectory, "ожидание мс после валидейта капчи.txt")))
      {
        try
        {
          float num2 = float.Parse(File.ReadAllText(Path.Combine(Form1.exeDirectory, "ожидание мс после валидейта капчи.txt")));
          if ((double) num2 >= 1.0)
            Form1.waitAfterValidate = num2;
        }
        catch
        {
          Form1.waitAfterValidate = 1f;
        }
      }
      else
      {
        File.WriteAllText(Path.Combine(Form1.exeDirectory, "ожидание мс после валидейта капчи.txt"), "1");
        Form1.waitAfterValidate = 1f;
      }
      if (File.Exists(Path.Combine(Form1.exeDirectory, "общее время не менее мс.txt")))
      {
        try
        {
          float num3 = float.Parse(File.ReadAllText(Path.Combine(Form1.exeDirectory, "общее время не менее мс.txt")));
          if ((double) num3 >= 1.0)
            Form1.wait4sec = (int) num3;
        }
        catch
        {
          Form1.wait4sec = 2000;
        }
      }
      else
      {
        File.WriteAllText(Path.Combine(Form1.exeDirectory, "общее время не менее мс.txt"), "3501");
        Form1.wait4sec = 2000;
      }
      for (int i = 0; i < Form1.customDatePicker.pickerCount; ++i)
        Form1.customDatePicker.succes[i].Image = (Image) Resources.down_arrow;
      Form1.status_work = "";
      Form1.Work = true;
      Form1.check_work_stop = false;
      while (Form1.check_work)
        Thread.Sleep(1);
      Form1.check_work_stop = true;
      Form1.check_time = true;
      Form1.GetSlotThreadstop = true;
      while (Form1.GetSlotsThread)
        Thread.Sleep(10);
      Form1.GetSlotThreadstop = false;
      this.timer1.Interval = 30;
      this.timer2.Interval = 10;
      this.timer1.Start();
      this.timer2.Start();
      Form1.customDatePicker.work.Visible = true;
      this.slet_button.Refresh();
      await Form1._intercept_NetworkResponse_NEW();
      
      // ДИАГНОСТИКА
      Program.RuntimeLog("WARN", "Debug", "State", $"Перед запуском SetScript: Work={Form1.Work}, check_time={Form1.check_time}, GetSlotThreadstop={Form1.GetSlotThreadstop}, FacilityId='{Form1.needData[Form1.now_car_index].FacilityId}'");
      
      _ = Task.Run(() => Form1.SetScript());
      Form1.PlayOptionalSound("on", (Func<Stream>) (() => (Stream) Resources.on));
      Program.RuntimeLog("INFO", "Verification", "Start", "Time-check start completed.");
    }
  }

  private void slet_button_Click(object sender, EventArgs e)
  {
    Form1.carListCompleted = false;
    this.StartStopBot();
  }

  private void slet_button_Paint(object sender, PaintEventArgs e)
  {
    LinearGradientBrush linearGradientBrush = !this.slet_hover ? new LinearGradientBrush(new System.Drawing.Point(0, 0), new System.Drawing.Point(this.slet_button.Width, this.slet_button.Height), Color.FromArgb(31 /*0x1F*/, 31 /*0x1F*/, 31 /*0x1F*/), Color.FromArgb(49, 49, 49)) : new LinearGradientBrush(new System.Drawing.Point(0, 0), new System.Drawing.Point(this.slet_button.Width, this.slet_button.Height), Color.FromArgb(40, 40, 40), Color.FromArgb(60, 60, 60));
    ((Graphics) e.Graphics).FillRectangle((Brush) linearGradientBrush, 0, 0, this.slet_button.Width, this.slet_button.Height);
    string str = Form1.check_time ? "Остановить проверку времени" : "Запустить проверку времени";
    Color color = Form1.check_time ? Color.FromArgb(232, 120, 120) : Color.FromArgb(120, 220, 130);
    using (Font font = new Font(Form1.UiFontMedium((FontCollection) this.MainForma.fonts), 13f))
    {
      SizeF sizeF = ((Graphics) e.Graphics).MeasureString(str, font);
      float x = (float) (((double) this.slet_button.Width - (double) sizeF.Width) / 2.0);
      float y = (float) (((double) this.slet_button.Height - (double) sizeF.Height) / 2.0);
      using (SolidBrush solidBrush = new SolidBrush(color))
        ((Graphics) e.Graphics).DrawString(str, font, (Brush) solidBrush, x, y);
    }
    linearGradientBrush.Dispose();
  }

  private void slet_button_MouseEnter(object sender, EventArgs e)
  {
    this.slet_hover = true;
    this.slet_button.Refresh();
  }

  private void slet_button_MouseLeave(object sender, EventArgs e)
  {
    this.slet_hover = false;
    this.slet_button.Refresh();
  }

  private void pictureBox1_Paint(object sender, PaintEventArgs e)
  {
    ((Graphics) e.Graphics).DrawString("Текущее время (МСК)", new Font(Form1.UiFontLight((FontCollection) this.MainForma.fonts), 9.5f), (Brush) new SolidBrush(Color.FromArgb(140, 140, 148)), 0.0f, 0.0f);
    ((Graphics) e.Graphics).DrawString(Form1.tektime, new Font(Form1.UiFontMedium((FontCollection) this.MainForma.fonts), 13f), (Brush) new SolidBrush(Color.FromArgb(236, 236, 240 /*0xF0*/)), 0.0f, 14f);
    ((Graphics) e.Graphics).DrawString("Текущая машина", new Font(Form1.UiFontLight((FontCollection) this.MainForma.fonts), 9.5f), (Brush) new SolidBrush(Color.FromArgb(140, 140, 148)), 0.0f, 44f);
    ((Graphics) e.Graphics).DrawString(Form1.tekform, new Font(Form1.UiFontMedium((FontCollection) this.MainForma.fonts), 13f), (Brush) new SolidBrush(Color.FromArgb(236, 236, 240 /*0xF0*/)), 0.0f, 58f);
  }

  private void checkBox2_CheckedChanged(object sender, EventArgs e)
  {
    Form1.isCreateReservation = !this.checkBox2.Checked;
    
    // Обновляем статус для текущей машины, чтобы при старте применилось сразу
    if (Form1.needData != null && Form1.now_car_index >= 0 && Form1.now_car_index < Form1.needData.Length)
    {
      Form1.needData[Form1.now_car_index].isCreateReservation = Form1.isCreateReservation;
    }
  }

  private void pictureBoxCapLeft_Click(object sender, EventArgs e)
  {
  }

  private void pictureBoxCapRight_Click(object sender, EventArgs e)
  {
  }

  private void pictureBoxCapSucces_Click(object sender, EventArgs e)
  {
    if (!Form1.capInWork)
      return;
    this.pictureBoxCaptcha.Image = (Image) null;
    Form1.capInWork = false;
  }

  private void pictureBoxCapLeft_MouseUp(object sender, MouseEventArgs e)
  {
    if (!Form1.capInWork || this.pictureBoxCaptcha.Image == null || Form1.selectedCapIndex <= 0)
      return;
    --Form1.selectedCapIndex;
    this.pictureBoxCaptcha.Image = (Image) new Bitmap((Image) Form1._variantsCap[Form1.selectedCapIndex].CombinedImage);
  }

  private void pictureBoxCapRight_MouseUp(object sender, MouseEventArgs e)
  {
    if (!Form1.capInWork || this.pictureBoxCaptcha.Image == null || Form1.selectedCapIndex >= Form1._variantsCap.Count - 1)
      return;
    ++Form1.selectedCapIndex;
    this.pictureBoxCaptcha.Image = (Image) new Bitmap((Image) Form1._variantsCap[Form1.selectedCapIndex].CombinedImage);
  }

  private void pictureBoxCapLeft_Paint(object sender, PaintEventArgs e)
  {
    ((Graphics) e.Graphics).DrawString("<", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 20f), (Brush) new SolidBrush(Color.FromArgb(230, 230, 230)), 0.0f, 0.0f);
  }

  private void pictureBoxCapRight_Paint(object sender, PaintEventArgs e)
  {
    ((Graphics) e.Graphics).DrawString(">", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 20f), (Brush) new SolidBrush(Color.FromArgb(230, 230, 230)), 0.0f, 0.0f);
  }

  private void pictureBoxCapSucces_Paint(object sender, PaintEventArgs e)
  {
    ((Graphics) e.Graphics).DrawString("ГОТОВО", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 14f), (Brush) new SolidBrush(Color.FromArgb(230, 230, 230)), 0.0f, 0.0f);
  }

  private void pictureBoxCaptcha_Paint(object sender, PaintEventArgs e)
  {
    if (Form1.capInWork)
      return;
    ((Graphics) e.Graphics).DrawString("ТУТ БУДЕТ КАПЧА!", new Font(Form1.UiFontFamily((FontCollection) this.MainForma.fonts), 20f), (Brush) new SolidBrush(Color.FromArgb(230, 230, 230)), 0.0f, 0.0f);
  }

  private void Form1_KeyDown(object sender, KeyEventArgs e)
  {
  }

  private void timer2_Tick(object sender, EventArgs e)
  {
    if (!Form1.capInWork || this.pictureBoxCaptcha.Image != null || Form1._variantsCap[0].CombinedImage == null)
      return;
    this.pictureBoxCaptcha.Image = (Image) new Bitmap((Image) Form1._variantsCap[0].CombinedImage);
  }

  private void pictureBox1_Click(object sender, EventArgs e)
  {
  }

  private void checkBox3_CheckedChanged(object sender, EventArgs e)
  {
    if (this.checkBox3.Checked)
    {
      this.timer3.Interval = 250;
      this.timer3.Start();
    }
    else
      this.timer3.Stop();
  }

  private void timer3_Tick(object sender, EventArgs e)
  {
    long millisecondsToTargetTime = Form1.CalculateMillisecondsToTargetTime();
    if ((!Form1.enableKeepAliveLogic || millisecondsToTargetTime <= 20000L || millisecondsToTargetTime >= 958000L) && (Form1.enableKeepAliveLogic || millisecondsToTargetTime <= 20000L || millisecondsToTargetTime >= 170000L) || !this.checkBox3.Checked || Form1.Work || Form1.carListCompleted)
      return;
    Thread.Sleep(new Random().Next(1, 6000));
    this.checkBox3.Checked = false;
    this.StartStopBot();
    this.timer3.Stop();
  }

  private void checkBox4_CheckedChanged(object sender, EventArgs e)
  {
    Form1.sratNaSlot = this.checkBox4.Checked;
    Program.RuntimeLog("INFO", "UI", "SettingChanged", $"No-request slot simulation={Form1.sratNaSlot.ToString()}.");
  }

  private void checkBox5_CheckedChanged(object sender, EventArgs e)
  {
    Form1.randomStart = this.checkBox5.Checked;
    Program.RuntimeLog("INFO", "UI", "SettingChanged", $"Randomized start offset={Form1.randomStart.ToString()}.");
  }

  private void switchSlotsVisible_Click(object sender, EventArgs e)
  {
    Form1.visibleSlotStats = !Form1.visibleSlotStats;
    Form1.customDatePicker.background_slots_aval.Refresh();
    Program.RuntimeLog("INFO", "UI", "PanelToggle", $"Slot statistics visibility={Form1.visibleSlotStats.ToString()}.");
  }

  private void checkBox6_CheckedChanged(object sender, EventArgs e)
  {
    Form1.enableKeepAliveLogic = this.checkBox6.Checked;
    Program.RuntimeLog("INFO", "UI", "SettingChanged", $"Keep-alive={Form1.enableKeepAliveLogic.ToString()}.");
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.components = (IContainer) new System.ComponentModel.Container();
    this.timer1 = new Timer(this.components);
    this.label1 = new Label();
    this.checkBox1 = new CheckBox();
    this.slet_button = new PictureBox();
    this.exit = new PictureBox();
    this.pictureBox1 = new PictureBox();
    this.checkBox2 = (CheckBox) new Form1.DarkCheckBox();
    this.pictureBoxCaptcha = new PictureBox();
    this.pictureBoxCapLeft = new PictureBox();
    this.pictureBoxCapRight = new PictureBox();
    this.pictureBoxCapSucces = new PictureBox();
    this.timer2 = new Timer(this.components);
    this.label2 = new Label();
    this.checkBox3 = (CheckBox) new Form1.DarkCheckBox();
    this.timer3 = new Timer(this.components);
    this.checkBox4 = (CheckBox) new Form1.DarkCheckBox();
    this.checkBox5 = (CheckBox) new Form1.DarkCheckBox();
    this.timer4 = new Timer(this.components);
    this.switchSlotsVisible = new PictureBox();
    this.checkBox6 = (CheckBox) new Form1.DarkCheckBox();
    ((ISupportInitialize) this.slet_button).BeginInit();
    ((ISupportInitialize) this.exit).BeginInit();
    ((ISupportInitialize) this.pictureBox1).BeginInit();
    ((ISupportInitialize) this.pictureBoxCaptcha).BeginInit();
    ((ISupportInitialize) this.pictureBoxCapLeft).BeginInit();
    ((ISupportInitialize) this.pictureBoxCapRight).BeginInit();
    ((ISupportInitialize) this.pictureBoxCapSucces).BeginInit();
    ((ISupportInitialize) this.switchSlotsVisible).BeginInit();
    this.SuspendLayout();
    this.timer1.Tick += new EventHandler(this.timer1_Tick);
    this.label1.AutoSize = true;
    this.label1.BackColor = Color.Transparent;
    this.label1.Font = (Font) new Font("Microsoft Sans Serif", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 204);
    this.label1.ForeColor = Color.White;
    this.label1.Location = new System.Drawing.Point(148, 475);
    this.label1.Margin = new Padding(4, 0, 4, 0);
    this.label1.Name = "label1";
    this.label1.Size = new System.Drawing.Size(54, 15);
    this.label1.TabIndex = 59;
    this.label1.Text = "Слоты ";
    this.checkBox1.AutoSize = true;
    this.checkBox1.BackColor = Color.Transparent;
    this.checkBox1.FlatStyle = FlatStyle.Flat;
    this.checkBox1.Font = (Font) new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, (byte) 204);
    this.checkBox1.ForeColor = Color.FromArgb(98, 200, 90);
    this.checkBox1.Location = new System.Drawing.Point(52, 443);
    this.checkBox1.Margin = new Padding(4, 3, 4, 3);
    this.checkBox1.Name = "checkBox1";
    this.checkBox1.Size = new System.Drawing.Size(104, 21);
    this.checkBox1.TabIndex = 61;
    this.checkBox1.Text = "ЧЕК ВРЕМЯ";
    this.checkBox1.UseVisualStyleBackColor = false;
    this.checkBox1.CheckedChanged += new EventHandler(this.checkBox1_CheckedChanged);
    this.slet_button.BackColor = Color.Transparent;
    this.slet_button.Location = new System.Drawing.Point(39, 286);
    this.slet_button.Margin = new Padding(4, 3, 4, 3);
    this.slet_button.Name = "slet_button";
    this.slet_button.Size = new System.Drawing.Size(351, 61);
    this.slet_button.TabIndex = 62;
    this.slet_button.TabStop = false;
    this.slet_button.Click += new EventHandler(this.slet_button_Click);
    this.slet_button.Paint += new PaintEventHandler(this.slet_button_Paint);
    this.slet_button.MouseEnter += new EventHandler(this.slet_button_MouseEnter);
    this.slet_button.MouseLeave += new EventHandler(this.slet_button_MouseLeave);
    this.exit.BackColor = Color.Transparent;
    this.exit.Location = new System.Drawing.Point(152, 14);
    this.exit.Margin = new Padding(4, 3, 4, 3);
    this.exit.Name = "exit";
    this.exit.Size = new System.Drawing.Size(37, 33);
    this.exit.TabIndex = 60;
    this.exit.TabStop = false;
    this.exit.Click += new EventHandler(this.exit_Click);
    this.exit.Paint += new PaintEventHandler(this.exit_Paint);
    this.exit.MouseLeave += new EventHandler(this.exit_MouseLeave);
    this.exit.MouseHover += new EventHandler(this.exit_MouseHover);
    this.pictureBox1.BackColor = Color.Transparent;
    this.pictureBox1.Location = new System.Drawing.Point(349, 298);
    this.pictureBox1.Margin = new Padding(4, 3, 4, 3);
    this.pictureBox1.Name = "pictureBox1";
    this.pictureBox1.Size = new System.Drawing.Size(293, 88);
    this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
    this.pictureBox1.TabIndex = 63 /*0x3F*/;
    this.pictureBox1.TabStop = false;
    this.pictureBox1.Click += new EventHandler(this.pictureBox1_Click);
    this.pictureBox1.Paint += new PaintEventHandler(this.pictureBox1_Paint);
    this.checkBox2.AutoSize = true;
    this.checkBox2.ForeColor = Color.FromArgb(206, 206, 212);
    this.checkBox2.Location = new System.Drawing.Point(321, 12);
    this.checkBox2.Margin = new Padding(4, 3, 4, 3);
    this.checkBox2.Name = "checkBox2";
    this.checkBox2.Size = new System.Drawing.Size(277, 19);
    this.checkBox2.TabIndex = 64 /*0x40*/;
    this.checkBox2.Text = "ПЕРЕНОС (галка = перенос, галки нет = рега)";
    this.checkBox2.UseVisualStyleBackColor = true;
    this.checkBox2.CheckedChanged += new EventHandler(this.checkBox2_CheckedChanged);
    this.pictureBoxCaptcha.BackColor = SystemColors.WindowFrame;
    this.pictureBoxCaptcha.BorderStyle = BorderStyle.FixedSingle;
    this.pictureBoxCaptcha.Location = new System.Drawing.Point(835, 37);
    this.pictureBoxCaptcha.Margin = new Padding(4, 3, 4, 3);
    this.pictureBoxCaptcha.Name = "pictureBoxCaptcha";
    this.pictureBoxCaptcha.Size = new System.Drawing.Size(441, 281);
    this.pictureBoxCaptcha.SizeMode = PictureBoxSizeMode.StretchImage;
    this.pictureBoxCaptcha.TabIndex = 65;
    this.pictureBoxCaptcha.TabStop = false;
    this.pictureBoxCaptcha.Paint += new PaintEventHandler(this.pictureBoxCaptcha_Paint);
    this.pictureBoxCapLeft.BackColor = SystemColors.WindowFrame;
    this.pictureBoxCapLeft.BorderStyle = BorderStyle.FixedSingle;
    this.pictureBoxCapLeft.Location = new System.Drawing.Point(835, 325);
    this.pictureBoxCapLeft.Margin = new Padding(4, 3, 4, 3);
    this.pictureBoxCapLeft.Name = "pictureBoxCapLeft";
    this.pictureBoxCapLeft.Size = new System.Drawing.Size(48 /*0x30*/, 41);
    this.pictureBoxCapLeft.SizeMode = PictureBoxSizeMode.StretchImage;
    this.pictureBoxCapLeft.TabIndex = 66;
    this.pictureBoxCapLeft.TabStop = false;
    this.pictureBoxCapLeft.Click += new EventHandler(this.pictureBoxCapLeft_Click);
    this.pictureBoxCapLeft.Paint += new PaintEventHandler(this.pictureBoxCapLeft_Paint);
    this.pictureBoxCapLeft.MouseUp += new MouseEventHandler(this.pictureBoxCapLeft_MouseUp);
    this.pictureBoxCapRight.BackColor = SystemColors.WindowFrame;
    this.pictureBoxCapRight.BorderStyle = BorderStyle.FixedSingle;
    this.pictureBoxCapRight.Location = new System.Drawing.Point(909, 325);
    this.pictureBoxCapRight.Margin = new Padding(4, 3, 4, 3);
    this.pictureBoxCapRight.Name = "pictureBoxCapRight";
    this.pictureBoxCapRight.Size = new System.Drawing.Size(49, 41);
    this.pictureBoxCapRight.SizeMode = PictureBoxSizeMode.StretchImage;
    this.pictureBoxCapRight.TabIndex = 67;
    this.pictureBoxCapRight.TabStop = false;
    this.pictureBoxCapRight.Click += new EventHandler(this.pictureBoxCapRight_Click);
    this.pictureBoxCapRight.Paint += new PaintEventHandler(this.pictureBoxCapRight_Paint);
    this.pictureBoxCapRight.MouseUp += new MouseEventHandler(this.pictureBoxCapRight_MouseUp);
    this.pictureBoxCapSucces.BackColor = Color.Teal;
    this.pictureBoxCapSucces.Location = new System.Drawing.Point(1155, 325);
    this.pictureBoxCapSucces.Margin = new Padding(4, 3, 4, 3);
    this.pictureBoxCapSucces.Name = "pictureBoxCapSucces";
    this.pictureBoxCapSucces.Size = new System.Drawing.Size(121, 42);
    this.pictureBoxCapSucces.SizeMode = PictureBoxSizeMode.StretchImage;
    this.pictureBoxCapSucces.TabIndex = 68;
    this.pictureBoxCapSucces.TabStop = false;
    this.pictureBoxCapSucces.Click += new EventHandler(this.pictureBoxCapSucces_Click);
    this.pictureBoxCapSucces.Paint += new PaintEventHandler(this.pictureBoxCapSucces_Paint);
    this.timer2.Tick += new EventHandler(this.timer2_Tick);
    this.label2.AutoSize = true;
    this.label2.BackColor = Color.Transparent;
    this.label2.Font = (Font) new Font("Microsoft Sans Serif", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 204);
    this.label2.ForeColor = Color.White;
    this.label2.Location = new System.Drawing.Point(832, 16 /*0x10*/);
    this.label2.Margin = new Padding(4, 0, 4, 0);
    this.label2.Name = "label2";
    this.label2.Size = new System.Drawing.Size(117, 15);
    this.label2.TabIndex = 69;
    this.label2.Text = "Токен активен : ";
    this.checkBox3.AutoSize = true;
    this.checkBox3.ForeColor = Color.FromArgb(206, 206, 212);
    this.checkBox3.Location = new System.Drawing.Point(321, 40);
    this.checkBox3.Margin = new Padding(4, 3, 4, 3);
    this.checkBox3.Name = "checkBox3";
    this.checkBox3.Size = new System.Drawing.Size(119, 19);
    this.checkBox3.TabIndex = 70;
    this.checkBox3.Text = "Авто-включение";
    this.checkBox3.UseVisualStyleBackColor = true;
    this.checkBox3.CheckedChanged += new EventHandler(this.checkBox3_CheckedChanged);
    this.timer3.Tick += new EventHandler(this.timer3_Tick);
    this.checkBox4.AutoSize = true;
    this.checkBox4.Checked = true;
    this.checkBox4.CheckState = CheckState.Checked;
    this.checkBox4.ForeColor = Color.FromArgb(206, 206, 212);
    this.checkBox4.Location = new System.Drawing.Point(502, 40);
    this.checkBox4.Margin = new Padding(4, 3, 4, 3);
    this.checkBox4.Name = "checkBox4";
    this.checkBox4.Size = new System.Drawing.Size(145, 19);
    this.checkBox4.TabIndex = 71;
    this.checkBox4.Text = "Без слот-чек-запроса";
    this.checkBox4.UseVisualStyleBackColor = true;
    this.checkBox4.CheckedChanged += new EventHandler(this.checkBox4_CheckedChanged);
    this.checkBox5.AutoSize = true;
    this.checkBox5.Checked = true;
    this.checkBox5.CheckState = CheckState.Checked;
    this.checkBox5.ForeColor = Color.FromArgb(206, 206, 212);
    this.checkBox5.Location = new System.Drawing.Point(502, 63 /*0x3F*/);
    this.checkBox5.Margin = new Padding(4, 3, 4, 3);
    this.checkBox5.Name = "checkBox5";
    this.checkBox5.Size = new System.Drawing.Size(148, 19);
    this.checkBox5.TabIndex = 72;
    this.checkBox5.Text = "Сдвиг старта (1-70 мс)";
    this.checkBox5.UseVisualStyleBackColor = true;
    this.checkBox5.CheckedChanged += new EventHandler(this.checkBox5_CheckedChanged);
    this.switchSlotsVisible.BackColor = Color.Transparent;
    this.switchSlotsVisible.Location = new System.Drawing.Point(657, 96 /*0x60*/);
    this.switchSlotsVisible.Margin = new Padding(4, 3, 4, 3);
    this.switchSlotsVisible.Name = "switchSlotsVisible";
    this.switchSlotsVisible.Size = new System.Drawing.Size(25, 25);
    this.switchSlotsVisible.SizeMode = PictureBoxSizeMode.StretchImage;
    this.switchSlotsVisible.TabIndex = 73;
    this.switchSlotsVisible.TabStop = false;
    this.switchSlotsVisible.Visible = false;
    this.switchSlotsVisible.Click += new EventHandler(this.switchSlotsVisible_Click);
    this.checkBox6.AutoSize = true;
    this.checkBox6.ForeColor = Color.FromArgb(206, 206, 212);
    this.checkBox6.Location = new System.Drawing.Point(321, 63 /*0x3F*/);
    this.checkBox6.Margin = new Padding(4, 3, 4, 3);
    this.checkBox6.Name = "checkBox6";
    this.checkBox6.Size = new System.Drawing.Size(81, 19);
    this.checkBox6.TabIndex = 74;
    this.checkBox6.Text = "Keep-alive";
    this.checkBox6.UseVisualStyleBackColor = true;
    this.checkBox6.CheckedChanged += new EventHandler(this.checkBox6_CheckedChanged);
    this.AutoScaleDimensions = new SizeF(7f, 15f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.BackColor = Color.Black;
    this.ClientSize = new System.Drawing.Size(724, 394);
    this.Controls.Add((Control) this.checkBox6);
    this.Controls.Add((Control) this.switchSlotsVisible);
    this.Controls.Add((Control) this.checkBox5);
    this.Controls.Add((Control) this.checkBox4);
    this.Controls.Add((Control) this.checkBox3);
    this.Controls.Add((Control) this.label2);
    this.Controls.Add((Control) this.pictureBoxCapSucces);
    this.Controls.Add((Control) this.pictureBoxCapRight);
    this.Controls.Add((Control) this.pictureBoxCapLeft);
    this.Controls.Add((Control) this.pictureBoxCaptcha);
    this.Controls.Add((Control) this.checkBox2);
    this.Controls.Add((Control) this.pictureBox1);
    this.Controls.Add((Control) this.slet_button);
    this.Controls.Add((Control) this.checkBox1);
    this.Controls.Add((Control) this.exit);
    this.Controls.Add((Control) this.label1);
    this.FormBorderStyle = FormBorderStyle.None;
    this.Margin = new Padding(4, 3, 4, 3);
    this.MaximizeBox = false;
    this.Name = nameof (Form1);
    this.ShowIcon = false;
    this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
    this.Load += new EventHandler(this.Form1_Load);
    this.Paint += new PaintEventHandler(this.Form1_Paint);
    this.MouseDown += new MouseEventHandler(this.Form1_MouseDown);
    this.MouseMove += new MouseEventHandler(this.Form1_MouseMove);
    this.MouseUp += new MouseEventHandler(this.Form1_MouseUp);
    this.Move += new EventHandler(this.Form1_Move);
    ((ISupportInitialize) this.slet_button).EndInit();
    ((ISupportInitialize) this.exit).EndInit();
    ((ISupportInitialize) this.pictureBox1).EndInit();
    ((ISupportInitialize) this.pictureBoxCaptcha).EndInit();
    ((ISupportInitialize) this.pictureBoxCapLeft).EndInit();
    ((ISupportInitialize) this.pictureBoxCapRight).EndInit();
    ((ISupportInitialize) this.pictureBoxCapSucces).EndInit();
    ((ISupportInitialize) this.switchSlotsVisible).EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  public class DirectBitmap : IDisposable
  {
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Bitmap Bitmap { get; private set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int[] Bits { get; private set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public bool Disposed { get; private set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int Height { get; private set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int Width { get; private set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    protected GCHandle BitsHandle { get; private set; }

    public DirectBitmap(int width, int height)
    {
      this.Width = width;
      this.Height = height;
      this.Bits = new int[width * height];
      this.BitsHandle = GCHandle.Alloc((object) this.Bits, (GCHandleType) 3);
      this.Bitmap = new Bitmap(width, height, width * 4, PixelFormat.Format32bppPArgb, this.BitsHandle.AddrOfPinnedObject());
    }

    public void SetPixel(int x, int y, Color colour)
    {
      this.Bits[x + y * this.Width] = colour.ToArgb();
    }

    public Color GetPixel(int x, int y) => Color.FromArgb(this.Bits[x + y * this.Width]);

    public void Dispose()
    {
      if (this.Disposed)
        return;
      this.Disposed = true;
      this.Bitmap.Dispose();
      this.BitsHandle.Free();
    }
  }

  public class MemoryManagement
  {
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
    private static extern int SetProcessWorkingSetSize(
      IntPtr process,
      int minimumWorkingSetSize,
      int maximumWorkingSetSize);

    public static void FlushMemory()
    {
      GC.Collect();
      GC.WaitForPendingFinalizers();
      if (Environment.OSVersion.Platform != PlatformID.Win32NT)
        return;
      Form1.MemoryManagement.SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, -1, -1);
    }
  }

 private class globalKeyboardHook
{
    private const int WH_KEYBOARD_LL = 13;
    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int WM_SYSKEYUP = 0x0105;

    public List<Keys> HookedKeys = new List<Keys>();
    private IntPtr hhook = IntPtr.Zero;
    private keyboardHookProc delegateHookProc;

    public event KeyEventHandler KeyDown;
    public event KeyEventHandler KeyUp;

    public globalKeyboardHook() => this.hook();

    ~globalKeyboardHook() => this.unhook();

    public void hook()
    {
        IntPtr hInstance = LoadLibrary("User32");
        this.delegateHookProc = new keyboardHookProc(this.hookProc);
        this.hhook = SetWindowsHookEx(WH_KEYBOARD_LL, this.delegateHookProc, hInstance, 0U);
    }

    public void unhook() => UnhookWindowsHookEx(this.hhook);

    public int hookProc(int code, int wParam, ref keyboardHookStruct lParam)
    {
        if (code >= 0)
        {
            Keys vkCode = (Keys)lParam.vkCode;
            if (this.HookedKeys.Contains(vkCode))
            {
                KeyEventArgs e = new KeyEventArgs(vkCode);
                if ((wParam == WM_KEYDOWN || wParam == WM_SYSKEYDOWN) && this.KeyDown != null)
                {
                    this.KeyDown(this, e);
                }
                else if ((wParam == WM_KEYUP || wParam == WM_SYSKEYUP) && this.KeyUp != null)
                {
                    this.KeyUp(this, e);
                }
                if (e.Handled)
                    return 1;
            }
        }
        return CallNextHookEx(this.hhook, code, wParam, ref lParam);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SetWindowsHookEx(
      int idHook,
      Form1.globalKeyboardHook.keyboardHookProc callback,
      IntPtr hInstance,
      uint threadId);

    [DllImport("user32.dll")]
    private static extern bool UnhookWindowsHookEx(IntPtr hInstance);

    [DllImport("user32.dll")]
    private static extern int CallNextHookEx(
      IntPtr idHook,
      int nCode,
      int wParam,
      ref Form1.globalKeyboardHook.keyboardHookStruct lParam);

    [DllImport("kernel32.dll")]
    private static extern IntPtr LoadLibrary(string lpFileName);

    public struct keyboardHookStruct
    {
      public int vkCode;
      public int scanCode;
      public int flags;
      public int time;
      public int dwExtraInfo;
    }

    public delegate int keyboardHookProc(
      int code,
      int wParam,
      ref Form1.globalKeyboardHook.keyboardHookStruct lParam);
  }

  private class GDI32
  {
    public const int SRCCOPY = 13369376;

    [DllImport("gdi32.dll")]
    public static extern bool BitBlt(
      IntPtr hObject,
      int nXDest,
      int nYDest,
      int nWidth,
      int nHeight,
      IntPtr hObjectSource,
      int nXSrc,
      int nYSrc,
      int dwRop);

    [DllImport("gdi32.dll")]
    public static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);

    [DllImport("gdi32.dll")]
    public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

    [DllImport("gdi32.dll")]
    public static extern bool DeleteDC(IntPtr hDC);

    [DllImport("gdi32.dll")]
    public static extern bool DeleteObject(IntPtr hObject);

    [DllImport("gdi32.dll")]
    public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
  }

  private class User32
  {
    [DllImport("user32.dll")]
    public static extern IntPtr GetDesktopWindow();

    [DllImport("user32.dll")]
    public static extern IntPtr GetWindowDC(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [DllImport("user32.dll")]
    public static extern IntPtr GetWindowRect(IntPtr hWnd, ref Form1.User32.RECT rect);

    public struct RECT
    {
      public int left;
      public int top;
      public int right;
      public int bottom;
    }
  }

  public static class WindowList
  {
    public static List<Form1.WindowInformation> GetAllWindows()
    {
      IntPtr desktopWindow = Form1.WindowList.GetDesktopWindow();
      List<Form1.WindowInformation> allWindows = new List<Form1.WindowInformation>();
      allWindows.Add(Form1.WindowList.winInfoGet(desktopWindow));
      foreach (IntPtr childWindow in Form1.WindowList.getChildWindows(desktopWindow))
      {
        try
        {
          StringBuilder text = new StringBuilder(1024 /*0x0400*/);
          StringBuilder lpClassName = new StringBuilder(1024 /*0x0400*/);
          Form1.WindowList.GetWindowText(childWindow, text, text.Capacity);
          Form1.WindowList.GetClassName(childWindow, lpClassName, lpClassName.Capacity);
          if (text.ToString() != "Run" && text.ToString() != "")
            allWindows.Add(Form1.WindowList.winInfoGet(childWindow));
        }
        catch (Exception ex)
        {
        }
      }
      return allWindows;
    }

    public static List<Form1.WindowInformation> GetAllWindowsExtendedInfo()
    {
      return Form1.WindowList.winInfoExtendedInfoProcess(Form1.WindowList.GetAllWindowsTree());
    }

    public static Form1.WindowInformation GetAllWindowsTree()
    {
      Form1.WindowInformation parent = Form1.WindowList.winInfoGet(Form1.WindowList.GetDesktopWindow());
      parent.ChildWindows = Form1.WindowList.getChildWindowsInfo(parent);
      return parent;
    }

    [DllImport("user32")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumChildWindows(
      IntPtr window,
      Form1.WindowList.EnumWindowProc callback,
      IntPtr i);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr FindWindowEx(
      IntPtr hwndParent,
      IntPtr hwndChildAfter,
      string lpszClass,
      string lpszWindow);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll")]
    private static extern IntPtr GetDesktopWindow();

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr GetWindow(IntPtr hWnd, Form1.WindowList.GetWindow_Cmd uCmd);

    [DllImport("user32.dll")]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

    [DllImport("User32.dll")]
    private static extern int SendMessage(
      IntPtr hwnd,
      Form1.WindowList.WMConstants wmConstant,
      int wParam,
      StringBuilder sb);

    [DllImport("User32.dll")]
    private static extern int SendMessage(
      IntPtr hwnd,
      Form1.WindowList.WMConstants wmConstant,
      IntPtr wParam,
      IntPtr lParam);

    private static bool enumWindow(IntPtr handle, IntPtr pointer)
    {
      if (!(GCHandle.FromIntPtr(pointer).Target is List<IntPtr> target))
        throw new InvalidCastException("GCHandle Target could not be cast as List<IntPtr>");
      target.Add(handle);
      return true;
    }

    private static List<IntPtr> getChildWindows(IntPtr parent)
    {
      List<IntPtr> childWindows = new List<IntPtr>();
      GCHandle gcHandle = GCHandle.Alloc((object) childWindows);
      try
      {
        // ISSUE: reference to a compiler-generated field
        // ISSUE: reference to a compiler-generated field
        EnumWindowProc callback = new EnumWindowProc(Form1.WindowList.enumWindow);
        Form1.WindowList.EnumChildWindows(parent, callback, GCHandle.ToIntPtr(gcHandle));
        return childWindows;
      }
      finally
      {
        if (gcHandle.IsAllocated)
          gcHandle.Free();
      }
    }

    private static List<Form1.WindowInformation> getChildWindowsInfo(Form1.WindowInformation parent)
    {
      List<Form1.WindowInformation> collection = new List<Form1.WindowInformation>();
      for (IntPtr index = Form1.WindowList.GetWindow(parent.Handle, Form1.WindowList.GetWindow_Cmd.GW_CHILD); index != IntPtr.Zero; index = Form1.WindowList.FindWindowEx(parent.Handle, index, (string) null, (string) null))
      {
        Form1.WindowInformation parent1 = Form1.WindowList.winInfoGet(index);
        parent1.Parent = parent;
        parent1.ChildWindows = Form1.WindowList.getChildWindowsInfo(parent1);
        collection.Add(parent1);
      }
      foreach (Form1.WindowInformation windowInformation in collection)
      {
        windowInformation.SiblingWindows.AddRange((IEnumerable<Form1.WindowInformation>) collection);
        windowInformation.SiblingWindows.Remove(windowInformation);
      }
      return collection;
    }

    private static List<Form1.WindowInformation> winInfoExtendedInfoProcess(
      Form1.WindowInformation winInfo)
    {
      List<Form1.WindowInformation> windowInformationList = new List<Form1.WindowInformation>();
      windowInformationList.Add(winInfo);
      foreach (Form1.WindowInformation childWindow in winInfo.ChildWindows)
        windowInformationList.AddRange((IEnumerable<Form1.WindowInformation>) Form1.WindowList.winInfoExtendedInfoProcess(childWindow));
      return windowInformationList;
    }

    private static Form1.WindowInformation winInfoGet(IntPtr hWnd)
    {
      StringBuilder text = new StringBuilder(1024 /*0x0400*/);
      StringBuilder lpClassName = new StringBuilder(1024 /*0x0400*/);
      Form1.WindowList.GetWindowText(hWnd, text, text.Capacity);
      Form1.WindowList.GetClassName(hWnd, lpClassName, lpClassName.Capacity);
      Form1.WindowInformation windowInformation = new Form1.WindowInformation();
      windowInformation.Handle = hWnd;
      windowInformation.Class = lpClassName.ToString();
      if (text.ToString() != string.Empty)
      {
        windowInformation.Caption = text.ToString();
      }
      else
      {
        StringBuilder sb = new StringBuilder(Convert.ToInt32(Form1.WindowList.SendMessage(windowInformation.Handle, Form1.WindowList.WMConstants.WM_GETTEXTLENGTH, IntPtr.Zero, IntPtr.Zero)) + 1);
        Form1.WindowList.SendMessage(windowInformation.Handle, Form1.WindowList.WMConstants.WM_GETTEXT, sb.Capacity, sb);
        windowInformation.Caption = sb.ToString();
      }
      return windowInformation;
    }

    private delegate bool EnumWindowProc(IntPtr hWnd, IntPtr parameter);

    private enum GetWindow_Cmd : uint
    {
      GW_HWNDFIRST,
      GW_HWNDLAST,
      GW_HWNDNEXT,
      GW_HWNDPREV,
      GW_OWNER,
      GW_CHILD,
      GW_ENABLEDPOPUP,
    }

    private enum WMConstants
    {
      WM_GETTEXT = 13, // 0x0000000D
      WM_GETTEXTLENGTH = 14, // 0x0000000E
    }
  }

  public class WindowInformation
  {
    public string Caption = string.Empty;
    public string Class = string.Empty;
    public List<Form1.WindowInformation> ChildWindows = new List<Form1.WindowInformation>();
    public IntPtr Handle;
    public List<Form1.WindowInformation> SiblingWindows = new List<Form1.WindowInformation>();

    public List<IntPtr> ChildWindowHandles
    {
      get
      {
        try
        {
          return this.ChildWindows.AsEnumerable<Form1.WindowInformation>().Select<Form1.WindowInformation, IntPtr>((Func<Form1.WindowInformation, IntPtr>) (c => c.Handle)).ToList<IntPtr>();
        }
        catch (Exception ex)
        {
          return (List<IntPtr>) null;
        }
      }
    }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.WindowInformation Parent { get; set; }

    public IntPtr ParentHandle => this.Parent != null ? this.Parent.Handle : IntPtr.Zero;

    public Process Process
    {
      get
      {
        try
        {
          int processId = 0;
          Form1.WindowInformation.GetWindowThreadProcessId(this.Handle, out processId);
          return Process.GetProcessById(processId);
        }
        catch (Exception ex)
        {
          return (Process) null;
        }
      }
    }

    public List<IntPtr> SiblingWindowHandles
    {
      get
      {
        try
        {
          return this.SiblingWindows.AsEnumerable<Form1.WindowInformation>().Select<Form1.WindowInformation, IntPtr>((Func<Form1.WindowInformation, IntPtr>) (s => s.Handle)).ToList<IntPtr>();
        }
        catch (Exception ex)
        {
          return (List<IntPtr>) null;
        }
      }
    }

    public int ThreadID
    {
      get
      {
        try
        {
          int processId = 0;
          return Form1.WindowInformation.GetWindowThreadProcessId(this.Handle, out processId);
        }
        catch (Exception ex)
        {
          return -1;
        }
      }
    }

    [DllImport("user32")]
    private static extern int GetWindowThreadProcessId(IntPtr hWnd, out int processId);

    public override string ToString()
    {
      return $"Window {this.Handle.ToString()} \"{this.Caption}\" {this.Class}";
    }
  }

  public class BitmapData
  {
    public byte[] Data { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public BitmapData(byte[] data, int width, int height)
    {
      Data = data;
      Width = width;
      Height = height;
    }

    public Mat ToMat(ImreadModes flags = ImreadModes.Unchanged) => Cv2.ImDecode(this.Data, flags);
  }

  private class Visual
  {
    public PrivateFontCollection fonts = new PrivateFontCollection();
    internal Bitmap evLo;
    internal Bitmap evLoG;

    public void Load()
    {
      this.evLo = new Bitmap((Image) Resources.EVE4GW);
      this.evLoG = new Bitmap((Image) Resources.EVE4G);
      this.Fonts();
    }

    [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
    public static extern IntPtr CrRoReR(
      int nLeftRect,
      int nTopRect,
      int nRightRect,
      int nBottomRect,
      int nWidthEllipse,
      int nHeightEllipse);

    [DllImport("gdi32.dll")]
    private static extern IntPtr AddFontMemResourceEx(
      IntPtr pbFont,
      uint cbFont,
      IntPtr pdv,
      [In] ref uint pcFonts);

    private void Fonts()
    {
      try 
      {
        byte[] tildaSansVf = Resources.TildaSans_VF;
        if (tildaSansVf != null && tildaSansVf.Length > 0)
        {
          IntPtr num1 = Marshal.AllocCoTaskMem(tildaSansVf.Length);
          Marshal.Copy(tildaSansVf, 0, num1, tildaSansVf.Length);
          uint pcFonts1 = 0;
          this.fonts.AddMemoryFont(num1, tildaSansVf.Length);
          Form1.Visual.AddFontMemResourceEx(num1, (uint)tildaSansVf.Length, IntPtr.Zero, ref pcFonts1);
          Marshal.FreeCoTaskMem(num1);
        }
        
        byte[] proximanovaBold = Resources.proximanova_bold;
        if (proximanovaBold != null && proximanovaBold.Length > 0)
        {
          IntPtr num2 = Marshal.AllocCoTaskMem(proximanovaBold.Length);
          Marshal.Copy(proximanovaBold, 0, num2, proximanovaBold.Length);
          uint pcFonts2 = 0;
          this.fonts.AddMemoryFont(num2, proximanovaBold.Length);
          Form1.Visual.AddFontMemResourceEx(num2, (uint)proximanovaBold.Length, IntPtr.Zero, ref pcFonts2);
          Marshal.FreeCoTaskMem(num2);
        }
      } 
      catch 
      {
        // Игнорируем ошибки, если шрифтов нет
      }
    }
  }

 private class DarkDateTimePicker : DateTimePicker
{
  private const int WM_PAINT = 15;
  private const int ArrowWidth = 20;

  public DarkDateTimePicker() => this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);

  protected override void WndProc(ref Message m)
  {
    base.WndProc(ref m);
    if (m.Msg != 15) return;

    // ВАЖНО: Если это спиннер (выбор времени), пропускаем кастомную отрисовку.
    // Это вернет стандартное выделение и нормальную работу.
    if (this.ShowUpDown)
    {
        return;
    }

    try
    {
      using (Graphics graphics = Graphics.FromHwnd(this.Handle))
      {
        System.Drawing.Rectangle clientRectangle = this.ClientRectangle;
        int num1 = Math.Max(0, clientRectangle.Width - 20);
        using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(44, 44, 50)))
          graphics.FillRectangle((Brush) solidBrush, 0, 0, clientRectangle.Width, clientRectangle.Height);
        
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        int x = clientRectangle.Width - 10;
        int num2 = clientRectangle.Height / 2;
        System.Drawing.Point[] points = new System.Drawing.Point[3]
        {
          new System.Drawing.Point(x - 4, num2 - 2),
          new System.Drawing.Point(x + 4, num2 - 2),
          new System.Drawing.Point(x, num2 + 3)
        };
        using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(168, 168, 178)))
          graphics.FillPolygon((Brush) solidBrush, points);

        using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(226, 226, 232)))
        {
          using (StringFormat format = new StringFormat()
          {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.None,
            FormatFlags = StringFormatFlags.NoWrap
          })
            graphics.DrawString(this.Text, (Font) this.Font, (Brush) solidBrush, new RectangleF(4f, 0.0f, (float) num1 - 4f, (float) clientRectangle.Height), format);
        }
      }
    }
    catch (Exception ex)
    {
    }
  }
}

  private class DarkCheckBox : CheckBox
  {
    private const int BoxSize = 15;
    private const int TextGap = 9;

    public DarkCheckBox()
    {
      this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
      this.BackColor = Color.FromArgb(15, 15, 15);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      System.Drawing.Rectangle clientRectangle = this.ClientRectangle;
      ((Graphics) e.Graphics).Clear(this.BackColor);
      ((Graphics) e.Graphics).SmoothingMode = SmoothingMode.AntiAlias;
      System.Drawing.Rectangle rect = new System.Drawing.Rectangle(0, (clientRectangle.Height - 15) / 2, 15, 15);
      if (this.Checked)
      {
        using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(64 /*0x40*/, 190, 84)))
        {
          ((Graphics) e.Graphics).FillRectangle((Brush) solidBrush, rect);
          using (Pen pen = new Pen(Color.FromArgb(18, 30, 18), 2f))
            ((Graphics) e.Graphics).DrawLines(pen, new System.Drawing.Point(rect.Left + 3, rect.Top + 7), new System.Drawing.Point(rect.Left + 6, rect.Top + 10), new System.Drawing.Point(rect.Left + 11, rect.Top + 4));
        }
      }
      else
      {
        using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(30, 30, 36)))
        {
          ((Graphics) e.Graphics).FillRectangle((Brush) solidBrush, rect);
          using (Pen pen = new Pen(Color.FromArgb(96 /*0x60*/, 96 /*0x60*/, 106), 1f))
            ((Graphics) e.Graphics).DrawRectangle(pen, rect.Left, rect.Top, rect.Width - 1, rect.Height - 1);
        }
      }
      using (SolidBrush solidBrush = new SolidBrush(this.ForeColor))
      {
        using (StringFormat format = new StringFormat()
        {
          LineAlignment = StringAlignment.Center,
          FormatFlags = StringFormatFlags.NoWrap
        })
          ((Graphics) e.Graphics).DrawString(this.Text, (Font) this.Font, (Brush) solidBrush, new RectangleF(24f, 0.0f, (float) (clientRectangle.Width - 15 - 9), (float) clientRectangle.Height), format);
      }
    }
  }

  private class DatePicker_Custom
  {
    public DateTimePicker[] dateTimePicker = new DateTimePicker[5];
    public DateTimePicker[] dateTimePicker_last = new DateTimePicker[5];
    public PictureBox[] succes = new PictureBox[5];
    public PictureBox background;
    public PictureBox background_slots_aval;
    private PictureBox add_picker;
    private PictureBox delete_picker;
    public PictureBox work;
    public int pickerCount;
    private Form parentForm;
    private FontCollection font;
    public string active_slots = "";

    public DatePicker_Custom(Form parent, FontCollection font1)
    {
      this.parentForm = parent;
      this.font = font1;
    }

    public void Load()
    {
      this.background = new PictureBox();
      this.background_slots_aval = new PictureBox();
      this.add_picker = new PictureBox();
      this.delete_picker = new PictureBox();
      this.work = new PictureBox();
      this.background.BackColor = Color.Black;
      this.background.Location = new System.Drawing.Point(235, 50);
      this.background.Size = new System.Drawing.Size(300, 200);
      this.background.BorderStyle = BorderStyle.None;
      this.background_slots_aval.BackColor = Color.Black;
      this.background_slots_aval.Location = new System.Drawing.Point(235, 50);
      this.background_slots_aval.Size = new System.Drawing.Size(300, 200);
      this.background_slots_aval.BorderStyle = BorderStyle.None;
      this.background_slots_aval.Paint += new PaintEventHandler(this.PaintBackground_aval);
      this.background_slots_aval.Click += new EventHandler(this.BackGround_Click);
      this.add_picker.Parent = (Control) this.background;
      this.add_picker.BackColor = Color.Transparent;
      this.add_picker.Location = new System.Drawing.Point(this.background.Width - 75, 10);
      this.add_picker.Size = new System.Drawing.Size(30, 30);
      this.add_picker.Click += new EventHandler(this.Add_picker_Click);
      this.add_picker.Cursor = Cursors.Hand;
      this.add_picker.SizeMode = PictureBoxSizeMode.StretchImage;
      try
      {
        this.add_picker.Image = (Image) Resources.plus;
      }
      catch (Exception ex)
      {
      }
      this.delete_picker.Parent = (Control) this.background;
      this.delete_picker.BackColor = Color.Transparent;
      this.delete_picker.Location = new System.Drawing.Point(this.background.Width - 35, 10);
      this.delete_picker.Size = new System.Drawing.Size(30, 30);
      this.delete_picker.Click += new EventHandler(this.Delete_picker_Click);
      this.delete_picker.Cursor = Cursors.Hand;
      this.delete_picker.SizeMode = PictureBoxSizeMode.StretchImage;
      try
      {
        this.delete_picker.Image = (Image) Resources.minus;
      }
      catch (Exception ex)
      {
      }
      this.background.Paint += new PaintEventHandler(this.PaintBackground);
      this.work.BackColor = Color.Transparent;
      this.work.SizeMode = PictureBoxSizeMode.StretchImage;
      this.work.Image = (Image) Resources.loading_image;
      this.work.Visible = false;
      this.work.Parent = (Control) this.background_slots_aval;
      this.work.Size = new System.Drawing.Size(30, 30);
      this.work.Location = new System.Drawing.Point(this.background_slots_aval.Width - 34, 10);
      this.background.Controls.Add((Control) this.add_picker);
      this.background.Controls.Add((Control) this.delete_picker);
      this.background_slots_aval.Controls.Add((Control) this.work);
      this.background.Click += new EventHandler(this.BackGround_Click);
      this.work.SendToBack();
    }

    private void BackGround_Click(object sender, EventArgs e) => this.background.Focus();

    private void PaintBackground(object sender, PaintEventArgs e)
    {
      LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new System.Drawing.Point(-1, -1), new System.Drawing.Point(this.background.Width, this.background.Height), Color.FromArgb(30, 30, 30), Color.FromArgb(60, 60, 64 /*0x40*/));
      ((Graphics) e.Graphics).FillRectangle((Brush) linearGradientBrush, -1, -1, this.background.Width, this.background.Height);
      ((Graphics) e.Graphics).DrawString("Возможный слот", new Font(Form1.UiFontSemibold(this.font), 15f), (Brush) new SolidBrush(Color.FromArgb(236, 236, 240 /*0xF0*/)), (PointF) new System.Drawing.Point(14, 12));
      linearGradientBrush.Dispose();
    }

    private void PaintBackground_aval(object sender, PaintEventArgs e)
    {
      LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new System.Drawing.Point(this.background_slots_aval.Width, this.background_slots_aval.Height), new System.Drawing.Point(-1, -1), Color.FromArgb(30, 30, 30), Color.FromArgb(58, 60, 64 /*0x40*/));
      ((Graphics) e.Graphics).FillRectangle((Brush) linearGradientBrush, -1, -1, this.background_slots_aval.Width, this.background_slots_aval.Height);
      if (!Form1.visibleSlotStats)
      {
        ((Graphics) e.Graphics).DrawString("Активные слоты", new Font(Form1.UiFontSemibold(this.font), 15f), (Brush) new SolidBrush(Color.FromArgb(236, 236, 240 /*0xF0*/)), (PointF) new System.Drawing.Point(14, 12));
        ((Graphics) e.Graphics).DrawString(this.active_slots, new Font(Form1.UiFontFamily(this.font), 11f), (Brush) new SolidBrush(Color.FromArgb(198, 198, 205)), (PointF) new System.Drawing.Point(14, 46));
      }
      else
      {
        ((Graphics) e.Graphics).DrawString("Занятые слоты", new Font(Form1.UiFontSemibold(this.font), 15f), (Brush) new SolidBrush(Color.FromArgb(236, 236, 240 /*0xF0*/)), (PointF) new System.Drawing.Point(14, 12));
        ((Graphics) e.Graphics).DrawString(Form1.localStatusText, new Font(Form1.UiFontFamily(this.font), 10f), (Brush) new SolidBrush(Color.FromArgb(198, 198, 205)), (PointF) new System.Drawing.Point(14, 46));
      }
      linearGradientBrush.Dispose();
    }

         public void Add_picker()
    {
      if (this.pickerCount >= this.dateTimePicker.Length)
        return;

      if (this.background == null)
      {
          this.background = new PictureBox();
          this.background.Size = new System.Drawing.Size(300, 200);
      }

      // 1. Левый пикер (Дата и время) - делаем чуть шире (150px)
      this.dateTimePicker[this.pickerCount] = new Form1.DarkDateTimePicker();
      this.dateTimePicker[this.pickerCount].Location = new System.Drawing.Point(10, 50 + this.pickerCount * 30);
      this.dateTimePicker[this.pickerCount].Width = 150; 
      this.dateTimePicker[this.pickerCount].Format = DateTimePickerFormat.Custom;
      this.dateTimePicker[this.pickerCount].Anchor = AnchorStyles.Top | AnchorStyles.Left; 
      this.background.Controls.Add((Control)this.dateTimePicker[this.pickerCount]);

      // 2. Правый пикер (До какого часа)
      this.dateTimePicker_last[this.pickerCount] = new Form1.DarkDateTimePicker();
      this.dateTimePicker_last[this.pickerCount].Location = new System.Drawing.Point(165, 50 + this.pickerCount * 30); // Сдвигаем вправо из-за ширины левого
      this.dateTimePicker_last[this.pickerCount].Width = this.background.Width - 195; 
      this.dateTimePicker_last[this.pickerCount].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; 
      this.dateTimePicker_last[this.pickerCount].Format = DateTimePickerFormat.Custom;
      this.dateTimePicker_last[this.pickerCount].ShowUpDown = true;
      this.background.Controls.Add((Control)this.dateTimePicker_last[this.pickerCount]);

      if (this.font != null)
      {
          this.dateTimePicker[this.pickerCount].Font = new Font(Form1.UiFontFamily(this.font), 9f, FontStyle.Bold);
          this.dateTimePicker[this.pickerCount].CalendarFont = new Font(Form1.UiFontFamily(this.font), 9f, FontStyle.Bold);
          this.dateTimePicker_last[this.pickerCount].Font = new Font(Form1.UiFontFamily(this.font), 9f, FontStyle.Bold);
          this.dateTimePicker_last[this.pickerCount].CalendarFont = new Font(Form1.UiFontFamily(this.font), 9f, FontStyle.Bold);
      }
      
      this.dateTimePicker_last[this.pickerCount].MinDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
      this.dateTimePicker_last[this.pickerCount].Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
      this.dateTimePicker_last[this.pickerCount].CustomFormat = "до HH:00";
      
      this.dateTimePicker_last[this.pickerCount].SendToBack();
      this.dateTimePicker[this.pickerCount].ValueChanged += new EventHandler(this.Change_picker_value);
      
      this.dateTimePicker[this.pickerCount].MinDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
      
      // КОРОТКИЙ ФОРМАТ, ЧТОБЫ ВСЁ ВЛЕЗЛО (без слова ВРЕМЯ)
      this.dateTimePicker[this.pickerCount].CustomFormat = "dd.MM.yyyy  HH:00"; 
      
      DateTime dateTime3 = DateTime.Today;
      dateTime3 = dateTime3.AddDays(1.0);
      this.dateTimePicker[this.pickerCount].Value = dateTime3.AddHours((double) Random.Shared.Next(0, 23));
      
      // 3. Кнопка (стрелочка)
      this.succes[this.pickerCount] = new PictureBox();
      this.succes[this.pickerCount].Location = new System.Drawing.Point(this.background.Width - 30, 50 + this.pickerCount * 30);
      this.succes[this.pickerCount].Width = 20;
      this.succes[this.pickerCount].Height = this.dateTimePicker_last[this.pickerCount].Height;
      this.succes[this.pickerCount].Anchor = AnchorStyles.Top | AnchorStyles.Right; 
      this.succes[this.pickerCount].BorderStyle = BorderStyle.None;
      this.succes[this.pickerCount].BackColor = Color.Transparent;
      this.succes[this.pickerCount].SizeMode = PictureBoxSizeMode.StretchImage;
      
      if (Resources.down_arrow != null)
          this.succes[this.pickerCount].Image = (Image) Resources.down_arrow;
          
      this.background.Controls.Add((Control) this.succes[this.pickerCount]);
      this.dateTimePicker_last[this.pickerCount].SendToBack();
      this.succes[this.pickerCount].BringToFront();
      
      ++this.pickerCount;
    }

    private void Add_picker_Click(object sender, EventArgs e) => this.Add_picker();

    private void Delete_picker_Click(object sender, EventArgs e)
    {
      if (this.pickerCount <= 0)
        return;
      --this.pickerCount;
      this.background.Controls.Remove((Control) this.dateTimePicker[this.pickerCount]);
      this.dateTimePicker[this.pickerCount] = (DateTimePicker) null;
      this.background.Controls.Remove((Control) this.dateTimePicker_last[this.pickerCount]);
      this.dateTimePicker_last[this.pickerCount] = (DateTimePicker) null;
      this.background.Controls.Remove((Control) this.succes[this.pickerCount]);
      this.succes[this.pickerCount] = (PictureBox) null;
    }

    private void Change_picker_value(object sender, EventArgs e)
    {
      DateTimePicker dateTimePicker1 = (DateTimePicker) sender;
      DateTimePicker dateTimePicker2 = this.dateTimePicker_last[Array.IndexOf<DateTimePicker>(this.dateTimePicker, dateTimePicker1)];
      DateTime dateTime1 = dateTimePicker1.Value;
      int year = dateTime1.Year;
      dateTime1 = dateTimePicker1.Value;
      int month = dateTime1.Month;
      dateTime1 = dateTimePicker1.Value;
      int day;
      if (dateTime1.Hour == 23)
      {
        dateTime1 = dateTimePicker1.Value;
        day = dateTime1.Day + 1;
      }
      else
      {
        dateTime1 = dateTimePicker1.Value;
        day = dateTime1.Day;
      }
      dateTime1 = dateTimePicker1.Value;
      int hour = dateTime1.Hour != 23 ? 23 : 0;
      dateTime1 = dateTimePicker1.Value;
      int second = dateTime1.Second;
      DateTime dateTime2 = new DateTime(year, month, day, hour, 0, second);
      dateTimePicker2.Value = dateTime2;
    }
  }

  public class Capacity
  {
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int free { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int occupied { get; set; }
  }

  public class CapacityData
  {
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacity { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacityPortal { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacityPortalSpecial { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacityTSO { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacityTSOSpecial { get; set; }
  }

  public class TimeslotItem
  {
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string facilityId { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string facilityName { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string facilityNameEng { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string slotDate { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string slotTime { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacity { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacityPortal { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacityPortalSpecial { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacityTSO { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public Form1.Capacity capacityTSOSpecial { get; set; }
  }

  public class TimeslotResponse
  {
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public List<Form1.TimeslotItem> capacities { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public bool hasNextPage { get; set; }
  }

  public struct ReservationData
  {
    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string ReservationId { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string FacilityId { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string Email { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string Phone { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string VehicleId { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string RegNumber { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string VehicleType { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string SubType { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string SubTypeId { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string VehicleTypeId { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string Model { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string Brand { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string IsRF { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string Status { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string ScanDocName { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string ScanDocPath { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string ScanDocSize { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string ScanDocCreatedAt { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string TypeOfTransportation { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string LoadCapacity { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string LastName { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string FirstName { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string MiddleName { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string License { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string CountryId { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string ArrivalDatePlan { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int IntervalIndex { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int TransportType { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int ModeType { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public bool IsTso { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string EncryptedTso { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string CaptchaToken { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string Timeslot { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string licenseDateEnd { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public bool isCreateReservation { get; set; }
  }

  public static class FastLogger
  {
    public static void Log(string message)
    {
      // Записываем лог в файл, чтобы читать без проблем с кодировкой
      try 
      { 
        System.IO.File.AppendAllText("bot_debug_log.txt", $"{DateTime.Now:HH:mm:ss.fff} | {message}\n"); 
      } 
      catch { }

      Program.RuntimeLog("DEBUG", "Legacy", "Diagnostic", RuntimeLogger.SanitizeLegacyMessage(message));
    }
  }

  public class TokenRefreshManager
  {
    private CancellationTokenSource _cts;
    private Task _refreshTask;
    private static readonly TimeSpan[] CriticalTimesMoscow = new TimeSpan[2]
    {
      new TimeSpan(10, 0, 0),
      new TimeSpan(12, 0, 0)
    };
    private const int PreRefreshSeconds = 45;
    private static readonly TimeZoneInfo MoscowTZ = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public DateTime? TargetSlotDateTime { get; set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public int RefreshIntervalMs { get; set; } = 55000;

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public bool IsRunning { get; private set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public DateTime LastUpdate { get; private set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public DateTime LastForcedUpdate { get; private set; }

    [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public event Action<string> TokenUpdated;

    private DateTime GetMoscowNow()
    {
      return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Form1.TokenRefreshManager.MoscowTZ);
    }

    public void Start()
    {
      if (this.IsRunning)
        return;
      this._cts = new CancellationTokenSource();
      this.IsRunning = true;
      this._refreshTask = Task.Run((Action) (() => this.RefreshLoop(this._cts.Token)), this._cts.Token);
      this.Log("[TokenManager] Запущен (интервал: 55 сек, критические окна: 10:00/12:00 МСК)");
    }

    public void Stop()
    {
      if (!this.IsRunning)
        return;
      this._cts?.Cancel();
      try
      {
        this._refreshTask?.Wait(2000);
      }
      catch
      {
      }
      this._cts?.Dispose();
      this._cts = (CancellationTokenSource) null;
      this.IsRunning = false;
      this.Log("[TokenManager] Остановлен");
    }

    private bool IsInPreRefreshWindow(out int secondsUntilCritical)
    {
      secondsUntilCritical = int.MaxValue;
      DateTime moscowNow = this.GetMoscowNow();
      DateTime date = moscowNow.Date;
      foreach (TimeSpan timeSpan in Form1.TokenRefreshManager.CriticalTimesMoscow)
      {
        DateTime dateTime = date + timeSpan;
        if (dateTime <= moscowNow)
          dateTime = dateTime.AddDays(1.0);
        double totalSeconds = (dateTime - moscowNow).TotalSeconds;
        if (totalSeconds > 0.0 && totalSeconds <= 45.0)
        {
          secondsUntilCritical = (int) totalSeconds;
          return true;
        }
        secondsUntilCritical = (int) Math.Min((double) secondsUntilCritical, totalSeconds);
      }
      return false;
    }

    private void RefreshLoop(CancellationToken token)
    {
      while (!token.IsCancellationRequested)
      {
        try
        {
          if (!this.TargetSlotDateTime.HasValue)
          {
            Thread.Sleep(1000);
          }
          else
          {
            bool flag = false;
            int secondsUntilCritical = 0;
            if (this.IsInPreRefreshWindow(out secondsUntilCritical) && DateTime.Now - this.LastForcedUpdate > TimeSpan.FromSeconds(30.0))
            {
              flag = true;
              this.Log($"[TokenManager] Критическое окно: обновление за {secondsUntilCritical}с до {(secondsUntilCritical <= 30 ? "10:00" : "12:00")} МСК");
            }
            if (flag || (DateTime.Now - this.LastUpdate).TotalMilliseconds >= (double) this.RefreshIntervalMs)
            {
              DefaultInterpolatedStringHandler interpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
              interpolatedStringHandler.AppendLiteral("[TokenManager] Вызов Alg_cap_New для ");
              ref DefaultInterpolatedStringHandler local = ref interpolatedStringHandler;
              DateTime? targetSlotDateTime = this.TargetSlotDateTime;
              DateTime dateTime = targetSlotDateTime.Value;
              local.AppendFormatted<DateTime>(dateTime, "HH:mm");
              interpolatedStringHandler.AppendLiteral(" ");
              interpolatedStringHandler.AppendFormatted(flag ? "[ФОРС]" : "[ПЛАН]");
              this.Log(interpolatedStringHandler.ToStringAndClear());
              targetSlotDateTime = this.TargetSlotDateTime;
              string str = Form1.Alg_cap_New(targetSlotDateTime.Value);
              if (str != "error" && str != "repeat" && !string.IsNullOrEmpty(str))
              {
                this.LastUpdate = DateTime.Now;
                if (flag)
                  this.LastForcedUpdate = DateTime.Now;
                Action<string> tokenUpdated = this.TokenUpdated;
                if (tokenUpdated != null)
                  tokenUpdated(str);
                this.Log($"[TokenManager] Токен обновлён: {str.Substring(0, Math.Min(8, str.Length))}...");
              }
              else
              {
                this.Log("[TokenManager] Неудача: response=" + str);
                Thread.Sleep(5000);
              }
            }
            int num = !this.IsInPreRefreshWindow(out secondsUntilCritical) ? Math.Min(Math.Max(1000, (int) ((double) this.RefreshIntervalMs - (DateTime.Now - this.LastUpdate).TotalMilliseconds)), 10000) : 1000;
            for (int index = 0; index < num; index += 100)
            {
              if (!token.IsCancellationRequested)
                Thread.Sleep(100);
              else
                break;
            }
          }
        }
        catch (OperationCanceledException ex)
        {
          break;
        }
        catch (Exception ex)
        {
          this.Log("[TokenManager] Ошибка: " + ex.Message);
          Thread.Sleep(3000);
        }
      }
    }

    private void Log(string msg)
    {
    }

    ~TokenRefreshManager() => this.Stop();
  }

  public static class EventName
  {
    public const string ResponseReceivedExtraInfo = "responseReceivedExtraInfo";
    public const string ResponseReceived = "responseReceived";
  }

  public class TileMatcher : IDisposable
  {
    private readonly AKAZE _detector;
    private readonly BFMatcher _matcher;
    private readonly float _matchRatioThreshold = 0.75f;
    private readonly double _ransacThreshold = 5.0;
    private readonly int _minInliers = 4;

    public TileMatcher()
    {
      this._detector = AKAZE.Create();
      this._matcher = new BFMatcher(NormTypes.Hamming);
    }

    private static Mat PreprocessInternal(Mat src)
    {
      Mat mat = src.Channels() == 1 ? src.Clone() : new Mat();
      if (src.Channels() != 1)
        Cv2.CvtColor((InputArray) src, (OutputArray) mat, ColorConversionCodes.BGR2GRAY);
      using (CLAHE clahe = Cv2.CreateCLAHE(10.0, new OpenCvSharp.Size?(new OpenCvSharp.Size(8, 8))))
      {
        Mat dst = new Mat();
        clahe.Apply((InputArray) mat, (OutputArray) dst);
        mat.Dispose();
        return dst;
      }
    }

    public (KeyPoint[], Mat) ComputeFeatures(Bitmap tile)
    {
      using (Mat mat = tile.ToMat())
      {
        using (Mat image = Form1.TileMatcher.PreprocessInternal(mat))
        {
          Mat descriptors = new Mat();
          KeyPoint[] keypoints = (KeyPoint[]) null;
          this._detector.DetectAndCompute((InputArray) image, (InputArray) null, out keypoints, (OutputArray) descriptors);
          return (keypoints, descriptors.Clone());
        }
      }
    }

    public double CompareTiles(KeyPoint[] kps1, Mat desc1, KeyPoint[] kps2, Mat desc2)
    {
      if (kps1 == null || kps2 == null || desc1 == null || desc2 == null || kps1.Length < this._minInliers || kps2.Length < this._minInliers)
        return 0.0;
      DMatch[][] dmatchArray1 = this._matcher.KnnMatch(desc1, desc2, 2);
      List<DMatch> dmatchList = new List<DMatch>();
      foreach (DMatch[] dmatchArray2 in dmatchArray1)
      {
        if (dmatchArray2.Length >= 2 && (double) dmatchArray2[0].Distance < (double) this._matchRatioThreshold * (double) dmatchArray2[1].Distance)
          dmatchList.Add(dmatchArray2[0]);
      }
      if (dmatchList.Count < this._minInliers)
        return 0.0;
      Point2f[] array1 = new Point2f[dmatchList.Count];
      Point2f[] array2 = new Point2f[dmatchList.Count];
      for (int index = 0; index < dmatchList.Count; ++index)
      {
        array1[index] = new Point2f(kps1[dmatchList[index].QueryIdx].Pt.X, kps1[dmatchList[index].QueryIdx].Pt.Y);
        array2[index] = new Point2f(kps2[dmatchList[index].TrainIdx].Pt.X, kps2[dmatchList[index].TrainIdx].Pt.Y);
      }
      using (Mat mat = new Mat())
      {
        using (Cv2.FindHomography(InputArray.Create<Point2f>(array1), InputArray.Create<Point2f>(array2), HomographyMethods.Ransac, this._ransacThreshold, (OutputArray) mat))
          return mat.Rows > 0 ? (double) Cv2.CountNonZero((InputArray) mat) : 0.0;
      }
    }

    public void Dispose()
    {
      this._detector?.Dispose();
      this._matcher?.Dispose();
    }
  }

  private static readonly object _captchaLogLock = new object();

  private static void SaveCaptchaJson(string jsonResponse, string tag = "v2")
  {
    if (string.IsNullOrWhiteSpace(jsonResponse))
      return;

    try
    {
      // Папка для логов рядом с exe: captcha_logs/yyyy-MM-dd/
      string dayFolder = Path.Combine(
        Form1.exeDirectory,
        "captcha_logs",
        DateTime.Now.ToString("yyyy-MM-dd"));

      Directory.CreateDirectory(dayFolder);

      // Имя: v2_2026-11-12_14-35-12-123_<короткий хеш>.json
      // Хеш — чтобы не было коллизий при одинаковых миллисекундах
      string hash;
      using (var sha = SHA256.Create())
      {
        byte[] bytes = Encoding.UTF8.GetBytes(jsonResponse);
        hash = BitConverter.ToString(sha.ComputeHash(bytes))
          .Replace("-", "")
          .Substring(0, 12);
      }

      string fileName = $"{tag}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss-fff}_{hash}.json";
      string fullPath = Path.Combine(dayFolder, fileName);

      // lock — на случай параллельных вызовов из разных потоков
      lock (_captchaLogLock)
      {
        File.WriteAllText(fullPath, jsonResponse, Encoding.UTF8);
      }
    }
    catch (Exception ex)
    {
      // не даём логу уронить основной пайплайн
      System.Console.WriteLine("[SaveCaptchaJson] " + ex.Message);
    }
  }
  
  public class CaptchaParser
  {
    private static readonly object ConsoleLock = new object();

    public static (List<Form1.CaptchaParser.CaptchaVariant>, Form1.CaptchaParser.CaptchaResponse) ParseAndCombine(
      string jsonResponse)
    {
      
      SaveCaptchaJson(jsonResponse, "v2");
      
      List<Form1.CaptchaParser.CaptchaVariant> captchaVariantList = new List<Form1.CaptchaParser.CaptchaVariant>();
      Form1.CaptchaParser.CaptchaResponse captchaResponse = new Form1.CaptchaParser.CaptchaResponse();
      try
      {
        captchaResponse = JsonSerializer.Deserialize<Form1.CaptchaParser.CaptchaResponse>(jsonResponse, new JsonSerializerOptions()
        {
          PropertyNameCaseInsensitive = true
        });
        Form1.CaptchaParser.Puzzle puzzle = captchaResponse?.Front ?? captchaResponse?.Puzzle;
        if (puzzle?.Tiles == null || puzzle.VariantsCapture == null)
          return (captchaVariantList, new Form1.CaptchaParser.CaptchaResponse());
        Dictionary<string, Bitmap> dictionary = new Dictionary<string, Bitmap>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase);
        foreach (Form1.CaptchaParser.Tile tile in puzzle.Tiles)
        {
          if (!string.IsNullOrEmpty(tile.ImageData) && !dictionary.ContainsKey(tile.TileId))
            dictionary[tile.TileId] = Form1.CaptchaParser.Base64ToBitmap(tile.ImageData);
        }
        foreach (List<string> stringList1 in puzzle.VariantsCapture)
        {
          List<Bitmap> images = new List<Bitmap>();
          List<string> stringList2 = new List<string>();
          foreach (string key in stringList1)
          {
            Bitmap bitmap;
            if (dictionary.TryGetValue(key, out bitmap) && bitmap != null)
            {
              images.Add(bitmap);
              stringList2.Add(key);
            }
          }
          if (images.Count > 0)
          {
            int num = images.Count == 9 ? 3 : (images.Count == 16 /*0x10*/ ? 4 : 3);
            string bgColor = "#1e1e1e";
            Bitmap bitmap = Form1.CaptchaParser.CombineImagesInGrid(images, bgColor, num, num);
            if (bitmap != null)
              captchaVariantList.Add(new Form1.CaptchaParser.CaptchaVariant()
              {
                CombinedImage = bitmap,
                TileIds = stringList2
              });
          }
        }
      }
      catch (Exception ex)
      {
        System.Console.WriteLine("Error: " + ex.Message);
      }
      return (captchaVariantList, captchaResponse);
    }

    private static Bitmap Base64ToBitmap(string base64)
    {
      try
      {
        int num = base64.IndexOf(',');
        if (num >= 0)
          base64 = base64.Substring(num + 1);
        using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(base64)))
        {
          Image original = Image.FromStream((Stream) memoryStream);
          return (original is Bitmap ? (Bitmap) original : (Bitmap) null) ?? new Bitmap(original);
        }
      }
      catch
      {
        return (Bitmap) null;
      }
    }

    private static Bitmap CombineImagesInGrid(
      List<Bitmap> images,
      string bgColor,
      int columns = 4,
      int rows = 4)
    {
      if (images == null || images.Count == 0)
        return (Bitmap) null;
      int num1 = columns * rows;
      while (images.Count < num1)
        images.Add(new Bitmap(1, 1));
      int[] source1 = new int[columns];
      int[] source2 = new int[rows];
      for (int index1 = 0; index1 < rows; ++index1)
      {
        for (int index2 = 0; index2 < columns; ++index2)
        {
          int index3 = index1 * columns + index2;
          if (index3 < images.Count && images[index3] != null)
          {
            source1[index2] = Math.Max(source1[index2], images[index3].Width);
            source2[index1] = Math.Max(source2[index1], images[index3].Height);
          }
        }
      }
      int width = ((IEnumerable<int>) source1).Sum();
      int height = ((IEnumerable<int>) source2).Sum();
      Color color = ColorTranslator.FromHtml(bgColor);
      Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
      using (Graphics graphics = Graphics.FromImage((Image) bitmap))
      {
        graphics.Clear(color);
        graphics.CompositingQuality = CompositingQuality.HighSpeed;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.SmoothingMode = SmoothingMode.HighSpeed;
        int num2 = 0;
        for (int index4 = 0; index4 < columns; ++index4)
        {
          int num3 = 0;
          for (int index5 = 0; index5 < rows; ++index5)
          {
            int index6 = index5 * columns + index4;
            if (index6 < images.Count && images[index6] != null)
            {
              Bitmap image = images[index6];
              int x = num2 + (source1[index4] - image.Width) / 2;
              int y = num3 + (source2[index5] - image.Height) / 2;
              graphics.DrawImage((Image) image, x, y, image.Width, image.Height);
              num3 += source2[index5];
            }
          }
          num2 += source1[index4];
        }
        return bitmap;
      }
    }

    public static void SaveVariants(
      List<Form1.CaptchaParser.CaptchaVariant> variants,
      string outputFolder)
    {
      Directory.CreateDirectory(outputFolder);
      string str1 = new Random().Next().ToString();
      for (int index = 0; index < variants.Count; ++index)
      {
        Form1.CaptchaParser.CaptchaVariant variant = variants[index];
        int count = variant.TileIds.Count;
        if (true)
          ;
        string str2;
        switch (count)
        {
          case 9:
            str2 = "3_";
            break;
          case 16 /*0x10*/:
            str2 = "4_";
            break;
          default:
            str2 = "";
            break;
        }
        if (true)
          ;
        string str3 = $"{str2}captcha_variant_{index + 1}_{str1}.png";
        string filename = Path.Combine(outputFolder, str3);
        variant.CombinedImage.Save(filename, ImageFormat.Png);
        System.Console.WriteLine($"Saved: {str3} [{string.Join(", ", (IEnumerable<string>) variant.TileIds)}]");
      }
    }

    private static Bitmap SharpenImage(Bitmap src, float amount = 1.5f, int radius = 1)
    {
      using (Mat mat1 = src.ToMat())
      {
        using (Mat mat2 = new Mat())
        {
          Cv2.GaussianBlur((InputArray) mat1, (OutputArray) mat2, new OpenCvSharp.Size(radius * 2 + 1, radius * 2 + 1), 0.0);
          using (Mat mat3 = new Mat())
          {
            Cv2.AddWeighted((InputArray) mat1, 1.0 + (double) amount, (InputArray) mat2, 0.0 - (double) amount, 0.0, (OutputArray) mat3);
            return mat3.ToBitmap();
          }
        }
      }
    }

    private static void RemoveWhiteNoise(List<Bitmap> tiles, string mode = "fast", int strength = 3)
    {
      if (tiles == null || tiles.Count == 0)
        return;
      for (int index = 0; index < tiles.Count; ++index)
      {
        using (Mat mat1 = tiles[index].ToMat())
        {
          using (Mat mat2 = new Mat())
          {
            if (mode.Equals("fast", StringComparison.OrdinalIgnoreCase))
            {
              int ksize = Math.Max(3, strength % 2 == 1 ? strength : strength + 1);
              Cv2.MedianBlur((InputArray) mat1, (OutputArray) mat2, ksize);
            }
            else
            {
              double h = (double) strength * 1.5;
              Cv2.FastNlMeansDenoisingColored((InputArray) mat1, (OutputArray) mat2, (float) h, (float) (h * 0.8));
            }
            tiles[index].Dispose();
            tiles[index] = mat2.ToBitmap();
          }
        }
      }
    }

    private static bool IsImageBlurred(Mat image, double threshold = 100.0)
    {
      using (Mat mat1 = image.Channels() == 1 ? image.Clone() : new Mat())
      {
        if (image.Channels() != 1)
          Cv2.CvtColor((InputArray) image, (OutputArray) mat1, ColorConversionCodes.BGR2GRAY);
        using (Mat mat2 = new Mat())
        {
          Cv2.Laplacian((InputArray) mat1, (OutputArray) mat2, (MatType) 6);
          Scalar mean = new Scalar();
          Scalar stddev = new Scalar();
          Cv2.MeanStdDev((InputArray) mat2, out mean, out stddev);
          bool flag = stddev.Val0 < threshold;
          mat1.Dispose();
          return flag;
        }
      }
    }

    public static List<Bitmap> SplitCombinedIntoTiles(Bitmap combined, int columns = 3, int rows = 3)
    {
      List<Bitmap> bitmapList = new List<Bitmap>();
      int num1 = combined.Width / columns;
      int num2 = combined.Height / rows;
      int num3 = combined.Width % columns;
      int num4 = combined.Height % rows;
      for (int index1 = 0; index1 < rows; ++index1)
      {
        for (int index2 = 0; index2 < columns; ++index2)
        {
          int width = num1 + (index2 < num3 ? 1 : 0);
          int height = num2 + (index1 < num4 ? 1 : 0);
          System.Drawing.Rectangle rect = new System.Drawing.Rectangle(index2 * num1 + Math.Min(index2, num3), index1 * num2 + Math.Min(index1, num4), width, height);
          bitmapList.Add(combined.Clone(rect, combined.PixelFormat));
        }
      }
      return bitmapList;
    }

    private static void AlignTilesTone(
      List<Bitmap> tiles,
      double targetLightness = -1.0,
      double targetContrast = -1.0)
    {
      if (tiles == null || tiles.Count == 0)
        return;
      List<(double meanL, double stdL, Mat mat)> source = new List<(double meanL, double stdL, Mat)>();
      Scalar mean = new Scalar();
      Scalar stddev = new Scalar();
      foreach (Bitmap tile in tiles)
      {
        using (Mat mat1 = tile.ToMat())
        {
          using (Mat mat2 = new Mat())
          {
            Cv2.CvtColor((InputArray) mat1, (OutputArray) mat2, ColorConversionCodes.BGR2Lab);
            using (Mat mat3 = new Mat())
            {
              Cv2.ExtractChannel((InputArray) mat2, (OutputArray) mat3, 0);
              Cv2.MeanStdDev((InputArray) mat3, out mean, out stddev);
              source.Add((mean.Val0, stddev.Val0, mat2.Clone()));
              mat2.Dispose();
            }
          }
        }
      }
      double val0_1 = targetLightness >= 0.0 ? targetLightness : source.Average(s => s.meanL);
      double val0_2 = Math.Max(targetContrast >= 0.0 ? targetContrast : source.Average(s => s.stdL), 1.0);
      double minVal = 0.0;
      double maxVal = 0.0;
      for (int index = 0; index < tiles.Count; ++index)
      {
        (double val0_3, double val0_4, Mat mat4) = source[index];
        using (Mat dst = new Mat())
        {
          Cv2.ExtractChannel((InputArray) mat4, (OutputArray) dst, 0);
          using (Mat mat5 = new Mat())
          {
            dst.ConvertTo((OutputArray) mat5, (MatType) 5);
            Cv2.Subtract((InputArray) mat5, new Scalar(val0_3), (OutputArray) mat5);
            Cv2.Divide((InputArray)mat5, (InputArray)new Scalar(val0_4), (OutputArray)mat5, dtype: (MatType)(-1));
            Cv2.Multiply((InputArray) mat5, (InputArray) new Scalar(val0_2), (OutputArray) mat5);
            Cv2.Add((InputArray) mat5, (InputArray) new Scalar(val0_1), (OutputArray) mat5);
            Cv2.MinMaxLoc((InputArray) mat5, out minVal, out maxVal);
            if (minVal < 0.0 || maxVal > (double) byte.MaxValue)
            {
              Cv2.Min(mat5, (double) byte.MaxValue, mat5);
              Cv2.Max(mat5, 0.0, mat5);
            }
            mat5.ConvertTo((OutputArray) mat5, (MatType) 0);
            Mat mat6 = new Mat();
            Cv2.InsertChannel((InputArray) mat5, (InputOutputArray) mat4, 0);
            try
            {
              Cv2.CvtColor((InputArray) mat4, (OutputArray) mat6, ColorConversionCodes.Lab2BGR);
              Bitmap bitmap = mat6.ToBitmap();
              tiles[index].Dispose();
              tiles[index] = bitmap;
              mat4.Dispose();
              dst.Dispose();
              mat5.Dispose();
              mat6.Dispose();
            }
            finally
            {
              mat6?.Dispose();
            }
          }
        }
      }
      foreach ((double, double, Mat) valueTuple in source)
        valueTuple.Item3?.Dispose();
    }

    public static List<Bitmap> PreprocessTiles(
      List<Bitmap> tiles,
      double blurThreshold = 100.0,
      OpenCvSharp.Size blurKernel = default (OpenCvSharp.Size),
      double blurSigma = 1.5,
      bool alignTone = true,
      double targetLightness = -1.0,
      double targetContrast = -1.0,
      bool denoise = true,
      string denoiseMode = "fast",
      int denoiseStrength = 5,
      bool sharpen = true,
      float sharpenAmount = 1.5f)
    {
      if (tiles == null || tiles.Count == 0)
        return tiles;
      if (blurKernel.Width == 0)
        blurKernel = new OpenCvSharp.Size(5, 5);
      List<Bitmap> tiles1 = new List<Bitmap>(tiles.Count);
      foreach (Bitmap tile in tiles)
      {
        using (Mat mat1 = tile.ToMat())
        {
          bool flag = Form1.CaptchaParser.IsImageBlurred(mat1, blurThreshold);
          Bitmap bitmap;
          if (sharpen && !flag)
            bitmap = Form1.CaptchaParser.SharpenImage(tile, sharpenAmount);
          else if (!flag)
          {
            using (Mat mat2 = new Mat())
            {
              Cv2.GaussianBlur((InputArray) mat1, (OutputArray) mat2, blurKernel, blurSigma, blurSigma);
              bitmap = mat2.ToBitmap();
            }
          }
          else
            bitmap = new Bitmap((Image) tile);
          tiles1.Add(bitmap);
          tile.Dispose();
        }
      }
      if (alignTone && tiles1.Count > 1)
        Form1.CaptchaParser.AlignTilesTone(tiles1, targetLightness, targetContrast);
      if (denoise)
        Form1.CaptchaParser.RemoveWhiteNoise(tiles1, denoiseMode, denoiseStrength);
      return tiles1;
    }

    public static Bitmap PreprocessCombinedImage(
      Bitmap combined,
      int gridSize,
      Form1.CaptchaParser.PreprocessingOptions opts)
    {
      Stopwatch stopwatch = new Stopwatch();
      stopwatch.Start();
      List<Bitmap> tiles = Form1.CaptchaParser.SplitCombinedIntoTiles(combined, gridSize, gridSize);
      List<Bitmap> images = Form1.CaptchaParser.PreprocessTiles(tiles, opts.BlurThreshold, opts.BlurKernel, opts.BlurSigma, opts.AlignTone, opts.TargetLightness, opts.TargetContrast, opts.Denoise, opts.DenoiseMode, opts.DenoiseStrength, opts.Sharpen, opts.SharpenAmount);
      Bitmap bitmap = Form1.CaptchaParser.CombineImagesInGrid(images, "#1e1e1e", gridSize, gridSize);
      foreach (Image image in images)
        image.Dispose();
      foreach (Image image in tiles)
        image.Dispose();
      stopwatch.Stop();
      return bitmap;
    }

    public static void ProcessRefsWithBlurAndToneAlign(
      string refsFolder,
      string outputFolder = "refs_blurred",
      double blurThreshold = 100.0,
      OpenCvSharp.Size blurKernel = default (OpenCvSharp.Size),
      double blurSigma = 1.5,
      bool alignTone = true,
      double targetLightness = -1.0,
      double targetContrast = -1.0,
      bool denoise = true,
      string denoiseMode = "fast",
      int denoiseStrength = 5,
      bool sharpen = true,
      float sharpenAmount = 1.5f)
    {
      if (blurKernel.Width == 0)
        blurKernel = new OpenCvSharp.Size(5, 5);
      Directory.CreateDirectory(outputFolder);
      string[] array = ((IEnumerable<string>) Directory.GetFiles(refsFolder, "*.png")).Concat<string>((IEnumerable<string>) Directory.GetFiles(refsFolder, "*.jpg")).Concat<string>((IEnumerable<string>) Directory.GetFiles(refsFolder, "*.jpeg")).ToArray<string>();
      System.Console.WriteLine($"Processing refs: {array.Length} files");
      string[] source = array;
      ParallelOptions parallelOptions1 = new ParallelOptions();
      parallelOptions1.MaxDegreeOfParallelism = Environment.ProcessorCount;
      Action<string> body1 = (Action<string>) (filePath =>
      {
        try
        {
          string fileName = Path.GetFileName(filePath);
          string withoutExtension = Path.GetFileNameWithoutExtension(filePath);
          int num = fileName.StartsWith("4") ? 4 : (fileName.StartsWith("3") ? 3 : 4);
          if (num != 4)
            return;
          using (Bitmap combined = new Bitmap(filePath))
          {
            List<Bitmap> tiles = Form1.CaptchaParser.SplitCombinedIntoTiles(combined, num, num);
            List<Bitmap> processedTiles = new List<Bitmap>(tiles.Count);
            int blurredCount = 0;
            int sharpenedCount = 0;
            int count = tiles.Count;
            ParallelOptions parallelOptions2 = new ParallelOptions();
            parallelOptions2.MaxDegreeOfParallelism = 4;
            Action<int> body2 = (Action<int>) (i =>
            {
              using (Mat mat3 = tiles[i].ToMat())
              {
                bool flag = Form1.CaptchaParser.IsImageBlurred(mat3, blurThreshold);
                Bitmap bitmap;
                if (sharpen && !flag)
                {
                  bitmap = Form1.CaptchaParser.SharpenImage(tiles[i], sharpenAmount);
                  ++sharpenedCount;
                }
                else if (!flag)
                {
                  using (Mat mat4 = new Mat())
                  {
                    Cv2.GaussianBlur((InputArray) mat3, (OutputArray) mat4, blurKernel, blurSigma, blurSigma);
                    bitmap = mat4.ToBitmap();
                    ++blurredCount;
                  }
                }
                else
                  bitmap = new Bitmap((Image) tiles[i]);
                lock (processedTiles)
                  processedTiles.Add(bitmap);
                tiles[i].Dispose();
              }
            });
            Parallel.For(0, count, parallelOptions2, body2);
            if (alignTone && processedTiles.Count > 1)
              Form1.CaptchaParser.AlignTilesTone(processedTiles, targetLightness, targetContrast);
            if (denoise)
              Form1.CaptchaParser.RemoveWhiteNoise(processedTiles, denoiseMode, denoiseStrength);
            Bitmap bitmap1 = Form1.CaptchaParser.CombineImagesInGrid(processedTiles, "#1e1e1e", num, num);
            string str1 = sharpen ? "_(sharp)" : "_(blur)";
            string str2 = $"4_{withoutExtension}{str1}.png";
            string filename = Path.Combine(outputFolder, str2);
            bitmap1.Save(filename, ImageFormat.Png);
            System.Console.WriteLine($"Done: {fileName} -> {str2} | Blur:{blurredCount} Sharp:{sharpenedCount}/{tiles.Count}");
            bitmap1.Dispose();
            foreach (Image image in processedTiles)
              image.Dispose();
          }
        }
        catch (Exception ex)
        {
          System.Console.WriteLine($"Error {Path.GetFileName(filePath)}: {ex.Message}");
        }
      });
      Parallel.ForEach<string>((IEnumerable<string>) source, parallelOptions1, body1);
      System.Console.WriteLine("Finished. Output: " + outputFolder);
    }

    public static List<Form1.CaptchaParser.ReferenceSet> LoadReferenceSets(
      string refsFolder,
      Form1.TileMatcher matcher,
      bool applyPreprocessing = true,
      #nullable enable
      Form1.CaptchaParser.PreprocessingOptions? preprocessOpts = null,
      bool cacheCombinedFeatures = false)
    {
      List<Form1.CaptchaParser.ReferenceSet> sets = new List<Form1.CaptchaParser.ReferenceSet>();
      string[] array = ((IEnumerable<string>) Directory.GetFiles(refsFolder, "*.png")).Concat<string>((IEnumerable<string>) Directory.GetFiles(refsFolder, "*.jpg")).Concat<string>((IEnumerable<string>) Directory.GetFiles(refsFolder, "*.jpeg")).ToArray<string>();
      Form1.CaptchaParser.PreprocessingOptions opts = preprocessOpts ?? Form1.CaptchaParser.PreprocessingOptions.Default;
      string[] source = array;
      ParallelOptions parallelOptions = new ParallelOptions();
      parallelOptions.MaxDegreeOfParallelism = Environment.ProcessorCount;
      Action<string> body = (Action<string>) (filePath =>
      {
        try
        {
          string fileName = Path.GetFileName(filePath);
          string withoutExtension = Path.GetFileNameWithoutExtension(filePath);
          int num1 = fileName.StartsWith("4") ? 4 : (fileName.StartsWith("3") ? 3 : 4);
          using (Bitmap bitmap1 = new Bitmap(filePath))
          {
            List<Bitmap> tiles = Form1.CaptchaParser.SplitCombinedIntoTiles(bitmap1, num1, num1);
            List<Bitmap> bitmapList = applyPreprocessing ? Form1.CaptchaParser.PreprocessTiles(tiles, opts.BlurThreshold, opts.BlurKernel, opts.BlurSigma, opts.AlignTone, opts.TargetLightness, opts.TargetContrast, opts.Denoise, opts.DenoiseMode, opts.DenoiseStrength, opts.Sharpen, opts.SharpenAmount) : tiles;
            Dictionary<int, (KeyPoint[], Mat)> dictionary = new Dictionary<int, (KeyPoint[], Mat)>();
            int num2 = num1 * num1;
            for (int index = 0; index < num2; ++index)
            {
              dictionary[index] = matcher.ComputeFeatures(bitmapList[index]);
              bitmapList[index].Dispose();
            }
            Form1.CaptchaParser.ReferenceSet referenceSet1 = new Form1.CaptchaParser.ReferenceSet()
            {
              Id = withoutExtension,
              GridSize = num1,
              FeaturesCache = dictionary
            };
            Bitmap bmp = referenceSet1.CombinedImageProcessed ?? bitmap1;
            referenceSet1.FastHash = Form1.CaptchaParser.ComputeFastHash(bmp);
            referenceSet1.ColorHistogram = Form1.CaptchaParser.ComputeColorHistogram(bmp);
            if (cacheCombinedFeatures)
            {
              Form1.CaptchaParser.ReferenceSet referenceSet2 = referenceSet1;
              Bitmap bitmap2 = applyPreprocessing ? Form1.CaptchaParser.PreprocessCombinedImage(bitmap1, num1, opts) : new Bitmap((Image) bitmap1);
              Bitmap bitmap3;
              Bitmap bitmap4 = bitmap3 = bitmap2;
              referenceSet2.CombinedImageProcessed = bitmap3;
              Bitmap tile = bitmap4;
              referenceSet1.CombinedFeatures = matcher.ComputeFeatures(tile);
            }
            lock (sets)
            {
              sets.Add(referenceSet1);
              System.Console.WriteLine($"[REF] Loaded: {withoutExtension} ({num1}x{num1})");
            }
            tiles.ForEach((Action<Bitmap>) (t => t?.Dispose()));
          }
        }
        catch (Exception ex)
        {
          System.Console.WriteLine($"Skipped {Path.GetFileName(filePath)}: {ex.Message}");
        }
      });
      Parallel.ForEach<string>((IEnumerable<string>) source, parallelOptions, body);
      System.Console.WriteLine($"Loaded ref sets: {sets.Count}");
      return sets;
    }

    public static 
    #nullable disable
    Form1.CaptchaParser.MatchScore FindBestReferenceFromTiles(
      Bitmap[] candidateTiles,
      List<Form1.CaptchaParser.ReferenceSet> references,
      Form1.TileMatcher matcher,
      double minTileScore = 3.0,
      int candidateGridSize = 3,
      bool applyPreprocessing = true,
      #nullable enable
      Form1.CaptchaParser.PreprocessingOptions? preprocessOpts = null)
    {
      int expectedTiles = candidateGridSize * candidateGridSize;
      if (candidateTiles.Length != expectedTiles)
        throw new ArgumentException($"Expected {expectedTiles} tiles for {candidateGridSize}x{candidateGridSize}");
      List<Bitmap> list = ((IEnumerable<Bitmap>) candidateTiles).Select<Bitmap, Bitmap>((Func<Bitmap, Bitmap>) (t => new Bitmap((Image) t))).ToList<Bitmap>();
      Form1.CaptchaParser.PreprocessingOptions preprocessingOptions = preprocessOpts ?? Form1.CaptchaParser.PreprocessingOptions.Default;
      List<Bitmap> bitmapList = applyPreprocessing ? Form1.CaptchaParser.PreprocessTiles(list, preprocessingOptions.BlurThreshold, preprocessingOptions.BlurKernel, preprocessingOptions.BlurSigma, preprocessingOptions.AlignTone, preprocessingOptions.TargetLightness, preprocessingOptions.TargetContrast, preprocessingOptions.Denoise, preprocessingOptions.DenoiseMode, preprocessingOptions.DenoiseStrength, preprocessingOptions.Sharpen, preprocessingOptions.SharpenAmount) : list;
      (KeyPoint[], Mat)[] candidateFeatures = new (KeyPoint[], Mat)[expectedTiles];
      for (int index = 0; index < expectedTiles; ++index)
        candidateFeatures[index] = matcher.ComputeFeatures(bitmapList[index]);
      List<Form1.CaptchaParser.MatchScore> results = new List<Form1.CaptchaParser.MatchScore>();
      object lockObj = new object();
      IEnumerable<Form1.CaptchaParser.ReferenceSet> source1 = references.Where<Form1.CaptchaParser.ReferenceSet>((Func<Form1.CaptchaParser.ReferenceSet, bool>) (r => r.GridSize == candidateGridSize));
      ParallelOptions parallelOptions = new ParallelOptions();
      parallelOptions.MaxDegreeOfParallelism = Environment.ProcessorCount;
      Action<Form1.CaptchaParser.ReferenceSet> body = (Action<Form1.CaptchaParser.ReferenceSet>) (reference =>
      {
        double num1 = 0.0;
        double[] source2 = new double[expectedTiles];
        for (int key = 0; key < expectedTiles; ++key)
        {
          (KeyPoint[] kps1_2, Mat desc1_2) = candidateFeatures[key];
          (KeyPoint[] kps2_2, Mat desc2_2) = reference.FeaturesCache[key];
          num1 += source2[key] = matcher.CompareTiles(kps1_2, desc1_2, kps2_2, desc2_2);
        }
        int num2 = ((IEnumerable<double>) source2).Count<double>((Func<double, bool>) (s => s >= minTileScore));
        lock (lockObj)
          results.Add(new Form1.CaptchaParser.MatchScore()
          {
            ReferenceId = reference.Id,
            TotalScore = num1,
            TileScores = source2,
            MatchedTiles = num2
          });
      });
      Parallel.ForEach<Form1.CaptchaParser.ReferenceSet>(source1, parallelOptions, body);
      foreach ((KeyPoint[], Mat) valueTuple in candidateFeatures)
        valueTuple.Item2?.Dispose();
      foreach (Bitmap bitmap in bitmapList)
        bitmap?.Dispose();
      foreach (Bitmap bitmap in list)
        bitmap?.Dispose();
      if (results.Count == 0)
        return new Form1.CaptchaParser.MatchScore()
        {
          ReferenceId = "NONE",
          TotalScore = 0.0,
          TileScores = new double[expectedTiles],
          MatchedTiles = 0
        };
      Form1.CaptchaParser.MatchScore referenceFromTiles = results.OrderByDescending<Form1.CaptchaParser.MatchScore, double>((Func<Form1.CaptchaParser.MatchScore, double>) (r => r.TotalScore)).First<Form1.CaptchaParser.MatchScore>();
      System.Console.WriteLine($"[MATCH] {referenceFromTiles.ReferenceId} | Score: {referenceFromTiles.TotalScore:F1} | Matched: {referenceFromTiles.MatchedTiles}/{expectedTiles}");
      return referenceFromTiles;
    }

    public static 
    #nullable disable
    Form1.CaptchaParser.FullImageMatchResult FindBestReferenceFullImage(
      Bitmap candidateCombined,
      List<Form1.CaptchaParser.ReferenceSet> references,
      Form1.TileMatcher matcher,
      bool applyPreprocessing = true,
      #nullable enable
      Form1.CaptchaParser.PreprocessingOptions? preprocessOpts = null,
      int gridSize = 4,
      int prefilterTopK = 20)
    {
      Form1.CaptchaParser.PreprocessingOptions opts = preprocessOpts ?? Form1.CaptchaParser.PreprocessingOptions.Default;
      Bitmap bitmap = applyPreprocessing ? Form1.CaptchaParser.PreprocessCombinedImage(candidateCombined, gridSize, opts) : new Bitmap((Image) candidateCombined);
      ulong candidateHash = Form1.CaptchaParser.ComputeFastHash(bitmap);
      double[] candidateHist = Form1.CaptchaParser.ComputeColorHistogram(bitmap);
      List<Form1.CaptchaParser.ReferenceSet> list = references.Where<Form1.CaptchaParser.ReferenceSet>((Func<Form1.CaptchaParser.ReferenceSet, bool>) (r => r.CombinedFeatures.Item1 != null)).Select(r =>
      {
        double num = (double) Form1.CaptchaParser.HammingDistance(candidateHash, r.FastHash) * 0.7 + Form1.CaptchaParser.HistogramDistance(candidateHist, r.ColorHistogram) * 100.0;
        var referenceFullImage = new{ Ref = r, Score = num };
        return referenceFullImage;
      }).OrderBy(x => x.Score).Take(prefilterTopK).Select(x => x.Ref).ToList<Form1.CaptchaParser.ReferenceSet>();
      (KeyPoint[] kps1, Mat desc1) = matcher.ComputeFeatures(bitmap);
      List<Form1.CaptchaParser.FullImageMatchResult> results = new List<Form1.CaptchaParser.FullImageMatchResult>();
      object lockObj = new object();
      List<Form1.CaptchaParser.ReferenceSet> source = list;
      ParallelOptions parallelOptions = new ParallelOptions();
      parallelOptions.MaxDegreeOfParallelism = Environment.ProcessorCount;
      Action<Form1.CaptchaParser.ReferenceSet> body = (Action<Form1.CaptchaParser.ReferenceSet>) (reference =>
      {
        (KeyPoint[], Mat) combinedFeatures = reference.CombinedFeatures;
        double num = matcher.CompareTiles(kps1, desc1, combinedFeatures.Item1, combinedFeatures.Item2);
        lock (lockObj)
          results.Add(new Form1.CaptchaParser.FullImageMatchResult()
          {
            ReferenceId = reference.Id,
            Score = num,
            Inliers = (int) num
          });
      });
      Parallel.ForEach<Form1.CaptchaParser.ReferenceSet>((IEnumerable<Form1.CaptchaParser.ReferenceSet>) source, parallelOptions, body);
      bitmap.Dispose();
      if (results.Count == 0)
        return new Form1.CaptchaParser.FullImageMatchResult()
        {
          ReferenceId = "NONE",
          Score = 0.0,
          Inliers = 0
        };
      Form1.CaptchaParser.FullImageMatchResult referenceFullImage1 = results.OrderByDescending<Form1.CaptchaParser.FullImageMatchResult, double>((Func<Form1.CaptchaParser.FullImageMatchResult, double>) (r => r.Score)).First<Form1.CaptchaParser.FullImageMatchResult>();
      System.Console.WriteLine($"[FULL-MATCH] {referenceFullImage1.ReferenceId} | Inliers: {referenceFullImage1.Inliers} (filtered from {references.Count} to {list.Count})");
      return referenceFullImage1;
    }

    public static void RunIntegrationTest(
      #nullable disable
      string refsFolder,
      string testImagesFolder,
      string outputFolder = "goodJob",
      double minTileScore = 3.0,
      int minMatchedTiles = 15,
      bool applyPreprocessing = true,
      #nullable enable
      Form1.CaptchaParser.PreprocessingOptions? preprocessOpts = null)
    {
      System.Console.WriteLine("Integration test (tile-based)");
      System.Console.WriteLine("Refs: " + refsFolder);
      System.Console.WriteLine("Tests: " + testImagesFolder);
      System.Console.WriteLine("Preprocessing: " + (applyPreprocessing ? "ON" : "OFF"));
      if (!Directory.Exists(refsFolder) || !Directory.Exists(testImagesFolder))
        return;
      Directory.CreateDirectory(outputFolder);
      using (Form1.TileMatcher matcher = new Form1.TileMatcher())
      {
        Form1.CaptchaParser.PreprocessingOptions opts = preprocessOpts ?? Form1.CaptchaParser.PreprocessingOptions.Light;
        List<Form1.CaptchaParser.ReferenceSet> source1 = Form1.CaptchaParser.LoadReferenceSets(refsFolder, matcher, applyPreprocessing, opts);
        if (source1.Count == 0)
        {
          System.Console.WriteLine("No refs");
        }
        else
        {
          Dictionary<int, List<Form1.CaptchaParser.ReferenceSet>> refsBySize = source1.GroupBy<Form1.CaptchaParser.ReferenceSet, int>((Func<Form1.CaptchaParser.ReferenceSet, int>) (r => r.GridSize)).ToDictionary<IGrouping<int, Form1.CaptchaParser.ReferenceSet>, int, List<Form1.CaptchaParser.ReferenceSet>>((Func<IGrouping<int, Form1.CaptchaParser.ReferenceSet>, int>) (g => g.Key), (Func<IGrouping<int, Form1.CaptchaParser.ReferenceSet>, List<Form1.CaptchaParser.ReferenceSet>>) (g => g.ToList<Form1.CaptchaParser.ReferenceSet>()));
          string[] array = ((IEnumerable<string>) Directory.GetFiles(testImagesFolder, "*.png")).Concat<string>((IEnumerable<string>) Directory.GetFiles(testImagesFolder, "*.jpg")).ToArray<string>();
          int savedCount = 0;
          Stopwatch stopwatch = Stopwatch.StartNew();
          string[] source2 = array;
          ParallelOptions parallelOptions = new ParallelOptions();
          parallelOptions.MaxDegreeOfParallelism = Environment.ProcessorCount;
          Action<string> body = (Action<string>) (testPath =>
          {
            string fileName = Path.GetFileName(testPath);
            if (string.IsNullOrEmpty(fileName))
              return;
            int num1 = fileName[0] == '3' ? 3 : (fileName[0] == '4' ? 4 : 0);
            List<Form1.CaptchaParser.ReferenceSet> references;
            if (num1 != 0 && refsBySize.TryGetValue(num1, out references))
            {
              try
              {
                using (Bitmap bitmap1 = new Bitmap(testPath))
                {
                  List<Bitmap> bitmapList = Form1.CaptchaParser.SplitCombinedIntoTiles(bitmap1, num1, num1);
                  Form1.CaptchaParser.MatchScore referenceFromTiles = Form1.CaptchaParser.FindBestReferenceFromTiles(bitmapList.ToArray(), references, matcher, minTileScore, num1, applyPreprocessing, opts);
                  foreach (Bitmap bitmap2 in bitmapList)
                    bitmap2?.Dispose();
                  int num2 = minMatchedTiles == 9 && num1 == 3 || minMatchedTiles == 16 /*0x10*/ && num1 == 4 ? num1 * num1 : minMatchedTiles;
                  if (referenceFromTiles.MatchedTiles >= num2)
                  {
                    using (Bitmap bitmap3 = applyPreprocessing ? Form1.CaptchaParser.PreprocessCombinedImage(bitmap1, num1, opts) : new Bitmap((Image) bitmap1))
                    {
                      string str = $"matched_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}_{string.Join("_", referenceFromTiles.ReferenceId.Split(Path.GetInvalidFileNameChars()))}_{num1}x{num1}_{fileName}";
                      string filename = Path.Combine(outputFolder, str);
                      bitmap3.Save(filename, ImageFormat.Png);
                      bitmap3.Dispose();
                      File.WriteAllText(Path.ChangeExtension(filename, ".txt"), $"Match: {referenceFromTiles.ReferenceId}\nGrid: {num1}x{num1}\nScore: {referenceFromTiles.TotalScore:F2}\nMatched: {referenceFromTiles.MatchedTiles}/{num1 * num1}\nTime: {DateTime.Now:HH:mm:ss}");
                      lock (Form1.CaptchaParser.ConsoleLock)
                      {
                        System.Console.WriteLine($"MATCH: {referenceFromTiles.ReferenceId} | Score: {referenceFromTiles.TotalScore:F1} | Matched: {referenceFromTiles.MatchedTiles}/{num1 * num1}");
                        System.Console.WriteLine("Saved: " + str);
                      }
                      Interlocked.Increment(ref savedCount);
                    }
                  }
                }
              }
              catch (Exception ex)
              {
                lock (Form1.CaptchaParser.ConsoleLock)
                  System.Console.WriteLine("Error: " + ex.Message);
              }
            }
          });
          Parallel.ForEach<string>((IEnumerable<string>) source2, parallelOptions, body);
          stopwatch.Stop();
          System.Console.WriteLine($"\nTotal: {stopwatch.ElapsedMilliseconds}ms | Success: {savedCount}/{array.Length}");
        }
      }
    }

    public static void RunIntegrationTest_FullImage(
      #nullable disable
      string refsProcessedBinPath,
      string testImagesFolder,
      string outputFolder = "goodJob_full",
      double minInliers = 20.0,
      bool applyPreprocessing = true,
      #nullable enable
      Form1.CaptchaParser.PreprocessingOptions? preprocessOpts = null,
      int prefilterTopK = 15)
    {
      System.Console.WriteLine("Integration test (FULL-IMAGE matching, cached refs)");
      System.Console.WriteLine("Refs (cached): " + refsProcessedBinPath);
      System.Console.WriteLine("Tests: " + testImagesFolder);
      System.Console.WriteLine("Preprocessing: " + (applyPreprocessing ? "ON" : "OFF"));
      System.Console.WriteLine($"Prefilter top-K: {prefilterTopK}");
      if (!File.Exists(refsProcessedBinPath) || !Directory.Exists(testImagesFolder))
        return;
      Directory.CreateDirectory(outputFolder);
      using (Form1.TileMatcher matcher = new Form1.TileMatcher())
      {
        Form1.CaptchaParser.PreprocessingOptions opts = preprocessOpts ?? Form1.CaptchaParser.PreprocessingOptions.Light;
        List<Form1.CaptchaParser.ReferenceSet> refsValid = Form1.CaptchaParser.LoadProcessedReferences(refsProcessedBinPath, matcher).Where<Form1.CaptchaParser.ReferenceSet>((Func<Form1.CaptchaParser.ReferenceSet, bool>) (r => r.CombinedFeatures.Item1 != null)).ToList<Form1.CaptchaParser.ReferenceSet>();
        if (refsValid.Count == 0)
        {
          System.Console.WriteLine("No refs with combined features");
        }
        else
        {
          System.Console.WriteLine($"Loaded {refsValid.Count} cached references");
          string[] array = ((IEnumerable<string>) Directory.GetFiles(testImagesFolder, "*.png")).Concat<string>((IEnumerable<string>) Directory.GetFiles(testImagesFolder, "*.jpg")).ToArray<string>();
          int savedCount = 0;
          Stopwatch stopwatch = Stopwatch.StartNew();
          string[] source = array;
          ParallelOptions parallelOptions = new ParallelOptions();
          parallelOptions.MaxDegreeOfParallelism = Environment.ProcessorCount;
          Action<string> body = (Action<string>) (testPath =>
          {
            string fileName = Path.GetFileName(testPath);
            if (string.IsNullOrEmpty(fileName))
              return;
            int gridSize = fileName[0] == '3' ? 3 : (fileName[0] == '4' ? 4 : 4);
            try
            {
              using (Bitmap bitmap1 = new Bitmap(testPath))
              {
                Form1.CaptchaParser.FullImageMatchResult referenceFullImage = Form1.CaptchaParser.FindBestReferenceFullImage(bitmap1, refsValid, matcher, applyPreprocessing, opts, gridSize, prefilterTopK);
                if ((double) referenceFullImage.Inliers < minInliers)
                  return;
                using (Bitmap bitmap2 = applyPreprocessing ? Form1.CaptchaParser.PreprocessCombinedImage(bitmap1, gridSize, opts) : new Bitmap((Image) bitmap1))
                {
                  string str = $"full_matched_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}_{string.Join("_", referenceFullImage.ReferenceId.Split(Path.GetInvalidFileNameChars()))}_{fileName}";
                  string filename = Path.Combine(outputFolder, str);
                  bitmap2.Save(filename, ImageFormat.Png);
                  bitmap2.Dispose();
                  File.WriteAllText(Path.ChangeExtension(filename, ".txt"), $"Match: {referenceFullImage.ReferenceId}\nGrid: {gridSize}x{gridSize}\nInliers: {referenceFullImage.Inliers}\nMinRequired: {minInliers}\nPrefilterTopK: {prefilterTopK}\nTime: {DateTime.Now:HH:mm:ss}");
                  lock (Form1.CaptchaParser.ConsoleLock)
                  {
                    System.Console.WriteLine($"MATCH: {referenceFullImage.ReferenceId} | Inliers: {referenceFullImage.Inliers}");
                    System.Console.WriteLine("Saved: " + str);
                  }
                  Interlocked.Increment(ref savedCount);
                }
              }
            }
            catch (Exception ex)
            {
              lock (Form1.CaptchaParser.ConsoleLock)
                System.Console.WriteLine("Error: " + ex.Message);
            }
          });
          Parallel.ForEach<string>((IEnumerable<string>) source, parallelOptions, body);
          foreach (Form1.CaptchaParser.ReferenceSet referenceSet in refsValid)
            referenceSet.CombinedImageProcessed?.Dispose();
          stopwatch.Stop();
          System.Console.WriteLine($"\nTotal: {stopwatch.ElapsedMilliseconds}ms | Success: {savedCount}/{array.Length}");
        }
      }
    }

    public static ulong ComputeFastHash(
    #nullable disable
    Bitmap bmp)
    {
      using (Bitmap src = new Bitmap((Image) bmp, 8, 8))
      {
        using (Mat mat = new Mat())
        {
          Cv2.CvtColor((InputArray) src.ToMat(), (OutputArray) mat, ColorConversionCodes.BGR2GRAY);
          double val0 = Cv2.Mean((InputArray) mat).Val0;
          ulong fastHash = 0;
          for (int i0 = 0; i0 < 8; ++i0)
          {
            for (int i1 = 0; i1 < 8; ++i1)
            {
              if ((double) mat.At<byte>(i0, i1) > val0)
                fastHash |= (ulong) (1L << i0 * 8 + i1);
            }
          }
          return fastHash;
        }
      }
    }

    public static int CountBits(ulong value) => BitOperations.PopCount(value);

    public static int HammingDistance(ulong a, ulong b) => Form1.CaptchaParser.CountBits(a ^ b);

    public static double[] ComputeColorHistogram(Bitmap bmp, int binsPerChannel = 3)
    {
      double[] source = new double[binsPerChannel * binsPerChannel * binsPerChannel];
      using (Mat mat = bmp.ToMat())
      {
        int height = mat.Height;
        int width = mat.Width;
        int num1 = 256 /*0x0100*/ / binsPerChannel;
        for (int i0 = 0; i0 < height; ++i0)
        {
          for (int i1 = 0; i1 < width; ++i1)
          {
            Vec3b vec3b = mat.At<Vec3b>(i0, i1);
            int num2 = Math.Min((int) vec3b.Item0 / num1, binsPerChannel - 1);
            int num3 = Math.Min((int) vec3b.Item1 / num1, binsPerChannel - 1);
            int index = Math.Min((int) vec3b.Item2 / num1, binsPerChannel - 1) * binsPerChannel * binsPerChannel + num3 * binsPerChannel + num2;
            ++source[index];
          }
        }
        double num4 = ((IEnumerable<double>) source).Sum();
        if (num4 > 0.0)
        {
          for (int index = 0; index < source.Length; ++index)
            source[index] /= num4;
        }
        return source;
      }
    }

    public static void SaveProcessedReferences(
      string references,
      string outputPath,
      Form1.TileMatcher matcher,
      #nullable enable
      Form1.CaptchaParser.PreprocessingOptions? opts = null)
    {
      Form1.CaptchaParser.PreprocessingOptions preprocessOpts = opts ?? Form1.CaptchaParser.PreprocessingOptions.Default;
      List<Form1.CaptchaParser.ReferenceSet> referenceSetList = Form1.CaptchaParser.LoadReferenceSets(references, matcher, preprocessOpts: preprocessOpts, cacheCombinedFeatures: true);
      using (FileStream fileStream = new FileStream(outputPath, (FileMode) 2, (FileAccess) 2))
      {
        using (BinaryWriter binaryWriter = new BinaryWriter((Stream) fileStream))
        {
          binaryWriter.Write(referenceSetList.Count);
          foreach (Form1.CaptchaParser.ReferenceSet referenceSet in referenceSetList)
          {
            binaryWriter.Write(referenceSet.Id ?? "");
            binaryWriter.Write(referenceSet.GridSize);
            if (referenceSet.CombinedImageProcessed != null)
            {
              using (MemoryStream memoryStream = new MemoryStream())
              {
                referenceSet.CombinedImageProcessed.Save((Stream) memoryStream, ImageFormat.Png);
                byte[] array = memoryStream.ToArray();
                binaryWriter.Write(array.Length);
                binaryWriter.Write(array);
              }
            }
            else
              binaryWriter.Write(0);
            binaryWriter.Write(referenceSet.FastHash);
            double[] colorHistogram = referenceSet.ColorHistogram;
            binaryWriter.Write(colorHistogram != null ? colorHistogram.Length : 0);
            if (referenceSet.ColorHistogram != null)
            {
              foreach (double num in referenceSet.ColorHistogram)
                binaryWriter.Write(num);
            }
          }
          System.Console.WriteLine($"Saved {referenceSetList.Count} processed refs to {outputPath}");
        }
      }
    }

    public static void BenchmarkFullImageSearch(
      #nullable disable
      string refsProcessedPath,
      string testImagesFolder,
      string outputFolder = "benchmark_results",
      int iterations = 3)
    {
      Directory.CreateDirectory(outputFolder);
      using (Form1.TileMatcher matcher = new Form1.TileMatcher())
      {
        Form1.CaptchaParser.PreprocessingOptions light = Form1.CaptchaParser.PreprocessingOptions.Light;
        List<Form1.CaptchaParser.ReferenceSet> list = Form1.CaptchaParser.LoadProcessedReferences(refsProcessedPath, matcher).Where<Form1.CaptchaParser.ReferenceSet>((Func<Form1.CaptchaParser.ReferenceSet, bool>) (r => r.CombinedFeatures.Item1 != null)).ToList<Form1.CaptchaParser.ReferenceSet>();
        string[] array = ((IEnumerable<string>) Directory.GetFiles(testImagesFolder, "*.png")).Take<string>(10).ToArray<string>();
        System.Console.WriteLine($"\n=== BENCHMARK: {array.Length} images, {list.Count} refs, {iterations} iterations ===");
        Stopwatch stopwatch1 = Stopwatch.StartNew();
        for (int index = 0; index < iterations; ++index)
        {
          foreach (string filename in array)
          {
            using (Bitmap candidateCombined = new Bitmap(filename))
            {
              int gridSize = Path.GetFileName(filename)[0] == '3' ? 3 : 4;
              Form1.CaptchaParser.FindBestReferenceFullImage(candidateCombined, list, matcher, preprocessOpts: light, gridSize: gridSize, prefilterTopK: list.Count);
            }
          }
        }
        stopwatch1.Stop();
        double num1 = (double) stopwatch1.ElapsedMilliseconds / (double) (array.Length * iterations);
        Stopwatch stopwatch2 = Stopwatch.StartNew();
        for (int index = 0; index < iterations; ++index)
        {
          foreach (string filename in array)
          {
            using (Bitmap candidateCombined = new Bitmap(filename))
            {
              int gridSize = Path.GetFileName(filename)[0] == '3' ? 3 : 4;
              Form1.CaptchaParser.FindBestReferenceFullImage(candidateCombined, list, matcher, preprocessOpts: light, gridSize: gridSize, prefilterTopK: 15);
            }
          }
        }
        stopwatch2.Stop();
        double num2 = (double) stopwatch2.ElapsedMilliseconds / (double) (array.Length * iterations);
        string str = $"\r\n                === SPEED COMPARISON ===\r\n                Images: {array.Length} | Refs: {list.Count} | Iterations: {iterations}\r\n\r\n                WITHOUT filter (full scan):\r\n                  Total: {stopwatch1.ElapsedMilliseconds} ms\r\n                  Avg per image: {num1:F1} ms\r\n\r\n                WITH filter (top-15):\r\n                  Total: {stopwatch2.ElapsedMilliseconds} ms\r\n                  Avg per image: {num2:F1} ms\r\n\r\n                Speedup: {num1 / num2:F2}x faster\r\n                ";
        System.Console.WriteLine(str);
        File.WriteAllText(Path.Combine(outputFolder, "benchmark.txt"), str);
      }
    }

    public static List<Form1.CaptchaParser.ReferenceSet> LoadProcessedReferences(
      string inputPath,
      Form1.TileMatcher matcher)
    {
      List<Form1.CaptchaParser.ReferenceSet> referenceSetList = new List<Form1.CaptchaParser.ReferenceSet>();
      using (FileStream fileStream = new FileStream(inputPath, (FileMode) 3, (FileAccess) 1))
      {
        using (BinaryReader binaryReader = new BinaryReader((Stream) fileStream))
        {
          int num1 = binaryReader.ReadInt32();
          for (int index1 = 0; index1 < num1; ++index1)
          {
            Form1.CaptchaParser.ReferenceSet referenceSet = new Form1.CaptchaParser.ReferenceSet()
            {
              Id = binaryReader.ReadString(),
              GridSize = binaryReader.ReadInt32()
            };
            int num2 = binaryReader.ReadInt32();
            if (num2 > 0)
            {
              using (MemoryStream memoryStream = new MemoryStream(binaryReader.ReadBytes(num2)))
              {
                referenceSet.CombinedImageProcessed = new Bitmap(Image.FromStream((Stream) memoryStream));
                referenceSet.CombinedFeatures = matcher.ComputeFeatures(referenceSet.CombinedImageProcessed);
              }
            }
            referenceSet.FastHash = binaryReader.ReadUInt64();
            int length = binaryReader.ReadInt32();
            if (length > 0)
            {
              referenceSet.ColorHistogram = new double[length];
              for (int index2 = 0; index2 < length; ++index2)
                referenceSet.ColorHistogram[index2] = binaryReader.ReadDouble();
            }
            referenceSet.FeaturesCache = new Dictionary<int, (KeyPoint[], Mat)>();
            referenceSetList.Add(referenceSet);
          }
          System.Console.WriteLine($"Loaded {referenceSetList.Count} processed refs from {inputPath}");
          return referenceSetList;
        }
      }
    }

    public static double HistogramDistance(double[] h1, double[] h2)
    {
      if (h1.Length != h2.Length)
        return double.MaxValue;
      double num = 0.0;
      for (int index = 0; index < h1.Length; ++index)
        num += Math.Abs(h1[index] - h2[index]);
      return num / (double) h1.Length;
    }

    public static Form1.CaptchaParser.FullImageMatchResult FindBestReferenceFullImage(
      Bitmap candidateCombined,
      List<Form1.CaptchaParser.ReferenceSet> references,
      Form1.TileMatcher matcher,
      bool applyPreprocessing = true,
      #nullable enable
      Form1.CaptchaParser.PreprocessingOptions? preprocessOpts = null,
      int gridSize = 4)
    {
      Form1.CaptchaParser.PreprocessingOptions opts = preprocessOpts ?? Form1.CaptchaParser.PreprocessingOptions.Default;
      Bitmap tile = applyPreprocessing ? Form1.CaptchaParser.PreprocessCombinedImage(candidateCombined, gridSize, opts) : new Bitmap((Image) candidateCombined);
      (KeyPoint[] kps1, Mat desc1) = matcher.ComputeFeatures(tile);
      List<Form1.CaptchaParser.FullImageMatchResult> results = new List<Form1.CaptchaParser.FullImageMatchResult>();
      object lockObj = new object();
      List<Form1.CaptchaParser.ReferenceSet> list = references.Where<Form1.CaptchaParser.ReferenceSet>((Func<Form1.CaptchaParser.ReferenceSet, bool>) (r => r.CombinedFeatures.Item1 != null)).ToList<Form1.CaptchaParser.ReferenceSet>();
      ParallelOptions parallelOptions = new ParallelOptions();
      parallelOptions.MaxDegreeOfParallelism = Environment.ProcessorCount;
      Action<Form1.CaptchaParser.ReferenceSet> body = (Action<Form1.CaptchaParser.ReferenceSet>) (reference =>
      {
        (KeyPoint[], Mat) combinedFeatures = reference.CombinedFeatures;
        double num = matcher.CompareTiles(kps1, desc1, combinedFeatures.Item1, combinedFeatures.Item2);
        lock (lockObj)
          results.Add(new Form1.CaptchaParser.FullImageMatchResult()
          {
            ReferenceId = reference.Id,
            Score = num,
            Inliers = (int) num
          });
      });
      Parallel.ForEach<Form1.CaptchaParser.ReferenceSet>((IEnumerable<Form1.CaptchaParser.ReferenceSet>) list, parallelOptions, body);
      tile.Dispose();
      if (results.Count == 0)
        return new Form1.CaptchaParser.FullImageMatchResult()
        {
          ReferenceId = "NONE",
          Score = 0.0,
          Inliers = 0
        };
      Form1.CaptchaParser.FullImageMatchResult referenceFullImage = results.OrderByDescending<Form1.CaptchaParser.FullImageMatchResult, double>((Func<Form1.CaptchaParser.FullImageMatchResult, double>) (r => r.Score)).First<Form1.CaptchaParser.FullImageMatchResult>();
      System.Console.WriteLine($"[FULL-MATCH] {referenceFullImage.ReferenceId} | Inliers: {referenceFullImage.Inliers}");
      return referenceFullImage;
    }

    public class Tile
    {
      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("tileId")]
      public 
      #nullable disable
      string TileId { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("imageData")]
      public string ImageData { get; set; }
    }

    public class Puzzle
    {
      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("tiles")]
      public List<Form1.CaptchaParser.Tile> Tiles { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("variantsCapture")]
      public List<List<string>> VariantsCapture { get; set; }
    }

    public class CaptchaResponse
    {
      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("type")]
      public int Type { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("token")]
      public string Token { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("puzzle")]
      public Form1.CaptchaParser.Puzzle Puzzle { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("front")]
      public Form1.CaptchaParser.Puzzle Front { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      [JsonPropertyName("canvasBackColor")]
      public string CanvasBackColor { get; set; }
    }

    public class CaptchaVariant
    {
      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public Bitmap CombinedImage { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public List<string> TileIds { get; set; }
    }

    public class ReferenceSet
    {
      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public string Id { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public int GridSize { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public Dictionary<int, (KeyPoint[], Mat)> FeaturesCache { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public Bitmap CombinedImageProcessed { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public (KeyPoint[], Mat) CombinedFeatures { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public ulong FastHash { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public double[] ColorHistogram { get; set; }
    }

    public class MatchScore
    {
      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public string ReferenceId { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public double TotalScore { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public double[] TileScores { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public int MatchedTiles { get; set; }
    }

    public class FullImageMatchResult
    {
      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public string ReferenceId { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public double Score { get; set; }

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public int Inliers { get; set; }
    }

    public class PreprocessingOptions
    {
      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public double BlurThreshold { get; set; } = 100.0;

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public OpenCvSharp.Size BlurKernel { get; set; } = new OpenCvSharp.Size(5, 5);

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public double BlurSigma { get; set; } = 1.5;

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public bool Sharpen { get; set; } = true;

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public float SharpenAmount { get; set; } = 1.5f;

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public bool AlignTone { get; set; } = true;

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public double TargetLightness { get; set; } = -1.0;

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public double TargetContrast { get; set; } = -1.0;

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public bool Denoise { get; set; } = true;

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public string DenoiseMode { get; set; } = "fast";

      [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
      public int DenoiseStrength { get; set; } = 5;

      public static Form1.CaptchaParser.PreprocessingOptions Default
      {
        get => new Form1.CaptchaParser.PreprocessingOptions();
      }

      public static Form1.CaptchaParser.PreprocessingOptions Light
      {
        get
        {
          return new Form1.CaptchaParser.PreprocessingOptions()
          {
            BlurThreshold = 75.0,
            BlurSigma = 1.2,
            Sharpen = false,
            SharpenAmount = 1.5f,
            AlignTone = true,
            Denoise = true,
            DenoiseMode = "fast",
            DenoiseStrength = 7
          };
        }
      }

      public static Form1.CaptchaParser.PreprocessingOptions Sharp
      {
        get
        {
          return new Form1.CaptchaParser.PreprocessingOptions()
          {
            BlurThreshold = 130.0,
            Sharpen = true,
            SharpenAmount = 1.8f,
            AlignTone = true,
            TargetContrast = 45.0,
            Denoise = true,
            DenoiseMode = "fast",
            DenoiseStrength = 3
          };
        }
      }
    }
  }

  public class KeysManager
  {
    private const int WM_ACTIVATE = 6;
    private const int WM_KEYDOWN = 256 /*0x0100*/;
    private const int WM_KEYUP = 257;
    private const int WA_ACTIVATE = 1;
    private const int WM_MOUSEMOVE = 512 /*0x0200*/;
    private const int WM_LBUTTONDOWN = 513;
    private const int WM_LBUTTONUP = 514;
    private const int WM_RBUTTONDOWN = 516;
    private const int WM_RBUTTONUP = 517;

    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    private static extern bool SendMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(Keys key);

    [DllImport("user32.dll")]
    private static extern bool EnableWindow(IntPtr hWnd, bool enable);

    public static void EnableInput(IntPtr hwnd, bool state = true)
    {
      Form1.KeysManager.EnableWindow(hwnd, state);
    }

    public static bool IsKeyPressed(Keys key)
    {
      return Form1.KeysManager.GetAsyncKeyState(key) != (short) 0;
    }

    public static void SendKey(IntPtr hwnd, Form1.KeysManager.VK key, int postTimeout = 0)
    {
      Form1.KeysManager.PostMessage(hwnd, 6U, 1, 0);
      Form1.KeysManager.PostMessage(hwnd, 256U /*0x0100*/, (int) key, 0);
      Thread.Sleep(postTimeout);
    }

    public static void SendKey(IntPtr hwnd, int key, int postTimeout = 0)
    {
      Form1.KeysManager.PostMessage(hwnd, 6U, 1, 0);
      Form1.KeysManager.PostMessage(hwnd, 256U /*0x0100*/, key, 0);
      Thread.Sleep(postTimeout);
    }

    public static void SendLeftClick(IntPtr hwnd, System.Drawing.Point point)
    {
      Form1.KeysManager.SendMessage(hwnd, 6U, 1, 0);
      int lParam = MakeLParam(point.X, point.Y);
      Form1.KeysManager.SendMessage(hwnd, 512U /*0x0200*/, 0, lParam);
      Form1.KeysManager.SendMessage(hwnd, 513U, 0, lParam);
      Form1.KeysManager.SendMessage(hwnd, 514U, 0, lParam);

      static int MakeLParam(int x, int y) => y << 16 /*0x10*/ | x & (int) ushort.MaxValue;
    }

    public static void SendRightClick(IntPtr hwnd, System.Drawing.Point point)
    {
      Form1.KeysManager.SendMessage(hwnd, 6U, 1, 0);
      int lParam = MakeLParam(point.X, point.Y);
      Form1.KeysManager.SendMessage(hwnd, 512U /*0x0200*/, 0, lParam);
      Form1.KeysManager.SendMessage(hwnd, 516U, 0, lParam);
      Form1.KeysManager.SendMessage(hwnd, 517U, 0, lParam);

      static int MakeLParam(int x, int y) => y << 16 /*0x10*/ | x & (int) ushort.MaxValue;
    }

    public static void DragMouse(IntPtr hwnd, System.Drawing.Point start, System.Drawing.Point end, bool ctrlMod = false)
    {
      Form1.KeysManager.SendMessage(hwnd, 6U, 1, 0);
      int lParam1 = MakeLParam(start.X, start.Y);
      int lParam2 = MakeLParam(end.X, end.Y);
      if (ctrlMod)
        Form1.KeysManager.SendKey(hwnd, Form1.KeysManager.VK.Ctrl);
      Form1.KeysManager.SendMessage(hwnd, 512U /*0x0200*/, 0, lParam1);
      Form1.KeysManager.SendMessage(hwnd, 513U, 0, lParam1);
      Form1.KeysManager.SendMessage(hwnd, 512U /*0x0200*/, 0, lParam2);
      Form1.KeysManager.SendMessage(hwnd, 514U, 0, lParam2);
      Thread.Sleep(500);

      static int MakeLParam(int x, int y) => y << 16 /*0x10*/ | x & (int) ushort.MaxValue;
    }

    public enum VK
    {
      Ctrl = 17, // 0x00000011
      Number0 = 48, // 0x00000030
      H = 72, // 0x00000048
      I = 73, // 0x00000049
      F2 = 113, // 0x00000071
      F4 = 115, // 0x00000073
    }
  }
}


internal class puzzleEngine : IDisposable
{
  private const 
  #nullable disable
  string OnnxModelPath = "se2006.onnx";
  private const string OnnxModelPathCPU = "se2006_cpu.onnx";
  private const int ImgSize = 224 /*0xE0*/;
  private static readonly float[] Mean = new float[3]
  {
    0.485f,
    0.456f,
    0.406f
  };
  private static readonly float[] Std = new float[3]
  {
    0.229f,
    0.224f,
    0.225f
  };
  private static 
  #nullable enable
  InferenceSession? _session;
  private static readonly 
  #nullable disable
  object _lock = new object();
  private static bool _isInitialized;
  private static bool _isWarmedUp;
  private static string _providerName = "unknown";
  private bool _disposed;

  public static string ProviderName => puzzleEngine._providerName;

  public static bool IsWarmedUp => puzzleEngine._isWarmedUp;

  private static string GetAssetPath(string fileName)
  {
    return Path.Combine(AppContext.BaseDirectory, fileName);
  }

  public static bool IsInitialized => puzzleEngine._isInitialized;

  public static void Initialize(bool useDml = true)
  {
    if (puzzleEngine._isInitialized)
      return;
    lock (puzzleEngine._lock)
    {
      if (puzzleEngine._isInitialized)
        return;
      Stopwatch stopwatch = Stopwatch.StartNew();
      puzzleEngine._session = puzzleEngine.CreateSession("se2006.onnx", "se2006_cpu.onnx", useDml);
      stopwatch.Stop();
      puzzleEngine._isInitialized = true;
      Console.WriteLine($"\uD83D\uDE80 PuzzleEngine initialized in {stopwatch.ElapsedMilliseconds}ms (DML: {useDml})");
    }
  }

  public static Task InitializeAsync(bool useDml = false)
  {
    return Task.Run((Action) (() => puzzleEngine.Initialize(useDml)));
  }

  public static Task EnsureWarmedUpAsync()
  {
    return Task.Run((Action) (() =>
    {
      try
      {
        puzzleEngine.WarmupInference(puzzleEngine._session ?? puzzleEngine.GetSession());
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Captcha.Puzzle", "Warmup", "Puzzle model warmup could not be started.", ex);
      }
    }));
  }

  private static void WarmupInference(InferenceSession session)
  {
    if (puzzleEngine._isWarmedUp || session == null)
      return;
    lock (puzzleEngine._lock)
    {
      if (puzzleEngine._isWarmedUp)
        return;
      try
      {
// === ДИАГНОСТИКА ПРОВАЙДЕРОВ ===
        string providersString = puzzleEngine._providerName ?? "unknown";
        try
        {
          var available = OrtEnv.Instance().GetAvailableProviders();
          providersString += " (available: " + string.Join(", ", available) + ")";
        }
        catch { }

        System.Console.WriteLine("🔍 ONNX Provider: " + providersString);
        Program.RuntimeLog("INFO", "Captcha.Puzzle", "Providers", "Провайдер: " + providersString);
// ===================================

        Stopwatch stopwatch = Stopwatch.StartNew();
        string inputName = session.InputNames.First<string>();
        float[] numArray1 = new float[3 * 224 * 224]; // 150528
        List<NamedOnnxValue> inputs = new List<NamedOnnxValue>()
        {
          NamedOnnxValue.CreateFromTensor<float>(
            inputName,
            new DenseTensor<float>(numArray1, new int[] { 1, 3, 224, 224 }))
        };
        using (session.Run((IReadOnlyCollection<NamedOnnxValue>) inputs))
        {
          stopwatch.Stop();
          
          puzzleEngine._isWarmedUp = true;
          Program.RuntimeLog("INFO", "Captcha.Puzzle", "Warmup",
            $"Puzzle model warmed up in {stopwatch.ElapsedMilliseconds}ms; provider={puzzleEngine._providerName}.");
          System.Console.WriteLine($"✅ PuzzleEngine warmup completed in {stopwatch.ElapsedMilliseconds}ms");
        }
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Captcha.Puzzle", "Warmup",
          "Puzzle model warmup failed; the first CAPTCHA will be slower.", ex);
        if (!puzzleEngine.SwitchToCpu("warmup failed"))
          return;
        puzzleEngine.WarmupInference(puzzleEngine._session);
      }
    }
  }

  private static bool SwitchToCpu(string reason)
  {
    lock (puzzleEngine._lock)
    {
      if (puzzleEngine._providerName == "CPU")
        return false;
      try
      {
        puzzleEngine._session?.Dispose();
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Captcha.Puzzle", "Fallback", "Could not dispose the DirectML session cleanly.", ex);
      }
      puzzleEngine._session = (InferenceSession) null;
      puzzleEngine._isWarmedUp = false;
      puzzleEngine._session = puzzleEngine.CreateSession("se2006.onnx", "se2006_cpu.onnx", false);
      puzzleEngine._isInitialized = true;
      Program.RuntimeLog("WARN", "Captcha.Puzzle", "Fallback", $"Puzzle model switched from DirectML to CPU: {reason}.");
      return true;
    }
  }

  private static IDisposableReadOnlyCollection<DisposableNamedOnnxValue> RunWithCpuFallback(
    InferenceSession session,
    List<NamedOnnxValue> inputs)
  {
    try
    {
      return session.Run((IReadOnlyCollection<NamedOnnxValue>) inputs);
    }
    catch (Exception ex)
    {
      bool flag = puzzleEngine._session != session;
      if (!puzzleEngine.SwitchToCpu("inference failed") && !flag)
        throw;
      Program.RuntimeLog("WARN", "Captcha.Puzzle", "Fallback", "Inference failed on DirectML; retrying the same batch on the current session.", ex);
      return (puzzleEngine._session ?? puzzleEngine.GetSession()).Run((IReadOnlyCollection<NamedOnnxValue>) inputs);
    }
  }

private static SessionOptions MakeOptions(bool dml)
{
    var o = new SessionOptions
    {
        GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL,
        LogSeverityLevel = OrtLoggingLevel.ORT_LOGGING_LEVEL_ERROR
    };

    if (dml)
    {
        // Требования DirectML EP
        o.ExecutionMode = ExecutionMode.ORT_SEQUENTIAL;
        o.EnableMemoryPattern = false;
        o.AppendExecutionProvider_DML(0); // при необходимости вынести deviceId в настройки
    }
    else
    {
        o.ExecutionMode = ExecutionMode.ORT_SEQUENTIAL;
        o.IntraOpNumThreads = Math.Max(1, Math.Min(Environment.ProcessorCount / 2, 8));
        o.InterOpNumThreads = 1;
    }
    return o;
}

private static InferenceSession CreateSession(string modelPath, string modelPathCPU, bool tryDml)
{
    string fullPath = puzzleEngine.GetAssetPath(modelPath);
    string assetPath = puzzleEngine.GetAssetPath(modelPathCPU);
    if (!File.Exists(fullPath))
        throw new FileNotFoundException("❌ Модель не найдена: " + fullPath);

    if (tryDml)
    {
        SessionOptions dmlOptions = null;
        try
        {
            dmlOptions = MakeOptions(dml: true);
            var opts = dmlOptions; // для замыкания
            var task = Task.Run(() => new InferenceSession(fullPath, opts));

            if (task.Wait(TimeSpan.FromSeconds(10)))
            {
                dmlOptions.Dispose();
                puzzleEngine._providerName = "DirectML";
                Program.RuntimeLog("INFO", "Captcha.Puzzle", "Provider", "DirectML provider loaded.");
                Console.WriteLine("✅ DirectML provider active");
                return task.Result;
            }

            // Таймаут: освободим всё, когда фоновая задача всё-таки завершится
            task.ContinueWith(t =>
            {
                if (t.Status == TaskStatus.RanToCompletion) t.Result.Dispose();
                opts.Dispose();
            }, TaskScheduler.Default);
            dmlOptions = null; // чтобы не освободить дважды в catch

            Program.RuntimeLog("WARN", "Captcha.Puzzle", "Provider", "DirectML initialization timed out; falling back to CPU.");
            Console.WriteLine("⚠️ DML timeout, falling back to CPU");
        }
        catch (Exception ex)
        {
            dmlOptions?.Dispose();
            var real = (ex as AggregateException)?.Flatten().InnerException ?? ex;
            Program.RuntimeLog("WARN", "Captcha.Puzzle", "Provider", "DirectML initialization failed; falling back to CPU.", real);
            Console.WriteLine($"⚠️ DML error: {real.Message}, using CPU");
        }
    }

    puzzleEngine._providerName = "CPU";
    if (!tryDml)
      Program.RuntimeLog("INFO", "Captcha.Puzzle", "Provider", "DirectML disabled by caller (tryDml=false); using CPU.");
    else
      Program.RuntimeLog("WARN", "Captcha.Puzzle", "Provider", "DirectML failed; running on CPU (several times slower).");

    using var cpuOptions = MakeOptions(dml: false);
    return new InferenceSession(File.Exists(assetPath) ? assetPath : fullPath, cpuOptions);
    Program.RuntimeLog("INFO", "Captcha.Puzzle", "Provider", $"CreateSession: tryDml={tryDml}");
}
  private static InferenceSession GetSession()
  {
    if (puzzleEngine._session != null)
      return puzzleEngine._session;
    lock (puzzleEngine._lock)
    {
      if (puzzleEngine._session != null)
        return puzzleEngine._session;
      puzzleEngine._session = puzzleEngine.CreateSession("se2006.onnx", "se2006_cpu.onnx", true);
      
      puzzleEngine._isInitialized = true;
      return puzzleEngine._session;
    }
  }

  private static float[] PreprocessImage(Bitmap bmp)
  {
    using (Mat mat = bmp.ToMat())
    {
      Cv2.CvtColor((InputArray) mat, (OutputArray) mat, ColorConversionCodes.BGR2RGB);
      Cv2.Resize((InputArray) mat, (OutputArray) mat, new OpenCvSharp.Size(224 /*0xE0*/, 224 /*0xE0*/), interpolation: InterpolationFlags.Area);
      float[] numArray = new float[150528];
      int num1 = 50176;
      byte[] destination = new byte[num1 * 3];
      if (mat.IsContinuous())
      {
        Marshal.Copy(mat.Data, destination, 0, destination.Length);
      }
      else
      {
        for (int i0 = 0; i0 < 224 /*0xE0*/; ++i0)
          Marshal.Copy(mat.Ptr(i0), destination, i0 * 224 /*0xE0*/ * 3, 672);
      }
      for (int index1 = 0; index1 < 3; ++index1)
      {
        float num2 = puzzleEngine.Mean[index1];
        float num3 = puzzleEngine.Std[index1];
        int num4 = index1 * num1;
        int index2 = index1;
        for (int index3 = 0; index3 < num1; ++index3)
        {
          float num5 = (float) destination[index2] / (float) byte.MaxValue;
          numArray[num4 + index3] = (num5 - num2) / num3;
          index2 += 3;
        }
      }
      return numArray;
    }
  }

  private static float[] Softmax(float[] logits, int batchSize)
  {
    float[] numArray = new float[logits.Length];
    for (int index1 = 0; index1 < batchSize; ++index1)
    {
      int index2 = index1 * 2;
      float num1 = Math.Max(logits[index2], logits[index2 + 1]);
      float num2 = MathF.Exp(logits[index2] - num1);
      float num3 = MathF.Exp(logits[index2 + 1] - num1);
      float num4 = num2 + num3;
      numArray[index2] = num2 / num4;
      numArray[index2 + 1] = num3 / num4;
    }
    return numArray;
  }

  public PuzzleResult Classify<T>(
    List<T> variants,
    Func<T, Bitmap> getImage,
    Func<T, List<string>> getIds)
  {
    Stopwatch stopwatch1 = Stopwatch.StartNew();
    if (variants == null || variants.Count != 15)
      throw new ArgumentException("Ожидается ровно 15 элементов");
    InferenceSession session = puzzleEngine._session ?? puzzleEngine.GetSession();
    string name = session.InputNames.First<string>();
    float[] batch = new float[2257920];
    Stopwatch stopwatch2 = Stopwatch.StartNew();
    long timestamp = Stopwatch.GetTimestamp();
    long[] taskStartTicks = new long[15];
    int[] taskThreadIds = new int[15];
    Parallel.For(0, 15, (Action<int>) (i =>
    {
      taskStartTicks[i] = Stopwatch.GetTimestamp();
      taskThreadIds[i] = Environment.CurrentManagedThreadId;
      float[] sourceArray = puzzleEngine.PreprocessImage(getImage(variants[i]));
      Array.Copy((Array) sourceArray, 0, (Array) batch, i * 3 * 224 /*0xE0*/ * 224 /*0xE0*/, sourceArray.Length);
    }));
    stopwatch2.Stop();
    double num1 = 0.0;
    for (int index = 0; index < 15; ++index)
    {
      double num2 = (double) (taskStartTicks[index] - timestamp) * 1000.0 / (double) Stopwatch.Frequency;
      if (num2 > num1)
        num1 = num2;
    }
    int num3 = ((IEnumerable<int>) taskThreadIds).Distinct<int>().Count<int>();
    int[] numArray1 = new int[4]
    {
      15,
      3,
      224 /*0xE0*/,
      224 /*0xE0*/
    };
    DenseTensor<float> denseTensor = new DenseTensor<float>(batch, new int[] { 15, 3, 224, 224 });
    List<NamedOnnxValue> inputs = new List<NamedOnnxValue>()
    {
      NamedOnnxValue.CreateFromTensor<float>(name, (Tensor<float>) denseTensor)
    };
    Stopwatch stopwatch3 = Stopwatch.StartNew();
    using (IDisposableReadOnlyCollection<DisposableNamedOnnxValue> source = puzzleEngine.RunWithCpuFallback(session, inputs))
    {
      stopwatch3.Stop();
      float[] numArray2 = puzzleEngine.Softmax(source.First<DisposableNamedOnnxValue>().AsTensor<float>().ToArray<float>(), 15);
      float[] numArray3 = new float[15];
      for (int index = 0; index < 15; ++index)
        numArray3[index] = numArray2[index * 2 + 1];
      int index1 = 0;
      float num4 = numArray3[0];
      for (int index2 = 1; index2 < 15; ++index2)
      {
        if ((double) numArray3[index2] < (double) num4)
        {
          num4 = numArray3[index2];
          index1 = index2;
        }
      }
      stopwatch1.Stop();
      return new PuzzleResult()
      {
        CorrectImage = new Bitmap((Image) getImage(variants[index1])),
        CorrectTileIds = new List<string>((IEnumerable<string>) getIds(variants[index1])),
        BestIndex = index1,
        Confidence = num4,
        InferenceTimeMs = (double) stopwatch3.ElapsedMilliseconds,
        TotalTimeMs = (double) stopwatch1.ElapsedMilliseconds,
        PreprocessTimeMs = stopwatch2.Elapsed.TotalMilliseconds,
        TaskStartMaxMs = num1,
        PreprocessThreads = num3
      };
    }
  }

  public Task<PuzzleResult> ClassifyAsync<T>(
    List<T> variants,
    Func<T, Bitmap> getImage,
    Func<T, List<string>> getIds)
  {
    return Task.Run<PuzzleResult>((Func<PuzzleResult>) (() => this.Classify<T>(variants, getImage, getIds)));
  }

  public void Dispose()
  {
    if (this._disposed)
      return;
    lock (puzzleEngine._lock)
    {
      puzzleEngine._session?.Dispose();
      puzzleEngine._session = (InferenceSession) null;
      puzzleEngine._isInitialized = false;
    }
    this._disposed = true;
  }

  public static void Reload(bool useDml = false)
  {
    lock (puzzleEngine._lock)
    {
      puzzleEngine._session?.Dispose();
      puzzleEngine._session = puzzleEngine.CreateSession("se2006.onnx", "se2006_cpu.onnx", useDml);
      puzzleEngine._isInitialized = true;
    }
  }
}


internal class IconLocatorEngine : IDisposable
{
  private const
#nullable disable
    string OnnxModelPath = "i0406.onnx";

  private const string PythonDir = "python_embedded";
  private const int ImgSize = 384;
  private const int HeatmapSize = 128 /*0x80*/;
  private const int NumIcons = 5;
  private const int IconEncoderSize = 224 /*0xE0*/;
  private const int StripRightCropPixels = 4;
  private const int MainWidth = 480;
  private const int MainHeight = 270;
  private const int TaskWidth = 480;
  private const int TaskHeight = 120;
  private const int SepHeight = 5;
  private const int TotalHeight = 395;

  private static readonly float[] Mean = new float[3]
  {
    0.485f,
    0.456f,
    0.406f
  };

  private static readonly float[] Std = new float[3]
  {
    0.229f,
    0.224f,
    0.225f
  };

  private static readonly Color[] VisColors = new Color[5]
  {
    Color.Red,
    Color.Lime,
    Color.Blue,
    Color.Yellow,
    Color.Magenta
  };

  private static
#nullable enable
    InferenceSession? _session;

  private static readonly
#nullable disable
    object _lock = new object();

  private static bool _isInitialized;
  private static bool _isWarmedUp;
  private bool _disposed;
  private static bool _pythonInitialized;

  private static
#nullable enable
    PyObject? _preprocessModule;

  private static readonly
#nullable disable
    object _pyCacheLock = new object();

  public static bool EnableDiagnostics = false;
  private static string _debugDir = "debug_output";
  private static readonly string _pythonExe = Path.Combine(AppContext.BaseDirectory, "python_embedded", "python.exe");
  private static readonly string _preprocessRunner = Path.Combine(AppContext.BaseDirectory, "preprocess_runner.py");
  private static readonly string _tempWorkDir = Path.Combine(Path.GetTempPath(), "icon_locator_work");
  private static bool _usingDml;

  public static bool IsInitialized => IconLocatorEngine._isInitialized;

  private static void Log(string message)
  {
    if (!IconLocatorEngine.EnableDiagnostics)
      return;
    Program.RuntimeLog("DEBUG", "Captcha.IconLocator", "Diagnostics", RuntimeLogger.SanitizeLegacyMessage(message));
  }

  private static void FlushLog()
  {
  }

  private static string ComputeMD5(string filePath)
  {
    try
    {
      using (MD5 md5 = MD5.Create())
      {
        using (FileStream fileStream = File.OpenRead(filePath))
          return BitConverter.ToString(((HashAlgorithm)md5).ComputeHash((Stream)fileStream)).Replace("-", "")
            .ToLowerInvariant();
      }
    }
    catch (Exception ex)
    {
      return "error: " + ex.Message;
    }
  }

  public static void Initialize(bool useDml = true)
  {
    if (IconLocatorEngine._isInitialized)
      return;
    lock (IconLocatorEngine._lock)
    {
      if (IconLocatorEngine._isInitialized)
        return;
      if (IconLocatorEngine.EnableDiagnostics)
        Program.RuntimeLog("DEBUG", "Captcha.IconLocator", nameof(Initialize), "Detailed model diagnostics enabled.");
      IconLocatorEngine.Log("\uD83D\uDE80 Starting initialization...");
      if (!IconLocatorEngine._pythonInitialized)
      {
        IconLocatorEngine.InitializePython();
        IconLocatorEngine._pythonInitialized = true;
      }

      IconLocatorEngine.Log(
        $"\uD83D\uDCE6 C# ONNX Runtime version: {typeof(InferenceSession).Assembly.GetName().Version}");
      string filePath = Path.Combine(AppContext.BaseDirectory, "i0406.onnx");
      IconLocatorEngine.Log("\uD83D\uDCC1 Model path: " + filePath);
      IconLocatorEngine.Log($"\uD83D\uDCCF Model exists: {File.Exists(filePath)}");
      if (File.Exists(filePath))
      {
        IconLocatorEngine.Log($"\uD83D\uDCCF Model size: {new FileInfo(filePath).Length:N0} bytes");
        IconLocatorEngine.Log("\uD83D\uDD10 Model MD5: " + IconLocatorEngine.ComputeMD5(filePath));
      }

      Stopwatch stopwatch = Stopwatch.StartNew();
      IconLocatorEngine._session = IconLocatorEngine.CreateSession("i0406.onnx", useDml);
      IconLocatorEngine.Log("\uD83D\uDCCB Session input names: " +
                            string.Join(", ", (IEnumerable<string>)IconLocatorEngine._session.InputNames));
      foreach (KeyValuePair<string, NodeMetadata> keyValuePair in (IEnumerable<KeyValuePair<string, NodeMetadata>>)
               IconLocatorEngine._session.InputMetadata)
        IconLocatorEngine.Log(
          $"   Input '{keyValuePair.Key}': shape=[{string.Join<int>(",", (IEnumerable<int>)keyValuePair.Value.Dimensions)}]");
      stopwatch.Stop();
      IconLocatorEngine._isInitialized = true;
      IconLocatorEngine.Log(
        $"\uD83D\uDE80 IconLocatorEngine initialized in {stopwatch.ElapsedMilliseconds}ms (DML: {useDml})");
      IconLocatorEngine.FlushLog();
    }
  }

  private static void InitializePython()
  {
    string baseDirectory = AppContext.BaseDirectory;
    string s1 = Path.Combine(baseDirectory, "python_embedded");
    IconLocatorEngine.Log("\uD83D\uDCC2 App dir: " + baseDirectory);
    IconLocatorEngine.Log("\uD83D\uDCC2 Python dir: " + s1);
    string str = Directory.Exists(s1)
      ? ((IEnumerable<string>)Directory.GetFiles(s1, "python3*.dll")).FirstOrDefault<string>(
        (Func<string, bool>)(f => Path.GetFileName(f) != "python3.dll"))
      : throw new DirectoryNotFoundException("❌ Python dir not found: " + s1);
    if (str == null)
      throw new FileNotFoundException("❌ python3X.dll not found in " + s1);
    IconLocatorEngine.Log("✅ Found Python DLL: " + Path.GetFileName(str));
    string s2 = ((IEnumerable<string>)Directory.GetFiles(s1, "python3*.zip")).FirstOrDefault<string>();
    if (s2 != null)
      IconLocatorEngine.Log("✅ Found stdlib zip: " + Path.GetFileName(s2));
    foreach (string file in Directory.GetFiles(s1, "python3*._pth"))
    {
      List<string> list = ((IEnumerable<string>)File.ReadAllLines(file)).ToList<string>();
      bool flag = false;
      for (int index = 0; index < list.Count; ++index)
      {
        if (list[index].Trim() == "#import site")
        {
          list[index] = "import site";
          flag = true;
        }
      }

      if (flag)
        File.WriteAllLines(file, (IEnumerable<string>)list);
      IconLocatorEngine.Log("✅ Updated " + Path.GetFileName(file));
    }

    Environment.SetEnvironmentVariable("PYTHONHOME", s1);
    Python.Runtime.Runtime.PythonDLL = str;
    try
    {
      PythonEngine.Initialize();
      IconLocatorEngine.Log("✅ PythonEngine initialized");
    }
    catch (Exception ex)
    {
      throw new Exception($"❌ PythonEngine.Initialize() failed: {ex.Message}\nDLL: {str}");
    }

    using (Py.GIL())
    {
      using (PyObject pyObject = PyModule.Import("sys"))
      {
        using (PyObject attr1 = pyObject.GetAttr("path"))
        {
          attr1.InvokeMethod("clear");
          attr1.InvokeMethod("append", (PyObject)new PyString(baseDirectory));
          attr1.InvokeMethod("append", (PyObject)new PyString(s1));
          if (s2 != null)
            attr1.InvokeMethod("append", (PyObject)new PyString(s2));
          string s3 = Path.Combine(s1, "Lib");
          if (Directory.Exists(s3))
            attr1.InvokeMethod("append", (PyObject)new PyString(s3));
          string s4 = Path.Combine(s1, "Lib", "site-packages");
          if (Directory.Exists(s4))
            attr1.InvokeMethod("append", (PyObject)new PyString(s4));
          string s5 = Path.Combine(s1, "DLLs");
          if (Directory.Exists(s5))
            attr1.InvokeMethod("append", (PyObject)new PyString(s5));
          using (PyObject attr2 = pyObject.GetAttr("version"))
          {
            IconLocatorEngine.Log($"\uD83D\uDC0D Python version: {attr2}");
            string[] strArray = new string[3]
            {
              "__future__",
              "PIL",
              "numpy"
            };
            foreach (string name in strArray)
            {
              try
              {
                using (PyModule.Import(name))
                  IconLocatorEngine.Log($"✅ {name} loaded");
              }
              catch (PythonException ex)
              {
                string message = $"❌ {name} not found: {ex.Message}";
                IconLocatorEngine.Log(message);
                throw new Exception(message);
              }
            }

            try
            {
              IconLocatorEngine._preprocessModule = PyModule.Import("preprocess");
              IconLocatorEngine.Log("✅ preprocess module preloaded");
            }
            catch (PythonException ex)
            {
              throw new Exception("❌ preprocess module not found: " + ex.Message);
            }
          }
        }
      }
    }
  }

  public static Task InitializeAsync(bool useDml = false)
  {
    return Task.Run((Action)(() => IconLocatorEngine.Initialize(useDml)));
  }

  public static Task EnsureWarmedUpAsync()
  {
    return Task.Run((Action)(() =>
    {
      try
      {
        InferenceSession session = IconLocatorEngine._session ?? IconLocatorEngine.GetSession();
        IconLocatorEngine.WarmupInference(session, session.InputNames.ToList<string>());
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Captcha.Icons", "Warmup", "Icon model warmup could not be started.", ex);
      }
    }));
  }

  private static bool SwitchToCpu(string reason)
  {
    lock (IconLocatorEngine._lock)
    {
      if (!IconLocatorEngine._usingDml)
        return false;
      try
      {
        IconLocatorEngine._session?.Dispose();
      }
      catch (Exception ex)
      {
        Program.RuntimeLog("WARN", "Captcha.Icons", "Fallback", "Could not dispose the DirectML session cleanly.", ex);
      }

      IconLocatorEngine._session = (InferenceSession)null;
      IconLocatorEngine._isWarmedUp = false;
      IconLocatorEngine._session = IconLocatorEngine.CreateSession("i0406.onnx", false);
      IconLocatorEngine._isInitialized = true;
      Program.RuntimeLog("WARN", "Captcha.Icons", "Fallback", $"Icon model switched from DirectML to CPU: {reason}.");
      return true;
    }
  }

  private static IDisposableReadOnlyCollection<DisposableNamedOnnxValue> RunWithCpuFallback(
    InferenceSession session,
    List<NamedOnnxValue> inputs)
  {
    try
    {
      return session.Run((IReadOnlyCollection<NamedOnnxValue>)inputs);
    }
    catch (Exception ex)
    {
      bool flag = IconLocatorEngine._session != session;
      if (!IconLocatorEngine.SwitchToCpu("inference failed") && !flag)
        throw;
      Program.RuntimeLog("WARN", "Captcha.Icons", "Fallback",
        "Inference failed on DirectML; retrying the same batch on the current session.", ex);
      return (IconLocatorEngine._session ?? IconLocatorEngine.GetSession()).Run(
        (IReadOnlyCollection<NamedOnnxValue>)inputs);
    }
  }

  private static InferenceSession CreateSession(string modelPath, bool tryDml)
  {
    Program.RuntimeLog("INFO", "Captcha.Puzzle", "Provider",
      $"CreateSession: tryDml={tryDml}\n{Environment.StackTrace}");
    string fullPath = Path.Combine(AppContext.BaseDirectory, modelPath);
    if (!File.Exists(fullPath))
      throw new FileNotFoundException("❌ Модель не найдена: " + fullPath);
    Func<SessionOptions> func = (Func<SessionOptions>)(() => new SessionOptions()
    {
      GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL,
      ExecutionMode = ExecutionMode.ORT_PARALLEL,
      IntraOpNumThreads = 8,
      InterOpNumThreads = 1,
      LogSeverityLevel = OrtLoggingLevel.ORT_LOGGING_LEVEL_ERROR,
      EnableMemoryPattern = true
    });
    if (tryDml)
    {
      try
      {
        SessionOptions dmlOptions = func();
        dmlOptions.AppendExecutionProvider_DML();
        using (CancellationTokenSource cancellationTokenSource =
               new CancellationTokenSource(TimeSpan.FromSeconds(10.0)))
        {
          Task<InferenceSession> task = Task.Run<InferenceSession>(
            (Func<InferenceSession>)(() => new InferenceSession(fullPath, dmlOptions)), cancellationTokenSource.Token);
          if (((Task)task).Wait(TimeSpan.FromSeconds(10.0)))
          {
            IconLocatorEngine.Log("✅ IconLocator: DirectML provider active");
            IconLocatorEngine._usingDml = true;
            return task.Result;
          }

          IconLocatorEngine.Log("⚠️ IconLocator: DML timeout, falling back to CPU");
        }
      }
      catch (Exception ex)
      {
        IconLocatorEngine.Log($"⚠️ IconLocator: DML error: {ex.Message}, using CPU");
      }
    }

    IconLocatorEngine._usingDml = false;
    return new InferenceSession(fullPath, func());
  }

  private static InferenceSession GetSession()
  {
    if (IconLocatorEngine._session != null)
      return IconLocatorEngine._session;
    lock (IconLocatorEngine._lock)
    {
      if (IconLocatorEngine._session != null)
        return IconLocatorEngine._session;
      IconLocatorEngine._session = IconLocatorEngine.CreateSession("i0406.onnx", false);
      IconLocatorEngine._isInitialized = true;
      return IconLocatorEngine._session;
    }
  }

  private static byte[] BitmapToRawRgba(Bitmap bmp, out int width, out int height)
  {
    width = bmp.Width;
    height = bmp.Height;
    int length = width * 4;
    Bitmap bitmap = bmp;
    bool flag = false;
    if (bmp.PixelFormat != PixelFormat.Format32bppArgb && bmp.PixelFormat != PixelFormat.Format32bppPArgb)
    {
      bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
      using (Graphics graphics = Graphics.FromImage((Image)bitmap))
      {
        graphics.DrawImage((Image)bmp, 0, 0);
        flag = true;
      }
    }

    try
    {
      Rectangle rect = new Rectangle(0, 0, width, height);
      System.Drawing.Imaging.BitmapData bitmapdata =
        bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      try
      {
        int num1 = Math.Abs(bitmapdata.Stride);
        byte[] destination = new byte[height * length];
        if (num1 == length)
        {
          Marshal.Copy(bitmapdata.Scan0, destination, 0, destination.Length);
        }
        else
        {
          for (int index = 0; index < height; ++index)
            Marshal.Copy(IntPtr.Add(bitmapdata.Scan0, index * num1), destination, index * length, length);
        }

        for (int index = 0; index < destination.Length; index += 4)
        {
          byte num2 = destination[index];
          byte num3 = destination[index + 1];
          byte num4 = destination[index + 2];
          byte num5 = destination[index + 3];
          destination[index] = num4;
          destination[index + 1] = num3;
          destination[index + 2] = num2;
          destination[index + 3] = num5;
        }

        return destination;
      }
      finally
      {
        bitmap.UnlockBits(bitmapdata);
      }
    }
    finally
    {
      if (flag)
        bitmap.Dispose();
    }
  }

  private static PyObject GetPreprocessModule()
  {
    if (IconLocatorEngine._preprocessModule != (PyObject)null)
      return IconLocatorEngine._preprocessModule;
    lock (IconLocatorEngine._pyCacheLock)
    {
      if (IconLocatorEngine._preprocessModule != (PyObject)null)
        return IconLocatorEngine._preprocessModule;
      IconLocatorEngine._preprocessModule = PyModule.Import("preprocess");
      return IconLocatorEngine._preprocessModule;
    }
  }

  private static (string imgName, string iconsName) IdentifyInputNames(InferenceSession session)
  {
    string str1 = (string)null;
    string str2 = (string)null;
    foreach (string inputName in (IEnumerable<string>)session.InputNames)
    {
      int[] dimensions = session.InputMetadata[inputName].Dimensions;
      if (dimensions.Length == 4 &&
          (dimensions[2] == 384 && dimensions[3] == 384 || dimensions[2] == -1 && dimensions[3] == -1))
        str1 = inputName;
      else if (dimensions.Length == 5 && (dimensions[1] == 5 && dimensions[3] == 224 /*0xE0*/ ||
                                          dimensions[1] == -1 && dimensions[3] == -1))
        str2 = inputName;
    }

    if (str1 == null || str2 == null)
    {
      IconLocatorEngine.Log("⚠️ Could not identify inputs by shape, using fallback order");
      str1 = session.InputNames[0];
      str2 = session.InputNames.Count > 1 ? session.InputNames[1] : session.InputNames[0];
    }

    return (str1, str2);
  }

  private static void EnsureWorkDir()
  {
    if (Directory.Exists(IconLocatorEngine._tempWorkDir))
      return;
    Directory.CreateDirectory(IconLocatorEngine._tempWorkDir);
  }


private static (float[] imgTensor, float[] iconsTensor, double scale, int padX, int padY) PreprocessWithPython(Bitmap quesBitmap, Bitmap iconsStripBitmap)
{
    float[] mean = { 0.485f, 0.456f, 0.406f };
    float[] std = { 0.229f, 0.224f, 0.225f };

    // --- 1. Основная картинка (384x384) ---
    float[] imgTensor = new float[3 * 384 * 384];
    int targetSize = 384;
    double scale = Math.Min((double)targetSize / quesBitmap.Width, (double)targetSize / quesBitmap.Height);
    int newW = (int)Math.Round(quesBitmap.Width * scale);
    int newH = (int)Math.Round(quesBitmap.Height * scale);
    int padX = (targetSize - newW) / 2;
    int padY = (targetSize - newH) / 2;

    using (var matQues = OpenCvSharp.Extensions.BitmapConverter.ToMat(quesBitmap))
    {
        Cv2.CvtColor(matQues, matQues, ColorConversionCodes.BGR2RGB);
        using (var resized = new Mat())
        {
            Cv2.Resize(matQues, resized, new OpenCvSharp.Size(newW, newH));
            for (int y = 0; y < newH; y++)
            {
                for (int x = 0; x < newW; x++)
                {
                    var pixel = resized.At<Vec3b>(y, x);
                    int py = y + padY;
                    int px = x + padX;
                    imgTensor[0 * 384 * 384 + py * 384 + px] = (pixel.Item0 / 255.0f - mean[0]) / std[0];
                    imgTensor[1 * 384 * 384 + py * 384 + px] = (pixel.Item1 / 255.0f - mean[1]) / std[1];
                    imgTensor[2 * 384 * 384 + py * 384 + px] = (pixel.Item2 / 255.0f - mean[2]) / std[2];
                }
            }
        }
    }

    // --- 2. Иконки (5 x 224 x 224) ---
    float[] iconsTensor = new float[5 * 3 * 224 * 224];
    using (var matIcons = OpenCvSharp.Extensions.BitmapConverter.ToMat(iconsStripBitmap))
    {
        Cv2.CvtColor(matIcons, matIcons, ColorConversionCodes.BGR2RGB);
        int iconW = matIcons.Width / 5;
        for (int i = 0; i < 5; i++)
        {
            using (var iconCrop = matIcons[new OpenCvSharp.Rect(i * iconW, 0, iconW, matIcons.Height)])
            using (var iconResized = new Mat())
            {
                Cv2.Resize(iconCrop, iconResized, new OpenCvSharp.Size(224, 224));
                for (int y = 0; y < 224; y++)
                {
                    for (int x = 0; x < 224; x++)
                    {
                        var pixel = iconResized.At<Vec3b>(y, x);
                        iconsTensor[i * 3 * 224 * 224 + 0 * 224 * 224 + y * 224 + x] = (pixel.Item0 / 255.0f - mean[0]) / std[0];
                        iconsTensor[i * 3 * 224 * 224 + 1 * 224 * 224 + y * 224 + x] = (pixel.Item1 / 255.0f - mean[1]) / std[1];
                        iconsTensor[i * 3 * 224 * 224 + 2 * 224 * 224 + y * 224 + x] = (pixel.Item2 / 255.0f - mean[2]) / std[2];
                    }
                }
            }
        }
    }

    return (imgTensor, iconsTensor, scale, padX, padY);
}

  private static void WarmupInference(InferenceSession session, List<string> inputNames)
  {
    if (IconLocatorEngine._isWarmedUp)
      return;
    lock (IconLocatorEngine._lock)
    {
      if (IconLocatorEngine._isWarmedUp)
        return;
      IconLocatorEngine.Log("\uD83D\uDD25 Warmup inference...");
      Stopwatch stopwatch = Stopwatch.StartNew();
      float[] numArray1 = new float[442368 /*0x06C000*/];
      float[] numArray2 = new float[752640];
      (string str1, string str2) = IconLocatorEngine.IdentifyInputNames(session);
      // ISSUE: field reference
      // ISSUE: field reference
      List<NamedOnnxValue> inputs = new List<NamedOnnxValue>()
      {
        NamedOnnxValue.CreateFromTensor<float>(str1, new DenseTensor<float>(numArray1, new int[] { 1, 3, 384, 384 })),
        NamedOnnxValue.CreateFromTensor<float>(str2, new DenseTensor<float>(numArray2, new int[] { 1, 5, 3, 224, 224 }))
      };
      using (IconLocatorEngine.RunWithCpuFallback(session, inputs))
      {
        stopwatch.Stop();
        IconLocatorEngine.Log($"✅ Warmup completed in {stopwatch.ElapsedMilliseconds}ms");
        IconLocatorEngine._isWarmedUp = true;
      }
    }
  }

  public static IconSearchResult LocateIcons(Bitmap quesBitmap, Bitmap iconsStripBitmap, string? saveVisualizationPath = null, string? debugOutputDir = null)
{
    Stopwatch stopwatch1 = Stopwatch.StartNew();
    try
    {
        InferenceSession session1 = IconLocatorEngine._session ?? IconLocatorEngine.GetSession();
        IconLocatorEngine.WarmupInference(session1, session1.InputNames.ToList<string>());
        InferenceSession session2 = IconLocatorEngine._session ?? session1;
        
        // Тут вызывается препроцессинг (тот, который ты используешь - Python или C#)
        (float[] imgTensor, float[] iconsTensor, double scale, int padX, int padY) = IconLocatorEngine.PreprocessWithPython(quesBitmap, iconsStripBitmap);
        
        (string str1, string str2) = IconLocatorEngine.IdentifyInputNames(session2);
        
        List<NamedOnnxValue> inputs = new List<NamedOnnxValue>()
        {
            NamedOnnxValue.CreateFromTensor<float>(str1, new DenseTensor<float>(imgTensor, new int[] { 1, 3, 384, 384 })),
            NamedOnnxValue.CreateFromTensor<float>(str2, new DenseTensor<float>(iconsTensor, new int[] { 1, 5, 3, 224, 224 }))
        };
        
        Stopwatch stopwatch2 = Stopwatch.StartNew();
        using (IDisposableReadOnlyCollection<DisposableNamedOnnxValue> source1 = IconLocatorEngine.RunWithCpuFallback(session2, inputs))
        {
            stopwatch2.Stop();
            float[] array = source1.First<DisposableNamedOnnxValue>().AsTensor<float>().ToArray<float>();
            float[] numArray = new float[81920];
            for (int index = 0; index < numArray.Length; ++index)
                numArray[index] = (float)(1.0 / (1.0 + (double)MathF.Exp(0.0f - array[index])));
                
            PointF[] source2 = new PointF[5];
            for (int index1 = 0; index1 < 5; ++index1)
            {
                int index2 = index1 * 128 * 128;
                int num1 = index2;
                float num2 = numArray[index2];
                for (int index3 = 1; index3 < 16384; ++index3)
                {
                    if ((double)numArray[index2 + index3] > (double)num2)
                    {
                        num2 = numArray[index2 + index3];
                        num1 = index2 + index3;
                    }
                }
                int num3 = num1 - index2;
                float num4 = (float)(num3 / 128) / (float)Math.Max(1, (int)sbyte.MaxValue);
                float num5 = (float)((double)(num3 % 128) / (double)Math.Max(1, (int)sbyte.MaxValue) * 384.0);
                float num6 = num4 * 384f;
                source2[index1] = new PointF((num5 - (float)padX) / (float)scale, (num6 - (float)padY) / (float)scale);
            }
            
            List<bool> boolList = new List<bool>();
            for (int index = 0; index < 5; ++index)
                boolList.Add((double)source2[index].Y < 270.0);
                
            IconSearchResult iconSearchResult1 = new IconSearchResult();
            iconSearchResult1.IconPositions = ((IEnumerable<PointF>)source2).ToList<PointF>();
            iconSearchResult1.IconFound = boolList;
            
            TimeSpan elapsed = stopwatch2.Elapsed;
            iconSearchResult1.InferenceTimeMs = elapsed.TotalMilliseconds;
            elapsed = stopwatch1.Elapsed;
            iconSearchResult1.TotalTimeMs = elapsed.TotalMilliseconds;
            
            return iconSearchResult1;
        }
    }
    catch (Exception ex)
    {
        IconLocatorEngine.Log($"❌ LocateIcons error: {ex.Message}\n{ex.StackTrace}");
        IconLocatorEngine.FlushLog();
        return new IconSearchResult();
    }
}
  
  public 
  #nullable disable
  Task<IconSearchResult> LocateIconsAsync(
    Bitmap quesBitmap,
    Bitmap iconsStripBitmap,
    #nullable enable
    string? saveVisualizationPath = null,
    string? debugOutputDir = null)
  {
    return Task.Run<IconSearchResult>((Func<IconSearchResult>) (() => IconLocatorEngine.LocateIcons(quesBitmap, iconsStripBitmap, saveVisualizationPath, debugOutputDir)));
  }

  public void Dispose()
  {
    if (this._disposed)
      return;
    lock (IconLocatorEngine._lock)
    {
      IconLocatorEngine._session?.Dispose();
      IconLocatorEngine._session = (InferenceSession) null;
      IconLocatorEngine._isInitialized = false;
      IconLocatorEngine._isWarmedUp = false;
      if (IconLocatorEngine._preprocessModule != (PyObject) null)
      {
        try
        {
          IconLocatorEngine._preprocessModule.Dispose();
        }
        catch
        {
        }
        IconLocatorEngine._preprocessModule = (PyObject) null;
      }
    }
    this._disposed = true;
  }

  public static void Reload(bool useDml = false)
  {
    lock (IconLocatorEngine._lock)
    {
      IconLocatorEngine._session?.Dispose();
      IconLocatorEngine._session = IconLocatorEngine.CreateSession("i0406.onnx", useDml);
      IconLocatorEngine._isInitialized = true;
      IconLocatorEngine._isWarmedUp = false;
    }
  }
  
}




public class PuzzleResult
{
  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public Bitmap CorrectImage { get; set; }

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public List<string> CorrectTileIds { get; set; } = new List<string>();

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public int BestIndex { get; set; }

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public float Confidence { get; set; }

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public double InferenceTimeMs { get; set; }

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public double TotalTimeMs { get; set; }

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public double PreprocessTimeMs { get; set; }

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public double TaskStartMaxMs { get; set; }

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public int PreprocessThreads { get; set; }
}



public class IconSearchResult
{
  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public List<PointF> IconPositions { get; set; } = new List<PointF>();

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public List<bool> IconFound { get; set; } = new List<bool>();

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public double InferenceTimeMs { get; set; }

  [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
  public double TotalTimeMs { get; set; }
}
