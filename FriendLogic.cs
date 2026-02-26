using SocialNetwork.BLL.Exceptions;
using SocialNetwork.DAL.Entities;
using SocialNetwork.DAL.Repositories;


namespace SocialNetwork.BLL.FriendLogic
{
    public class FriendLogic
    {
        private readonly IUserRepository _userRepository;
        private readonly IFriendRepository _friendRepository;

        public FriendLogic(IUserRepository userRepository, IFriendRepository friendRepository)
        {
            _userRepository = userRepository;
            _friendRepository = friendRepository;
        }

        public void AddFriend(int currentUserId, string friendEmail)
        {
            var friend = _userRepository.FindByEmail(friendEmail);

            if (friend == null)
            {
                throw new UserNotFoundException(friendEmail);
            }

            var friendEntity = new FriendEntity
            {
                user_id = currentUserId,
                friend_id = friend.id
            };

            _friendRepository.Create(friendEntity);
        }
    }
}
