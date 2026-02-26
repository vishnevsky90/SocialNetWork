using SocialNetwork.BLL.Exceptions;
using SocialNetwork.BLL.FriendLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialNetwork.PLL.Views
{
    public class AddFriendView
    {
        private readonly FriendLogic _friendLogic;

        public AddFriendView(FriendLogic friendLogic)
        {
            _friendLogic = friendLogic;
        }

        public void Show(int currentUserId)
        {
            Console.WriteLine("Введите email пользователя для добавления в друзья:");
            string email = Console.ReadLine();

            try
            {
                _friendLogic.AddFriend(currentUserId, email);
                Console.WriteLine("Пользователь успешно добавлен в друзья!");
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception)
            {
                Console.WriteLine("Произошла ошибка при добавлении в друзья.");
            }
        }
    }
}
