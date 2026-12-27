namespace TaskApi.Models
{
    public class AccessToken
    {
        public AccessToken(string token, string username, DateTime expiresAt)
        {
            Token = token;
            UserName = username;
            ExpiresAt = expiresAt;
        }

        public string Token { get; private set; }
        public string UserName { get; private set; }
        public DateTime ExpiresAt { get; private set; }
    }
}
