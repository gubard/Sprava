using Cai.Ui;
using Cromwell.Ui;
using Diocles.Ui;
using Inanna.Generator;
using Inanna.Ui;
using Melnikov.Ui;
using Pheidippides.Ui;
using Sprava.Ui;
using Weber.Ui;
using NavigationBarView = Inanna.Ui.NavigationBarView;
using NavigationBarViewModel = Inanna.Ui.NavigationBarViewModel;

[assembly: ViewPair(typeof(PaneView), typeof(PaneViewModel))]
[assembly: ViewPair(typeof(MainView), typeof(MainViewModel))]
[assembly: ViewPair(typeof(AppSettingView), typeof(AppSettingViewModel))]
[assembly: ViewPair(typeof(NavigationBarView), typeof(NavigationBarViewModel))]
[assembly: ViewPair(typeof(DeveloperView), typeof(DeveloperViewModel))]
[assembly: ViewPair(typeof(FilesPanelView), typeof(FilesPanelViewModel))]
[assembly: ViewPair(typeof(FileSystemView), typeof(FileSystemViewModel))]
[assembly: ViewPair(typeof(FtpParametersView), typeof(FtpParametersViewModel))]
[assembly: ViewPair(typeof(FtpFilesView), typeof(FtpFilesViewModel))]
[assembly: ViewPair(typeof(FilesPanelHeaderView), typeof(FilesPanelHeaderViewModel))]
[assembly: ViewPair(typeof(CredentialHeaderView), typeof(CredentialHeaderViewModel))]
[assembly: ViewPair(typeof(CredentialView), typeof(CredentialViewModel))]
[assembly: ViewPair(typeof(RootCredentialsView), typeof(RootCredentialsViewModel))]
[assembly: ViewPair(typeof(CredentialParametersView), typeof(CredentialParametersViewModel))]
[assembly: ViewPair(typeof(RootCredentialsHeaderView), typeof(RootCredentialsHeaderViewModel))]
[assembly: ViewPair(typeof(RootToDosView), typeof(RootToDosViewModel))]
[assembly: ViewPair(typeof(ToDoListView), typeof(ToDoListViewModel))]
[assembly: ViewPair(typeof(ToDoParametersView), typeof(ToDoParametersViewModel))]
[assembly: ViewPair(typeof(ToDoTreeView), typeof(ToDoTreeViewModel))]
[assembly: ViewPair(typeof(ToDosHeaderView), typeof(ToDosHeaderViewModel))]
[assembly: ViewPair(typeof(ToDoItemView), typeof(ToDoItemViewModel))]
[assembly: ViewPair(typeof(ChangeParentToDoView), typeof(ChangeParentToDoViewModel))]
[assembly: ViewPair(typeof(SearchToDoView), typeof(SearchToDoViewModel))]
[assembly: ViewPair(typeof(SignUpView), typeof(SignUpViewModel))]
[assembly: ViewPair(typeof(SignInView), typeof(SignInViewModel))]
[assembly: ViewPair(typeof(StackView), typeof(StackViewModel))]
[assembly: ViewPair(typeof(DialogView), typeof(DialogViewModel))]
[assembly: ViewPair(typeof(ExceptionView), typeof(ExceptionViewModel))]
[assembly: ViewPair(typeof(ValidationErrorsView), typeof(ValidationErrorsViewModel))]
[assembly: ViewPair(typeof(ChangeOrderView), typeof(ChangeOrderViewModel))]
[assembly: ViewPair(typeof(FilesView), typeof(FilesViewModel))]
[assembly: ViewPair(typeof(ToDoItemHeaderView), typeof(ToDoItemHeaderViewModel))]
[assembly: ViewPair(typeof(StatusBarView), typeof(StatusBarViewModel))]
[assembly: ViewPair(typeof(ChangeParentCredentialView), typeof(ChangeParentCredentialViewModel))]
[assembly: ViewPair(typeof(CredentialTreeView), typeof(CredentialTreeViewModel))]
[assembly: ViewPair(typeof(LinearBarcodeView), typeof(LinearBarcodeViewModel))]
[assembly: ViewPair(typeof(LinearBarcodeGeneratorView), typeof(LinearBarcodeGeneratorViewModel))]
[assembly: ViewPair(typeof(AddBarcodeFileView), typeof(AddBarcodeFileViewModel))]
[assembly: ViewPair(typeof(AlarmsParametersView), typeof(AlarmsParametersViewModel))]
[assembly: ViewPair(typeof(AlarmsView), typeof(AlarmsViewModel))]
[assembly: ViewPair(typeof(AdaptiveButtonsView), typeof(AdaptiveButtonsViewModel))]
[assembly: ViewPair(typeof(AlarmListView), typeof(AlarmListViewModel))]
[assembly: ViewPair(typeof(LogsView), typeof(LogsViewModel))]
[assembly: ViewPair(typeof(ServiceOfflineStatusView), typeof(ServiceOfflineStatusViewModel))]
