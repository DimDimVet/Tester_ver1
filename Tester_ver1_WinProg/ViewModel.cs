using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;

namespace Tester_ver1_WinProg
{
    public class ViewModel : INotifyPropertyChanged
    {
        /*модель*/
        HandlerCOM handlerCOM;

        /*кнопки*/
        /*Настройки порта*/
        public ICommand RefreshBtnClick { get; set; }
        private bool _refreshBtnIsEnable;
        public bool RefreshBtnIsEnable
        {
            get => _refreshBtnIsEnable;
            set
            {
                if (_refreshBtnIsEnable == value) return;
                _refreshBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand OpenBtnClick { get; set; }
        private bool _openBtnIsEnable;
        public bool OpenBtnIsEnable
        {
            get => _openBtnIsEnable;
            set
            {
                if (_openBtnIsEnable == value) return;
                _openBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand CloseBtnClick { get; set; }
        private bool _closeBtnIsEnable;
        public bool CloseBtnIsEnable
        {
            get => _closeBtnIsEnable;
            set
            {
                if (_closeBtnIsEnable == value) return;
                _closeBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand SendBtnClick { get; set; }
        private bool _sendBtnIsEnable;
        public bool SendBtnIsEnable
        {
            get => _sendBtnIsEnable;
            set
            {
                if (_sendBtnIsEnable == value) return;
                _sendBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand ClearBtnClick { get; set; }
        private bool _clearBtnIsEnable;
        public bool ClearBtnIsEnable
        {
            get => _clearBtnIsEnable;
            set
            {
                if (_clearBtnIsEnable == value) return;
                _clearBtnIsEnable = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату РЕЛЕ*/
        public ICommand ReleONBtnClick { get; set; }
        private Brush _releONBackground;
        public Brush ReleONBackground
        {
            get => _releONBackground;
            set
            {
                if (_releONBackground == value) return;
                _releONBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand ReleOFFBtnClick { get; set; }
        private Brush _releOFFBackground;
        public Brush ReleOFFBackground
        {
            get => _releOFFBackground;
            set
            {
                if (_releOFFBackground == value) return;
                _releOFFBackground = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату читать ADC*/
        public ICommand ADCReadBtnClick { get; set; }
        private Brush _ADCReadBackground;
        public Brush ADCReadBackground
        {
            get => _ADCReadBackground;
            set
            {
                if (_ADCReadBackground == value) return;
                _ADCReadBackground = value;
                OnPropertyChanged();
            }
        }
        /*Команды установить порт 1 ADC*/
        public ICommand ADCIN1BtnClick { get; set; }
        private Brush _ADCIN1Background;
        public Brush ADCIN1Background
        {
            get => _ADCIN1Background;
            set
            {
                if (_ADCIN1Background == value) return;
                _ADCIN1Background = value;
                OnPropertyChanged();
            }
        }
        /*Команды установить порт 2 ADC*/
        public ICommand ADCIN2BtnClick { get; set; }
        private Brush _ADCIN2Background;
        public Brush ADCIN2Background
        {
            get => _ADCIN2Background;
            set
            {
                if (_ADCIN2Background == value) return;
                _ADCIN2Background = value;
                OnPropertyChanged();
            }
        }
        /*Команды установить порт 3 ADC*/
        public ICommand ADCIN3BtnClick { get; set; }
        private Brush _ADCIN3Background;
        public Brush ADCIN3Background
        {
            get => _ADCIN3Background;
            set
            {
                if (_ADCIN3Background == value) return;
                _ADCIN3Background = value;
                OnPropertyChanged();
            }
        }
        /*Команды установить порт 4 ADC*/
        public ICommand ADCIN4BtnClick { get; set; }
        private Brush _ADCIN4Background;
        public Brush ADCIN4Background
        {
            get => _ADCIN4Background;
            set
            {
                if (_ADCIN4Background == value) return;
                _ADCIN4Background = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату канал 1*/
        public ICommand AdgIn1ONBtnClick { get; set; }
        private Brush _adgIn1ONBackground;
        public Brush AdgIn1ONBackground
        {
            get => _adgIn1ONBackground;
            set
            {
                if (_adgIn1ONBackground == value) return;
                _adgIn1ONBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgIn1OFFBtnClick { get; set; }
        private Brush _adgIn1OFFBackground;
        public Brush AdgIn1OFFBackground
        {
            get => _adgIn1OFFBackground;
            set
            {
                if (_adgIn1OFFBackground == value) return;
                _adgIn1OFFBackground = value;
                OnPropertyChanged();
            }
        }

        public ICommand AdgS1ONBtnClick { get; set; }
        private Brush _adgS1ONBackground;
        public Brush AdgS1ONBackground
        {
            get => _adgS1ONBackground;
            set
            {
                if (_adgS1ONBackground == value) return;
                _adgS1ONBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS1OFFBtnClick { get; set; }
        private Brush _adgS1OFFBackground;
        public Brush AdgS1OFFBackground
        {
            get => _adgS1OFFBackground;
            set
            {
                if (_adgS1OFFBackground == value) return;
                _adgS1OFFBackground = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату канал 2*/
        public ICommand AdgIn2ONBtnClick { get; set; }
        private Brush _adgIn2ONBackground;
        public Brush AdgIn2ONBackground
        {
            get => _adgIn2ONBackground;
            set
            {
                if (_adgIn2ONBackground == value) return;
                _adgIn2ONBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS2ONBtnClick { get; set; }
        private Brush _adgS2ONBackground;
        public Brush AdgS2ONBackground
        {
            get => _adgS2ONBackground;
            set
            {
                if (_adgS2ONBackground == value) return;
                _adgS2ONBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgIn2OFFBtnClick { get; set; }
        private Brush _adgIn2OFFBackground;
        public Brush AdgIn2OFFBackground
        {
            get => _adgIn2OFFBackground;
            set
            {
                if (_adgIn2OFFBackground == value) return;
                _adgIn2OFFBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS2OFFBtnClick { get; set; }
        private Brush _adgS2OFFBackground;
        public Brush AdgS2OFFBackground
        {
            get => _adgS2OFFBackground;
            set
            {
                if (_adgS2OFFBackground == value) return;
                _adgS2OFFBackground = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату канал 3*/

        public ICommand AdgIn3ONBtnClick { get; set; }
        private Brush _adgIn3ONBackground;
        public Brush AdgIn3ONBackground
        {
            get => _adgIn3ONBackground;
            set
            {
                if (_adgIn3ONBackground == value) return;
                _adgIn3ONBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS3ONBtnClick { get; set; }
        private Brush _adgS3ONBackground;
        public Brush AdgS3ONBackground
        {
            get => _adgS3ONBackground;
            set
            {
                if (_adgS3ONBackground == value) return;
                _adgS3ONBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgIn3OFFBtnClick { get; set; }
        private Brush _adgIn3OFFBackground;
        public Brush AdgIn3OFFBackground
        {
            get => _adgIn3OFFBackground;
            set
            {
                if (_adgIn3OFFBackground == value) return;
                _adgIn3OFFBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS3OFFBtnClick { get; set; }
        private Brush _adgS3OFFBackground;
        public Brush AdgS3OFFBackground
        {
            get => _adgS3OFFBackground;
            set
            {
                if (_adgS3OFFBackground == value) return;
                _adgS3OFFBackground = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату канал 4*/
        public ICommand AdgIn4ONBtnClick { get; set; }
        private Brush _adgIn4ONBackground;
        public Brush AdgIn4ONBackground
        {
            get => _adgIn4ONBackground;
            set
            {
                if (_adgIn4ONBackground == value) return;
                _adgIn4ONBackground = value;
                OnPropertyChanged();
            }
        }

        public ICommand AdgS4ONBtnClick { get; set; }
        private Brush _adgS4ONBackground;
        public Brush AdgS4ONBackground
        {
            get => _adgS4ONBackground;
            set
            {
                if (_adgS4ONBackground == value) return;
                _adgS4ONBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgIn4OFFBtnClick { get; set; }
        private Brush _adgIn4OFFBackground;
        public Brush AdgIn4OFFBackground
        {
            get => _adgIn4OFFBackground;
            set
            {
                if (_adgIn4OFFBackground == value) return;
                _adgIn4OFFBackground = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS4OFFBtnClick { get; set; }
        private Brush _adgS4OFFBackground;
        public Brush AdgS4OFFBackground
        {
            get => _adgS4OFFBackground;
            set
            {
                if (_adgS4OFFBackground == value) return;
                _adgS4OFFBackground = value;
                OnPropertyChanged();
            }
        }

        /*чеки*/
        private bool _rtsCheckClick;//
        public bool RtsCheckClick
        {
            get => _rtsCheckClick;
            set
            {
                if (_rtsCheckClick == value) return;
                _rtsCheckClick = value;
                OnPropertyChanged();
            }
        }

        private bool _dtrCheckClick;//
        public bool DtrCheckClick
        {
            get => _dtrCheckClick;
            set
            {
                if (_dtrCheckClick == value) return;
                _dtrCheckClick = value;
                OnPropertyChanged();
            }
        }

        /*списки*/
        public ObservableCollection<string> PortCombo { get; set; } = new ObservableCollection<string>();//
        private string _portComboSelectItem;
        public string PortComboSelectItem
        {
            get => _portComboSelectItem;
            set
            {
                if (_portComboSelectItem == value) return;
                _portComboSelectItem = value;
                OnPropertyChanged();
            }
        }
        private int _portComboSelectIndex;
        public int PortComboSelectIndex
        {
            get => _portComboSelectIndex;
            set
            {
                if (_portComboSelectIndex == value) return;
                _portComboSelectIndex = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<int> BaudCombo { get; set; } = new ObservableCollection<int>();//
        private int _baudComboSelectItem;
        public int BaudComboSelectItem
        {
            get => _baudComboSelectItem;
            set
            {
                if (_baudComboSelectItem == value) return;
                _baudComboSelectItem = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<Parity> ParityCombo { get; set; } = new ObservableCollection<Parity>();//
        private Parity _parityComboSelectItem;
        public Parity ParityComboSelectItem
        {
            get => _parityComboSelectItem;
            set
            {
                if (_parityComboSelectItem == value) return;
                _parityComboSelectItem = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<int> DataBitsCombo { get; set; } = new ObservableCollection<int>();//
        private int _dataBitsComboSelectItem;
        public int DataBitsComboSelectItem
        {
            get => _dataBitsComboSelectItem;
            set
            {
                if (_dataBitsComboSelectItem == value) return;
                _dataBitsComboSelectItem = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<StopBits> StopBitsCombo { get; set; } = new ObservableCollection<StopBits>();//
        private StopBits _stopBitsComboSelectItem;
        public StopBits StopBitsComboSelectItem
        {
            get => _stopBitsComboSelectItem;
            set
            {
                if (_stopBitsComboSelectItem == value) return;
                _stopBitsComboSelectItem = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<Handshake> HandshakeCombo { get; set; } = new ObservableCollection<Handshake>();//
        private Handshake _handshakeComboSelectItem;
        public Handshake HandshakeComboSelectItem
        {
            get => _handshakeComboSelectItem;
            set
            {
                if (_handshakeComboSelectItem == value) return;
                _handshakeComboSelectItem = value;
                OnPropertyChanged();
            }
        }

        /*тексты*/
        private string _logText;
        public string LogText
        {
            get => _logText;
            set
            {
                if (_logText == value) return;
                _logText = value;
                OnPropertyChanged();
            }
        }
        private string _sendBox;
        public string SendBox
        {
            get => _sendBox;
            set
            {
                if (_sendBox == value) return;
                _sendBox = value;
                OnPropertyChanged();
            }
        }

        private string _logInfa;
        public string LogInfa
        {
            get => _logInfa;
            set
            {
                if (_logInfa == value) return;
                _logInfa = value;
                OnPropertyChanged();
            }
        }
        
        /*вход*/
        public ViewModel()
        {
            InitButtons();

            handlerCOM = new HandlerCOM(this);

            MainWindow.OnIsClosed += Closed;
        }
        private void InitButtons()
        {
            RefreshBtnClick = new RelayCommand(OnRefreshBtnClick, CanRefreshBtnClick);
            OpenBtnClick = new RelayCommand(OnOpenBtnClick, CanOpenBtnClick);
            CloseBtnClick = new RelayCommand(OnCloseBtnClick, CanCloseBtnClick);
            SendBtnClick = new RelayCommand(OnSendBtnClick, CanSendBtnClick);
            ClearBtnClick = new RelayCommand(OnClearBtnClick, CanClearBtnClick);

            ReleONBtnClick = new RelayCommand(OnReleONBtnClick, CanReleONBtnClick);
            ReleOFFBtnClick = new RelayCommand(OnReleOFFBtnClick, CanReleOFFBtnClick);

            ADCReadBtnClick = new RelayCommand(OnADCReadBtnClick, CanADCReadBtnClick);

            ADCIN1BtnClick = new RelayCommand(OnADCIN1BtnClick, CanADCIN1BtnClick);
            ADCIN2BtnClick = new RelayCommand(OnADCIN2BtnClick, CanADCIN2BtnClick);
            ADCIN3BtnClick = new RelayCommand(OnADCIN3BtnClick, CanADCIN3BtnClick);
            ADCIN4BtnClick = new RelayCommand(OnADCIN4BtnClick, CanADCIN4BtnClick);

            AdgIn1ONBtnClick = new RelayCommand(OnAdgIn1ONBtnClick, CanAdgIn1ONBtnClick);
            AdgS1ONBtnClick = new RelayCommand(OnAdgS1ONBtnClick, CanAdgS1ONBtnClick);
            AdgIn1OFFBtnClick = new RelayCommand(OnAdgIn1OFFBtnClick, CanAdgIn1OFFBtnClick);
            AdgS1OFFBtnClick = new RelayCommand(OnAdgS1OFFBtnClick, CanAdgS1OFFBtnClick);

            AdgIn2ONBtnClick = new RelayCommand(OnAdgIn2ONBtnClick, CanAdgIn2ONBtnClick);
            AdgS2ONBtnClick = new RelayCommand(OnAdgS2ONBtnClick, CanAdgS2ONBtnClick);
            AdgIn2OFFBtnClick = new RelayCommand(OnAdgIn2OFFBtnClick, CanAdgIn2OFFBtnClick);
            AdgS2OFFBtnClick = new RelayCommand(OnAdgS2OFFBtnClick, CanAdgS2OFFBtnClick);

            AdgIn3ONBtnClick = new RelayCommand(OnAdgIn3ONBtnClick, CanAdgIn3ONBtnClick);
            AdgS3ONBtnClick = new RelayCommand(OnAdgS3ONBtnClick, CanAdgS3ONBtnClick);
            AdgIn3OFFBtnClick = new RelayCommand(OnAdgIn3OFFBtnClick, CanAdgIn3OFFBtnClick);
            AdgS3OFFBtnClick = new RelayCommand(OnAdgS3OFFBtnClick, CanAdgS3OFFBtnClick);

            AdgIn4ONBtnClick = new RelayCommand(OnAdgIn4ONBtnClick, CanAdgIn4ONBtnClick);
            AdgS4ONBtnClick = new RelayCommand(OnAdgS4ONBtnClick, CanAdgS4ONBtnClick);
            AdgIn4OFFBtnClick = new RelayCommand(OnAdgIn4OFFBtnClick, CanAdgIn4OFFBtnClick);
            AdgS4OFFBtnClick = new RelayCommand(OnAdgS4OFFBtnClick, CanAdgS4OFFBtnClick);

        }

        /*обработка кнопок РЕЛЕ*/
        public void OnReleONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandONRELE);
            ReleONBackground = handlerCOM.ColorOn;
            ReleOFFBackground = handlerCOM.ColorOFF;
        }
        private bool CanReleONBtnClick(object parameter)
        {
            return true;
        }

        public void OnReleOFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandOFFRELE);
            ReleOFFBackground = handlerCOM.ColorOn;
            ReleONBackground = handlerCOM.ColorOFF;
        }
        private bool CanReleOFFBtnClick(object parameter)
        {
            return true;
        }
        /*Команды на плату читать ADC*/
        public void OnADCReadBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandADCRead);
        }
        private bool CanADCReadBtnClick(object parameter)
        {
            return true;
        }
        /*Команды установить порт 1 ADC*/
        public void OnADCIN1BtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandADCIN1);
            ADCIN1Background = handlerCOM.ColorOn;
            ADCIN2Background = handlerCOM.ColorOFF;
            ADCIN3Background = handlerCOM.ColorOFF;
            ADCIN4Background = handlerCOM.ColorOFF;
        }
        private bool CanADCIN1BtnClick(object parameter)
        {
            return true;
        }
        /*Команды установить порт 2 ADC*/
        public void OnADCIN2BtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandADCIN2);
            ADCIN1Background = handlerCOM.ColorOFF;
            ADCIN2Background = handlerCOM.ColorOn;
            ADCIN3Background = handlerCOM.ColorOFF;
            ADCIN4Background = handlerCOM.ColorOFF;
        }
        private bool CanADCIN2BtnClick(object parameter)
        {
            return true;
        }
        /*Команды установить порт 3 ADC*/
        public void OnADCIN3BtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandADCIN3);
            ADCIN1Background = handlerCOM.ColorOFF;
            ADCIN2Background = handlerCOM.ColorOFF;
            ADCIN3Background = handlerCOM.ColorOn;
            ADCIN4Background = handlerCOM.ColorOFF;
        }
        private bool CanADCIN3BtnClick(object parameter)
        {
            return true;
        }
        /*Команды установить порт 4 ADC*/
        public void OnADCIN4BtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandADCIN4);
            ADCIN1Background = handlerCOM.ColorOFF;
            ADCIN2Background = handlerCOM.ColorOFF;
            ADCIN3Background = handlerCOM.ColorOFF;
            ADCIN4Background = handlerCOM.ColorOn;
        }
        private bool CanADCIN4BtnClick(object parameter)
        {
            return true;
        }
        /*обработка кнопок канал 1*/
        public void OnAdgIn1ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn1ON);
            AdgIn1ONBackground = handlerCOM.ColorOn;
            AdgIn1OFFBackground = handlerCOM.ColorOFF;
        }
        private bool CanAdgIn1ONBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS1ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS1ON);
            AdgS1ONBackground = handlerCOM.ColorOn;
            AdgS1OFFBackground = handlerCOM.ColorOFF;
        }
        private bool CanAdgS1ONBtnClick(object parameter)
        {
            return true;
        }
        //
        public void OnAdgIn1OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn1OFF);
            AdgIn1ONBackground = handlerCOM.ColorOFF;
            AdgIn1OFFBackground = handlerCOM.ColorOn;
        }
        private bool CanAdgIn1OFFBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS1OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS1OFF);
            AdgS1ONBackground = handlerCOM.ColorOFF;
            AdgS1OFFBackground = handlerCOM.ColorOn;
        }
        private bool CanAdgS1OFFBtnClick(object parameter)
        {
            return true;
        }

        /*обработка кнопок канал 2*/
        public void OnAdgIn2ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn2ON);
            AdgIn2ONBackground = handlerCOM.ColorOn;
            AdgIn2OFFBackground = handlerCOM.ColorOFF;
        }
        private bool CanAdgIn2ONBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS2ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS2ON);
            AdgS2ONBackground = handlerCOM.ColorOn;
            AdgS2OFFBackground = handlerCOM.ColorOFF;
        }
        private bool CanAdgS2ONBtnClick(object parameter)
        {
            return true;
        }
        //
        public void OnAdgIn2OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn2OFF);
            AdgIn2ONBackground = handlerCOM.ColorOFF;
            AdgIn2OFFBackground = handlerCOM.ColorOn;
        }
        private bool CanAdgIn2OFFBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS2OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS2OFF);
            AdgS2ONBackground = handlerCOM.ColorOFF;
            AdgS2OFFBackground = handlerCOM.ColorOn;
        }
        private bool CanAdgS2OFFBtnClick(object parameter)
        {
            return true;
        }

        /*обработка кнопок канал 3*/
        private bool CanAdgIn3ONBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgIn3ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn3ON);
            AdgIn3ONBackground = handlerCOM.ColorOn;
            AdgIn3OFFBackground = handlerCOM.ColorOFF;
        }
        public void OnAdgS3ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS3ON);
            AdgS3ONBackground = handlerCOM.ColorOn;
            AdgS3OFFBackground = handlerCOM.ColorOFF;
        }
        private bool CanAdgS3ONBtnClick(object parameter)
        {
            return true;
        }
        //
        private bool CanAdgIn3OFFBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgIn3OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn3OFF);
            AdgIn3ONBackground = handlerCOM.ColorOFF;
            AdgIn3OFFBackground = handlerCOM.ColorOn;
        }
        public void OnAdgS3OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS3OFF);
            AdgS3ONBackground = handlerCOM.ColorOFF;
            AdgS3OFFBackground = handlerCOM.ColorOn;
        }
        private bool CanAdgS3OFFBtnClick(object parameter)
        {
            return true;
        }

        /*обработка кнопок канал 4*/
        public void OnAdgIn4ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn4ON);
            AdgIn4ONBackground = handlerCOM.ColorOn;
            AdgIn4OFFBackground = handlerCOM.ColorOFF;
        }
        private bool CanAdgIn4ONBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS4ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS4ON);
            AdgS4ONBackground = handlerCOM.ColorOn;
            AdgS4OFFBackground = handlerCOM.ColorOFF;
        }
        private bool CanAdgS4ONBtnClick(object parameter)
        {
            return true;
        }
        //
        public void OnAdgIn4OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn4OFF);
            AdgIn4ONBackground = handlerCOM.ColorOFF;
            AdgIn4OFFBackground = handlerCOM.ColorOn;
        }
        private bool CanAdgIn4OFFBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS4OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS4OFF);
            AdgS4ONBackground = handlerCOM.ColorOFF;
            AdgS4OFFBackground = handlerCOM.ColorOn;
        }
        private bool CanAdgS4OFFBtnClick(object parameter)
        {
            return true;
        }

        /*обработка кнопок порта*/
        public void OnRefreshBtnClick(object parameter)
        {
            handlerCOM.RefreshBtnClick();
        }
        private bool CanRefreshBtnClick(object parameter)
        {
            return true;
        }

        public void OnOpenBtnClick(object parameter)
        {
            handlerCOM.OpenBtnClick();
        }
        private bool CanOpenBtnClick(object parameter)
        {
            return true;
        }

        public void OnCloseBtnClick(object parameter)
        {
            handlerCOM.CloseBtnClick();
        }
        private bool CanCloseBtnClick(object parameter)
        {
            return true;
        }

        public void OnSendBtnClick(object parameter)
        {
            handlerCOM.SendBtnClick();
        }
        private bool CanSendBtnClick(object parameter)
        {
            return true;
        }

        public void OnClearBtnClick(object parameter)
        {
            handlerCOM.ClearBtnClick();
        }
        private bool CanClearBtnClick(object parameter)
        {
            return true;
        }

        /*обработчик*/
        private void Closed(bool flag)
        {
            handlerCOM.Closed(flag);
        }

        /*обработка текстов - евенты*/
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
