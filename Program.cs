
using SocialNetwork.BLL.Services;
using SocialNetwork.PLL.Views;
using SocialNetwork.DAL.Repositories;
using SocialNetwork.BLL.FriendLogic;

namespace SocialNetwork
{
    class Program
    {
        static MessageService messageService;
        static UserService userService;
        public static MainView mainView;
        public static RegistrationView registrationView;
        public static AuthenticationView authenticationView;
        public static UserMenuView userMenuView;
        public static UserInfoView userInfoView;
        public static UserDataUpdateView userDataUpdateView;
        public static MessageSendingView messageSendingView;
        public static UserIncomingMessageView userIncomingMessageView;
        public static UserOutcomingMessageView userOutcomingMessageView;
        public static FriendRepository friendRepository;
        public static FriendLogic friendLogic;
        public static AddFriendView addFriendView;
        public static UserRepository userRepository;

        static void Main(string[] args)
        {
            // Устанавливаем кодировку для консоли
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            userService = new UserService();
            messageService = new MessageService();

            mainView = new MainView();
            registrationView = new RegistrationView(userService);
            authenticationView = new AuthenticationView(userService);
            userMenuView = new UserMenuView(userService, messageService, addFriendView);
            userInfoView = new UserInfoView();
            userDataUpdateView = new UserDataUpdateView(userService);
            messageSendingView = new MessageSendingView(messageService, userService);
            userIncomingMessageView = new UserIncomingMessageView();
            userOutcomingMessageView = new UserOutcomingMessageView();
            friendRepository = new FriendRepository();
            friendLogic = new FriendLogic(userRepository, friendRepository);
            addFriendView = new AddFriendView(friendLogic);
            userRepository = new UserRepository();

            while (true)
            {
                mainView.Show();
            }
        }
    }
}