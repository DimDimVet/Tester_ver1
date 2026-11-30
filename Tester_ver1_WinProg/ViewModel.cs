using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Windows.Input;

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
        private bool _releONBtnIsEnable;
        public bool ReleONBtnIsEnable
        {
            get => _releONBtnIsEnable;
            set
            {
                if (_releONBtnIsEnable == value) return;
                _releONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand ReleOFFBtnClick { get; set; }
        private bool _releOFFBtnIsEnable;
        public bool ReleOFFBtnIsEnable
        {
            get => _releOFFBtnIsEnable;
            set
            {
                if (_releOFFBtnIsEnable == value) return;
                _releOFFBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        /*Команды на плату читать ADC*/
        public ICommand ADCReadBtnClick { get; set; }
        private bool _ADCReadBtnIsEnable;
        public bool ADCReadBtnIsEnable
        {
            get => _ADCReadBtnIsEnable;
            set
            {
                if (_ADCReadBtnIsEnable == value) return;
                _ADCReadBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        /*Команды на плату канал 1*/
        public ICommand AdgIn1ONBtnClick { get; set; }
        private bool _adgIn1ONBtnIsEnable;
        public bool AdgIn1ONBtnIsEnable
        {
            get => _adgIn1ONBtnIsEnable;
            set
            {
                if (_adgIn1ONBtnIsEnable == value) return;
                _adgIn1ONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgIn1OFFBtnClick { get; set; }
        private bool _adgIn1OFFBtnIsEnable;
        public bool AdgIn1OFFBtnIsEnable
        {
            get => _adgIn1OFFBtnIsEnable;
            set
            {
                if (_adgIn1OFFBtnIsEnable == value) return;
                _adgIn1OFFBtnIsEnable = value;
                OnPropertyChanged();
            }
        }

        public ICommand AdgS1ONBtnClick { get; set; }
        private bool _adgS1ONBtnIsEnable;
        public bool AdgS1ONBtnIsEnable
        {
            get => _adgS1ONBtnIsEnable;
            set
            {
                if (_adgS1ONBtnIsEnable == value) return;
                _adgS1ONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS1OFFBtnClick { get; set; }
        private bool _adgS1OFFBtnIsEnable;
        public bool AdgS1OFFBtnIsEnable
        {
            get => _adgS1OFFBtnIsEnable;
            set
            {
                if (_adgS1OFFBtnIsEnable == value) return;
                _adgS1OFFBtnIsEnable = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату канал 2*/
        public ICommand AdgIn2ONBtnClick { get; set; }
        private bool _adgIn2ONBtnIsEnable;
        public bool AdgIn2ONBtnIsEnable
        {
            get => _adgIn2ONBtnIsEnable;
            set
            {
                if (_adgIn2ONBtnIsEnable == value) return;
                _adgIn2ONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS2ONBtnClick { get; set; }
        private bool _adgS2ONBtnIsEnable;
        public bool AdgS2ONBtnIsEnable
        {
            get => _adgS2ONBtnIsEnable;
            set
            {
                if (_adgS2ONBtnIsEnable == value) return;
                _adgS2ONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgIn2OFFBtnClick { get; set; }
        private bool _adgIn2OFFBtnIsEnable;
        public bool AdgIn2OFFBtnIsEnable
        {
            get => _adgIn2OFFBtnIsEnable;
            set
            {
                if (_adgIn2OFFBtnIsEnable == value) return;
                _adgIn2OFFBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS2OFFBtnClick { get; set; }
        private bool _adgS2OFFBtnIsEnable;
        public bool AdgS2OFFBtnIsEnable
        {
            get => _adgS2OFFBtnIsEnable;
            set
            {
                if (_adgS2OFFBtnIsEnable == value) return;
                _adgS2OFFBtnIsEnable = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату канал 3*/

        public ICommand AdgIn3ONBtnClick { get; set; }
        private bool _adgIn3ONBtnIsEnable;
        public bool AdgIn3ONBtnIsEnable
        {
            get => _adgIn3ONBtnIsEnable;
            set
            {
                if (_adgIn3ONBtnIsEnable == value) return;
                _adgIn3ONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS3ONBtnClick { get; set; }
        private bool _adgS3ONBtnIsEnable;
        public bool AdgS3ONBtnIsEnable
        {
            get => _adgS3ONBtnIsEnable;
            set
            {
                if (_adgS3ONBtnIsEnable == value) return;
                _adgS3ONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgIn3OFFBtnClick { get; set; }
        private bool _adgIn3OFFBtnIsEnable;
        public bool AdgIn3OFFBtnIsEnable
        {
            get => _adgIn3OFFBtnIsEnable;
            set
            {
                if (_adgIn3OFFBtnIsEnable == value) return;
                _adgIn3OFFBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS3OFFBtnClick { get; set; }
        private bool _adgS3OFFBtnIsEnable;
        public bool AdgS3OFFBtnIsEnable
        {
            get => _adgS3OFFBtnIsEnable;
            set
            {
                if (_adgS3OFFBtnIsEnable == value) return;
                _adgS3OFFBtnIsEnable = value;
                OnPropertyChanged();
            }
        }

        /*Команды на плату канал 4*/
        public ICommand AdgIn4ONBtnClick { get; set; }
        private bool _adgIn4ONBtnIsEnable;
        public bool AdgIn4ONBtnIsEnable
        {
            get => _adgIn4ONBtnIsEnable;
            set
            {
                if (_adgIn4ONBtnIsEnable == value) return;
                _adgIn4ONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS4ONBtnClick { get; set; }
        private bool _adgS4ONBtnIsEnable;
        public bool AdgS4ONBtnIsEnable
        {
            get => _adgS4ONBtnIsEnable;
            set
            {
                if (_adgS4ONBtnIsEnable == value) return;
                _adgS4ONBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgIn4OFFBtnClick { get; set; }
        private bool _adgIn4OFFBtnIsEnable;
        public bool AdgIn4OFFBtnIsEnable
        {
            get => _adgIn4OFFBtnIsEnable;
            set
            {
                if (_adgIn4OFFBtnIsEnable == value) return;
                _adgIn4OFFBtnIsEnable = value;
                OnPropertyChanged();
            }
        }
        public ICommand AdgS4OFFBtnClick { get; set; }
        private bool _adgS4OFFBtnIsEnable;
        public bool AdgS4OFFBtnIsEnable
        {
            get => _adgS4OFFBtnIsEnable;
            set
            {
                if (_adgS4OFFBtnIsEnable == value) return;
                _adgS4OFFBtnIsEnable = value;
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
        }
        private bool CanReleONBtnClick(object parameter)
        {
            return true;
        }

        public void OnReleOFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandOFFRELE);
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
        /*обработка кнопок канал 1*/
        public void OnAdgIn1ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn1ON);
        }
        private bool CanAdgIn1ONBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS1ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS1ON);
        }
        private bool CanAdgS1ONBtnClick(object parameter)
        {
            return true;
        }
        //
        public void OnAdgIn1OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn1OFF);
        }
        private bool CanAdgIn1OFFBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS1OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS1OFF);
        }
        private bool CanAdgS1OFFBtnClick(object parameter)
        {
            return true;
        }

        /*обработка кнопок канал 2*/
        public void OnAdgIn2ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn2ON);
        }
        private bool CanAdgIn2ONBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS2ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS2ON);
        }
        private bool CanAdgS2ONBtnClick(object parameter)
        {
            return true;
        }
        //
        public void OnAdgIn2OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn2OFF);
        }
        private bool CanAdgIn2OFFBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS2OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS2OFF);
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
        }
        public void OnAdgS3ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS3ON);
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
        }
        public void OnAdgS3OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS3OFF);
        }
        private bool CanAdgS3OFFBtnClick(object parameter)
        {
            return true;
        }

        /*обработка кнопок канал 4*/
        public void OnAdgIn4ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn4ON);
        }
        private bool CanAdgIn4ONBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS4ONBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS4ON);
        }
        private bool CanAdgS4ONBtnClick(object parameter)
        {
            return true;
        }
        //
        public void OnAdgIn4OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgIn4OFF);
        }
        private bool CanAdgIn4OFFBtnClick(object parameter)
        {
            return true;
        }
        public void OnAdgS4OFFBtnClick(object parameter)
        {
            handlerCOM.BtnComandClick(handlerCOM.comandAdgS4OFF);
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
